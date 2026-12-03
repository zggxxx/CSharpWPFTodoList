using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_SQL.Model
{
	public partial class TodoItem:ObservableObject
	{
		public int Id { get; set; }
		[ObservableProperty]
		public string _title;

		[ObservableProperty]
		public bool _isCompleted;
	}
}
