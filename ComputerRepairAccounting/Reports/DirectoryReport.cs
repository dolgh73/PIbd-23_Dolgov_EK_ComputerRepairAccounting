using ComputerRepairAccounting.Builders;
using ComputerRepairAccounting.Entities.Enums;
using ComputerRepairAccounting.Interfaces;
using Serilog;

namespace ComputerRepairAccounting.Reports;

public class DirectoryReport(IMasterRepository masters, IComponentRepository components,
    IWarehouseRepository warehouses, ILogger logger)
{
    public void Generate(string path, DirectorySelection selection)
    {
        try
        {
            logger.Information("Отчёт Word: справочники {Selection}, файл {Path}", selection, path);
            if (selection == DirectorySelection.None || (selection & ~DirectorySelection.All) != 0)
                throw new ArgumentException("Выберите хотя бы один справочник.");
            var builder = new WordBuilder().AddHeader("Справочники фирмы по ремонту компьютерной техники")
                .AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            if (selection.HasFlag(DirectorySelection.Masters))
                builder.AddHeader("Мастера").AddTable(["Код", "ФИО", "Квалификация"],
                    masters.ReadAll().OrderBy(x => x.FullName).Select(x => new[]
                    {
                        x.Id.ToString(), x.FullName, x.Qualification switch
                        {
                            MasterQualification.Technician => "Техник",
                            MasterQualification.SeniorTechnician => "Старший техник",
                            MasterQualification.Engineer => "Инженер", _ => "Не указана"
                        }
                    }), [1000, 4800, 3800]);
            if (selection.HasFlag(DirectorySelection.Components))
                builder.AddHeader("Комплектующие").AddTable(["Код", "Название", "Описание"],
                    components.ReadAll().OrderBy(x => x.Name).Select(x => new[] { x.Id.ToString(), x.Name, x.Description }),
                    [1000, 3600, 5000]);
            if (selection.HasFlag(DirectorySelection.Warehouses))
                builder.AddHeader("Склады").AddTable(["Код", "Название", "Количество мест"],
                    warehouses.ReadAll().OrderBy(x => x.Name).Select(x => new[] { x.Id.ToString(), x.Name, x.Capacity.ToString() }),
                    [1000, 5200, 3400]);
            builder.Save(path);
            logger.Information("Отчёт Word успешно сохранён: {Path}", path);
        }
        catch (Exception error)
        {
            logger.Error(error, "Ошибка отчёта Word: {Selection}, {Path}", selection, path);
            throw;
        }
    }
}
