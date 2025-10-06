using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repositpry.Entities;

namespace TodoList.Repositpry.TaskRepository
{
    internal class TasksRepository : ITasksRepository
    {
        private static List<TaskModel> _tasks = new List<TaskModel>();
        public static List<TaskModel> Tasks { get { return _tasks; } }

        public void AddTasks(TaskModel taskModel)
        {
            Tasks.Add(taskModel);
        }

        public void DeleteTasks(TaskModel taskModel)
        {
            TaskModel taskForDelete = Tasks.FirstOrDefault(x => x.Text == taskModel.Text);
            Tasks.Remove(taskForDelete);
        }

        public List<TaskModel> GetTasks()
        {
            return Tasks;
        }
    }
}
