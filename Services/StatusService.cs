using static System.Net.WebRequestMethods;

using Tickets.Web.Models.Dto;
namespace Tickets.Web.Services
{
    public class StatusService
    {
        private readonly HttpClient _http;

        public StatusService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<StatusTicketDto>> GetStatusAsync()
        {
            var result = await _http.GetFromJsonAsync<List<StatusTicketDto>>("api/statustickets");
            return result ?? new List<StatusTicketDto>();
        }
    }
}