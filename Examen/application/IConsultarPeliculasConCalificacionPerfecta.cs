using core;
using System.Collections.Generic;

namespace application
{
    public interface IConsultarPeliculasConCalificacionPerfecta
    {
        IEnumerable<Pelicula> ConsultarPeliculasConCalificacionPerfecta();
    }
}
