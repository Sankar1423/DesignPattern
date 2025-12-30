//Observer pattern allows objects to be notified automatically when another object’s state changes,
//without tight coupling.
using Observer;

ThemeManager themeManager = new ThemeManager();

IObserver header = new Header();
IObserver sidebar = new Sidebar();

themeManager.Attach(header);
themeManager.Attach(sidebar);

themeManager.SetTheme("Dark");
themeManager.SetTheme("Light");

Console.ReadLine();

//ThemeManager changes state, Calls Notify(), All observers receive Update()

//In UI applications, when a theme or data changes, multiple components need to update. Observer pattern allows
//components to subscribe to changes and get notified automatically, keeping the system loosely coupled.