using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Knock_knock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var listener = new TcpListener(IPAddress.Loopback, 5000);
            listener.Start();
            Console.WriteLine("Server lissening on port 5000...");

            while (true) // en client ad gangen; ny samtale = ny joke
            {
                using TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("Client connected.");
                NetworkStream stream = client.GetStream();

                var protocol = new KnockKnock();
                Send(stream, protocol.Start());

                byte[] buffer = new byte[1024];
                while (!protocol.IsFinished)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break; // clienten lukkede forbindelsen

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"CLIENT: {message}");

                    string reply = protocol.Process(message);
                    Console.WriteLine($"SERVER: {reply}");
                    Send(stream, reply);
                }
                Console.WriteLine("Done.");
            }

            static void Send(NetworkStream stream, string message)
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                stream.Write(data, 0, data.Length);
            }
        }
    }
}
