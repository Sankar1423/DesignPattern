using System;
using System.Collections.Generic;
using System.Text;

namespace Composite
{
    public interface IUIComponent
    {
        void Render();
    }

    //Leaf Components
    // [Button]
    public class Button : IUIComponent
    {
        public void Render()
        {
            Console.WriteLine("Rendering Button");
        }
    }

    // [TextBox]
    public class TextBox : IUIComponent
    {
        public void Render()
        {
            Console.WriteLine("Rendering TextBox");
        }
    }

    // Composite Component
    public class Panel : IUIComponent
    {
        private readonly List<IUIComponent> _children = new List<IUIComponent>();

        public void Add(IUIComponent component)
        {
            _children.Add(component);
        }

        public void Remove(IUIComponent component)
        {
            _children.Remove(component);
        }

        public void Render()
        {
            Console.WriteLine("Rendering Panel");

            foreach (var child in _children)
            {
                child.Render();
            }
        }
    }
}
