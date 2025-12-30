using System;
using System.Collections.Generic;
using System.Text;

namespace Template
{
    // Abstract Class (Template)
    public abstract class FormSubmission
    {
        // Template Method (fixed structure)
        public void Submit()
        {
            Validate();
            Save();
            ShowConfirmation();
        }

        protected abstract void Validate();

        protected virtual void Save()
        {
            Console.WriteLine("Saving form data");
        }

        protected virtual void ShowConfirmation()
        {
            Console.WriteLine("Showing confirmation message");
        }
    }
    //✔ Submit() defines the algorithm
    //✔ Abstract + virtual methods = customizable steps
}
