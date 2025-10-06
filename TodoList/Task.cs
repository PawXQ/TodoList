using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TodoList
{
    public class Task
    //public class Task : INotifyPropertyChanged
    {
        public string Content { get; set; }

        //public bool _isFinished = false;
        //public bool isFinished
        //{
        //    get => _isFinished;
        //    set
        //    {
        //        _isFinished = value;
        //        OnPropertyChanged("isFinished");
        //        OnPropertyChanged("DiabledButton");
        //    }
        //}

        //public bool DiabledButton => !_isFinished;
        //public ICommand ChangeTaskState { get; set; }
        //public ICommand Remove { get; set; }


        public Task(string content)
        {
            this.Content = content;
        }


        //public Task(string content, Action<Task> RemoveTask)
        //{
        //    this.Content = content;
        //    this.ChangeTaskState = new RelayCommand(() => this.isFinished = !this.isFinished, () => true);
        //    this.Remove = new RelayCommand(() => RemoveTask(this), () => true);
        //}

        //public event PropertyChangedEventHandler PropertyChanged;
        //protected void OnPropertyChanged(string propertyName)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        //}
    }
}
