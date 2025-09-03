namespace DapperTut.Models;

public class Car
{
    public Guid IdCar { get; set; }
    public string ModelName { get; set; } = string.Empty;
    
    // Many-Many
    public ICollection<Part> Parts { get; set; }
}