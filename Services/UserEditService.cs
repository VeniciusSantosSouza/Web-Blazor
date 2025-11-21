using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Tickets.Web.Models.Dto;

namespace Tickets.Web.Services
{
    public class UserEditService
    {
        private readonly HttpClient _httpClient;

        public UserEditService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obter usuário por Id
        public async Task<UserPostDto> GetUserByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<UserPostDto>($"api/users/{id}");
            }
            catch
            {
                return null;
            }
        }

        // Atualizar usuário
        public async Task<(bool Success, string Message)> UpdateUserAsync(int id, UserPostDto user)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/users/{id}", user);

            if (response.IsSuccessStatusCode)
            {
                return (true, "Usuário atualizado com sucesso!");
            }
            else
            {
                var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                return (false, error?["Message"] ?? "Erro ao atualizar usuário.");
            }
        }
    }
}
