using System;
using System.Collections.Generic;
using System.Text;

namespace Memento
{
    //Caretaker(Manages History)
    public class History
    {
        private Stack<TextEditorMemento> _undoStack =
            new Stack<TextEditorMemento>();

        public void Save(TextEditorMemento memento)
        {
            _undoStack.Push(memento);
        }

        public TextEditorMemento Undo()
        {
            return _undoStack.Pop();
        }
    }
    //✔ Does not modify the state
    //✔ Only stores mementos
}
