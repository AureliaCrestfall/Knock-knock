using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Knock_knock.model;
using Knock_knock.Options;
using Microsoft.Extensions.Options;


namespace Knock_knock.Strategies
{
    public class RandomJokeSelector : IJokeSelector
    {
        private readonly List<KnockKnockJoke> _jokes;

        public RandomJokeSelector(List<KnockKnockJoke> jokes)
        {
            _jokes = jokes;
        }

        public KnockKnockJoke SelectJoke()
        {
            int index = Random.Shared.Next(_jokes.Count);

            return _jokes[index];
        }
    }
}