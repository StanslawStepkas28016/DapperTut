namespace DapperTut.Dtos;

public class AddPartDto
{
    public required string Name { get; init; } = string.Empty;
    public required DateTime DateOfProduction { get; init; } = DateTime.MinValue;
    public required Guid IdWarehouse { get; init; } = Guid.Empty;
}