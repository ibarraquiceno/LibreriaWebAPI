using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public class PrestamosService : IPrestamosService
    {
        public Task<PrestamosResponse> CreateAsync(PrestamosRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<PrestamosResponse>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<PrestamosResponse> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<PrestamosResponse> UpdateAsync(int id, PrestamosRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
