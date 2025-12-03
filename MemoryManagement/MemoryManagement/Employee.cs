using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoryManagement
{
    /// <summary>
    /// Demo class: contains a basic data member (salary) and an object of Address class
    /// </summary>
    class Employee
    {
        private double salary;
        private Address address;

        public Employee(int salary = 0)
        {
            Salary = salary;

            //Address object needs to be initialized to be used:
            address = new Address()
            {
                Number = 1234,
                StreetName = "ABC Road",
                PostalCode = "ABCD123"
            };

        }
        public double Salary
        {
            get { return salary; }
            set { salary = value; }
        }

        public Address Address
        {
            get { return address; }
            set { address = value; }
        }


    }

    class Address
    {
        public int Number { get; set; }
        public string StreetName { get; set; }
        public string PostalCode { get; set; }
    }
}
