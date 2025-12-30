using System;
using System.Collections.Generic;
using System.Text;

namespace Facade
{
    public class UIScreenFacade
    {
        private UserService _userService;
        private ThemeService _themeService;
        private ControlService _controlService;
        private LoggerService _loggerService;

        public UIScreenFacade()
        {
            _userService = new UserService();
            _themeService = new ThemeService();
            _controlService = new ControlService();
            _loggerService = new LoggerService();
        }

        public void OpenScreen()
        {
            _userService.LoadUser();
            _themeService.ApplyTheme();
            _controlService.InitializeControls();
            _loggerService.Log();
        }
    }
}
