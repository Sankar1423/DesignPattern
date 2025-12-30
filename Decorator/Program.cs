using Decorator;

IUIControl textBox = new TextBox();

// Add Border
IUIControl borderedTextBox = new BorderDecorator(textBox);

// Add ScrollBar + Border
IUIControl decoratedTextBox =
    new ScrollBarDecorator(borderedTextBox);

decoratedTextBox.Render();

Console.ReadLine();