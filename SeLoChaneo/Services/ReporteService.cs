using ReporteMvc = SeLoChaneo.Models.Reporte;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SeLoChaneo.Services
{
    public class ReporteService : IReporteService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiUrl = "https://localhost:7126/api/Reportes";

        public ReporteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ReporteMvc>> ObtenerTodos()
        {
            var response = await _httpClient.GetAsync(apiUrl);
            if (!response.IsSuccessStatusCode)
                return new List<ReporteMvc>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ReporteMvc>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }

        public async Task<ReporteMvc> ObtenerPorId(int id)
        {
            var response = await _httpClient.GetAsync($"{apiUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return null!;

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ReporteMvc>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }

        public async Task Crear(ReporteMvc reporte)
        {
            var json = JsonSerializer.Serialize(reporte);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(apiUrl, content);
        }

        public async Task Eliminar(int id)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{id}");
        }
    }
}

