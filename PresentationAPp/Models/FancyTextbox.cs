using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationApp.Models
{
    internal class FancyTextbox : TextBox
    {
		private string _font;

		public string Font
		{
			get { return _font; }
			set { _font = value; }
		}

        public FancyTextbox() : base() //good practice to add base (call to constructor) even if it is the default one
        {
            Font = "DEFAULT";
        }

        public FancyTextbox(string font) : base("This is a fancy text box")
        {
            Font = font;
        }

        //Override again in the grand-child
        //public override string Copy()
        //{
        //    if (string.IsNullOrEmpty(base.Copy()))
        //        return "Fancy Text box copied... ";

        //    return base.Copy() + "... something else";
        //}

        //Override again in the grand-child
        public override string Link 
        { 
            set
            {
                if (value == "www.abc.com")
                    base.Link = "www.xyz.com";
                
            }
        }

        //Static the belongs to grand-child (will hide the one coming from any parent)
        private static int _count;

        public static int Count
        {
            get { return _count; }
            set { _count = value; }
        }

    }
}
