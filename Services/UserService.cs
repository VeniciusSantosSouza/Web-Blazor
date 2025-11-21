using System.Net;
using System.Net.Http.Json;
using Tickets.Web.Models;
using static Tickets.Web.Models.ApiModels;

namespace Tickets.Web.Services
{
        // Interface para injeção de dependência
        public interface IUserService
        {
            Task<LoginResponse> Login(string email, string password);
        }

        public class UserService : IUserService
        {
            private readonly HttpClient _httpClient;
            private const string LoginRoute = "http://localhost:5276/api/users/login"; 

            public UserService(HttpClient httpClient)
            {
                _httpClient = httpClient;
            }

            public async Task<LoginResponse> Login(string email, string password)
            {
                // 1. Cria o objeto de requisição usando o record
                var loginRequest = new LoginRequest(email, password);

                try
                {
                    // 2. Envia a requisição POST com o corpo em JSON
                    var response = await _httpClient.PostAsJsonAsync(LoginRoute, loginRequest);

                    // 3. Verifica o código de status para sucesso (2xx)
                    if (response.IsSuccessStatusCode)
                    {
                        // Deserializa a resposta de sucesso para o record LoginResponse
                        return await response.Content.ReadFromJsonAsync<LoginResponse>()
                               ?? new LoginResponse(false, "Resposta da API vazia ou inválida.");
                    }
                    else
                    {
                        // 4. Lida com códigos de status de erro (ex: 401 Unauthorized, 400 Bad Request)
                        var errorContent = await response.Content.ReadAsStringAsync();

                        return new LoginResponse(
                            Success: false,
                            Message: $"Falha no login: {response.StatusCode}. Detalhes: {errorContent}"
                        );
                    }
                }
                catch (HttpRequestException ex)
                {
                    // Erros de rede, DNS, ou outros erros HTTP subjacentes
                    return new LoginResponse(
                        Success: false,
                        Message: $"Erro de comunicação com a API: {ex.Message}"
                    );
                }
            }
        }
    }

