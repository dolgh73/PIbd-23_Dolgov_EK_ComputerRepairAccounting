using ComputerRepairAccounting.Data;
using ComputerRepairAccounting.Entities;
using ComputerRepairAccounting.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairAccounting.Repositories;

public class WarehouseRepository : IWarehouseRepository
{
    private readonly Func<DataContext> _contextFactory;
    private readonly ILogger _logger;

    public WarehouseRepository() : this(() => new DataContext(), Log.Logger) { }
    public WarehouseRepository(Func<DataContext> contextFactory, ILogger logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }
    public IReadOnlyList<Warehouse> ReadAll()
    {
        using var context = _contextFactory();
        var result = context.Warehouses.AsNoTracking().OrderBy(x => x.Id).ToList();
        _logger.Information("Чтение Warehouse: {Count} записей", result.Count);
        return result;
    }
    public Warehouse ReadById(int id)
    {
        using var context = _contextFactory();
        return context.Warehouses.AsNoTracking().SingleOrDefault(x => x.Id == id)
            ?? throw new InvalidOperationException("Запись не найдена.");
    }
    public void Create(Warehouse entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            _logger.Information("Создание Warehouse: {@Entity}", entity);
            context.Warehouses.Add(entity);
            context.SaveChanges();
            _logger.Information("Создан Warehouse {Id}", entity.Id);
        }
        catch (Exception error)
        {
            _logger.Error(error, "Ошибка создания Warehouse");
            throw;
        }
    }
    public void Update(Warehouse entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            var existing = context.Warehouses.SingleOrDefault(x => x.Id == entity.Id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Entry(existing).CurrentValues.SetValues(entity);
            context.SaveChanges();
            _logger.Information("Обновлен Warehouse: {@Entity}", entity);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка изменения Warehouse"); throw; }
    }
    public void Delete(int id)
    {
        using var context = _contextFactory();
        try
        {
            var entity = context.Warehouses.SingleOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Remove(entity);
            context.SaveChanges();
            _logger.Information("Удален Warehouse {Id}", id);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка удаления Warehouse {Id}", id); throw; }
    }
}
