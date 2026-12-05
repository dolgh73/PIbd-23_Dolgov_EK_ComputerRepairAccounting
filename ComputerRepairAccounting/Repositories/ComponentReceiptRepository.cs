using ComputerRepairAccounting.Data;
using ComputerRepairAccounting.Entities;
using ComputerRepairAccounting.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairAccounting.Repositories;

public class ComponentReceiptRepository : IComponentReceiptRepository
{
    private readonly Func<DataContext> _contextFactory;
    private readonly ILogger _logger;

    public ComponentReceiptRepository() : this(() => new DataContext(), Log.Logger) { }
    public ComponentReceiptRepository(Func<DataContext> contextFactory, ILogger logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }
    public IReadOnlyList<ComponentReceipt> ReadAll()
    {
        using var context = _contextFactory();
        var result = context.ComponentReceipts.AsNoTracking().Include(x => x.Components).OrderBy(x => x.Id).ToList();
        _logger.Information("Чтение ComponentReceipt: {Count} записей", result.Count);
        return result;
    }
    public void Create(ComponentReceipt entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        using var transaction = context.Database.BeginTransaction();
        try
        {
            _logger.Information("Создание ComponentReceipt: {@Entity}", entity);
            context.ComponentReceipts.Add(entity);
            context.SaveChanges();
            transaction.Commit();
            _logger.Information("Создан ComponentReceipt {Id}", entity.Id);
        }
        catch (Exception error)
        {
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackError)
            {
                _logger.Error(rollbackError, "Ошибка отката транзакции");
            }
            _logger.Error(error, "Ошибка создания ComponentReceipt");
            throw;
        }
    }
    public void Delete(int id)
    {
        using var context = _contextFactory();
        try
        {
            var entity = context.ComponentReceipts.SingleOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Запись не найдена.");
            context.Remove(entity);
            context.SaveChanges();
            _logger.Information("Удален ComponentReceipt {Id}", id);
        }
        catch (Exception error) { _logger.Error(error, "Ошибка удаления ComponentReceipt {Id}", id); throw; }
    }
}
