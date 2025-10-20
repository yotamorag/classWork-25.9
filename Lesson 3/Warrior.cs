using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_3
{
    internal class Warrior:Player
    {
        public bool HasSword
        {
            get; private set;
        }
        public Warrior(string name, bool HasSword):base(name)
        {
            Name = name;
            HasSword=false;
        }
    }
}
