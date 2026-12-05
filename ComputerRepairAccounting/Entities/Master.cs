using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ComputerRepairAccounting.Entities.Enums;

namespace ComputerRepairAccounting.Entities;

public class Master
{
    public Master() { }
    [Key]
    public int Id { get; private set; }
    [Required]
    [MaxLength(200)]
    public string FullName { get; private set; } = string.Empty;
    public MasterQualification Qualification { get; private set; }

    public static Master CreateEntity(int id, string fullName, MasterQualification qualification)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Укажите ФИО мастера.");
        if (qualification == MasterQualification.None || !Enum.IsDefined(qualification))
            throw new ArgumentException("Выберите квалификацию мастера.");
        return new Master { Id = id, FullName = fullName.Trim(), Qualification = qualification };
    }
}
