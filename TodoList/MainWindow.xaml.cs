using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TodoList.Presenters;
using TodoList.Repositpry.Entities;
using static TodoList.Contracts.TasksContract;

namespace TodoList
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, ITasksView
    {
        ITasksPresenter tasksPresenter;
        public TaskViewModel TaskViewModel { get; set; } = new TaskViewModel();
        public MainWindow()
        {
            InitializeComponent();
            this.tasksPresenter = new TasksPresenter(this);
            DataContext = TaskViewModel;
        }

        public void RenderTask(List<Task> tasks)
        {
            TaskViewModel.refreshTasks(tasks);
        }
        public void CreateTask(string text)
        {
            tasksPresenter.CreateTask(text);
        }
        public void DeleteTask(Task task)
        {
            TaskModel taskModel = new TaskModel(task.Content);
            tasksPresenter.RemoveTask(taskModel);
        }

        private void CreateTaskButton_Click(object sender, RoutedEventArgs e)
        {
            CreateTask(TaskViewModel.ToDoText);
        }

        private void DeteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Task task = new Task(button.Tag.ToString());
            DeleteTask(task);
        }
    }
}
