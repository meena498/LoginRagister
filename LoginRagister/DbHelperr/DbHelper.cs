using Npgsql;
namespace LoginRagister.DbHelperr;
public class DbHelper
{
    private readonly string _connString;

    public DbHelper(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection");
    }

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(_connString);
    }
}