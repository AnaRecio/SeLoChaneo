using SeLoChaneo.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using ClienteMvc = SeLoChaneo.Models.Cliente;

namespace SeLoChaneo.Services
{
    public class ClienteService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiUrl = "https://localhost:7126/api/Clientes";

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        public ClienteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ClienteMvc>> ObtenerTodos()
        {
            var response = await _httpClient.GetAsync(apiUrl);
            if (!response.IsSuccessStatusCode)
                return new List<ClienteMvc>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ClienteMvc>>(content, _jsonOptions)!;
        }

        public async Task<ClienteMvc?> ObtenerPorId(string id)
        {
            var response = await _httpClient.GetAsync($"{apiUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClienteMvc>(content, _jsonOptions);
        }

        public async Task Crear(ClienteMvc cliente)
        {
            var json = JsonSerializer.Serialize(cliente, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al crear cliente en API: {response.StatusCode} - {error}");
            }
        }

        public async Task Actualizar(string id, ClienteMvc cliente)
        {
            var json = JsonSerializer.Serialize(cliente, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"{apiUrl}/{id}", content);
        }

        public async Task Eliminar(string id)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{id}");
        }
    }
}


