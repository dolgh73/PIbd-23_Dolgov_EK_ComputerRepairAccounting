using ComputerRepairAccounting.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ComputerRepairAccounting.Interfaces;
using ComputerRepairAccounting.Repositories;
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
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
        try
        {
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
    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();
        container.RegisterType<DataContext>();
        container.RegisterInstance<ILogger>(Log.Logger);
        container.RegisterInstance<Func<DataContext>>(() => container.Resolve<DataContext>());

        container.RegisterType<IMasterRepository, MasterRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IComponentRepository, ComponentRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IWarehouseRepository, WarehouseRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IComponentReceiptRepository, ComponentReceiptRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IRepairRepository, RepairRepository>(new ContainerControlledLifetimeManager());
        container.RegisterType<IDevicePlacementRepository, DevicePlacementRepository>(new ContainerControlledLifetimeManager());
        return container;
    }
}
