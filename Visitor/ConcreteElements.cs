using System;
using System.Collections.Generic;
using System.Text;

namespace Visitor
{
    // Visitor Interface
    public interface IUIVisitor
    {
        void Visit(Button button);
        void Visit(TextBox textBox);
    }

    // Element Interface
    public interface IUIElement
    {
        void Accept(IUIVisitor visitor);
    }

    // Button
    public class Button : IUIElement
    {
        public void Accept(IUIVisitor visitor)
        {
            visitor.Visit(this);
        }

        public void Click()
        {
            Console.WriteLine("Button clicked");
        }
    }

    //TextBox
    public class TextBox : IUIElement
    {
        public void Accept(IUIVisitor visitor)
        {
            visitor.Visit(this);
        }

        public void EnterText()
        {
            Console.WriteLine("Text entered");
        }
    }
}
