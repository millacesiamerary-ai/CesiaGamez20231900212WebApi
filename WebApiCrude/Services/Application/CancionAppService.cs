using CesiaGamez20231900212.Models;
using CesiaGamez20231900212.Services.Domain;

namespace CesiaGamez20231900212.Services.Application
{
    public class CancionAppService
    {
        private List<Cancion> canciones = new List<Cancion>();
        private CancionDomainService domain;

        public CancionAppService()
        {
            Cancion cancion1 = new Cancion();
            cancion1.Id = 1;
            cancion1.Nombre = "The Eternal Son";
            cancion1.Artista = "Rivers & Robots";
            cancion1.Album = "Remembrance";
            cancion1.FechaLanzamiento = new DateTime(2016, 01, 01);
            canciones.Add(cancion1);

            Cancion cancion2 = new Cancion();
            cancion2.Id = 2;
            cancion2.Nombre = "Fullness of God";
            cancion2.Artista = "Rivers & Robots";
            cancion2.Album = "Remembrance";
            cancion2.FechaLanzamiento = new DateTime(2016, 01, 01);
            canciones.Add(cancion2);

            Cancion cancion3 = new Cancion();
            cancion3.Id = 3;
            cancion3.Nombre = "A la sombra de tus alas";
            cancion3.Artista = "BRIELS";
            cancion3.Album = "Desconocido";
            cancion3.FechaLanzamiento = new DateTime(2020, 01, 01);
            canciones.Add(cancion3);

            Cancion cancion4 = new Cancion();
            cancion4.Id = 4;
            cancion4.Nombre = "ily anyway";
            cancion4.Artista = "Strings & Heart";
            cancion4.Album = "Desconocido";
            cancion4.FechaLanzamiento = new DateTime(2021, 01, 01);
            canciones.Add(cancion4);

            Cancion cancion5 = new Cancion();
            cancion5.Id = 5;
            cancion5.Nombre = "LIKE WATER";
            cancion5.Artista = "Forrest Frank, Limoblaze";
            cancion5.Album = "Desconocido";
            cancion5.FechaLanzamiento = new DateTime(2022, 01, 01);
            canciones.Add(cancion5);

            domain = new CancionDomainService();
        }

        public List<Cancion> ObtenerCanciones() => canciones;

        public Cancion ObtenerCancionPorId(int id)
        {
            return canciones.Where(x => x.Id == id).First();
        }

        public void GuardarCancion(Cancion cancion)
        {
            if (!domain.GuardarCancion(cancion)) return;
            canciones.Add(cancion);
        }

        public void ActualizarCancion(Cancion cancion)
        {
            Cancion? cancionExistente = canciones.Where(x => x.Id == cancion.Id).FirstOrDefault();
            if (cancionExistente == null) return;
            cancionExistente.Nombre = cancion.Nombre;
            cancionExistente.Artista = cancion.Artista;
            cancionExistente.Album = cancion.Album;
            cancionExistente.FechaLanzamiento = cancion.FechaLanzamiento;
        }

        public void EliminarCancion(int id)
        {
            canciones.RemoveAll(x => x.Id == id);
        }
    }
}