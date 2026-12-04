using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Knock_knock.model;



namespace Knock_knock.Strategies
{
    public class SequentialJokeSelector : IJokeSelector
    {
        private readonly List<KnockKnockJoke> _jokes;
        private int _currentIndex;
        private readonly object _lock = new();

        public SequentialJokeSelector(List<KnockKnockJoke> jokes)
        {
            _jokes = jokes;
            _currentIndex = 0;
        }

        public KnockKnockJoke SelectJoke()
        {
            lock (_lock)
            {
                KnockKnockJoke joke = _jokes[_currentIndex];

                _currentIndex++;

                if (_currentIndex >= _jokes.Count)
                {
                    _currentIndex = 0;
                }

                return joke;
            }
        }
    }
}
