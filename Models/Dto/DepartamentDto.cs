using System.ComponentModel.DataAnnotations;

namespace Tickets.Web.Models.Dto
{
    public class DepartamentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool AccepTicket { get; set; }
    }
}
