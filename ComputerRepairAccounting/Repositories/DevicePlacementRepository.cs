using ComputerRepairAccounting.Data;
using ComputerRepairAccounting.Entities;
using ComputerRepairAccounting.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairAccounting.Repositories;

public class DevicePlacementRepository : IDevicePlacementRepository
{
    private readonly Func<DataContext> _contextFactory;
    private readonly ILogger _logger;

    public DevicePlacementRepository() : this(() => new DataContext(), Log.Logger) { }
    public DevicePlacementRepository(Func<DataContext> contextFactory, ILogger logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }
    public IReadOnlyList<DevicePlacement> ReadAll()
    {
        using var context = _contextFactory();
        var result = context.DevicePlacements.AsNoTracking().OrderBy(x => x.Id).ToList();
        _logger.Information("Чтение DevicePlacement: {Count} записей", result.Count);
        return result;
    }
    public void Create(DevicePlacement entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            _logger.Information("Создание DevicePlacement: {@Entity}", entity);
            context.DevicePlacements.Add(entity);
            context.SaveChanges();
            _logger.Information("Создан DevicePlacement {Id}", entity.Id);
        }
        catch (Exception error)
        {
            _logger.Error(error, "Ошибка создания DevicePlacement");
            throw;
        }
    }
    public void Delete(int id)
    {
        using var context = _contextFactory();
        try
        {
            var entity = context.DevicePlacements.SingleOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Remove(entity);
            context.SaveChanges();
            _logger.Information("Удален DevicePlacement {Id}", id);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка удаления DevicePlacement {Id}", id); throw; }
    }
}
