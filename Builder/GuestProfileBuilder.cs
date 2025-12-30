using System;
using System.Collections.Generic;
using System.Text;

namespace Builder
{
    public class GuestProfileBuilder : IUserProfileBuilder
    {
        private UserProfileUI _ui = new UserProfileUI();

        public void BuildHeader()
        {
            _ui.Header = "Guest Welcome Header";
        }

        public void BuildBody()
        {
            _ui.Body = "Limited Guest Content";
        }

        public void BuildFooter()
        {
            _ui.Footer = "Guest Footer";
        }

        public UserProfileUI GetUI()
        {
            return _ui;
        }
    }

}
