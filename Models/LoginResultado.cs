namespace LoginMvcMariaDb.Models
{
    public class LoginResultado
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdUsuario { get; set; }
        public string? Usuario { get; set; }
        public string? Email { get; set; }
        public string? Nombre { get; set; }
    }
}
