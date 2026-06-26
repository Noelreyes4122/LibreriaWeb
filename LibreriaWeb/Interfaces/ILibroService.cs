using LibreriaWeb.Models;

namespace LibreriaWeb.Interfaces
{
    public interface ILibroService
    {
        Task<List<Libro>> GetAllLibrosAsync();
        Task<Libro?> GetLibroByIdAsync(int id);
        Task<Libro> CreateLibroAsync(Libro libro);
        Task<bool> DeleteLibroAsync(int id);
    }
}