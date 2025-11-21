using System.Text.Json;
using Tickets.Web.Models.Dto;
using System.Net.Http.Json;

namespace Tickets.Web.Services
{
    public class UserCreateService
    {
        private readonly HttpClient _httpClient;

        public UserCreateService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(bool Success, string Message)> CreateUserAsync(UserPostDto dto)
        {
            try
            {
                // Faz o POST para o endpoint da API
                var response = await _httpClient.PostAsJsonAsync("api/users", dto);

                // Lê o corpo da resposta
                var responseText = await response.Content.ReadAsStringAsync();

                // Tenta interpretar a mensagem vinda da API
                string message;
                try
                {
                    var json = JsonDocument.Parse(responseText);
                    message = json.RootElement.TryGetProperty("Message", out var msg)
                        ? msg.GetString() ?? responseText
                        : responseText;
                }
                catch
                {
                    message = responseText;
                }

                // Retorna sucesso ou erro de acordo com o status HTTP
                if (response.IsSuccessStatusCode)
                    return (true, message);

                return (false, message);
            }
            catch (Exception ex)
            {
                return (false, $"Erro ao conectar com a API: {ex.Message}");
            }
        }
    }
}
