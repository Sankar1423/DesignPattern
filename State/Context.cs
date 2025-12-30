using System;
using System.Collections.Generic;
using System.Text;

namespace State
{
    // Context (Holds Current State)
    public class ButtonContext
    {
        private IButtonState _state;

        public ButtonContext(IButtonState initialState)
        {
            _state = initialState;
        }

        public void SetState(IButtonState state)
        {
            _state = state;
        }

        public void Click()
        {
            _state.Click();
        }
    }

    //✔ Context delegates behavior to the current state
    //✔ No conditionals here
}
