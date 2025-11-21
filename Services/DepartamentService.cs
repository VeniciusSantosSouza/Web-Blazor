using System.Net.Http.Json;
using Tickets.Web.Models.Dto;

namespace Tickets.Web.Services
{
    public class DepartamentService
    {
        private readonly HttpClient _http;

        public DepartamentService(HttpClient http)
        {
            _http = http;
        }

        // 🚀 ESTE É O MÉTODO QUE FALTAVA!
        public async Task<List<DepartamentDto>> GetDepartamentsAsync()
        {
            var result = await _http.GetFromJsonAsync<List<DepartamentDto>>("api/departaments");

            return result ?? new List<DepartamentDto>();
        }
    }
}
