using ComputerRepairAccounting.Data;
using ComputerRepairAccounting.Entities;
using ComputerRepairAccounting.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairAccounting.Repositories;

public class MasterRepository : IMasterRepository
{
    private readonly Func<DataContext> _contextFactory;
    private readonly ILogger _logger;

    public MasterRepository() : this(() => new DataContext(), Log.Logger) { }
    public MasterRepository(Func<DataContext> contextFactory, ILogger logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }
    public IReadOnlyList<Master> ReadAll()
    {
        using var context = _contextFactory();
        var result = context.Masters.AsNoTracking().OrderBy(x => x.Id).ToList();
        _logger.Information("Чтение Master: {Count} записей", result.Count);
        return result;
    }
    public Master ReadById(int id)
    {
        using var context = _contextFactory();
        return context.Masters.AsNoTracking().SingleOrDefault(x => x.Id == id)
            ?? throw new InvalidOperationException("Запись не найдена.");
    }
    public void Create(Master entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            _logger.Information("Создание Master: {@Entity}", entity);
            context.Masters.Add(entity);
            context.SaveChanges();
            _logger.Information("Создан Master {Id}", entity.Id);
        }
        catch (Exception error)
        {
            _logger.Error(error, "Ошибка создания Master");
            throw;
        }
    }
    public void Update(Master entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            var existing = context.Masters.SingleOrDefault(x => x.Id == entity.Id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Entry(existing).CurrentValues.SetValues(entity);
            context.SaveChanges();
            _logger.Information("Обновлен Master: {@Entity}", entity);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка изменения Master"); throw; }
    }
    public void Delete(int id)
    {
        using var context = _contextFactory();
        try
        {
            var entity = context.Masters.SingleOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Remove(entity);
            context.SaveChanges();
            _logger.Information("Удален Master {Id}", id);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка удаления Master {Id}", id); throw; }
    }
}
