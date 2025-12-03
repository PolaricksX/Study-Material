namespace PresentationApp.Models
{
    //Common data members and methods (behaviors)
    /*
     *  -Data
     * height 
     * width
     * link
     * 
     * -Behaviors
     * copy
     * paste
     * cut
     * update link
     * Resize
     */
    internal abstract class PresentationObject
    {
        //Common Data members - backing fields
        private double _height;
        private double _width;
        private string _link;

        //Properties
        public double Height
        {
            get { return _height; }
            set { _height = value; } //Add validation
        }

        public double Width
        {
            get { return _width; }
            set { _width = value; } //Add validation
        }

        //Note: a property can be virtual in case you need to change the behavior of the set or the get in the derived class.
        public virtual string Link
        {
            get { return _link; }
            set { _link = value; } //Add validation
        }

        //Method members
        /*  A method marked as virtual allow us to override it in derived class
         *  keyword virtual is used only once when the method is introduced for the first time.
         */
        public virtual string Copy()
        {
            return $"Presentation object is copied to clip board";
        }


        public void Resize(double width, double height)
        {
            Height = height;
            Width = width;
        }

        // Reset Method to back to original state 
        //protected: can be access in derived classes
        protected void ResetObject()
        {
            Height = 0;
            Width = 0;
            Link = "NA";
        }

        //Constructors: with arguments
        public PresentationObject(double height, double width)
        {
            Width = width;
            Height = height;
            LastUpdated = DateTime.Now;
        }

        public PresentationObject(string link)
        {
            Link = link;
            LastUpdated = DateTime.Now;
        }

        //Auto-Implemented property
        //protected: can be access in derived classes (only set is protected - get is public)
        public DateTime LastUpdated { get; protected set; }

        //Changing the behavior of ToString method that is coming from the Object class
        public override string ToString()
        {
            return "This is a new presentation object";
        }

        //Static member in parent class in parent class
        private static int _count;

        public static int Count
        {
            get { return _count; }
            set { _count = value; }
        }

        //A draw method 
        //public virtual string Draw()
        //{
        //    //return "PLEASE MY DEAR PROGRAMMING OVERRIDE THIS METHOD";
        //    throw new NotImplementedException("YOU MUST IMPL... ");
        //}

        public abstract string Draw();

        public abstract double CalculateSomething(int x, int y);

        public abstract int MyProperty { get; }

    }
}