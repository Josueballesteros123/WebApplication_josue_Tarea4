namespace WebApplication_josue_Tarea4.Models
{
    public class DetallePedido
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }

        // Relacion con Pedido
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }

        // Relacion con Producto
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }
    }
}
