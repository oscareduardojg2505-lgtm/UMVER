using System.Data;
using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Models;
using MySqlConnector;

namespace LoginMvcMariaDb.Services
{
    public class AuthService : IAuthService
    {
        private readonly MariaDbConnectionFactory _connectionFactory;

        public AuthService(MariaDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<LoginResultado> ValidarLoginAsync(string usuarioEmail, string password)
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new MySqlCommand("admin_3.SP_VALIDAR_LOGIN", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("P_USUARIO_EMAIL", usuarioEmail);
            command.Parameters.AddWithValue("P_PASSWORD", password);

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new LoginResultado
                {
                    Exito = Convert.ToInt32(reader["EXITO"]) == 1,
                    Mensaje = reader["MENSAJE"]?.ToString() ?? string.Empty,
                    IdUsuario = reader["ID_USUARIO"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["ID_USUARIO"]),
                    Usuario = reader["USUARIO"] == DBNull.Value
                        ? null
                        : reader["USUARIO"].ToString(),
                    Email = reader["EMAIL"] == DBNull.Value
                        ? null
                        : reader["EMAIL"].ToString(),
                    Nombre = reader["NOMBRE"] == DBNull.Value
                        ? null
                        : reader["NOMBRE"].ToString()
                };
            }

            return new LoginResultado
            {
                Exito = false,
                Mensaje = "No se obtuvo respuesta del procedimiento de login."
            };
        }
    }
}
