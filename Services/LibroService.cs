using Biblioteca.Core.Interfaces;
using Biblioteca.Core.Models;
using System.Collections.Generic;

namespace Biblioteca.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _repo;

        public LibroService(ILibroRepository repo)
        {
            _repo = repo;
        }

        public void AgregarLibro(Libro libro)
        {
            // Validaciones básicas
            if (libro == null)
            {
                System.Console.WriteLine("Error: libro nulo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(libro.Titulo) || string.IsNullOrWhiteSpace(libro.Autor))
            {
                System.Console.WriteLine("Error: título y autor son obligatorios.\n");
                return;
            }

            // Evitar duplicados por título+autor
            var existente = _repo.GetByTitulo(libro.Titulo);
            if (existente != null && existente.Autor != null && existente.Autor.Equals(libro.Autor, System.StringComparison.OrdinalIgnoreCase))
            {
                System.Console.WriteLine("Error: ya existe un libro con ese título y autor.\n");
                return;
            }

            _repo.Add(libro);
            System.Console.WriteLine("Material registrado\n");
        }

        public List<Libro> ObtenerLibros() => _repo.GetAll();

        public Libro BuscarPorTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo)) return null;
            return _repo.GetByTitulo(titulo);
        }
    }
}