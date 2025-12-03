using PresentationApp.Models;

namespace PresentationApp
{
    /* Inheritance Session Outline:
    *   How to implement Inheritance?
    *   What happens in the memory?
    *   Constructors: Parent - Child
    *   Base Class - Derived Class Accessibility
    *   Accessing members in the base class
    *   Access modifiers
    * 	Multi layer inheritance 
    *   Overriding methods: (virtual keyword)
    *	Static in inheritance
    */
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Hello, OOP Relations 😉\n");

            //InheritanceIntroduction();
            //StaticInInheritance();

            //Spoilers 😜
            //Console.WriteLine("Spoilers 😜: casting demo coming soon");
            //CastingDemo();
            PresentationSoftwareDemo();

        }

        static void InheritanceIntroduction()
        {
            Console.WriteLine("Examine Inheritance closely.. 🤔\n");
            Console.WriteLine("Inheritance: PresentationObject in the parent class..\n");
            //PresentationObject presentation = new PresentationObject(100, 200); //became abstract

            PrintHeader($"Calling ToString for {nameof(PresentationObject)} class");
            //Console.WriteLine(presentation.ToString());

            PrintHeader($"Calling Copy for {nameof(PresentationObject)}");
            //Console.WriteLine(presentation.Copy());

            Console.WriteLine("\n************");
            Console.WriteLine("TextBox is child class\n");
            Console.WriteLine("Inheritance is Is-As relation between child and parent.");
            Console.WriteLine("TextBox Is-A PresentationObject");
            Console.WriteLine("Remember that to build a child object, a parent object needs to be constructed.");
            Console.WriteLine("🍫.. What does this mean in terms of code? ... 🍫\n");
            TextBox textBox1 = new TextBox("This is new text ");
            PrintHeader($"Calling ToString for {nameof(TextBox)} class");
            Console.WriteLine(textBox1);
            PrintHeader($" Calling Copy for {nameof(PresentationObject)} class");
            Console.WriteLine(textBox1.Copy());
            textBox1.Link = "www.abc.com"; //check the use of base keyword in the overridden setter

            TextBox textBox2 = new TextBox(40, 100);
            TextBox textBox3 = new TextBox("Hello world");

            //Image: another child class of PresentationObject
            Console.WriteLine("\n************");
            Console.WriteLine("Image is child class");
            Console.WriteLine("Image Is-A PresentationObject");
            Image image = new Image("photo.jpg");
            PrintHeader($"Calling ToString for {nameof(Image)} class");
            Console.WriteLine(image);

            //Image: another child class of PresentationObject
            Console.WriteLine("\n************");
            Console.WriteLine("FancyTextBox is child class of textBox");
            FancyTextbox fancy = new FancyTextbox("lucida");
            Console.WriteLine(fancy.Copy());

            ClearScreen();
        }

        static void StaticInInheritance()
        {
            Console.WriteLine("Access of static member in parent and child classes.. 😧\n");
            /* Public static members in the parent class can be accessed from both Parent & Child Classes. */

            //Count is a static in PresentationObject accesses by the class name.
            Console.WriteLine($"Count in presentationObject {PresentationObject.Count}");
            Console.WriteLine($"Count in presentationObject {PresentationObject.Count++}");
            //Count can be accessed using any child class name, but it is not recommended (see the green color is different of the class name)
            Console.WriteLine($"Count in from TextBox {TextBox.Count++}");
            Console.WriteLine($"Count in from TextBox {TextBox.Count++}");
            Console.WriteLine($"Count in from TextBox {TextBox.Count}");
            //Except if the child has a static field with the same name
            Console.WriteLine($"Count in from FancyTextBox {FancyTextbox.Count++}");
            Console.WriteLine($"Count in from FancyTextBox {FancyTextbox.Count}");

            ClearScreen();
        }

        static void CastingDemo()
        {
            #region Example of parsing & casting
            //Examples of parsing: converting from string to int
            int num = int.Parse("123");
            //num = int.Parse(Console.ReadLine());
            //num = int.Parse( File.ReadAllText("somefile" ));

            //Parse from string to boolean
            bool isAvailable = bool.Parse("true");

            // Example of casting: changing the values with the same numeric values(same family)
            int x = 10;
            double y = x; //Implicit casting >> No data loss
            y = 10.20;
            int w = (int)y; //Explicit casting >> Possible data less

            //Cannot cast between non numeric values.
            //w = (int)isAvailable; //Error
            //w = (int)"122"; //Error
            #endregion

            #region Casting in OOP
            //Casting in OOP
            TextBox textBox = new TextBox("this is a textbox");
            PresentationObject shape = textBox;

            /* You create 2 pointers: textBox and shape
             * both are pointing to the same location in memory.
             *      textBox : will be able to see all what a TextBox class can offer.
             *      shape   : will have a limited view  of because it is defined as a PresentationObject class
             * 
             * This is known as upcasting: treating a child object as parent object.     
             */

            textBox.AppendText("This is casting demo");
            //shape.AppendText("..."); //shape cannot see AppendText as it is pointing to the parent part

            /*  Both pointers are pointing to the same memory location
             *  Hence a change of data or property using any pointer (variable name) will change the value for both.
             */
            shape.Link = "www.shape.com";
            textBox.Link = "www.textBox.com";
            //Test it
            Console.WriteLine(shape.Link);
            Console.WriteLine(textBox.Link);

            /* you have been using upcasting without knowing - implicitly. 
             * The WriteLine(object value) methods expects an object. 
             * When you pass any object, the compiler will upcast to the parent of classes, the object class
             */
            Console.WriteLine(shape.ToString());
            Console.WriteLine(textBox);

            Console.WriteLine(shape.Copy());
            Console.WriteLine(textBox.Copy());

            //Another way to upcast: Create a child object and directly assign to a parent object.
            PresentationObject shape2 = new FancyTextbox("font");

            //Destroy the pointer to the TextBox object
            textBox = null;

            //shape is still pointing to the memory block in HEAP so the garbage collector will not delete it.

            //Create new pointer to the same memory location
            //TextBox textBox2 = shape; //we cannot implicitly assign a parent object to a child object
            //as keyword: (down) cast shape to TextBox if possible

            TextBox textbox2 = (TextBox)shape;
            Console.WriteLine(textbox2.Text);
            //Image image = (Image)shape;  //it is possible to force cast to any child class.
            //Console.WriteLine(image.Source);

            //Explicit casting: not safe could throw an exception
            FancyTextbox fancy = (FancyTextbox)shape2;
            fancy.Font = "New Font";
            Console.WriteLine(fancy.Font);

            //WHY NOT SAFE??

            //Example 1: Shape3 is created as PresentationObject
            //PresentationObject shape3 = new PresentationObject(100, 200); //became abstract

            //Uncomment the below statement which will not create an error. 
            //FancyTextBox fancy2 = (FancyTextBox) shape3;
            //Will throw an exception when the program runs as it cannot cast.

            //Example 2:
            //Explicit casting: not safe could throw an exception - in the commented code below an exception will be thrown
            //Image image0 = (Image) shape2;
            //Console.WriteLine(image0.Source);

            /*Note: 
             * cannot cast between class in different branches - syntax error.
             * No casting between siblings
             */
            //Image Test = (Image)fancy;

            /*
            *  HOW TO SAFELY DOWN CAST?
            */

            //Method 1: using "is" keyword within if statement
            if (shape2 is Image)
            {
                Image img1 = (Image)shape2;
                Console.WriteLine(img1.Source);
            }
            else
            {
                Console.WriteLine("This is not an image..");
            }

            /*
             *  Method 2: using "is" keyword within if statement
             *  if casting is possible create an Image pointer called image3 and point to the memory location of shape2
             */
            if (shape2 is Image img) // try to cast >> successful create object img
            {
                Console.WriteLine(img.Source);
            }
            else
            {
                Console.WriteLine("This is not an image..");
            }

            /* Method 3: using "as" key word - which will try to cast
             * If casting is successful: image1 will point to the object in memory otherwise it will be null
             */
            Image image3 = shape2 as Image;
            if (image3 != null)
            {
                Console.WriteLine(image3.Source);
                Console.WriteLine(image3.ToString());
            }
            else
            {
                Console.WriteLine("casting failed");

            }

            //Note:
            //shape2 was created as a FancyTextBox object
            if (shape2 is FancyTextbox)
            {
                //..true
            }

            if (shape2 is TextBox)
            {
                //true as well.. a child is identified as a parent class..
            }

            //WriteLine uses upcasting to accept any class object
            Console.WriteLine("🍫.. WriteLine uses upcasting to accept any class object.How? ... 🍫\n");
            Console.WriteLine(shape);
            Console.WriteLine(textBox);
            Console.WriteLine(image3);
            Console.WriteLine(new FancyTextbox());

            #endregion

        }

        static void PresentationSoftwareDemo()
        {
            PresentationSoftware app = new PresentationSoftware();

            //create objects to add them to the app 
            //PresentationObject shape = new PresentationObject(100, 200); //became abstract
            TextBox textBox = new TextBox("...");
            FancyTextbox fancyTextBox = new FancyTextbox("font");
            Image image = new Image("abc.jpg");


            //Adding shapes to the app (using old method)
            //app.AddNewShapeV1(shape);
            app.AddNewShapeV1(textBox);
            app.AddNewShapeV1(fancyTextBox);
            app.AddNewShapeV1(image);
            app.AddNewShapeV1(new Image("xyz.png"));
            //app.AddNewShapeV1(new Random());

            //Adding shapes to the app (using newer method)
            //app.AddNewShapeV2(shape);
            app.AddNewShapeV2(textBox);
            app.AddNewShapeV2(fancyTextBox);
            app.AddNewShapeV2(image);
            app.AddNewShapeV2(new Image("xyz.png"));

            //Chaining or piping calls
            //app.AddNewShapeV2(shape)
             app  .AddNewShapeV2(textBox)
               .AddNewShapeV2(image);

            //Copy all my my shapes
            //app.CopyShape(shape);
            textBox.Copy();
            app.CopyShape(textBox);
            app.CopyShape(fancyTextBox);
            app.CopyShape(image);
            app.CopyShape(new TextBox("on the run"));


            //Draw method
            app.DrawShapes(textBox);
            app.DrawShapes(fancyTextBox);
            app.DrawShapes(image);

            //Calling the abstract method Draw and experiencing polymorphic behavior
            app.DrawAllShapes();

        }

        //Helper method
        static void PrintHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($">>>>>> {text} <<<<<<<<");
            Console.ResetColor();
        }

        static void ClearScreen()
        {
            Console.WriteLine($"\n\nPress any key to continue...");
            Console.ReadLine();
            Console.Clear();
            Console.WriteLine("\x1b[3J");
        }
    }
}
/*
 * Analysis:
 * 
 * TextBox
 * 
 * -Data
 * text
 * height 
 * width
 * link
 * 
 * -Behaviors
 * edit text
 * copy
 * paste
 * cut
 * update link
 * Resize
 * 
 * Table
 * 
 * -Data
 * # row & # columns
 * height 
 * width
 * link
 * 
 * -Behaviours
 * change row
 * change columns
 * copy
 * paste
 * cut
 * update link
 * Resize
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