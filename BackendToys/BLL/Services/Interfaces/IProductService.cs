using BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    // Interfaz de producto que a su vez tiene un metodo propio
    public interface IProductService : IRepository<ProductCreateDTO, ProductReadDTO, ProductCreateDTO>
    {
        Task<IEnumerable<ProductReadDTO>> GetByNameAsync(int productId);
    }
}
