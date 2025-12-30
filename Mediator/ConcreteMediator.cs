using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator
{
    //Concrete Mediator
    public class LoginFormMediator : IFormMediator
    {
        public UsernameTextBox Username { get; set; }
        public PasswordTextBox Password { get; set; }
        public LoginButton Login { get; set; }

        public void Notify(UIControl sender)
        {
            if (!string.IsNullOrEmpty(Username.Text) &&
                !string.IsNullOrEmpty(Password.Text))
            {
                Login.Enabled = true;
            }
            else
            {
                Login.Enabled = false;
            }
        }
    }
}
