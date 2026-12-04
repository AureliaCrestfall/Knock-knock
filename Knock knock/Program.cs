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

            while (true)
            {
                // Hovedtråden gør KUN det her: vent på en ny klient...
                TcpClient client = listener.AcceptTcpClient();   // ingen "using" her!

                // ...og giv den til en ny tråd, som tager sig af samtalen.
                var thread = new Thread(() => HandleClient(client));
                thread.Start();
            }
        }

        // Kører i sin egen tråd - én gang pr. klient
        static void HandleClient(TcpClient client)
        {
            try
            {
                using (client)   // "using" flyttes hertil, så klienten lukkes når TRÅDEN er færdig
                {
                    Console.WriteLine("Client connected.");
                    NetworkStream stream = client.GetStream();

                    var protocol = new KnockKnock();   // egen instans pr. klient = egen tilstand
                    Send(stream, protocol.Start());

                    byte[] buffer = new byte[1024];
                    while (!protocol.IsFinished)
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead == 0) break;

                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine($"CLIENT: {message}");

                        string reply = protocol.Process(message);
                        Console.WriteLine($"SERVER: {reply}");
                        Send(stream, reply);
                    }
                    Console.WriteLine("Done.");
                }
            }
            catch (Exception ex)   // en klient der dropper må ikke vælte hele serveren
            {
                Console.WriteLine($"Client error: {ex.Message}");
            }
        }

        static void Send(NetworkStream stream, string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            stream.Write(data, 0, data.Length);
        }
    }
}