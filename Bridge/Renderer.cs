using System;
using System.Collections.Generic;
using System.Text;

namespace Bridge
{
    //Implementor Interface (Renderer)
    public interface IRenderer
    {
        void Render(string controlType);
    }

    //Concrete Implementations (Platforms)

    //Windows Renderer
    public class WindowsRenderer : IRenderer
    {
        public void Render(string controlType)
        {
            Console.WriteLine($"Rendering {controlType} on Windows");
        }
    }

    //Linux Renderer
    public class LinuxRenderer : IRenderer
    {
        public void Render(string controlType)
        {
            Console.WriteLine($"Rendering {controlType} on Linux");
        }
    }
}
