using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ExampleTwo
{
    internal interface ICustomComerer
    {
        bool Comerer(int X, int Y);
    }


    class AscCustomComperer : ICustomComerer
    {
        public bool Comerer(int X, int Y) => X > Y;
    }

    class DecCustomComperer : ICustomComerer
    {
        public bool Comerer(int X, int Y) => X < Y;
    }


}
