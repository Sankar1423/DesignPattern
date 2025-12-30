using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype
{
    public class ThemeCache
    {
        private static Dictionary<string, UITheme> themes = new Dictionary<string, UITheme>();

        public static void LoadThemes()
        {
            themes["light"] = new LightTheme();
            themes["dark"] = new DarkTheme();
        }

        public static UITheme GetTheme(string key)
        {
            return (UITheme)themes[key].Clone();
        }
    }
}
