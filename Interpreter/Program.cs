//Interpreter pattern represents grammar rules as classes and interprets expressions by evaluating an
//expression tree

//        // Expression: 5 + 10 - 3

using Interpreter;

IExpression five = new NumberExpression(5);
IExpression ten = new NumberExpression(10);
IExpression three = new NumberExpression(3);

IExpression add = new AddExpression(five, ten);
IExpression result = new SubtractExpression(add, three);

Console.WriteLine("Result: " + result.Interpret());

Console.ReadLine();
//Interpreter pattern is used when we need to evaluate simple expressions or rules. Each rule is represented
//as a class, and expressions are interpreted recursively using a tree structure.