using Microsoft.EntityFrameworkCore;
using Step3_SQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_SQL.Common
{
	public class AppDbContext:DbContext
	{
		public DbSet<TodoItem> Todos {  get; set; }
		public AppDbContext()
		{

		}
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlite("Data Source=todo.db");
		}
	}
}
