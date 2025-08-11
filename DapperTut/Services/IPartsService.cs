using DapperTut.Dtos;
using DapperTut.Models;

namespace DapperTut.Services;

public interface IPartsService
{
    Task<List<Part>> GetAllParts(CancellationToken cancellationToken);
    Task<Part> GetSpecifiedPart(Guid idPart, CancellationToken cancellationToken);
    Task<List<Part>> GetPartsWithWarehouses(CancellationToken cancellationToken);
    Task<Guid> AddPart(AddPartDto addPartDto, CancellationToken cancellationToken);
    Task<List<Part>> GetNParts(int n, CancellationToken cancellationToken);
}