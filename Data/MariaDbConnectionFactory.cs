using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace LoginMvcMariaDb.Data
{
    public class MariaDbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public MariaDbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public MySqlConnection CreateConnection()
        {
            var connectionString = _configuration.GetConnectionString("MariaDbConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("No existe la cadena de conexión MariaDbConnection.");
            }

            return new MySqlConnection(connectionString);
        }
    }
}
