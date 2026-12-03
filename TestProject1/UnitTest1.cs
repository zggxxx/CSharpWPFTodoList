using Microsoft.EntityFrameworkCore;
using Step3_SQL.Common;
using Step3_SQL.DataRepository.Impl;
using Step3_SQL.Model;
using Step3_SQL.ViewModel;
using System.Threading.Tasks;

namespace TestProject1
{
	public class UnitTest1
	{
		[Fact]
		public async Task AddTodoItem_ShouldSaveToDatabase()
		{
			var fakeRepo = new FakeRepository();
			var vm = new MainViewModel(fakeRepo) { NewTodoTitle = "    "};
			await vm.AddCommand.ExecuteAsync(null);
			Assert.Empty(vm.Todos);
			Assert.Empty(await fakeRepo.GetTodoItemsAsync());
		}
		[Fact]
		public async Task LoaingItems_AddShouldNotAllowed()
		{
			var fakeRepo = new FakeRepository();
			var vm = new MainViewModel(fakeRepo);

			var task = vm.LoadCommand.ExecuteAsync(null);

			Assert.True(vm.Loading);
			Assert.True(vm.Loaded);
			Assert.False(vm.LoadCommand.CanExecute(null));
			Assert.False(vm.AddCommand.CanExecute(null));

			await task;
		}
		[Fact]
		public async Task DeleteCommand_WithNonExistentItem_MsgShouldSet() {
			var fakeRepo = new FakeRepository();
			var vm = new MainViewModel(fakeRepo);

			var ghostItem = new TodoItem() { Id=999,Title="幽灵任务"};
			await vm.DeleteCommand.ExecuteAsync(ghostItem);
			Assert.False(vm.Deleting);
			Assert.Contains("不存在",vm.Msg);
		}

		[Fact]
		public async Task AddCommand_WithValidInput_ShouldAddToList()
		{
			var fakeRepo = new FakeRepository();
			var vm = new MainViewModel(fakeRepo);
			vm.NewTodoTitle = "新任务";
			await vm.AddCommand.ExecuteAsync(null);

			Assert.NotEmpty(await fakeRepo.GetTodoItemsAsync());
			Assert.NotEmpty(vm.Todos);
			Assert.Equal("新任务", vm.Todos[0].Title);
			Assert.Equal(string.Empty,vm.NewTodoTitle);
		}
		[Fact]
		public async Task UpdateCommand_WhenCheckboxToggled_ShouldPersist()
		{
			var fakeRepo = new FakeRepository();
			var vm = new MainViewModel(fakeRepo);
			vm.NewTodoTitle = "新任务";
			await vm.AddCommand.ExecuteAsync(null);
			var source = vm.Todos[0];
			source.IsCompleted = true;
			await fakeRepo.UpdateAsync(source);
			var list = await fakeRepo.GetTodoItemsAsync();
			Assert.True(list[0].IsCompleted);
		}
	}
}
