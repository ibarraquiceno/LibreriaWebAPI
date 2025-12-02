using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public interface IEstudiantesService
    {
        Task<EstudiantesResponse> CreateAsync(EstudiantesRequest request);
        Task<EstudiantesResponse> UpdateAsync(int id, EstudiantesRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<EstudiantesResponse>> GetAllAsync();
        Task<EstudiantesResponse> GetByIdAsync(int id);
    }
}
