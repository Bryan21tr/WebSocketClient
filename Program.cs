using System;
using WebSocketSharp.NetCore;

namespace ChatClient
{
    class Program
    {
        static void Main(string[] args)
        {
            // URL del servidor WebSocket
            string url = "ws://localhost:8080/chat";

            using (var ws = new WebSocket(url))
            {
                // Evento al recibir mensaje
                ws.OnMessage += (sender, e) =>
                {
                    Console.WriteLine($"Mensaje recibido del servidor: {e.Data}");
                };

                // Evento al conectarse
                ws.OnOpen += (sender, e) =>
                { 
                    Console.WriteLine("Conexión establecida.");
                    
                };

                // Evento al cerrarse la conexión
                ws.OnClose += (sender, e) =>
                {
                    Console.WriteLine("Conexión cerrada.");
                };

                // Conectar al servidor
                ws.Connect();

                Console.WriteLine("Presiona 'Enter' para enviar un mensaje o 'quit' para salir.");

                while (true)
                {
                    string input = Console.ReadLine();
                    if (input.ToLower() == "quit")
                        break;

                    ws.Send(input);
                }

                ws.Close();
            }
        }
    }
}