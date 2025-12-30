using System;
using System.Collections.Generic;
using System.Text;

namespace Command
{
    //Save Command
    public class SaveCommand : ICommand
    {
        private readonly TextEditor _editor;

        public SaveCommand(TextEditor editor)
        {
            _editor = editor;
        }

        public void Execute()
        {
            _editor.Save();
        }
    }

    //Open Command
    public class OpenCommand : ICommand
    {
        private readonly TextEditor _editor;

        public OpenCommand(TextEditor editor)
        {
            _editor = editor;
        }

        public void Execute()
        {
            _editor.Open();
        }
    }
}
