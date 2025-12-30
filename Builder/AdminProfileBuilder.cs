using System;
using System.Collections.Generic;
using System.Text;

namespace Builder
{
    public class AdminProfileBuilder : IUserProfileBuilder
    {
        private UserProfileUI _ui = new UserProfileUI();

        public void BuildHeader()
        {
            _ui.Header = "Admin Dashboard Header";
        }

        public void BuildBody()
        {
            _ui.Body = "Admin Controls and Reports";
        }

        public void BuildFooter()
        {
            _ui.Footer = "Admin Footer";
        }

        public UserProfileUI GetUI()
        {
            return _ui;
        }
    }

}
