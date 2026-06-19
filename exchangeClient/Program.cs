// See https://aka.ms/new-console-template for more information

using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;


TcpClient client = new TcpClient();
int remotePort = 3800;
string? message;
try
{
    client.Connect(IPAddress.Loopback, remotePort);
    NetworkStream ns = client.GetStream();
    using StreamWriter sw = new StreamWriter(ns);
    using StreamReader sr = new StreamReader(ns);
    sw.AutoFlush = true;
    
    string? input1 = sr.ReadLine();
    Console.Write(input1);
    message = Console.ReadLine();
    sw.WriteLine(message);
    
    string? input2 = sr.ReadLine();
    Console.Write(input2);
    message = Console.ReadLine();
    sw.WriteLine(message);
    
    string? authResult = sr.ReadLine();
    if (authResult != null && authResult.Contains("busy"))
    {
        Console.WriteLine(authResult);
        return;
    }

    
    do
    {
        Console.Write("Enter currency to exchange(USD EURO/EURO USD):");
        message = Console.ReadLine();
        sw.WriteLine(message);
        
        if (message == "exit") break;
        
        message = sr.ReadLine();
        Console.WriteLine($"{client.Client.RemoteEndPoint}:{message}");
    } while (true);
    ns.Close();
    client.Close();
    Console.ReadLine();
}
catch (Exception e)
{
    Console.WriteLine(e);
    throw;
}
finally
{
    client.Close();
}








