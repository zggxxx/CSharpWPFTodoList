using Step3_SQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_SQL.DataRepository.Impl
{
	public class FakeRepository : ITodoRepository
	{
		private readonly List<TodoItem> todos = new List<TodoItem>();
		public Task AddTodoItemAsync(TodoItem todoItem)
		{
			todos.Add(todoItem);
			return Task.CompletedTask;
		}

		public Task DeleteTodoItemAsync(TodoItem todoItem)
		{
			var target = todos.FirstOrDefault(x=>x.Id == todoItem.Id);
			if(target == null)
			{
				throw new ArgumentException($"任务ID:{todoItem.Id}不存在");
			}
			todos.Remove(todoItem);
			return Task.CompletedTask;
		}

		public Task<List<TodoItem>> GetTodoItemsAsync()
		{
			return Task.FromResult(todos);
		}

		public Task UpdateAsync(TodoItem todoItem)
		{
			var index = todos.FindIndex(x=>x.Id == todoItem.Id);
			if (index >= 0) {
				todos[index] = todoItem;
			}
			return Task.CompletedTask;
		}
	}
}
