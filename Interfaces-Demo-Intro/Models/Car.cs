using Interfaces_Demo_Intro.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Demo_Intro.Models
{
    public class Vehicle
    {

    }
    // Car class implementing IMovable
    public class Car : Vehicle, IMovable 
    {
       
        public string Model { get; set; }
        public int FuelLevel { get; private set; }
        public int Consumption { get; private set; }

        public Car(string model, int initialSpeed, int consumption)
        {
            Model = model;
            Speed = initialSpeed;
            Consumption = consumption;
            FuelLevel = 100;
              
        }

        private int _speed;

        public int Speed
        {
            get { return _speed; }
            set { 
                if (value < 0) value = 0; 
                _speed = value; 
            }
        }


        public void Move()
        {
            if (FuelLevel > 0)
            {
                Console.WriteLine($"{Model} is driving at {Speed} km/h on the road!");
                FuelLevel -= Consumption;
            }
            else
            {
                Console.WriteLine($"{Model} has run out of fuel!");
            }
        }

        public void Refuel()
        {
            FuelLevel = 100;
            Console.WriteLine($"{Model} has been refueled!");
        }
    }
}
