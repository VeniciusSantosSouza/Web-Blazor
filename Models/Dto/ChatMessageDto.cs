using System;

namespace Tickets.Web.Models.Dto
{
    public class ChatMessageDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string SenderName { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsTechnician { get; set; } // true se for técnico, false se for usuário
    }

    public class NewChatMessageDto
    {
        public string Content { get; set; }
        public int TicketId { get; set; }
        // O backend deve inferir o SenderName e IsTechnician com base no usuário logado
    }
}
