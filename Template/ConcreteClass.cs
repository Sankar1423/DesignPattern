using System;
using System.Collections.Generic;
using System.Text;

namespace Template
{
    //User Form
    public class UserForm : FormSubmission
    {
        protected override void Validate()
        {
            Console.WriteLine("Validating user form");
        }
    }

    //Admin Form
    public class AdminForm : FormSubmission
    {
        protected override void Validate()
        {
            Console.WriteLine("Validating admin form with extra checks");
        }
    }
}
