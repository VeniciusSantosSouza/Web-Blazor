namespace Tickets.Web.Models.Dto
{
    // Novo nome para o DTO de resposta da API
    public class TicketDetailsDto
    {
        public int Id { get; set; }
        public string Desc { get; set; }
        public DateTime OpenDateTime { get; set; }
        public int PriorityLevel { get; set; }

        // Usuário
        public int UserId { get; set; }
        public string UserName { get; set; }

        // Departamento
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        // Categoria
        public int CategoryId { get; set; }
        public string CategoryDesc { get; set; }

        // Status
        public int StatusId { get; set; }
        public string StatusDesc { get; set; }
    }
}
