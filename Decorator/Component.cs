using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Decorator
{
    //Component Interface
    public interface IUIControl
    {
        void Render();
    }

    //Concrete Component
    public class TextBox : IUIControl
    {
        public void Render()
        {
            Console.WriteLine("Rendering TextBox");
        }
    }

    //Base Decorator
    public abstract class UIControlDecorator : IUIControl
    {
        protected IUIControl _control;

        protected UIControlDecorator(IUIControl control)
        {
            _control = control;
        }

        public virtual void Render()
        {
            _control.Render();
        }
    }

    //Concrete Decorators
    //Border Decorator
    public class BorderDecorator : UIControlDecorator
    {
        public BorderDecorator(IUIControl control) : base(control) { }

        public override void Render()
        {
            base.Render();
            Console.WriteLine("Adding Border");
        }
    }

    //ScrollBar Decorator
    public class ScrollBarDecorator : UIControlDecorator
    {
        public ScrollBarDecorator(IUIControl control) : base(control) { }

        public override void Render()
        {
            base.Render();
            Console.WriteLine("Adding ScrollBar");
        }
    }

}
