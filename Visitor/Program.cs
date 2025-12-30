//Visitor pattern allows adding new operations to object structures without modifying the objects themselves.

using System.Xml.Linq;
using Visitor;

List<IUIElement> uiElements = new List<IUIElement>
        {
            new Button(),
            new TextBox()
        };

IUIVisitor analytics = new AnalyticsVisitor();
IUIVisitor report = new ReportVisitor();

foreach (var element in uiElements)
{
    element.Accept(analytics);
}

System.Console.WriteLine();

foreach (var element in uiElements)
{
    element.Accept(report);
}

Console.ReadLine();

// Element accepts visitor, Visitor performs operation, Element structure remains unchanged
// This is called double dispatch.

// In UI systems, when we need to add analytics or reporting to controls without modifying them, Visitor
// pattern helps by moving that logic into separate visitor classes.
