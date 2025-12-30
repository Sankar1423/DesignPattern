using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype
{
    public abstract class UITheme : IUITheme
    {
        public string? ThemeName { get; set; }
        public string? BackgroundColor { get; set; }
        public string? Font { get; set; }

        public abstract void ShowTheme();

        public object Clone()
        {
            // Shallow copy (same as Java's super.clone())
            return this.MemberwiseClone();
        }
    }
}
