using Knock_knock.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Knock_knock
{
    
    public class KnockKnock
    {
        private ConversationState _state;
        private readonly KnockKnockJoke _joke;

        public KnockKnock(KnockKnockJoke joke)
        {
            _joke = joke;
        }

        public bool IsFinished => _state == ConversationState.Finished;

        public string Start()
        {
            _state = ConversationState.WaitingForWhosThere;
            return "Knock! Knock!";
        }

      
        public string Process(string input)
        {
            string answer = input.ToLower();

            switch (_state)
            {
                case ConversationState.WaitingForWhosThere:
                    if (answer == "who's there" || answer == "who is there")
                    {
                        _state = ConversationState.WaitingForWho;
                        return _joke.Who;
                    }
                    return "You are supposed to say: Who's there?";

                case ConversationState.WaitingForWho:
                    if (answer == $"{_joke.Who} who".ToLower())
                    {
                        _state = ConversationState.Finished;
                        return _joke.Punchline;
                    }
                    return $"You are supposed to say: {_joke.Who} who?";

                default:
                    return "The joke is over.";
            }
        }
    }
}
