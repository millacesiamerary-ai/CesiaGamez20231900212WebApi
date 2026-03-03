using CesiaGamez20231900212.Models;

namespace CesiaGamez20231900212.Services.Domain
{
    public class CancionDomainService
    {
        public CancionDomainService() { }

        public bool GuardarCancion(Cancion cancion)
        {
            if (string.IsNullOrEmpty(cancion.Nombre) ||
                string.IsNullOrEmpty(cancion.Artista))
            {
                return false;
            }
            return true;
        }
    }
}