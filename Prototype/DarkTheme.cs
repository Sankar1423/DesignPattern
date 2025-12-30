using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype
{
    public class DarkTheme : UITheme
    {
        public DarkTheme()
        {
            ThemeName = "Dark Theme";
            BackgroundColor = "Black";
            Font = "Calibri";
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
