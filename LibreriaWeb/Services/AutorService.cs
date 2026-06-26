using LibreriaWeb.Interfaces;
using LibreriaWeb.Models;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace LibreriaWeb.Services
{
    public class AutorService : IAutorService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AutorService> _logger;
        private readonly IConfiguration _configuration;

        public AutorService(HttpClient httpClient,
            ILogger<AutorService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<Autor>> GetAllAutoresAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo todos los autores");
                return await _httpClient.GetFromJsonAsync<List<Autor>>("api/Autores") ?? new List<Autor>();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener autores: {error}", ex.Message);
                return new List<Autor>();
            }
        }

        public async Task<Autor?> GetAutorByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo autor con ID: {id}", id);
                return await _httpClient.GetFromJsonAsync<Autor>($"api/Autores/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener autor: {error}", ex.Message);
                return null;
            }
        }

        public async Task<Autor> CreateAutorAsync(Autor autor)
        {
            try
            {
                _logger.LogInformation("Creando autor: {nombre}", autor.Nombre);
                var response = await _httpClient.PostAsJsonAsync("api/Autores", autor);
                return await response.Content.ReadFromJsonAsync<Autor>() ?? autor;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al crear autor: {error}", ex.Message);
                return autor;
            }
        }

        public async Task<bool> DeleteAutorAsync(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando autor con ID: {id}", id);
                var response = await _httpClient.DeleteAsync($"api/Autores/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar autor: {error}", ex.Message);
                return false;
            }
        }
    }
}