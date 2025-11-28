using Npgsql;

namespace Acelab.Api.Data
{
    public class PgConnectionFactory
    {
        private readonly string _connectionString;
        public PgConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }
        public NpgsqlConnection Create() => new NpgsqlConnection(_connectionString);
    }
}
