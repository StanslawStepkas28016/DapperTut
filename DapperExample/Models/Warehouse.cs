namespace DapperTut.Models;

public class Warehouse
{
    public Guid IdWarehouse { get; private set; }
    public string Address { get; private set; } = string.Empty;
    
    // One-Many
    public ICollection<Part> Parts { get; set; }
}