using Microsoft.EntityFrameworkCore;

namespace WebApplication_josue_Tarea4.Models
{
    public class RestauranteContext : DbContext
    {
        public RestauranteContext(DbContextOptions<RestauranteContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Datos de ejemplo - Categorias
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Bebidas", Descripcion = "Refrescos, jugos y bebidas calientes", Activa = true, FechaCreacion = new DateTime(2026, 1, 15) },
                new Categoria { Id = 2, Nombre = "Platos Fuertes", Descripcion = "Carnes, pastas y platos principales", Activa = true, FechaCreacion = new DateTime(2026, 1, 15) },
                new Categoria { Id = 3, Nombre = "Postres", Descripcion = "Dulces, helados y pasteles", Activa = true, FechaCreacion = new DateTime(2026, 2, 10) },
                new Categoria { Id = 4, Nombre = "Entradas", Descripcion = "Sopas, ensaladas y aperitivos", Activa = true, FechaCreacion = new DateTime(2026, 3, 5) }
            );

            // Datos de ejemplo - Productos
            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Coca Cola", Precio = 1.50m, Disponible = true, CategoriaId = 1 },
                new Producto { Id = 2, Nombre = "Jugo de Naranja", Precio = 2.00m, Disponible = true, CategoriaId = 1 },
                new Producto { Id = 3, Nombre = "Hamburguesa Clasica", Precio = 8.50m, Disponible = true, CategoriaId = 2 },
                new Producto { Id = 4, Nombre = "Pasta Alfredo", Precio = 7.00m, Disponible = true, CategoriaId = 2 },
                new Producto { Id = 5, Nombre = "Lomo Saltado", Precio = 12.00m, Disponible = true, CategoriaId = 2 },
                new Producto { Id = 6, Nombre = "Flan de Vainilla", Precio = 3.50m, Disponible = true, CategoriaId = 3 },
                new Producto { Id = 7, Nombre = "Brownie con Helado", Precio = 4.50m, Disponible = true, CategoriaId = 3 },
                new Producto { Id = 8, Nombre = "Sopa del Dia", Precio = 3.00m, Disponible = true, CategoriaId = 4 }
            );

            // Datos de ejemplo - Clientes
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, NombreCompleto = "Josue Martinez", Telefono = "0991234567", Email = "josue@email.com", Direccion = "Av. Principal 123" },
                new Cliente { Id = 2, NombreCompleto = "Maria Lopez", Telefono = "0987654321", Email = "maria@email.com", Direccion = "Calle Secundaria 456" },
                new Cliente { Id = 3, NombreCompleto = "Carlos Perez", Telefono = "0976543210", Email = "carlos@email.com", Direccion = "Av. Central 789" }
            );

            // Datos de ejemplo - Pedidos
            modelBuilder.Entity<Pedido>().HasData(
                new Pedido { Id = 1, Fecha = new DateTime(2026, 6, 1), Total = 20.00m, Estado = "Entregado", ClienteId = 1 },
                new Pedido { Id = 2, Fecha = new DateTime(2026, 6, 3), Total = 15.50m, Estado = "Pendiente", ClienteId = 2 },
                new Pedido { Id = 3, Fecha = new DateTime(2026, 6, 5), Total = 25.00m, Estado = "En Preparacion", ClienteId = 3 }
            );

            // Datos de ejemplo - DetallePedidos
            modelBuilder.Entity<DetallePedido>().HasData(
                new DetallePedido { Id = 1, Cantidad = 2, Subtotal = 17.00m, PedidoId = 1, ProductoId = 3 },
                new DetallePedido { Id = 2, Cantidad = 2, Subtotal = 3.00m, PedidoId = 1, ProductoId = 1 },
                new DetallePedido { Id = 3, Cantidad = 1, Subtotal = 7.00m, PedidoId = 2, ProductoId = 4 },
                new DetallePedido { Id = 4, Cantidad = 1, Subtotal = 8.50m, PedidoId = 2, ProductoId = 3 },
                new DetallePedido { Id = 5, Cantidad = 1, Subtotal = 12.00m, PedidoId = 3, ProductoId = 5 },
                new DetallePedido { Id = 6, Cantidad = 2, Subtotal = 9.00m, PedidoId = 3, ProductoId = 7 },
                new DetallePedido { Id = 7, Cantidad = 1, Subtotal = 4.00m, PedidoId = 3, ProductoId = 2 }
            );
        }
    }
}
