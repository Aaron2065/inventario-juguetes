using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendToys.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        // Inyeccion del servicio de productos
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        // Metodo para obtener todos los productos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        // Metodo para obtener un producto por nombre
        [HttpGet("por-nombre/{productId}")]
        public async Task<IActionResult> GetByTienda(int productId)
        {
            var products = await _productService.GetByNameAsync(productId);
            return Ok(products);
        }

        // Metodo para agregar un producto
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductCreateDTO dto)
        {
            if (dto.ImagenArchivo != null)
            {
                using var ms = new MemoryStream();
                await dto.ImagenArchivo.CopyToAsync(ms);
                var bytes = ms.ToArray();
                dto.Imagen = Convert.ToBase64String(bytes);
            }

            await _productService.AddAsync(dto);
            return Ok(new { message = "Producto creado exitosamente" });
        }

        // Metodo para actualizar un producto
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] ProductCreateDTO dto)
        {
            if (dto.ImagenArchivo != null)
            {
                using var ms = new MemoryStream();
                await dto.ImagenArchivo.CopyToAsync(ms);
                var bytes = ms.ToArray();
                dto.Imagen = Convert.ToBase64String(bytes);
            }

            await _productService.UpdateAsync(id, dto);
            return Ok(new { message = "Producto actualizado correctamente" });
        }

        // Metodo para eliminar un producto
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            return Ok();
        }
    }
}
