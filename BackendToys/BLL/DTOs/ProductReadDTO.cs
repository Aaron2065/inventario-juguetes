using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    // DTO que sirve para leer los datos de un producto
    public class ProductReadDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        public int? RestriccionEdad { get; set; }

        public string Compania { get; set; } = null!;

        public decimal Precio { get; set; }

        public string? Imagen { get; set; }
    }
}
