using System;

public sealed class UIThemeManager
{
    // 1️ Private static instance (single copy)
    private static UIThemeManager _instance;

    // 2️ Object used for thread safety
    private static readonly object _lock = new object();

    // 3️ Private constructor (prevents new)
    private UIThemeManager()
    {
        CurrentTheme = "Light";
    }

    // 4️ Public static property to get the instance
    public static UIThemeManager Instance
    {
        get
        {
            // Thread-safe check
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new UIThemeManager();
                }
                return _instance;
            }
        }
    }

    // Shared data
    public string CurrentTheme { get; set; }

    public void ApplyTheme()
    {
        Console.WriteLine($"Applying {CurrentTheme} theme to UI");
    }
}
