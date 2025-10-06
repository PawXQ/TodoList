using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.Repositpry.Entities
{
    internal class TaskModel
    {
        public string Text { get; }
        public TaskModel(string text)
        {
            this.Text = text;
        }
    }
}
