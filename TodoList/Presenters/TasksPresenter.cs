using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repositpry;
using TodoList.Repositpry.Entities;
using TodoList.Repositpry.TaskRepository;
using static TodoList.Contracts.TasksContract;

namespace TodoList.Presenters
{
    internal class TasksPresenter : ITasksPresenter
    {
        ITasksView tasksView;
        ITasksRepository tasksRepository;
        public TasksPresenter(ITasksView tasksView)
        {
            this.tasksView = tasksView;
            this.tasksRepository = new TasksRepository();
        }
        public void CreateTask(string text)
        {
            TaskModel taskModel = new TaskModel(text);
            this.tasksRepository.AddTasks(taskModel);
            List<TaskModel> modeltasks = this.tasksRepository.GetTasks();

            List<Task> tasks = modeltasks.Select(x => new Task(x.Text)).ToList();
            this.tasksView.RenderTask(tasks);
        }

        public void RemoveTask(TaskModel taskModel)
        {
            tasksRepository.DeleteTasks(taskModel);
            List<TaskModel> modeltasks = this.tasksRepository.GetTasks();

            List<Task> tasks = modeltasks.Select(x => new Task(x.Text)).ToList();
            this.tasksView.RenderTask(tasks);
        }
    }
}
