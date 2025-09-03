namespace DapperTut.Models;

public class Part
{
    public Guid IdPart { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfProduction { get; set; }

    // One-Many
    public Warehouse Warehouse { get; set; }

    // Many-Many
    public ICollection<Car> Cars { get; set; }
}