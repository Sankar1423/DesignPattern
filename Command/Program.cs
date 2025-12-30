// Command pattern encapsulates a request as an object, decoupling the sender from the receiver and enabling
// undo, redo, and flexible execution.

using Command;

TextEditor editor = new TextEditor();

ICommand saveCommand = new SaveCommand(editor);
ICommand openCommand = new OpenCommand(editor);

Button saveButton = new Button(saveCommand);
Button openButton = new Button(openCommand);

saveButton.Click();
openButton.Click();

Console.ReadLine();

//Button (Invoker) calls Execute(), Command calls Receiver method, UI is decoupled from logic

//In UI applications, buttons should not contain business logic. Command pattern wraps actions like Save or
//Open into command objects, allowing the UI to execute them without knowing the implementation.