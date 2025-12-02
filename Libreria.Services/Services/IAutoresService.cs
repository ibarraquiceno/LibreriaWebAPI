using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public interface IAutoresService
    {
        Task<AutoresResponse> CreateAsync(AutoresRequest request);
        Task<AutoresResponse> UpdateAsync(int id, AutoresRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<AutoresResponse>> GetAllAsync();
        Task<AutoresResponse> GetByIdAsync(int id);
    }
}
