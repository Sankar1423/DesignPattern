// Singleton ensures that only ONE instance of a class is created and provides a global access point to it.

UIThemeManager theme1 = UIThemeManager.Instance;
theme1.ApplyTheme();

UIThemeManager theme2 = UIThemeManager.Instance;
theme2.CurrentTheme = "Dark";
theme2.ApplyTheme();

Console.WriteLine(
    ReferenceEquals(theme1, theme2)
        ? "Same instance (Singleton works)"
        : "Different instances"
);


Console.ReadLine();
