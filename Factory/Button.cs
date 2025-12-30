using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public class Button : IUIControl
    {
        public void Render()
        {
            Console.WriteLine("Rendering Button");
        }
    }
}
