namespace Domain.Model
{
    public class MedioDePago
    {
        public int Id { get; set; }
        public TipoPago Tipo { get; set; }

        // Relaciones
        public ICollection<Comanda> Comandas { get; set; } = new List<Comanda>();
    }
}