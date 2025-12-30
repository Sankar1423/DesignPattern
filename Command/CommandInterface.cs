using System;
using System.Collections.Generic;
using System.Text;

namespace Command
{
    public interface ICommand
    {
        void Execute();
    }

    // Receiver (Actual Logic)
    public class TextEditor
    {
        public void Save()
        {
            Console.WriteLine("Text saved");
        }

        public void Open()
        {
            Console.WriteLine("Text opened");
        }

        //Receiver contains real business logic
    }
}
