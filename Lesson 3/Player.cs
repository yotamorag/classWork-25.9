using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_3
{
    internal class Player
    {
        public string Name { get; init; }
        public int strength { get; protected set; }
        public int HealingPoints { get; protected set; }
        public Player(string name)
        {
            this.Name = name;
            HealingPoints = 10;
            strength = 100;
        }
        public virtual void Attack(Player p2)
        {
            Console.WriteLine("Haa Ha");
            p2.HealingPoints -= strength;
        }
    }
    }

    

