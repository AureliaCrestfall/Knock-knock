using System;
using System.IO;
using Knock_knock.Network;
using Knock_knock.Options;
using Knock_knock.Strategies;

namespace Knock_knock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string settingsFile = Path.Combine(
                    AppContext.BaseDirectory,
                    "appsettings.json");

                if (!File.Exists(settingsFile))
                {
                    throw new FileNotFoundException(
                        $"Configuration file was not found: {settingsFile}");
                }

                AppSettings settings = AppSettings.Load(settingsFile);

                IJokeSelector jokeSelector =
                    CreateJokeSelector(settings);

                KnockKnockServer server =
                    new KnockKnockServer(
                        settings.Server,
                        jokeSelector);

                server.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine("The server could not start:");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static IJokeSelector CreateJokeSelector(
            AppSettings settings)
        {
            return settings.JokeSelection.Strategy switch
            {
                "Random" => new RandomJokeSelector(settings.Jokes),

                "Sequential" => new SequentialJokeSelector(settings.Jokes),

                _ => throw new InvalidOperationException(
                    $"Unknown joke selection strategy: {settings.JokeSelection.Strategy}")
            };
        }
    }
}