namespace StaticDemo.Models
{
    class Cookie
    {
        //Data fields
        private int _size = 1;
        private string _topping = "plain";

        //Class member: static members
        private static int _count = 0;

        //Constants
        public const int YEAR = 2025;
        public const int MAX_EXPAIRY_YEARS = 1;


        public Cookie(int size, string topping)
        {
            Size = size;
            Topping = topping;
            //_count++; //Use property
            Count++; //or use the class name: Cookie.Count++;
        }

        static Cookie()
        {
            Count = 0;
           
        }

        //Destructor - finalizer: decrease counter
        ~Cookie()
        {
            Count--;
        }

        public int Size
        {
            get { return _size; }
            set
            {
                if (value >= 1 && value <= 5)
                    _size = value;
            }
        }
        public string Topping
        {
            get { return _topping; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _topping = value;
            }
        }
        public override string ToString()
        {
            return $"Cookie size: {Size} - Topping:{Topping}";
        }
        public int GetSize()
        {
            return Size;
        }

        //Static methods: can access static members (variables & methods) only
        public static int GetCount()
        {
            return _count;
        }

        /* Instance method can access static members.
         * This is considered BAD/POOR programming style - need an instance to access this method.
         * NEVER create an instance method to only access static data (Points will be deducted in Quiz, lab or test)
         */
        public int GetCount2()
        {
            return _count;
        }

        //Full property: note that all parts of the property (backing field, set and get) must be static
        public static int Count
        {
            get { return _count; }
            private set
            {
                if (value >= 0) _count = value;
            }
        }

        //A static member can be a property
        public static string Brand { get; set; }

        //Full property: note that all parts of the property (backing field, set and get) must be static
        private static string _shape;

        public static string Shape
        {
            get { return _shape; }
            set { _shape = value; }
        }

        /**
         *          WHO CAN ACCESS WHAT???
         * */

        public void InstanceMethod_NoneStatic()
        {
            //Can access non-static data members
            Size = 5;
            Topping = "Sugar";
            _size = 1;

            Topping = "NA";
            _topping = "Chocolate";

            //Can access non-static method members
            string temp = this.ToString();
            int s = this.GetSize();

            //Can access Static data & Method members
            Cookie._count = 0;
            GetCount();
            Count = 4;
            Brand = "NA";
            Shape = "NA";
            int c = GetCount();
        }

        //Class owned members - shared amount all instances 
        public static void StaticMethod_OWEN_BY_CLASS()
        {
            //can only access static data & methods
            _count = 0;
            GetCount();
            Brand = "ABC";
            Shape = "Star";
            int c = GetCount();

            //CANNOT access non static data (Cannot access instance data member)
            //_size = 0;
            //_topping = "none";

            //CANNOT access non static methods (Cannot access instance method member)
            //ToString();
        }

        //How to access an instance members from static methods: pass it as argument
        public static void StaticMethodToAccessInstanceMembers(Cookie passedCookie)
        {
            //1. Use the passed argument Cookie object to access a non-static data or method
            passedCookie.Topping = "Cinnamon";
            passedCookie._size = 1;
            passedCookie.Size = 1;
            passedCookie.ToString();

            //2. Create an object of Cookie in the method and access all instance members
            Cookie temp = new Cookie(1, "Ginger");
            temp._size = 5;


        }
    }

}