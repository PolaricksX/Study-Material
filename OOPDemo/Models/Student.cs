using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPDemo.Models
{
    /// <summary>
    /// Student class used for demo.
    /// Created in a separate file and folder: better practice to keep our project clean.
    /// </summary>
    class Student
    {
        /**
         * Data Members:
         * 
         *  - Assignment to default values: 
         *      - Can take place in the constructor.
         *      - Can take place while declaration if these value are not passed from the user for the program.
         *      - Can use default values in the constructor passed variables as well.
         *      
         *  - Object, Collections & Arrays data members require initialization using the new operator. Done on 
         *      - Declaration. (or)
         *      - In the constructor.
         *      
         */
        //Basic (string is not basic but added here (will be discussed later))
        private int _id, _age; 
        private string _firstName, _lastName;
        private string _program;
        private bool _isRegisted;

        //Complex: Arrays, lists objects: require initialization
        //public double[] _grades = new double[10];
        private double[] _grades; //needs initialization: = new double[10];

        //Constants
        private const double TAX_RATE = 1.15;
        private readonly int   NUMBER_COURSES;

        //Method - Behaviors

        /**
        * Constructors: create different constructors if needed.
        * 
        * A constructor with no arguments is known as default constructor.
        * You will loose the option to use a default constructor once there is a constructor with arguments
        * To be able to use a default constructor, either use a default value for arguments or create an empty constructor
        * 
        * code snippet: ctor to create a constructor
        */

        //public Student()
        //{
        //    NUMBER_COURSES = 20;
        //    _grades = new double[NUMBER_COURSES];
        //}

        public Student(int id=999) //an argument with default value
        {
            NUMBER_COURSES = 20;
            _grades = new double[NUMBER_COURSES];
            //this._id = id; //this keyword is used to identify private data field from passed argument.
            //SetID(id); //Validate using the setter.
            ID = id; // Validate using the property S
        }

        //Constructor with three parameters
        public Student(int id, string firstName, string lastName) 
            :this(id)
        {
            //NUMBER_COURSES = 20;
            //_grades = new double[NUMBER_COURSES];  
            //_id = id;
            //_firstName = firstName;
            //_lastName = lastName;
            FirstName = firstName; //Using properties to set  backing fields
            LastName = lastName;
        }
        public Student(string firstName, string lastName)
            : this() //will use the default value of 999 for ID
        {
            FirstName = firstName; //Using properties to set  backing fields
            LastName = lastName;
        }

        public Student(int id_x, string firstName_x, string lastName_x, string program)
            : this(id_x, firstName_x, lastName_x)
        {
            //_program = program;
            Program = program;
        }

        //public Student(int id, string program)
        //    :this(id,"No Name","No Name")
        //{
        //    _program = program;
        //}

        //Destructor: will be called automatically when the object is out of scope
        ~Student()
        {
            //Mainly used to release resources
        }


        /**
       * Getter & Setter methods: 
       *  - Used to retrieve and changes values of private data fields.
       *  - Not commonly used in .NET as we use Properties (discussed below)
       */

        /* Getters
         *  - Never change a value of backing field in a setter.
         *  - Always have a public access modifier
         *  - Note the use of the verb Get in the name of the method.
         */

        //Getters: methods
        public string GetFirstName()
        {
            return _firstName;
        }

        public string GetLastName()
        {
            return _lastName;
        }

        public int GetID()
        {
            return _id;
        }

        /* Setters
        *  - Note the use of the verb set in the name of the method.
        *  - Validation of private field takes place in setters.
        */
        public void SetLastName(string lastName)
        {
            //Validation: no empty or null
            if (string.IsNullOrEmpty(lastName))
                //throw new ArgumentException("Last Name cannot be null or empty", "LastName");
                throw new ArgumentException("Last Name cannot be null or empty", nameof(lastName));

            _lastName = lastName;
        }
        public void SetProgram(string program)
        {
            //Validation: if empty or null set "Not Decided"
            if (string.IsNullOrEmpty(program))
                _program = "Not Decided";

            _program = program;
        }

        //Setter and getter at the same time: set the value and return it.
        public string SetFirstName(string firstName)
        {
            if (string.IsNullOrEmpty(firstName))
                throw new ArgumentException("First Name cannot be null", nameof(_firstName));

            return _firstName = firstName;
        }

        //Setter and getter at the same time: set the value and return it.        
        //Overloaded setter: different setters for the same backing field with different inputs.
        public int SetAge(int age)
        {
            //validation: age should be greater than 16
            if (_age <= 16) //add constant
                throw new ArgumentOutOfRangeException(nameof(age), "Age should be greater than 16");

            return _age = age;
        }

        public int SetAge(DateTime dob)
        {
            //validation: age should be greater than 16
            if (DateTime.Today.Year - dob.Year <= 16) //add constant
                throw new ArgumentOutOfRangeException(nameof(dob), "Age should be greater than 16");

            return _age = DateTime.Today.Year - dob.Year;
        }

        //Note the use of a private Setter: used for validation only
        private void SetID(int id)
        {
            //validation: id should have 3 digits
            if (id < 100)
                throw new ArgumentOutOfRangeException(nameof(id), "ID should have 3 digits");

            _id = id;
        }

        //Behavior Methods

        //Special Type of getter that depends on multiple backing fields
        public string GetFullName()
        {
            return $"{_lastName}, {_firstName}";
        }

        public double GetHighestGrade()
        {
            double max = _grades[0];
            for (int i = 1; i < _grades.Length; i++)
            {
                if (max < _grades[i])
                    max = _grades[i];
            }
            return max;
            //or
            //return _grades.Max(); //this is still O(n)
        }

        //Behavior Method
        public string DisplayStudentDetails()
        {
            return $"ID: {_id} - Name: {GetFullName()}";
        }

        //Behavior method
        public double CalculateTax(double income)
        {
            return income * (TAX_RATE - 1);
        }

        /**
        * Properties (a .Net feature):
        * 
        * Auto-implemented Properties in C# and any other .Net language will create a private field (under the hood) that will support the public field.
        * Properties facilitate creating setters and getters.
        * 
        * How to check that a private field is created? (After building the project) 
        * 
        * We can use a .NET Disassembler. .Net always installs one, usually installed under: (for version 4.6.1 change path as per the version installed on your system)
        * C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.6.1 Tools\ildasm.exe
        * Locate the DLL file created by the project and open it using the ildasm.exe, examine the defined classes.
        * All public properties will have private data field backing it.
        */

        //Auto-implemented property (or short properties)
        public double GPA { get; set; }
        public int IQ { get; private set; }


        /**
        * Full Property includes:
        *  - A private data field (backing field)
        *  - Public property with same data type of the private backing data field.
        *  - get code block: returns the private backing field.
        *  - set code block: uses value is a keyword for the passed argument to change the value of the backing field.
        *      Validation takes place in the Set block.
        */

        private string _address;

        public string Address
        {
            get { return _address; }
            set
            {
                //Validation
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Address cannot be empty or null", nameof(Address));
                _address = value;
            }
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("First Name cannot be null", nameof(FirstName));
                _firstName = value;
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Last Name cannot be null", nameof(LastName));
                _lastName = value;
            }
        }

        public string Program
        {
            get { return _program; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _program = value;
                else
                    _program = "NOT Decided";
                //We do not always need to throw an exception. It depends on the requirements\logic. 
            }
        }

        public int ID
        {
            get { return _id; }
            private set //note the private access modifier
            {
                if (value < 100)
                    throw new ArgumentException("ID has to be at least 3 digits", nameof(ID));

                _id = value;
            }
        }

        //Calculated Property: has a get block only (which is a read only by default)
        public string FullName
        {
            get
            {
                return $"{LastName}, {FirstName}";
            }
        }

        public string Details
        {
            get
            {
                return $"ID#{ID} - Name:{FirstName} {LastName} - Program:{Program}";
            }
        }

        //Calculated Property: has a get block only
        public double TotalScores
        {
            get
            {
                double total = 0;
                foreach(double score in _grades)
                    total += score;
                return total;
            }
        }





    }
}
