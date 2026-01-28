namespace ApiVehiculo.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        public required string Placa { get; set; }

        public required string Provincia { get; set; }
    }
}