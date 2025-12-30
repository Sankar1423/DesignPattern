using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility
{
    //Empty Field Validation
    public class EmptyValidation : ValidationHandler
    {
        public override bool Handle(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Validation Failed: Input is empty");
                return false;
            }

            return _nextHandler?.Handle(input) ?? true;
        }
    }

    //Email Format Validation
    public class EmailValidation : ValidationHandler
    {
        public override bool Handle(string input)
        {
            if (!input.Contains("@"))
            {
                Console.WriteLine("Validation Failed: Invalid email format");
                return false;
            }

            return _nextHandler?.Handle(input) ?? true;
        }
    }

    //Length Validation
    public class LengthValidation : ValidationHandler
    {
        public override bool Handle(string input)
        {
            if (input.Length < 5)
            {
                Console.WriteLine("Validation Failed: Input too short");
                return false;
            }

            Console.WriteLine("All validations passed ✅");
            return true;
        }
    }
}
