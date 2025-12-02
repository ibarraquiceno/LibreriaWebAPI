using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public class AutoresServices : IAutoresService
    {
        public Task<AutoresResponse> CreateAsync(AutoresRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<AutoresResponse>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<AutoresResponse> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<AutoresResponse> UpdateAsync(int id, AutoresRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
