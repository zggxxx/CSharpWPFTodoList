using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Step3_SQL.Common;
using Step3_SQL.DataRepository;
using Step3_SQL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Step3_SQL.ViewModel
{
	public partial class MainViewModel : ObservableObject
	{
		private readonly ITodoRepository _todoRepository;
		[ObservableProperty]
		[NotifyCanExecuteChangedFor(nameof(AddCommand))]
		private string _newTodoTitle;
		[ObservableProperty]
		[NotifyCanExecuteChangedFor(nameof(LoadCommand)),NotifyCanExecuteChangedFor(nameof(AddCommand)),NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
		private bool _loading = false;
		[ObservableProperty]
		[NotifyCanExecuteChangedFor(nameof(DeleteCommand)),NotifyCanExecuteChangedFor(nameof(LoadCommand))]
		private bool _deleting = false;
		[ObservableProperty]
		private bool _loaded = false;
		[ObservableProperty]
		private string _msg;
		
		public ObservableCollection<TodoItem> Todos { get; } = new();
		public MainViewModel(ITodoRepository todoRepository)
		{
			_todoRepository = todoRepository;
		}

		[RelayCommand(CanExecute= nameof(CanAdd)) ]
		public async Task AddAsync()
		{
			if (string.IsNullOrWhiteSpace(NewTodoTitle)) return;
			var item = new TodoItem() { Title = NewTodoTitle,IsCompleted = false};
			await _todoRepository.AddTodoItemAsync(item);
			item.PropertyChanged += Item_PropertyChanged;
			Todos.Add(item);
			NewTodoTitle = string.Empty;
		}
		[RelayCommand(CanExecute =nameof(CanLoad))]
		public async Task LoadAsync()
		{
			if(!Loaded)Loaded = true;
			Loading = true;
			try
			{
				var list = await _todoRepository.GetTodoItemsAsync();
				//await Task.Delay(5000); //模拟延迟
				Todos.Clear();
				foreach (var item in list)
				{
					item.PropertyChanged += Item_PropertyChanged;
					Todos.Add(item);
				}
				Msg = "加载完成！";
			}
			catch (Exception ex)
			{
				Msg = ex.Message;
			}
			finally
			{
				Loading = false;
			}
		}

		private async void Item_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(TodoItem.IsCompleted) && sender is TodoItem item)
			{
				try
				{
					await _todoRepository.UpdateAsync(item);
					Msg = "状态已保存";
				}
				catch (Exception ex)
				{
					Msg = $"保存失败: {ex.Message}";
					// 如果保存失败，最好还要把界面的 CheckBox 状态回滚，但这涉及到更复杂的逻辑
				}
			}
		}

		[RelayCommand(CanExecute=nameof(CanDelete))]
		public async Task DeleteAsync(TodoItem item)
		{
			Deleting = true;
			try
			{
				//await Task.Delay(2000); //模拟延迟
				await _todoRepository.DeleteTodoItemAsync(item);
				Todos.Remove(item);
				Msg = $"任务{item.Id}已删除";
			}catch(ArgumentException ex)
			{
				Todos.Remove(item);
				Msg = ex.Message;
			}
			catch(Exception ex)
			{
				Msg = ex.Message;
			}
			finally
			{
				Deleting = false;
			}
		}
		private bool CanAdd()
		{
			return !string.IsNullOrWhiteSpace(NewTodoTitle) && !Loading && Loaded;
		}
		private bool CanLoad()
		{
			return !Loading && !Deleting;
		}
		private bool CanDelete()
		{
			return !Deleting && !Loading;
		}
	}
}
