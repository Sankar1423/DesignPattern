//Memento pattern captures an object’s state and allows it to be restored later without violating encapsulation.
using Memento;

TextEditor editor = new TextEditor();
History history = new History();

editor.Content = "Hello";
history.Save(editor.Save());

editor.Content = "Hello World";
history.Save(editor.Save());

editor.Content = "Hello World!!!";
Console.WriteLine("Current: " + editor.Content);

// Undo
editor.Restore(history.Undo());
Console.WriteLine("After Undo: " + editor.Content);

editor.Restore(history.Undo());
Console.WriteLine("After Undo: " + editor.Content);

Console.ReadLine();

//In UI editors, undo functionality is implemented using Memento pattern. The editor saves its state as a
//snapshot, and the caretaker restores it when undo is triggered.