namespace WebApplication_josue_Tarea4.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public bool Disponible { get; set; }

        // Relacion con Categoria
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
    }
}
