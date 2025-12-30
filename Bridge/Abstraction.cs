using System;
using System.Collections.Generic;
using System.Text;

namespace Bridge
{
    //Abstraction(UI Control)
    public abstract class UIControl
    {
        protected IRenderer _renderer;

        protected UIControl(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public abstract void Draw();

        //Bridge connection happens here
        //UIControl has-a Renderer
    }
    //Refined Abstractions
    //Button Control
    public class Button : UIControl
    {
        public Button(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.Render("Button");
        }
    }
    //TextBox Control
    public class TextBox : UIControl
    {
        public TextBox(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.Render("TextBox");
        }
    }
}
