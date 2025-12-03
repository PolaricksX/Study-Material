using Interfaces_Demo_Intro.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Demo_Intro.Models
{
    // Turtle class implementing IMovable
    public class Turtle : IMovable
    {
        public int Speed { get; set; }
        public int Energy { get; private set; }
        public string Name { get; set; }

        public Turtle(string name, int initialSpeed)
        {
            Name = name;
            Speed = initialSpeed;
            Energy = 10;
        }

        public void Move()
        {
            if (Energy > 0)
            {
                Console.WriteLine($"{Name} is slowly crawling at {Speed} km/h!");
                Energy -= 2;
            }
            else
            {
                Console.WriteLine($"{Name} is too tired to move...");
            }
        }

        public void Rest()
        {
            Energy = 10;
            Console.WriteLine($"{Name} has rested and recovered energy!");
        }
    }
}
