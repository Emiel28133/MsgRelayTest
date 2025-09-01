using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class RelayClient
{
    static void Main(string[] args)
    {
        TcpClient client = new TcpClient("localhost", 5000);
        NetworkStream stream = client.GetStream();

        Console.WriteLine("Connected to relay server.");

        // Start background thread to listen for messages
        Thread receiveThread = new Thread(() =>
        {
            try
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine("\n[Message] " + msg);
                }
            }
            catch { }
        });
        receiveThread.Start();

        // Main thread sends messages
        while (true)
        {
            string msg = Console.ReadLine();
            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);
        }
    }
}