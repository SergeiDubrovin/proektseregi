using System;

namespace Pis1laba
{
    public class MenuItem
    {
        public string Title;
        private Action _action;

        public MenuItem(string title, Action action)
        {
            Title = title;
            _action = action;
        }

        public void Run()
        {
            _action();
        }
    }
}