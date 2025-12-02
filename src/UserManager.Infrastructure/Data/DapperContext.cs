using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace UserManager.Infrastructure.Data;

/// <summary>
/// Contexto para la conexión a la base de datos usando Dapper.
/// </summary>
public class DapperContext
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public DapperContext(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException("La cadena de conexión 'DefaultConnection' no se encuentra.");
    }

    /// <summary>
    /// Crea una nueva conexión a la base de datos.
    /// </summary>
    /// <returns>Una conexión IDbConnection abierta.</returns>
    public IDbConnection CreateConnection()
        => new NpgsqlConnection(_connectionString);
}
