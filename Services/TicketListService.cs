using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Tickets.Web.Models.Dto;
using static System.Net.WebRequestMethods;

namespace Tickets.Web.Services
{
    public class TicketListService
    {
        private readonly HttpClient _httpClient;

        public TicketListService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // 🔹 Obter todos os tickets
        public async Task<List<TicketListDto>> GetAllTicketsAsync()
        {
            try
            {
                var tickets = await _httpClient.GetFromJsonAsync<List<TicketListDto>>("api/tickets");
                return tickets ?? new List<TicketListDto>();
            }
            catch
            {
                return new List<TicketListDto>();
            }
        }

        // 🔹 Obter ticket por ID
        public async Task<TicketListDto> GetTicketByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<TicketListDto>($"api/tickets/{id}");
            }
            catch
            {
                return null;
            }
        }

        // 🔹 Deletar ticket
        public async Task<bool> DeleteTicketAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/tickets/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTicketSolutionAsync(TicketSolutionDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync("api/tickets/solution", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
