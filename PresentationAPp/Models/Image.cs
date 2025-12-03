namespace PresentationApp.Models
{
    internal class Image : PresentationObject
    {
        private string _souce;

        public string Source
        {
            get { return _souce; }
            set { _souce = value; }
        }

        public override string Copy()
        {
            return "Image copied to clipboard";
        }

        //Constructor is using static methods to get width and height of an image. 
        public Image(string source) : base(GetImageHeight(source), Image.GetImageWidth(source))
        {
            Source = source;
        }

        private static double GetImageHeight(string source)
        {
            return 100;
        }

        private static double GetImageWidth(string source)
        {
            return 200;
        }

        public override string Draw()
        {
            return $"drawing the image: {Source} ";
        }

        public override double CalculateSomething(int percent, int resolution)
        {
            return percent + resolution;
        }

        public override int MyProperty
        {
            get { return (int)(Height + Width); }
        }
    }
}


/*
 * Analysis:
 * 
 * Image
 * 
 * -Data
 * source
 * height 
 * width
 * link
 * 
 * -Behaviours
 * change source
 * Resize
 * copy
 * paste
 * cut
 * update link
 */