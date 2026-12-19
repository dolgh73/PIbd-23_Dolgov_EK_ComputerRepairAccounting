using ComputerRepairAccounting.Data;
using ComputerRepairAccounting.Entities;
using ComputerRepairAccounting.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairAccounting.Repositories;

public class RepairRepository : IRepairRepository
{
    private readonly Func<DataContext> _contextFactory;
    private readonly ILogger _logger;

    public RepairRepository() : this(() => new DataContext(), Log.Logger) { }
    public RepairRepository(Func<DataContext> contextFactory, ILogger logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }
    public IReadOnlyList<Repair> ReadAll()
    {
        using var context = _contextFactory();
        var result = context.Repairs.AsNoTracking().Include(x => x.Components).OrderBy(x => x.Id).ToList();
        _logger.Information("Чтение Repair: {Count} записей", result.Count);
        return result;
    }
    public void Create(Repair entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        using var context = _contextFactory();
        using var transaction = context.Database.BeginTransaction();
        try
        {
            _logger.Information("Создание Repair: {@Entity}", entity);
            context.Repairs.Add(entity);
            context.SaveChanges();
            transaction.Commit();
            _logger.Information("Создан Repair {Id}", entity.Id);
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
            _logger.Error(error, "Ошибка создания Repair");
            throw;
        }
    }
}
