using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator
{
    //Username TextBox
    public class UsernameTextBox : UIControl
    {
        public string Text { get; set; }

        public UsernameTextBox(IFormMediator mediator) : base(mediator) { }

        public override void Changed()
        {
            _mediator.Notify(this);
        }
    }

    //Password TextBox
    public class PasswordTextBox : UIControl
    {
        public string Text { get; set; }

        public PasswordTextBox(IFormMediator mediator) : base(mediator) { }

        public override void Changed()
        {
            _mediator.Notify(this);
        }
}

    //Login Button
    public class LoginButton : UIControl
    {
        public bool Enabled { get; set; }

        public LoginButton(IFormMediator mediator) : base(mediator) { }

        public override void Changed()
        {
            _mediator.Notify(this);
        }

        public void Click()
        {
            Console.WriteLine(Enabled
                ? "Login button clicked"
                : "Login button disabled");
        }
    }
}
