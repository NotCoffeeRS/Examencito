namespace core
{
    public class Pelicula
    {
        public string Nombre { get; set; }
        public int AnoEstreno { get; set; }
        public string Tipo { get; set; }
        public string Sinopsis { get; set; }
        public List<string> Actores { get; set; }
        public double Calificacion { get; set; }

        public Pelicula()
        {
            Nombre = string.Empty;
            Tipo = string.Empty;
            Sinopsis = string.Empty;
            Actores = new List<string>();
        }
    }
}
