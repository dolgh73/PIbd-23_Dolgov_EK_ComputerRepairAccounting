using ComputerRepairAccounting.Builders;
using ComputerRepairAccounting.Interfaces;
using Serilog;

namespace ComputerRepairAccounting.Reports;

public class RepairChartReport(IRepairRepository repairs, IMasterRepository masters, ILogger logger)
{
    public void Generate(string path, DateTime date)
    {
        try
        {
            logger.Information("Отчёт PDF: ремонты за {Date}, файл {Path}", date.Date, path);
            var names = masters.ReadAll().ToDictionary(x => x.Id, x => x.FullName);
            var data = repairs.ReadAll().Where(x => x.RepairDate.ToLocalTime().Date == date.Date)
                .GroupBy(x => x.MasterId)
                .Select(group => (Caption: names.GetValueOrDefault(group.Key, $"Мастер {group.Key}"), Value: (double)group.Count()))
                .OrderByDescending(x => x.Value).ThenBy(x => x.Caption).ToList();
            new PdfBuilder().AddHeader("Распределение ремонтов по мастерам")
                .AddText($"Дата: {date:dd.MM.yyyy}. Всего ремонтов: {data.Sum(x => x.Value):0}.")
                .AddText("Каждый сектор показывает долю мастера в общем количестве ремонтов за день.")
                .AddPieChart(data).Save(path);
            logger.Information("Отчёт PDF успешно сохранён: {Path}", path);
        }
        catch (Exception error)
        {
            logger.Error(error, "Ошибка отчёта PDF за {Date}, {Path}", date.Date, path);
            throw;
        }
    }
}
