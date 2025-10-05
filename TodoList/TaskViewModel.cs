using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TodoList
{
    public class TaskViewModel : INotifyPropertyChanged
    {
        private string _todoText;
        public String ToDoText
        {
            get => _todoText;
            set
            {
                _todoText = value;
                OnPropertyChanged("ToDoText");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public ObservableCollection<Task> Tasks { get; set; } = new ObservableCollection<Task>();

        public void CreateTask()
        {
            Task task = new Task(this.ToDoText, RemoveTask);
            this.Tasks.Add(task);
        }

        public void RemoveTask(Task task)
        {
            this.Tasks.Remove(task);
        }

        public ICommand CreateTaskCommand { get; set; }

        public TaskViewModel()
        {
            CreateTaskCommand = new RelayCommand(CreateTask, () => true);
        }

    }
}
