namespace Tickets.Web.Models
{
    public class ApiModels
    {
        public record LoginRequest(string Email, string Password);
        public record LoginResponse(
        bool Success,
        string Message
    );
    }
}

