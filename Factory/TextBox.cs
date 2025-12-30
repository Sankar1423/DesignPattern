using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public class TextBox : IUIControl
    {
        public void Render()
        {
            Console.WriteLine("Rendering TextBox");
        }
    }
}
