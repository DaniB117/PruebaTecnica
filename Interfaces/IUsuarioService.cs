using PruebaTecnica.DTOs;
using PruebaTecnica.Entities;

namespace PruebaTecnica.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario> CreateAsync(UsuarioDto dto);
        Task<Usuario?> UpdateAsync(int id, UsuarioDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
