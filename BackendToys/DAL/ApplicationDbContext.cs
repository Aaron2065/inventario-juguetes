using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 3,
                    Nombre = "Producto Demo 1",
                    Descripcion = "Descripción de ejemplo",
                    Compania = "DemoCorp",
                    Precio = 100,
                    RestriccionEdad = 18,
                    Imagen = null
                },
                new Product
                {
                    Id = 4,
                    Nombre = "Producto Demo 2",
                    Descripcion = "Otro producto de prueba",
                    Compania = "TestCorp",
                    Precio = 250,
                    RestriccionEdad = null,
                    Imagen = null
                }
            );
        }
    }
}
