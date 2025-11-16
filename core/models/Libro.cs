namespace Biblioteca.Core.Models
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }

        public Libro() { } // constructor vacío para deserialización desde archivo

        public Libro(string titulo, string autor)
        {
            Titulo = titulo;
            Autor = autor;
        }
    }
}