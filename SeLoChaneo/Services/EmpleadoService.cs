using EmpleadoMvc = SeLoChaneo.Models.Empleado;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SeLoChaneo.Services
{
    public class EmpleadoService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiUrl = "https://localhost:7126/api/Empleados";

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        public EmpleadoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<EmpleadoMvc>> ObtenerTodos()
        {
            var response = await _httpClient.GetAsync(apiUrl);
            if (!response.IsSuccessStatusCode)
                return new List<EmpleadoMvc>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<EmpleadoMvc>>(content, _jsonOptions)!;
        }

        public async Task<EmpleadoMvc?> ObtenerPorCedula(string cedula)
        {
            var response = await _httpClient.GetAsync($"{apiUrl}/{cedula}");
            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<EmpleadoMvc>(content, _jsonOptions);
        }

        public async Task Crear(EmpleadoMvc empleado)
        {
            var json = JsonSerializer.Serialize(empleado, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(apiUrl, content);
        }

        public async Task Actualizar(string cedula, EmpleadoMvc empleado)
        {
            var json = JsonSerializer.Serialize(empleado, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"{apiUrl}/{cedula}", content);
        }

        public async Task Eliminar(string cedula)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{cedula}");
        }
    }
}




