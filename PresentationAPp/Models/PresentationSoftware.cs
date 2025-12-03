
namespace PresentationApp.Models
{
    //Connect the dots: using the classes we created in an app  
    internal class PresentationSoftware
    {
        //data member
        private int _serialNumber;
        private string _version;

        //Composition: one-to-one (1:1) relation with the hosting class
        private TextBox textBox = new TextBox(); //Objects require initialization [new] operator
        private Image image = new Image("abc.jpg");

        //Composition: one-to-many (1:*) or zero-to-many (0:*) relation with the hosting class
        private List<TextBox> _textBoxes = new List<TextBox>();
        private List<Image> _images = new List<Image>();

        /* 
         *  TASK: Create a method to add presentation objects to the app
         * 
         *  Objective from demo is to create one method to add to the proper list.
         *  
         *  Utilize "Upcasting" feature to be able to pass objects of the same family to the method
         *  Usually when the upcasting feature is used when the logic of the method requires the use of common methods among all classes.
        */

        public PresentationSoftware AddNewShapeV1(PresentationObject shape)
        {
            //OLD WAY
            Console.WriteLine(shape.GetType());
            Console.WriteLine(shape.ToString());

            if (shape.GetType() == typeof(TextBox))
            {
                TextBox textBox = (TextBox)shape;
                _textBoxes.Add(textBox);
            }
            //.. 

            return this;
        }

        public PresentationSoftware AddNewShapeV2(PresentationObject shape)
        {
            //New way using is keyword
            if (shape is TextBox textBoxTemp)
                _textBoxes.Add(textBoxTemp);
            else if (shape is Image imageTemp)
                _images.Add(imageTemp);

            return this;
        }

        /* You can see how different forms of the Copy method is called inside: CopyObject
           * The Copy() method is overridden in each of the derived classes.
           */

        public void CopyShape(PresentationObject shape)
        {
            Console.WriteLine(shape.Copy());
        }

        //Draw shape from outside
        public void DrawShapes(PresentationObject shape)
        {
            Console.WriteLine(shape.Draw());
        }

        //Method to call abstract method Draw internal 
        public void DrawAllShapes()
        {
            //list of PresentationObject that will not contain PresentationObject instances , only child type
            List<PresentationObject> shapes = new List<PresentationObject>();

            //shapes.Add(new PresentationObject()); //PresentationObject is abstract >> cannot initialize
            shapes.Add(new Image("image")); //
            shapes.Add(new TextBox("TextBox"));
            shapes.Add(new FancyTextbox("Fancy"));

            shapes.AddRange(_images);
            shapes.AddRange(_textBoxes);

            //Notice how we are looping over the list and access the common abstract behavior
            foreach (PresentationObject shape in shapes)
            {
                Console.WriteLine(shape.Draw());
            }
        }


    }
}
