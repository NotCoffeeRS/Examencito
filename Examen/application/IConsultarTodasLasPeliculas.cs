using core;
using System.Collections.Generic;

namespace application
{
    public interface IConsultarTodasLasPeliculas
    {
        IEnumerable<Pelicula> ConsultarTodasLasPeliculas();
    }
}
