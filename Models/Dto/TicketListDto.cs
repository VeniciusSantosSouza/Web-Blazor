namespace Tickets.Web.Models.Dto
{
    public class TicketListDto
    {
        public int Id { get; set; }
        public string Desc { get; set; }
        public DateTime OpenDateTime { get; set; }
        public int PriorityLevel { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; }

        public int DeptId { get; set; }
        public string DeptName { get; set; }

        public int CategoryId { get; set; }
        public string CategoryDesc { get; set; }

        public int StatusId { get; set; }
        public string StatusDesc { get; set; }

        public int TransactionsCount { get; set; }

        // Aliases
        public string DepartamentName => DeptName;
        public string CategoryName => CategoryDesc;
        public string Status => StatusDesc;
    }
}