using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Implementations
{
    public class ProductService : IProductService
    {

        private readonly ApplicationDbContext _context;

        // Inyección de dependencias
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logica de negocio para obtener todos los productos
        public async Task<IEnumerable<ProductReadDTO>> GetAllAsync()
        {
            return await _context.Products
                .Select(p => new ProductReadDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    RestriccionEdad = p.RestriccionEdad,
                    Compania = p.Compania,
                    Precio = p.Precio,
                    Imagen = p.Imagen
                })
                .ToListAsync();
        }

        // Logica de negocio para obtener un producto por su nombre
        public Task<IEnumerable<ProductReadDTO>> GetByNameAsync(int productId)
        {
            throw new NotImplementedException();
        }

        // Logica de negocio paara agregar un producto
        public async Task AddAsync(ProductCreateDTO dto)
        {
            var producto = new Product
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                RestriccionEdad = dto.RestriccionEdad,
                Compania = dto.Compania,
                Precio = dto.Precio,
                Imagen = dto.Imagen ?? string.Empty
            };

            await _context.Products.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        // Logica de negocio para actualizar un producto
        public async Task UpdateAsync(int id, ProductCreateDTO dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                throw new Exception("Producto no encontrado");
            }

            product.Nombre = dto.Nombre;
            product.Descripcion = dto.Descripcion;
            product.RestriccionEdad = dto.RestriccionEdad;
            product.Compania = dto.Compania;
            product.Precio = dto.Precio;
            product.Imagen = dto.Imagen;

            await _context.SaveChangesAsync();
        }

        // Logica de negocio para eliminar un producto
        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}
