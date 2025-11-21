
namespace Tickets.Web.Models.Dto
{
    public class UserListDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool Blocked { get; set; }
        public string? Departament { get; set; }
        public string? StatusUser { get; set; }
        public string? Profile { get; set; }
    }
}
