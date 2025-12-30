//Composite pattern is used for tree structures like UI layouts. It allows us to treat single controls and
//groups the same, which simplifies client code. However, it can make structure validation harder and add complexity.


// Leaf controls
using Composite;

IUIComponent button = new Button();
IUIComponent textBox = new TextBox();

// Composite - Main panel
Panel mainPanel = new Panel();
mainPanel.Add(button);
mainPanel.Add(textBox);

// Nested composite - Child panel
Panel childPanel = new Panel();
childPanel.Add(new Button());
childPanel.Add(new TextBox());

mainPanel.Add(childPanel);

// Client treats everything uniformly
mainPanel.Render();
Console.ReadLine();

//The Main method acts as the client. It creates leaf objects and composite objects, builds a tree structure,
//and calls Render() once. The Composite pattern ensures both leaf and composite are treated uniformly