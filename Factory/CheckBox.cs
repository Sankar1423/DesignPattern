using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public class CheckBox : IUIControl
    {
        public void Render()
        {
            Console.WriteLine("Rendering CheckBox");
        }
    }
}
