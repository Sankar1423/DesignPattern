using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public class UIControlFactory
    {
        public static IUIControl CreateControl(string controlType)
        {
            return controlType.ToLower() switch
            {
                "button" => new Button(),
                "textbox" => new TextBox(),
                "checkbox" => new CheckBox(),
                _ => throw new ArgumentException("Invalid control type")
            };
        }
    }
}
