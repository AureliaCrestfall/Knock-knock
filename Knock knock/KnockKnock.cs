using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Knock_knock
{
    public class KnockKnock
    {
        
        public const string FinishedPrefix = "DONE:";

        private static readonly List<KnockKnockJoke> Jokes = new()
    {
        new KnockKnockJoke { Who = "Lettuce", Punchline = "Lettuce in, it's cold out here!" },
        new KnockKnockJoke { Who = "Boo",     Punchline = "Don't cry, it's only a joke!" },
        new KnockKnockJoke { Who = "Orange",  Punchline = "Orange you glad I didn't say banana?" },
        new KnockKnockJoke { Who = "Cow says", Punchline = "No, a cow says moooo!" }
    };

        private static readonly Random Rng = new();

        private ConversationState _state;
        private readonly KnockKnockJoke _joke;

        public KnockKnock()
        {
            _joke = Jokes[Random.Shared.Next(Jokes.Count)];
        }

        public bool IsFinished => _state == ConversationState.Finished;

        public string Start()
        {
            _state = ConversationState.WaitingForWhosThere;
            return "Knock! Knock!";
        }

        public string Process(string input)
        {
            input = input.Trim();

            switch (_state)
            {
                case ConversationState.WaitingForWhosThere:
                    if (Matches(input, "Who is there"))
                    {
                        _state = ConversationState.WaitingForWho;
                        return _joke.Who;
                    }
                    return "You are supposed to say: Who is there";

                case ConversationState.WaitingForWho:
                    if (Matches(input, $"{_joke.Who} who?"))
                    {
                        _state = ConversationState.Finished;
                        return FinishedPrefix + _joke.Punchline;
                    }
                    return $"You are supposed to say: {_joke.Who} who?";

                default:
                    return FinishedPrefix + "The joke is over.";
            }
        }

        private static bool Matches(string input, string expected)
            => string.Equals(input, expected, StringComparison.OrdinalIgnoreCase);
    }
}
