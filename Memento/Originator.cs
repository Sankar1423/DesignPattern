using System;
using System.Collections.Generic;
using System.Text;

namespace Memento
{
    //Originator (Object Whose State Changes)x
    public class TextEditor
    {
        public string Content { get; set; }

        public TextEditorMemento Save()
        {
            return new TextEditorMemento(Content);
        }

        public void Restore(TextEditorMemento memento)
        {
            Content = memento.Content;
        }
    }
    //✔ Creates and restores mementos
    //✔ Internal details remain hidden
}
