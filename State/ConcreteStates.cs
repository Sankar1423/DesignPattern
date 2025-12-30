using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace State
{
    //State Interface
    public interface IButtonState
    {
        void Click();
    }

    //Disabled State
    public class DisabledState : IButtonState
    {
        public void Click()
        {
            Console.WriteLine("Button is disabled. Click ignored.");
        }
}

    //Enabled State
    public class EnabledState : IButtonState
    {
        public void Click()
        {
            Console.WriteLine("Button clicked successfully.");
        }
}

    //Loading State
    public class LoadingState : IButtonState
    {
        public void Click()
        {
            Console.WriteLine("Button is loading. Please wait...");
        }
    }

}
