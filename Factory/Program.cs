//Factory Pattern provides an interface for creating objects but lets a factory class decide which
//object to create.

//In simple words:
//👉 Object creation logic is moved to one place (factory)
//👉 Client does not use new

using Factory;

IUIControl control1 = UIControlFactory.CreateControl("button");
control1.Render();

IUIControl control2 = UIControlFactory.CreateControl("textbox");
control2.Render();

IUIControl control3 = UIControlFactory.CreateControl("checkbox");
control3.Render();

Console.ReadLine();