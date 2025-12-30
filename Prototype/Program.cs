using Prototype;

ThemeCache.LoadThemes();

// Clone Light Theme for User A
UITheme userATheme = ThemeCache.GetTheme("light");
userATheme.ThemeName = "User A Light Theme";
userATheme.ShowTheme();

// Clone Dark Theme for User B
UITheme userBTheme = ThemeCache.GetTheme("dark");
userBTheme.ThemeName = "User B Dark Theme";
userBTheme.ShowTheme();

Console.ReadLine();