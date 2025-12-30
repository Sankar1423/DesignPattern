// State pattern allows an object to change its behavior when its state changes, by delegating behavior to
// state objects.
using State;

ButtonContext button = new ButtonContext(new DisabledState());
button.Click();

button.SetState(new EnabledState());
button.Click();

button.SetState(new LoadingState());
button.Click();

Console.ReadLine();
//Context switches state object, Behavior changes automatically, No if (state == ...)

//In UI components, behavior changes based on state, like enabled or disabled buttons. State pattern moves this
//behavior into separate state classes, removing conditionals and making the code extensible.