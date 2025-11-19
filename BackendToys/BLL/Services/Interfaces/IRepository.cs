using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    // Interfaz generica para que otras interfaces hereden de ella sus metodos principales
    public interface IRepository<TCreateDTO, TReadDTO, TUpdateDTO>
        where TCreateDTO : class
        where TReadDTO : class, new()
        where TUpdateDTO : class
    {
        Task<IEnumerable<TReadDTO>> GetAllAsync();
        Task AddAsync(TCreateDTO dto);
        Task UpdateAsync(int id, TUpdateDTO dto);
        Task DeleteAsync(int id);
    }
}
