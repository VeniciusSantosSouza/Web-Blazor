using System.ComponentModel.DataAnnotations;

namespace Tickets.Web.Models.Dto
{
    public class TicketSolutionDto
    {
        public int Id { get; set; } // PK
        public int UserId { get; set; }  // FK USER
        public int DepartamentId { get; set; } // FK DEPARTAMENT
        public int CategoryId { get; set; } // FK CATEGORIE
        public int StatusTicketId { get; set; } // FK STATUS
        public int PriorityLevel { get; set; }
        public string Desc { get; set; }
        public DateTime OpenDateTime { get; set; }

        // 🔹 Campos necessários para solução
        [Required]
        [StringLength(500, MinimumLength = 10)]
        public string SolutionDesc { get; set; }

        public DateTime? CloseDateTime { get; set; }
    }
}
