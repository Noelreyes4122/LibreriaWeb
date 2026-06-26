using LibreriaWeb.Interfaces;
using LibreriaWeb.Models;
using System.Net.Http.Json;

namespace LibreriaWeb.Services
{
    public class LibroService : ILibroService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<LibroService> _logger;
        private readonly IConfiguration _configuration;

        public LibroService(HttpClient httpClient,
            ILogger<LibroService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<Libro>> GetAllLibrosAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo todos los libros");
                return await _httpClient.GetFromJsonAsync<List<Libro>>("api/Libros") ?? new List<Libro>();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener libros: {error}", ex.Message);
                return new List<Libro>();
            }
        }

        public async Task<Libro?> GetLibroByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo libro con ID: {id}", id);
                return await _httpClient.GetFromJsonAsync<Libro>($"api/Libros/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener libro: {error}", ex.Message);
                return null;
            }
        }

        public async Task<Libro> CreateLibroAsync(Libro libro)
        {
            try
            {
                _logger.LogInformation("Creando libro: {titulo}", libro.Titulo);
                var response = await _httpClient.PostAsJsonAsync("api/Libros", libro);
                return await response.Content.ReadFromJsonAsync<Libro>() ?? libro;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al crear libro: {error}", ex.Message);
                return libro;
            }
        }

        public async Task<bool> DeleteLibroAsync(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando libro con ID: {id}", id);
                var response = await _httpClient.DeleteAsync($"api/Libros/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar libro: {error}", ex.Message);
                return false;
            }
        }
    }
}