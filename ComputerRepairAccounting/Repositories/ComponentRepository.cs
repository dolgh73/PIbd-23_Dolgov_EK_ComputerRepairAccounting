using ComputerRepairAccounting.Data;
using ComputerRepairAccounting.Entities;
using ComputerRepairAccounting.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairAccounting.Repositories;

public class ComponentRepository : IComponentRepository
{
    private readonly Func<DataContext> _contextFactory;
    private readonly ILogger _logger;

    public ComponentRepository() : this(() => new DataContext(), Log.Logger) { }
    public ComponentRepository(Func<DataContext> contextFactory, ILogger logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }
    public IReadOnlyList<Component> ReadAll()
    {
        using var context = _contextFactory();
        var result = context.Components.AsNoTracking().OrderBy(x => x.Id).ToList();
        _logger.Information("Чтение Component: {Count} записей", result.Count);
        return result;
    }
    public Component ReadById(int id)
    {
        using var context = _contextFactory();
        return context.Components.AsNoTracking().SingleOrDefault(x => x.Id == id)
            ?? throw new InvalidOperationException("Запись не найдена.");
    }
    public void Create(Component entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            _logger.Information("Создание Component: {@Entity}", entity);
            context.Components.Add(entity);
            context.SaveChanges();
            _logger.Information("Создан Component {Id}", entity.Id);
        }
        catch (Exception error)
        {
            _logger.Error(error, "Ошибка создания Component");
            throw;
        }
    }
    public void Update(Component entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        try
        {
            var existing = context.Components.SingleOrDefault(x => x.Id == entity.Id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Entry(existing).CurrentValues.SetValues(entity);
            context.SaveChanges();
            _logger.Information("Обновлен Component: {@Entity}", entity);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка изменения Component"); throw; }
    }
    public void Delete(int id)
    {
        using var context = _contextFactory();
        try
        {
            var entity = context.Components.SingleOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Remove(entity);
            context.SaveChanges();
            _logger.Information("Удален Component {Id}", id);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка удаления Component {Id}", id); throw; }
    }
}
