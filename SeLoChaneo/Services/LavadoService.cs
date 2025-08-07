using LavadoMvc = SeLoChaneo.Models.Lavado;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SeLoChaneo.Services
{
    public class LavadoService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiUrl = "https://localhost:7126/api/Lavados";

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        public LavadoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<LavadoMvc>> ObtenerTodos()
        {
            var response = await _httpClient.GetAsync(apiUrl);
            if (!response.IsSuccessStatusCode) return new List<LavadoMvc>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<LavadoMvc>>(content, _jsonOptions)!;
        }

        public async Task<LavadoMvc?> ObtenerPorId(int id)
        {
            var response = await _httpClient.GetAsync($"{apiUrl}/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<LavadoMvc>(content, _jsonOptions);
        }

        public async Task Crear(LavadoMvc lavado)
        {
            var json = JsonSerializer.Serialize(lavado, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(apiUrl, content);
        }

        public async Task Actualizar(int id, LavadoMvc lavado)
        {
            var json = JsonSerializer.Serialize(lavado, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"{apiUrl}/{id}", content);
        }

        public async Task Eliminar(int id)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{id}");
        }
    }
}

