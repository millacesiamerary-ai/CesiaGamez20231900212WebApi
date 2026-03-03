namespace CesiaGamez20231900212.Models
{
    public class Cancion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Artista { get; set; }
        public string Album { get; set; }
        public DateTime FechaLanzamiento { get; set; }
    }
}