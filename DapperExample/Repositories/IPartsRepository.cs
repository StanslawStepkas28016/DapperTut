using DapperTut.Dtos;
using DapperTut.Models;

namespace DapperTut.Repositories;

public interface IPartsRepository
{
    Task<List<Part>> GetAllParts(CancellationToken cancellationToken);
    Task<Part?> GetSpecifiedPart(Guid idPart, CancellationToken cancellationToken);
    Task<List<Part>> GetPartsWithWarehouses(CancellationToken cancellationToken);

    Task<int> AddPart(Guid idPart, AddPartDto addPartDto,
        CancellationToken cancellationToken);

    Task<List<Part>> GetPartsWithCars(CancellationToken cancellationToken);
    Task<List<Part>> GetNParts(int n, CancellationToken cancellationToken);
}