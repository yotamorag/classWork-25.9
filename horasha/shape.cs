using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace horasha
{
    internal class shape
    {
        public string Name { get; init; }

        public shape (string name)
        {
            Name = name;
        }

        public virtual double CalculateArea()
        {
            return 0;
        }
        public virtual double CalculatePerimeter()
        {
            return 0;
        }

    }
}
