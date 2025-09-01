using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;

class RelayServer
{
    private static List<TcpClient> clients = new List<TcpClient>();
    private static object lockObj = new object();

    static void Main(string[] args)
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Relay server running on port 5000...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            lock (lockObj) clients.Add(client);

            Console.WriteLine("New client connected!");
            Thread clientThread = new Thread(HandleClient);
            clientThread.Start(client);
        }
    }

    private static void HandleClient(object obj)
    {
        TcpClient client = (TcpClient)obj;
        NetworkStream stream = client.GetStream();

        try
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                if (bytesRead == 0) break; // client disconnected

                string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine("Received: " + msg);

                // Relay message to all other clients
                lock (lockObj)
                {
                    foreach (var otherClient in clients)
                    {
                        if (otherClient != client)
                        {
                            try
                            {
                                otherClient.GetStream().Write(buffer, 0, bytesRead);
                            }
                            catch { }
                        }
                    }
                }
            }
        }
        catch { }
        finally
        {
            Console.WriteLine("Client disconnected.");
            lock (lockObj) clients.Remove(client);
            client.Close();
        }
    }
}
