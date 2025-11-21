using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Tickets.Web.Models.Dto;

namespace Tickets.Web.Services
{
    public class UserListService
    {
        private readonly HttpClient _httpClient;

        public UserListService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obter todos os usuários
        public async Task<List<UserListDto>> GetAllUsersAsync()
        {
            try
            {
                var users = await _httpClient.GetFromJsonAsync<List<UserListDto>>("api/users");
                return users ?? new List<UserListDto>();
            }
            catch
            {
                return new List<UserListDto>();
            }
        }

        // Obter usuário por ID
        public async Task<UserListDto> GetUserByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<UserListDto>($"api/users/{id}");
            }
            catch
            {
                return null;
            }
        }

        // Deletar usuário
        public async Task<bool> DeleteUserAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/users/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
