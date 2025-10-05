using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TodoList
{
    internal class RelayCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        Action callback;
        Func<bool> canExecute;

        public RelayCommand(Action callback, Func<bool> canExecute)
        {
            this.callback = callback;
            this.canExecute = canExecute;
        }


        public bool CanExecute(object parameter)
        {
            return this.canExecute();
        }

        public void Execute(object parameter)
        {
            this.callback();
        }
    }
}
