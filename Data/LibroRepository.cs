using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Biblioteca.Core.Models;
using Biblioteca.Core.Interfaces;

namespace Biblioteca.Data
{
    public class LibroRepository : ILibroRepository
    {
        private readonly string _filePath = "libros.txt";
        private readonly List<Libro> _libros = new();

        public LibroRepository()
        {
            if (File.Exists(_filePath))
            {
                foreach (var line in File.ReadAllLines(_filePath))
                {
                    var parts = line.Split('|');
                    if (parts.Length == 2)
                        _libros.Add(new Libro(parts[0], parts[1]));
                }
            }
        }

        public void Add(Libro libro)
        {
            _libros.Add(libro);
            File.WriteAllLines(_filePath, _libros.Select(l => $"{l.Titulo}|{l.Autor}"));
        }

        public List<Libro> GetAll() => _libros;

        public Libro GetByTitulo(string titulo) =>
            _libros.FirstOrDefault(l => l.Titulo != null && l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));
    }
}