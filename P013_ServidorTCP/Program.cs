using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        int puerto = 4000;
        TcpListener servidor = null;

        try
        {
            // Crear listener en cualquier IP local
            servidor = new TcpListener(IPAddress.Any, puerto);
            servidor.Start();

            Console.WriteLine("Servidor TCP iniciado en el puerto 5000...");
            Console.WriteLine("Esperando cliente...");

            // Aceptar UN cliente
            TcpClient cliente = servidor.AcceptTcpClient();
            Console.WriteLine("Cliente conectado.");

            NetworkStream stream = cliente.GetStream();
            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);
            writer.AutoFlush = true;

            string mensaje;

            while (true)
            {
                mensaje = reader.ReadLine();

                if (mensaje == null)
                    break;

                Console.WriteLine("Cliente: " + mensaje);

                string respuesta = ProcesarComando(mensaje);

                writer.WriteLine(respuesta);

                if (mensaje.ToUpper() == "SALIR")
                    break;
            }

            Console.WriteLine("Cliente desconectado.");
            reader.Close();
            writer.Close();
            cliente.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            if (servidor != null)
                servidor.Stop();
        }

        Console.WriteLine("Servidor finalizado.");
    }

    static string ProcesarComando(string comando)
    {
        if (string.IsNullOrWhiteSpace(comando))
            return "Comando vacío.";

        string cmd = comando.ToUpper();

        if (cmd == "HOLA")
        {
            return "Hola, cliente.";
        }
        else if (cmd == "HORA")
        {
            return "Hora actual: " + DateTime.Now.ToString("HH:mm:ss");
        }
        else if (cmd.StartsWith("MAYUS "))
        {
            string texto = comando.Substring(6);
            return texto.ToUpper();
        }
        else if (cmd == "SALIR")
        {
            return "Conexión cerrada.";
        }
        else
        {
            return "Comando no reconocido.";
        }
    }
}