using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype
{
    public class LightTheme : UITheme
    {
        public LightTheme()
        {
            ThemeName = "Light Theme";
            BackgroundColor = "White";
            Font = "Segoe UI";
        }

        public override void ShowTheme()
        {
            Console.WriteLine($"Theme: {ThemeName}");
            Console.WriteLine($"Background: {BackgroundColor}");
            Console.WriteLine($"Font: {Font}");
            Console.WriteLine();
        }
    }
}
