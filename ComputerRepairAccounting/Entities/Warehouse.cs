using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ComputerRepairAccounting.Entities;

public class Warehouse
{
    public Warehouse() { }
    [Key]
    public int Id { get; private set; }
    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;
    public int Capacity { get; private set; }

    public static Warehouse CreateEntity(int id, string name, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Укажите название склада.");
        if (capacity <= 0)
            throw new ArgumentException("Вместимость склада должна быть положительной.");
        return new Warehouse { Id = id, Name = name.Trim(), Capacity = capacity };
    }
}
