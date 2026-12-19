using ComputerRepairAccounting.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ComputerRepairAccounting.Interfaces;
using ComputerRepairAccounting.Repositories;
using ComputerRepairAccounting.Reports;
using Unity;
using Unity.Lifetime;

namespace ComputerRepairAccounting;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json").Build();
        var logsDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
        Directory.CreateDirectory(logsDirectory);
        configuration["Serilog:WriteTo:0:Args:path"] = Path.Combine(logsDirectory, "repair-.log");
        configuration["Serilog:WriteTo:0:Args:shared"] = "true";
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
        try
        {
            Log.Information("Приложение запущено. Папка логов: {LogsDirectory}", logsDirectory);
            if (!RequestDatabasePassword()) return;
            using var container = CreateContainer();
            if (args.Contains("--migrate"))
            {
                using var context = container.Resolve<DataContext>();
                context.Database.Migrate();
                Log.Information("Миграции применены");
                return;
            }
            Application.Run(container.Resolve<MainForm>());
        }
        catch (Exception error)
        {
            Log.Fatal(error, "Ошибка запуска приложения");
            MessageBox.Show(error.Message, "Ошибка запуска");
        }
        finally { Log.CloseAndFlush(); }
    }
    private static bool RequestDatabasePassword()
    {
        var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.local.json", optional: true).Build();
        var connectionString = Environment.GetEnvironmentVariable("COMPUTER_REPAIR_CONNECTION")
            ?? configuration.GetConnectionString("RepairDatabase");
        var connection = new Npgsql.NpgsqlConnectionStringBuilder(connectionString);
        if (!string.IsNullOrEmpty(connection.Password)
            || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PGPASSWORD"))) return true;

        using var dialog = new Form
        {
            Text = "Подключение к базе данных", ClientSize = new Size(380, 145),
            FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterScreen,
            MaximizeBox = false, MinimizeBox = false
        };
        var label = new Label { Text = "Введите пароль PostgreSQL:", AutoSize = true, Location = new Point(20, 20) };
        var password = new TextBox { UseSystemPasswordChar = true, Location = new Point(20, 48), Width = 340 };
        var connect = new Button { Text = "Подключиться", Location = new Point(120, 95), Width = 130, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Отмена", Location = new Point(260, 95), Width = 100, DialogResult = DialogResult.Cancel };
        dialog.Controls.AddRange([label, password, connect, cancel]);
        dialog.AcceptButton = connect;
        dialog.CancelButton = cancel;
        dialog.Shown += (_, _) => password.Focus();
        if (dialog.ShowDialog() != DialogResult.OK || string.IsNullOrEmpty(password.Text)) return false;
        Environment.SetEnvironmentVariable("PGPASSWORD", password.Text);
        return true;
    }
    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();
        container.RegisterType<DataContext>();
        container.RegisterInstance<ILogger>(Log.Logger);
        container.RegisterInstance<Func<DataContext>>(() => container.Resolve<DataContext>());
        container.RegisterType<DirectoryReport>();
        container.RegisterType<ComponentMovementReport>();
        container.RegisterType<RepairChartReport>();

        container.RegisterType<IMasterRepository, MasterRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IComponentRepository, ComponentRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IWarehouseRepository, WarehouseRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IComponentReceiptRepository, ComponentReceiptRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IRepairRepository, RepairRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IDevicePlacementRepository, DevicePlacementRepository>(new ContainerControlledLifetimeManager());
        return container;
    }
}
