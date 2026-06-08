using System.ComponentModel.DataAnnotations;

namespace WebApplication_josue_Tarea4.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }

        // Relacion con Cliente
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
