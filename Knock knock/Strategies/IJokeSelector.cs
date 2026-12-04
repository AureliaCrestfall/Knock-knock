using Knock_knock.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Knock_knock.Strategies
{
    public interface IJokeSelector
    {
        KnockKnockJoke SelectJoke();
    }
}
