using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace horasha
{
    internal class circle:shape
    {
        internal class rectangle : shape
        {
            private double radius;
            public double Radius
            {
                get { return radius; }
                set
                {
                    if (value < 0)
                    {
                        throw new ArgumentException("width cannot be negitive");
                    }
                    radius = value;
                }
            }
            public rectangle(double radius) : base
                {
                Radius = radius;
            }
        }
    }
}
