//Abstract Factory provides an interface to create families of related objects without specifying their
//concrete classes.

//In simple words:
//👉 Factory of factories
//👉 Creates related UI components together (Button + TextBox + Checkbox)

// DI Registration
using AbstractFactory;
using Microsoft.Extensions.DependencyInjection;

    // Change factory to switch entire UI theme
    IUIFactory factory = new LightThemeFactory();

    IButton button = factory.CreateButton();
    ITextBox textBox = factory.CreateTextBox();

    button.Render();
    textBox.Render();

    Console.WriteLine();

    // Switch to Dark Theme
    factory = new DarkThemeFactory();

    button = factory.CreateButton();
    textBox = factory.CreateTextBox();

    button.Render();
    textBox.Render();

Console.ReadLine();