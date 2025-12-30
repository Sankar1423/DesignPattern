using System;
using System.Collections.Generic;
using System.Text;

namespace Observer
{
    //Concrete Observers(UI Components)
    //Header
    public class Header : IObserver
    {
        public void Update(string theme)
        {
            Console.WriteLine($"Header updated to {theme} theme");
        }
    }

    //Sidebar
    public class Sidebar : IObserver
    {
        public void Update(string theme)
        {
            Console.WriteLine($"Sidebar updated to {theme} theme");
        }
    }
}
