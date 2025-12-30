using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility
{

    //Each handler knows only the next handler
    public abstract class ValidationHandler
    {
        protected ValidationHandler _nextHandler;

        public void SetNext(ValidationHandler nextHandler)
        {
            _nextHandler = nextHandler;
        }

        public abstract bool Handle(string input);
    }
}
