using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_3
{
    internal class wizard : Player
    {
        public int MagicLevel { get; private set; }
        public wizard(string name, int level) : base(name)
        {
            Name = name;
            MagicLevel = level;
        }
       
    }
}
