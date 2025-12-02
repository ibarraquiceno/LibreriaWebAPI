using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public class Categorias : ICategoriasService
    {
        public Task<CategoriasResponse> CreateAsync(CategoriasRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<CategoriasResponse>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<CategoriasResponse> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<CategoriasResponse> UpdateAsync(int id, CategoriasRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
