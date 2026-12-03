using Step3_SQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_SQL.DataRepository
{
	public interface ITodoRepository
	{
		Task<List<TodoItem>> GetTodoItemsAsync();
		Task AddTodoItemAsync(TodoItem todoItem);
		Task DeleteTodoItemAsync(TodoItem todoItem);
		Task UpdateAsync(TodoItem todoItem);
	}
}
