using System;
using System.Collections.Generic;
using System.Text;

namespace Visitor
{
    // Concrete Visitor(New Operation)
    // Analytics Visitor
    public class AnalyticsVisitor : IUIVisitor
    {
        public void Visit(Button button)
        {
            Console.WriteLine("Tracking analytics for Button");
        }

        public void Visit(TextBox textBox)
        {
            Console.WriteLine("Tracking analytics for TextBox");
        }
    }

    // Another Visitor(Reporting)
    public class ReportVisitor : IUIVisitor
    {
        public void Visit(Button button)
        {
            Console.WriteLine("Reporting Button usage");
        }

        public void Visit(TextBox textBox)
        {
            Console.WriteLine("Reporting TextBox usage");
        }
    }
}
