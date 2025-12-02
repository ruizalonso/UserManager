using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using UserManager.Domain.Entities;
using UserManager.Domain.Interfaces;
using UserManager.Infrastructure.Data;

namespace UserManager.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de usuarios usando Dapper.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly DapperContext _context;

    public UserRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<int> AddAsync(User entity)
    {
        using var connection = _context.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("p_name", entity.Name);
        parameters.Add("p_phone", entity.Phone);
        parameters.Add("p_address", entity.Address);
        parameters.Add("p_countryid", entity.CountryId);
        parameters.Add("p_departmentid", entity.DepartmentId);
        parameters.Add("p_municipalityid", entity.MunicipalityId);
        parameters.Add("p_id", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        await connection.ExecuteAsync("sp_user_create", parameters, commandType: CommandType.StoredProcedure);

        return parameters.Get<int>("p_id");
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _context.CreateConnection();
        var rowsAffected = await connection.ExecuteAsync("sp_user_delete", new { p_id = id }, commandType: CommandType.StoredProcedure);
        return true; // En este caso asumimos éxito si no hay excepción, o podríamos verificar rowsAffected si el SP retornara algo.
    }

    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        using var connection = _context.CreateConnection();
        var users = await connection.QueryAsync<User>("SELECT * FROM sp_User_GetAll()", commandType: CommandType.Text);
        return users.ToList();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var connection = _context.CreateConnection();
        var user = await connection.QuerySingleOrDefaultAsync<User>("SELECT * FROM sp_User_GetById(@p_Id)", new { p_Id = id }, commandType: CommandType.Text);
        return user;
    }

    public async Task<bool> UpdateAsync(User entity)
    {
        using var connection = _context.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("p_id", entity.Id);
        parameters.Add("p_name", entity.Name);
        parameters.Add("p_phone", entity.Phone);
        parameters.Add("p_address", entity.Address);
        parameters.Add("p_countryid", entity.CountryId);
        parameters.Add("p_departmentid", entity.DepartmentId);
        parameters.Add("p_municipalityid", entity.MunicipalityId);

        await connection.ExecuteAsync("sp_user_update", parameters, commandType: CommandType.StoredProcedure);
        return true;
    }
}
