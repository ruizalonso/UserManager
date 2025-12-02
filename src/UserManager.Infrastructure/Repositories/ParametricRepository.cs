using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using UserManager.Domain.Entities;
using UserManager.Domain.Interfaces;
using UserManager.Infrastructure.Data;

namespace UserManager.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de tablas paramétricas.
/// </summary>
public class ParametricRepository : IParametricRepository
{
    private readonly DapperContext _context;

    public ParametricRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<bool> CountryExistsAsync(int id)
    {
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM \"Countries\" WHERE \"Id\" = @Id", new { Id = id });
        return count > 0;
    }

    public async Task<bool> DepartmentExistsAsync(int id, int countryId)
    {
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM \"Departments\" WHERE \"Id\" = @Id AND \"CountryId\" = @CountryId", new { Id = id, CountryId = countryId });
        return count > 0;
    }

    public async Task<IReadOnlyList<Country>> GetCountriesAsync()
    {
        using var connection = _context.CreateConnection();
        var countries = await connection.QueryAsync<Country>("SELECT * FROM sp_GetCountries()", commandType: CommandType.Text);
        return countries.ToList();
    }

    public async Task<IReadOnlyList<Department>> GetDepartmentsByCountryIdAsync(int countryId)
    {
        using var connection = _context.CreateConnection();
        var departments = await connection.QueryAsync<Department>("SELECT * FROM sp_GetDepartmentsByCountry(@p_CountryId)", new { p_CountryId = countryId }, commandType: CommandType.Text);
        return departments.ToList();
    }

    public async Task<IReadOnlyList<Municipality>> GetMunicipalitiesByDepartmentIdAsync(int departmentId)
    {
        using var connection = _context.CreateConnection();
        var municipalities = await connection.QueryAsync<Municipality>("SELECT * FROM sp_GetMunicipalitiesByDepartment(@p_DepartmentId)", new { p_DepartmentId = departmentId }, commandType: CommandType.Text);
        return municipalities.ToList();
    }

    public async Task<bool> MunicipalityExistsAsync(int id, int departmentId)
    {
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM \"Municipalities\" WHERE \"Id\" = @Id AND \"DepartmentId\" = @DepartmentId", new { Id = id, DepartmentId = departmentId });
        return count > 0;
    }
}
