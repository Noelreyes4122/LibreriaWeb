namespace LibreriaWeb.Interfaces
{
    public interface IAIService
    {
        Task<string> GetRecomendacionAsync(string humor);
        Task<string> GetDescripcionLibroAsync(string titulo, string autor);
    }
}