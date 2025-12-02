using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public interface ICategoriasService
    {
        Task<CategoriasResponse> CreateAsync(CategoriasRequest request);
        Task<CategoriasResponse> UpdateAsync(int id, CategoriasRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<CategoriasResponse>> GetAllAsync();
        Task<CategoriasResponse> GetByIdAsync(int id);

    }
}
