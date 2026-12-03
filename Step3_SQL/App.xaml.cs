using Step3_SQL.Common;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Step3_SQL
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
	{
		private void Application_Startup(object sender, StartupEventArgs e)
		{
			using var db = new AppDbContext();
			db.Database.EnsureCreated();
		}
	}

}
