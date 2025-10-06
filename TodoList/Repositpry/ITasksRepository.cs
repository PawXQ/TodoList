using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repositpry.Entities;

namespace TodoList.Repositpry
{
    internal interface ITasksRepository
    {
        List<TaskModel> GetTasks();
        void DeleteTasks(TaskModel taskModel);
        void AddTasks(TaskModel taskModel);
    }
}
