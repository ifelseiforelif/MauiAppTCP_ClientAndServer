using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MauiApp2
{
    internal class MyTcpServer
    {
        private static readonly int _PORT = 5000;
        public static event Action<string>? OnLog;
      
        private static async Task HandleClientAsync(TcpClient client)
        {
            using NetworkStream stream = client.GetStream();
            using StreamReader sr = new StreamReader(stream, Encoding.UTF8);
            try
            {
               
                while (true)
                {
                    string? messageFromClient = await sr.ReadLineAsync();
                    if (messageFromClient == null)
                    {
                        break;
                    }
                    OnLog?.Invoke($"Server received: {messageFromClient}");
                    byte[] bytesResponse = Encoding.UTF8.GetBytes($"Your message was {messageFromClient}\n");
                    await stream.WriteAsync(bytesResponse, 0, bytesResponse.Length);
                 
                }
            }
            catch (Exception ex)
            {

                OnLog?.Invoke($"{ex.Message}");
            }
            finally
            {
                OnLog?.Invoke($"Client disconnected {client.Client.RemoteEndPoint}");
                client.Close();

            }
        }
        public static async Task RunAsync()
        {
            //слухаємо все на порту _PORT
            TcpListener listener = new TcpListener(IPAddress.Any, _PORT);
            //Запускаємо прослуховування
            listener.Start();
            OnLog?.Invoke("Server has been started");
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                OnLog?.Invoke($"Client connected {client.Client.RemoteEndPoint}");
                _ = HandleClientAsync(client);

            }
        }
    }
}
