using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory
{
    //🔹 Step 1: Abstract Products (UI Controls)
    public interface IButton
    {
        void Render();
    }

    public interface ITextBox
    {
        void Render();
    }
    //🔹 Step 2: Concrete Products – Light Theme
    public class LightButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Rendering Light Theme Button");
        }
    }

    public class LightTextBox : ITextBox
    {
        public void Render()
        {
            Console.WriteLine("Rendering Light Theme TextBox");

        }
    }

    //🔹 Step 3: Concrete Products – Dark Theme
    public class DarkButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Rendering Dark Theme Button");
        }
    }

    public class DarkTextBox : ITextBox
    {
        public void Render()
        {
            Console.WriteLine("Rendering Dark Theme TextBox");
        }
    }
}
