namespace core
{
    public class Actor
    {
        public string Nombre { get; set; }
        public string Pais { get; set; }
        public string Genero { get; set; }
        public int Edad { get; set; }

        public Actor()
        {
            Nombre = string.Empty;
            Pais = string.Empty;
            Genero = string.Empty;
        }
    }
}