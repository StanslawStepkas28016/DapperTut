using DapperTut.Dtos;
using DapperTut.Models;
using DapperTut.Repositories;

namespace DapperTut.Services;

public class PartsService : IPartsService
{
    private readonly IPartsRepository _partsRepository;

    public PartsService(IPartsRepository partsRepository)
    {
        _partsRepository = partsRepository;
    }

    public async Task<List<Part>> GetAllParts(CancellationToken cancellationToken)
    {
        var allParts = await _partsRepository.GetAllParts(cancellationToken);
        return allParts;
    }

    public async Task<Part> GetSpecifiedPart(Guid idPart, CancellationToken cancellationToken)
    {
        if (idPart == Guid.Empty)
        {
            throw new ArgumentException($"Provided {idPart.GetType()} can't be empty!");
        }

        var part = await _partsRepository.GetSpecifiedPart(idPart, cancellationToken);

        if (part == null)
        {
            throw new Exception("Specified part was not found");
        }

        return part;
    }

    public async Task<List<Part>> GetPartsWithWarehouses(CancellationToken cancellationToken)
    {
        var partsWithWarehouses = await _partsRepository.GetPartsWithWarehouses(cancellationToken);
        return partsWithWarehouses;
    }

    public async Task<Guid> AddPart(AddPartDto addPartDto, CancellationToken cancellationToken)
    {
        var idPart = Guid.NewGuid();

        var rowsAffected = await _partsRepository.AddPart(idPart, addPartDto, cancellationToken);

        if (rowsAffected != 1)
        {
            throw new Exception("Error while adding a Part!");
        }

        return idPart;
    }

    public async Task<List<Part>> GetNParts(int n, CancellationToken cancellationToken)
    {
        var nParts = await _partsRepository.GetNParts(n, cancellationToken);
        return nParts;
    }
    
}