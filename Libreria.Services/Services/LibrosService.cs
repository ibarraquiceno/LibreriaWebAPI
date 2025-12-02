using Libreria.Services.Dtos.Request;

namespace Libreria.Services.Services
{
    public class LibrosService : ILibrosService
    {
        Task<LibrosResponse> ILibrosService.CreateAsync(LibrosRequest request)
        {
            throw new NotImplementedException();
        }

        Task<bool> ILibrosService.DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<List<LibrosResponse>> ILibrosService.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        Task<LibrosResponse> ILibrosService.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<LibrosResponse> ILibrosService.UpdateAsync(int id, LibrosRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
