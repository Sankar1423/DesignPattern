// Template Method defines the skeleton of an algorithm and lets subclasses override specific steps without
// changing the algorithm structure.

using Template;

FormSubmission userForm = new UserForm();
userForm.Submit();

Console.WriteLine();

FormSubmission adminForm = new AdminForm();
adminForm.Submit();

Console.ReadLine();

// Calls steps in fixed order, Subclass changes only specific steps, Algorithm structure remains unchanged

//In UI workflows like form submission, the steps remain the same but some validations differ. Template Method
//keeps the flow fixed and allows subclasses to customize only the required steps