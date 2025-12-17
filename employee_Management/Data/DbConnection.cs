using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace employee_Management.Data
{
    public class DbConnection
    {
        private readonly IConfiguration _configuration;

        public DbConnection(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection GetConnection()
        {
            // Use connection string from appsettings.json
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
    }
}
