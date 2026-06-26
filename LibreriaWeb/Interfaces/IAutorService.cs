using LibreriaWeb.Models;

namespace LibreriaWeb.Interfaces
{
    public interface IAutorService
    {
        Task<List<Autor>> GetAllAutoresAsync();
        Task<Autor?> GetAutorByIdAsync(int id);
        Task<Autor> CreateAutorAsync(Autor autor);
        Task<bool> DeleteAutorAsync(int id);
    }
}