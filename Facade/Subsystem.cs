using System;
using System.Collections.Generic;
using System.Text;

namespace Facade
{
    class UserService
    {
        public void LoadUser()
        {
            Console.WriteLine("User data loaded");
        }
    }

    class ThemeService
    {
        public void ApplyTheme()
        {
            Console.WriteLine("UI theme applied");
        }
    }

    class ControlService
    {
        public void InitializeControls()
        {
            Console.WriteLine("UI controls initialized");
        }
    }

    class LoggerService
    {
        public void Log()
        {
            Console.WriteLine("Screen open logged");
        }
    }
}
