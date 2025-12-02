using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public interface IPrestamosService
    {
        Task<PrestamosResponse> CreateAsync(PrestamosRequest request);
        Task<PrestamosResponse> UpdateAsync(int id, PrestamosRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<PrestamosResponse>> GetAllAsync();
        Task<PrestamosResponse> GetByIdAsync(int id);
    }
}
