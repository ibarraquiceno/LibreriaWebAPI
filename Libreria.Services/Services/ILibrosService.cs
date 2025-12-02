using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public interface ILibrosService
    {
        Task<LibrosResponse> CreateAsync(LibrosRequest request);
        Task<LibrosResponse> UpdateAsync(int id, LibrosRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<LibrosResponse>> GetAllAsync();
        Task<LibrosResponse> GetByIdAsync(int id);

    }
}
