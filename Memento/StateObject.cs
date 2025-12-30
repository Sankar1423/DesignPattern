using System;
using System.Collections.Generic;
using System.Text;

namespace Memento
{
    //Memento (State Object)
    public class TextEditorMemento
    {
        public string Content { get; }

        public TextEditorMemento(string content)
        {
            Content = content;
        }
    }
    // ✔ Stores state only
    // ✔ No behavior
}
