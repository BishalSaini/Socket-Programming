using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class ServerProgram
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Server started on port 5000");

        var dataset = new Dictionary<string, Dictionary<string, int>>
        {
            {"SetA", new Dictionary<string, int>{{"One",1},{"Two",2}} },
            {"SetB", new Dictionary<string, int>{{"Three",3},{"Four",4}} },
            {"SetC", new Dictionary<string, int>{{"Five",5},{"Six",6}} },
            {"SetD", new Dictionary<string, int>{{"Seven",7},{"Eight",8}} },
            {"SetE", new Dictionary<string, int>{{"Nine",9},{"Ten",10}} }
        };

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Thread t = new Thread(() => HandleClient(client, dataset));
            t.Start();
        }
    }

    static void HandleClient(TcpClient client, Dictionary<string, Dictionary<string, int>> dataset)
    {
        try
        {
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[4096];
            int bytes = stream.Read(buffer, 0, buffer.Length);
            string encryptedRequest = Encoding.UTF8.GetString(buffer, 0, bytes);

            string request = EncryptDecrypt.Decrypt(encryptedRequest);
            Console.WriteLine($"Received: {request}");

            string response;

            if (string.IsNullOrWhiteSpace(request))
            {
                response = "EMPTY";
            }
            else
            {
                string[] parts = request.Split('-');

                if (parts.Length == 2 && dataset.ContainsKey(parts[0]) && dataset[parts[0]].ContainsKey(parts[1]))
                {
                    int num = dataset[parts[0]][parts[1]];

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(num.ToString());
                    for (int i = 0; i < num; i++)
                    {
                        sb.AppendLine(DateTime.Now.AddSeconds(i).ToString("dd-MM-yyyy HH:mm:ss"));
                    }
                    response = sb.ToString();
                }
                else
                {
                    response = "Invalid request";
                }
            }

            string encryptedResponse = EncryptDecrypt.Encrypt(response);

            byte[] respData = Encoding.UTF8.GetBytes(encryptedResponse);
            stream.Write(respData, 0, respData.Length);

            stream.Close();
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Client error: {ex.Message}");
        }
    }
}
