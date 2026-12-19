using ComputerRepairAccounting.Builders;
using ComputerRepairAccounting.Interfaces;
using Serilog;

namespace ComputerRepairAccounting.Reports;

public class ComponentMovementReport(IComponentRepository components, IComponentReceiptRepository receipts,
    IRepairRepository repairs, ILogger logger)
{
    public void Generate(string path, DateTime from, DateTime to, int? componentId)
    {
        try
        {
            logger.Information("Отчёт Excel: {From} — {To}, комплектующее {ComponentId}, файл {Path}", from, to, componentId, path);
            if (from.Date > to.Date) throw new ArgumentException("Начало периода не может быть позже окончания.");
            var names = components.ReadAll().ToDictionary(x => x.Id, x => x.Name);
            if (componentId.HasValue && !names.ContainsKey(componentId.Value))
                throw new ArgumentException("Выбранное комплектующее не найдено.");
            var incoming = receipts.ReadAll()
                .Where(x => x.ReceiptDate.ToLocalTime().Date >= from.Date && x.ReceiptDate.ToLocalTime().Date <= to.Date)
                .SelectMany(x => x.Components.Select(item => (Date: x.ReceiptDate.ToLocalTime(), Operation: "Поступление",
                    Id: x.Id, ComponentId: item.ComponentId, Received: item.Quantity, Used: 0)));
            var outgoing = repairs.ReadAll()
                .Where(x => x.RepairDate.ToLocalTime().Date >= from.Date && x.RepairDate.ToLocalTime().Date <= to.Date)
                .SelectMany(x => x.Components.Select(item => (Date: x.RepairDate.ToLocalTime(), Operation: "Ремонт",
                    Id: x.Id, ComponentId: item.ComponentId, Received: 0, Used: item.Quantity)));
            var movements = incoming.Concat(outgoing)
                .Where(x => !componentId.HasValue || x.ComponentId == componentId)
                .OrderBy(x => x.Date).ThenBy(x => x.Operation).ThenBy(x => x.Id).ThenBy(x => x.ComponentId).ToList();
            var selected = componentId.HasValue ? names[componentId.Value] : "Все комплектующие";
            new ExcelBuilder().AddHeader("Движение комплектующих")
                .AddText($"Период: {from:dd.MM.yyyy} — {to:dd.MM.yyyy} включительно")
                .AddText($"Комплектующие: {selected}")
                .AddText("Количество указано в штуках. Итоги отражают обороты за период.")
                .AddTable(["Дата", "Операция", "Номер", "Комплектующее", "Поступило, шт.", "Использовано, шт."],
                    movements.Select(x => new object[] { x.Date.ToString("dd.MM.yyyy HH:mm"), x.Operation, x.Id,
                        names.GetValueOrDefault(x.ComponentId, $"Код {x.ComponentId}"), x.Received, x.Used }),
                    [23, 18, 12, 38, 19, 21],
                    ["Итого", "", "", "", movements.Sum(x => (long)x.Received), movements.Sum(x => (long)x.Used)])
                .Save(path);
            logger.Information("Отчёт Excel сохранён: {Count} строк, {Path}", movements.Count, path);
        }
        catch (Exception error)
        {
            logger.Error(error, "Ошибка отчёта Excel: {From} — {To}, комплектующее {ComponentId}", from, to, componentId);
            throw;
        }
    }
}
