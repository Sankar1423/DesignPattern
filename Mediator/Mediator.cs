using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator
{
    //Mediator Interface
    public interface IFormMediator
    {
        void Notify(UIControl sender);
    }

    ///Base Component
    public abstract class UIControl
    {
        protected IFormMediator _mediator;

        protected UIControl(IFormMediator mediator)
        {
            _mediator = mediator;
        }

        public abstract void Changed();
    }
}
