using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Step3_SQL.Common;
using Step3_SQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_SQL.DataRepository.Impl
{
	public class SqliteRepository : ITodoRepository
	{
		public async Task AddTodoItemAsync(TodoItem todoItem)
		{
			using var db = new AppDbContext();
			db.Todos.Add(todoItem);
			await db.SaveChangesAsync();
		}

		public async Task DeleteTodoItemAsync(TodoItem todoItem)
		{
			using var db = new AppDbContext();
			var target = db.Todos.FirstOrDefault(x => x.Id == todoItem.Id);
			if(target == null)
			{
				throw new ArgumentException($"任务ID:{todoItem.Id}不存在");
			}
			db.Todos.Remove(target);
			await db.SaveChangesAsync();
		}

		public async Task<List<TodoItem>> GetTodoItemsAsync()
		{
			using var db = new AppDbContext();
			return await db.Todos.ToListAsync();
		}

		public async Task UpdateAsync(TodoItem todoItem)
		{
			using var db = new AppDbContext();
			db.Todos.Update(todoItem);
			await db.SaveChangesAsync();
		}
	}
}
