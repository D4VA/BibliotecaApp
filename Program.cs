using System;
using Biblioteca.Core.Models;
using Biblioteca.Services;
using Biblioteca.Data;

class Program
{
    static void Main()
    {
        var repo = new LibroRepository();
        var service = new LibroService(repo);

        int opcion;
        do
        {
            Console.WriteLine("===== MENU BIBLIOTECA =====");
            Console.WriteLine("1. Agregar libro");
            Console.WriteLine("2. Listar libros");
            Console.WriteLine("3. Buscar libro por título");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Comando no reconocido. Use solo números.\n");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();

                    Console.Write("Autor: ");
                    string autor = Console.ReadLine();

                    service.AgregarLibro(new Libro(titulo, autor));
                    Console.WriteLine("Libro agregado con éxito!\n");
                    break;

                case 2:
                    var libros = service.ObtenerLibros();
                    Console.WriteLine("--- LISTA DE LIBROS ---");
                    foreach (var l in libros)
                        Console.WriteLine($"{l.Titulo} - {l.Autor}");
                    Console.WriteLine();
                    break;

                case 3:
                    Console.Write("Ingrese título a buscar: ");
                    string t = Console.ReadLine();
                    var libro = service.BuscarPorTitulo(t);

                    if (libro != null)
                        Console.WriteLine($"Encontrado: {libro.Titulo} - {libro.Autor}\n");
                    else
                        Console.WriteLine("No encontrado.\n");
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.\n");
                    break;
            }

        } while (opcion != 4);
    }
}