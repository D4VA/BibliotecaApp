using System.Collections.Generic;
using Biblioteca.Core.Models;

namespace Biblioteca.Core.Interfaces
{
    public interface ILibroRepository
    {
        void Add(Libro libro);
        List<Libro> GetAll();
        Libro GetByTitulo(string titulo);
    }
}