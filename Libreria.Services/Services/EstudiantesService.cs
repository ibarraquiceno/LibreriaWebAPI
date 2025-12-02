using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public class EstudiantesService : IEstudiantesService
    {
        public Task<EstudiantesResponse> CreateAsync(EstudiantesRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<EstudiantesResponse>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<EstudiantesResponse> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EstudiantesResponse> UpdateAsync(int id, EstudiantesRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
