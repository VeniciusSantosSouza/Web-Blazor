namespace Tickets.Web.Models.Dto
{
    public class UserPostDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool Blocked { get; set; }
        public int? Departament { get; set; }
        public int? StatusUser { get; set; }
        public int? Profile { get; set; }
    }
}
