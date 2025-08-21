using System;
using System.Net.Sockets;
using System.Text;

class ClientProgram
{
    static void Main()
    {

        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        Console.Write("Enter your request : ");
        string request = Console.ReadLine();

        string encryptedRequest = EncryptDecrypt.Encrypt(request);
        byte[] data = Encoding.UTF8.GetBytes(encryptedRequest);
        stream.Write(data, 0, data.Length);


        byte[] buffer = new byte[4096];
        int bytes = stream.Read(buffer, 0, buffer.Length);
        string encryptedResponse = Encoding.UTF8.GetString(buffer, 0, bytes);

        string response = EncryptDecrypt.Decrypt(encryptedResponse);

        Console.WriteLine("\nServer Response:");
        Console.WriteLine(response);

        stream.Close();
        client.Close();
    }
}
