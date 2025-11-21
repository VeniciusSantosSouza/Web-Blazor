using Tickets.Web.Models.Dto;
using System.Net.Http.Json;

namespace Tickets.Web.Services
{
    public class ProfileService
    {
        private readonly HttpClient _http;

        public ProfileService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ProfileDto>> GetProfilesAsync()
        {
            return await _http.GetFromJsonAsync<List<ProfileDto>>("api/userprofiles");
        }
    }
}
