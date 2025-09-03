using System.Data;
using Dapper;
using DapperTut.Database;
using DapperTut.Dtos;
using DapperTut.Models;

namespace DapperTut.Repositories;

public class PartsRepository : IPartsRepository
{
    private readonly ISqlServerConnectionFactory _connection;

    public PartsRepository(ISqlServerConnectionFactory connection)
    {
        _connection = connection;
    }

    public async Task<List<Part>> GetAllParts(CancellationToken cancellationToken)
    {
        using IDbConnection connection = await _connection.CreateConnectionAsync(cancellationToken);

        IEnumerable<Part> parts = await connection.QueryAsync<Part>(
            """
            SELECT * FROM Part;
            """
        );

        return parts.ToList();
    }

    public async Task<Part?> GetSpecifiedPart(Guid idPart, CancellationToken cancellationToken)
    {
        using IDbConnection connection = await _connection.CreateConnectionAsync(cancellationToken);

        Part? part = await connection.QueryFirstOrDefaultAsync<Part>(
            """
            SELECT * FROM Part 
            WHERE IdPart = @IdPart;
            """,
            new { IdPart = idPart }
        )!;

        return part;
    }

    public async Task<List<Part>> GetPartsWithWarehouses(CancellationToken cancellationToken)
    {
        using IDbConnection connection = await _connection.CreateConnectionAsync(cancellationToken);

        IEnumerable<Part> parts = await connection.QueryAsync<Part, Warehouse, Part>(
            """
            SELECT p.IdPart, p.Name, w.IdWarehouse, Address FROM Part p
            JOIN Warehouse w ON p.IdWarehouse = w.IdWarehouse;
            """,
            (part, warehouse) =>
            {
                part.Warehouse = warehouse;
                return part;
            },
            splitOn: "IdWarehouse"
        );

        return parts.ToList();
    }

    public async Task<int> AddPart(Guid idPart, AddPartDto addPartDto,
        CancellationToken cancellationToken)
    {
        using var connection = await _connection.CreateConnectionAsync(cancellationToken);

        var rowsAffected = await connection.ExecuteAsync(
            """
            INSERT INTO Part(IdPart, Name, DateOfProduction, IdWarehouse) 
            VALUES(@IdPart, @Name, @DateOfProduction, @IdWarehouse);
            """,
            new
            {
                IdPart = idPart,
                Name = addPartDto.Name,
                DateOfProduction = addPartDto.DateOfProduction,
                IdWarehouse = addPartDto.IdWarehouse
            }
        );

        return rowsAffected;
    }

    public async Task<List<Part>> GetPartsWithCars(CancellationToken cancellationToken)
    {
        using var connection = await _connection.CreateConnectionAsync(cancellationToken);

        IEnumerable<Part> partsWithCars = await connection.QueryAsync<Part, Car, Part>(
            """
            SELECT p.IdPart, p.Name, p.DateOfProduction FROM Part p
            JOIN PartCar pc on p.IdPart = pc.IdPart
            ;
            """,
            (part, car) =>
            {
                part.Cars.Add(car);
                return part;
            },
            splitOn: ""
        );

        return partsWithCars.ToList();
    }

    public async Task<List<Part>> GetNParts(int n, CancellationToken cancellationToken)
    {
        using IDbConnection connection = await _connection.CreateConnectionAsync(cancellationToken);

        IEnumerable<Part> queryAsync = await connection.QueryAsync<Part>(
            """
            SELECT TOP(@n) IdPart FROM Part;
            """,
            new { n }
        );

        return queryAsync.ToList();
    }
}