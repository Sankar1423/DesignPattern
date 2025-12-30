using System;
using System.Collections.Generic;
using System.Text;

namespace Interpreter
{
    //Expression Interface
    public interface IExpression
    {
        int Interpret();
    }

    //Terminal Expression (Leaf)
    public class NumberExpression : IExpression
    {
        private readonly int _number;

        public NumberExpression(int number)
        {
            _number = number;
        }

        public int Interpret()
        {
            return _number;
        }
        //Represents numbers / literals
    }
}
