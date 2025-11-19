using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BLL.DTOs
{
    // DTO que sirve para crear y modificar un producto
    public class ProductCreateDTO
    {
        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = null!;

        [MaxLength(100)]
        public string? Descripcion { get; set; }

        [Range(0, 100)]
        public int? RestriccionEdad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Compania { get; set; } = null!;

        [Range(1.0, 1000.0)]
        [DataType(DataType.Currency)]
        public decimal Precio { get; set; }

        [Required]
        public IFormFile? ImagenArchivo { get; set; }

        public string? Imagen { get; set; }
    }
}
