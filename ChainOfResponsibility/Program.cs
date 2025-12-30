//Chain of Responsibility allows multiple objects to handle a request without the sender knowing
//which one will process it.

// Create handlers
using ChainOfResponsibility;

ValidationHandler emptyCheck = new EmptyValidation();
ValidationHandler emailCheck = new EmailValidation();
ValidationHandler lengthCheck = new LengthValidation();

// Build chain
emptyCheck.SetNext(emailCheck);
emailCheck.SetNext(lengthCheck);

// Simulate UI input
string userInput = "user@example.com";

// Start chain
emptyCheck.Handle(userInput);
//First handler checks, If it can’t reject → passes to next, Chain continues until handled or ends

Console.ReadLine();