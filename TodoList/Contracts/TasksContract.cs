using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repositpry.Entities;

namespace TodoList.Contracts
{
    internal class TasksContract
    {
        internal interface ITasksPresenter
        {
            void CreateTask(string task);
            void RemoveTask(TaskModel taskModel);
        }
        internal interface ITasksView
        {
            void RenderTask(List<Task> tasks);
        }
    }
}
