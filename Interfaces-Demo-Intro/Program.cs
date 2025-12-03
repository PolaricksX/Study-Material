using Interfaces_Demo_Intro.Interfaces;
using Interfaces_Demo_Intro.Models;

namespace Interfaces_Demo_Intro
{
    // Game class to demonstrate usage
    public class Game
    {
        public static void Main()
        {
            // Create instances of our movable objects
            Car sportsCar = new Car("Ferrari", 200,40);
            Car familyCar = new Car("Volvo", 120,20);
            Turtle pet = new Turtle("Speedy", 1);

            // Create a list of movable objects
            List<IMovable> movableObjects = new List<IMovable>
            {
                sportsCar,
                familyCar,
                pet
            };

            // Simulate some game rounds
            Console.WriteLine("=== Game Starting ===\n");

            // Move all objects for 3 rounds
            for (int round = 1; round <= 4; round++)
            {
                Console.WriteLine($"Round {round}:");
                foreach (IMovable obj in movableObjects)
                {
                    obj.Move();
                }
                Console.WriteLine();
            }

            // Demonstrate specific object actions
            sportsCar.Refuel();
            pet.Rest();

            Console.WriteLine("\n=== Final Round ===");
            foreach (var obj in movableObjects)
            {
                obj.Move();
            }
        }
    }
}
