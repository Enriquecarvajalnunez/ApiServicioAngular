namespace ApiServiciosAngular.Models
{
    public class Servicios
    {
        public int id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string ImagenBase64 { get; set; }
    }
}
