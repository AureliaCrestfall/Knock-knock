using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Knock_knock.model;

namespace Knock_knock.Options
{
    public class AppSettings
    {
        public ServerOptions Server { get; set; }

        public JokeSelectionOptions JokeSelection { get; set; }

        public List<KnockKnockJoke> Jokes { get; set; }

        public static AppSettings Load(string path)
        {
            string json = File.ReadAllText(path);

            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (settings == null)
            {
                throw new InvalidOperationException("Could not read appsettings.json.");
                    
            }

            

            return settings;
        }

       
        
    }
}
