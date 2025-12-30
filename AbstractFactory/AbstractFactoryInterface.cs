using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory
{
    //🔹 Step 4: Abstract Factory Interface
    public interface IUIFactory
    {
        IButton CreateButton();
        ITextBox CreateTextBox();
    }

    //🔹 Step 5: Concrete Factories
    //Light Theme Factory
    public class LightThemeFactory : IUIFactory
    {
        public IButton CreateButton()
        {
            return new LightButton();
        }

        public ITextBox CreateTextBox()
        {
            return new LightTextBox();
        }
    }

    // Dark Theme Factory
    public class DarkThemeFactory : IUIFactory
    {
        public IButton CreateButton()
        {
            return new DarkButton();
        }

        public ITextBox CreateTextBox()
        {
            return new DarkTextBox();
        }
    }
}
