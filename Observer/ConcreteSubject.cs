using System;
using System.Collections.Generic;
using System.Text;

namespace Observer
{
    //Observer Interface
    public interface IObserver
    {
        void Update(string theme);
    }

    //Subject Interface
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    //Concrete Subject(Theme Manager)

    public class ThemeManager : ISubject
    {
        private readonly List<IObserver> _observers = new List<IObserver>();
        private string _currentTheme;

        public void SetTheme(string theme)
        {
            _currentTheme = theme;
            Notify();
        }

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_currentTheme);
            }
        }
    }


    //✔ Subject doesn’t know who observers are
    //✔ Just notifies them
}
