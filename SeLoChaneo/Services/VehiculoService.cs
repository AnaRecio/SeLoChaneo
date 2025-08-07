using VehiculoMvc = SeLoChaneo.Models.Vehiculo;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SeLoChaneo.Services
{
    public class VehiculoService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiUrl = "https://localhost:7126/api/vehiculos";

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        public VehiculoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<VehiculoMvc>> ObtenerTodos()
        {
            var response = await _httpClient.GetAsync(apiUrl);
            if (!response.IsSuccessStatusCode) return new List<VehiculoMvc>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<VehiculoMvc>>(content, _jsonOptions)!;
        }

        public async Task<VehiculoMvc?> ObtenerPorPlaca(string placa)
        {
            var response = await _httpClient.GetAsync($"{apiUrl}/{placa}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<VehiculoMvc>(content, _jsonOptions);
        }

        public async Task Crear(VehiculoMvc vehiculo)
        {
            var json = JsonSerializer.Serialize(vehiculo, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al crear vehículo: {response.StatusCode} - {error}");
            }
        }

        public async Task Actualizar(string placa, VehiculoMvc vehiculo)
        {
            var json = JsonSerializer.Serialize(vehiculo, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"{apiUrl}/{placa}", content);
        }

        public async Task Eliminar(string placa)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{placa}");
        }
    }
}




