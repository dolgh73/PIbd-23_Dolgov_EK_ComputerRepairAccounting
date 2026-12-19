namespace ComputerRepairAccounting.Entities.Enums;

[Flags]
public enum DirectorySelection
{
    None = 0,
    Masters = 1,
    Components = 2,
    Warehouses = 4,
    All = Masters | Components | Warehouses
}
