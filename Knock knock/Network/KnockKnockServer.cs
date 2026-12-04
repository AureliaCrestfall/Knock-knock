using System.Net;
using System.Net.Sockets;
using System.Text;
using Knock_knock.Options;
using Knock_knock.Strategies;

namespace Knock_knock.Network
{
    public class KnockKnockServer
    {
        
        private static readonly UTF8Encoding _utf8 = new UTF8Encoding(false);    
        private const string FinishedPrefix = "DONE:";

        private readonly ServerOptions _options;
        private readonly IJokeSelector _jokeSelector;

        private readonly object _lock = new();
        private int _activeClients;

        public KnockKnockServer(ServerOptions options,IJokeSelector jokeSelector)
        {
            _options = options;
            _jokeSelector = jokeSelector;
        }

        public void Run()
        {
            TcpListener listener = new TcpListener(IPAddress.Loopback, _options.Port);
            listener.Start();
            Console.WriteLine($"Server listening on port {_options.Port} (max {_options.MaxClients} clients)...");

            while (true)
            {
                
                TcpClient client = listener.AcceptTcpClient();

                
                bool hasRoom;
                lock (_lock)
                {
                    hasRoom = _activeClients < _options.MaxClients;
                    if (hasRoom)
                    {
                        _activeClients++;
                    }
                }

                if (!hasRoom)
                {
                    RejectClient(client);
                    continue;
                }

                
                Thread thread = new Thread(() => HandleClient(client));
                thread.Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                using (client)
                {
                    Console.WriteLine("Client connected.");

                    using NetworkStream stream = client.GetStream();
                    using StreamReader reader = new StreamReader(stream, _utf8);
                    using StreamWriter writer = new StreamWriter(stream, _utf8);
                    writer.AutoFlush = true;
                    writer.NewLine = "\n";

                    KnockKnock protocol = new KnockKnock(_jokeSelector.SelectJoke());
                    Send(writer, protocol.Start());

                    while (!protocol.IsFinished)
                    {
                        string? line = reader.ReadLine();
                        if (line == null)
                        {
                            break; 
                        }

                        Console.WriteLine($"CLIENT: {line}");

                        string reply = protocol.Process(line);
                        if (protocol.IsFinished)
                        {
                            reply = FinishedPrefix + reply;
                        }
                        Send(writer, reply);
                    }

                    Console.WriteLine("Done.");
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Client error: {ex.Message}");
            }
            finally
            {
                lock (_lock)
                {
                    _activeClients--;
                }
            }
        }

        private static void RejectClient(TcpClient client)
        {
            Console.WriteLine("Client rejected: maximum number of clients reached.");

            try
            {
                using (client)
                {
                    StreamWriter writer = new StreamWriter(client.GetStream(), _utf8);
                    writer.AutoFlush = true;
                    writer.NewLine = "\n";
                    Send(writer, FinishedPrefix + "Server is full, try again later.");
                }
            }
            catch (Exception)
            {
                
            }
        }

        private static void Send(StreamWriter writer, string message)
        {
            writer.WriteLine(message);
            Console.WriteLine($"SERVER: {message}");
        }
    }
}
