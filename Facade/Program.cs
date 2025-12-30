//Facade provides a simple, unified interface to a complex set of subsystems.

using Facade;

UIScreenFacade screen = new UIScreenFacade();
screen.OpenScreen();
Console.ReadLine();