//Mediator pattern reduces coupling by centralizing object interactions in a mediator instead of allowing
//direct communication.

using Mediator;

LoginFormMediator mediator = new LoginFormMediator();

UsernameTextBox username = new UsernameTextBox(mediator);
PasswordTextBox password = new PasswordTextBox(mediator);
LoginButton login = new LoginButton(mediator);

mediator.Username = username;
mediator.Password = password;
mediator.Login = login;

username.Text = "admin";
username.Changed();

password.Text = "1234";
password.Changed();

login.Click();

Console.ReadLine();
// In UI forms, components like textboxes and buttons interact frequently. Mediator centralizes this logic,
// so components don’t depend on each other, improving maintainability