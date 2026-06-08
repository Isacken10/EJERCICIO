using System.Security.Cryptography.X509Certificates;

public class Libro
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int AnioPublicacion { get; set; }
    public string ISBN { get; set; }
    public bool Disponible { get; set; }

    public Libro(int Id, string Titulo, string Autor, int AnioPublicacion, string ISBN, bool Disponible)
    {
        this.Id = Id;
        this.Titulo = Titulo;
        this.Autor = Autor;
        this.AnioPublicacion = AnioPublicacion;
        this.ISBN = ISBN;
        this.Disponible = Disponible;
    }
}

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; }

    public Usuario(int Id, string Nombre)
    {
        this.Id = Id;
        this.Nombre = Nombre;
    }
}

public class Prestamo
{
    public int Id { get; set; }
    public Usuario Usuario { get; set; }
    public Libro Libro { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public bool Activo { get; set; }

    public Prestamo(int id, Usuario usuario, Libro libro, DateTime fechaPrestamo, bool activo)
    {
        Id = id;
        Usuario = usuario;
        Libro = libro;
        FechaPrestamo = fechaPrestamo;
        Activo = activo;
    }
}

public class RunApp
{
    public static void Main(string[] args)
    {
        List<Libro> libros = CargarLibros();

        List<Usuario> usuarios = CargarUsuarios();

        List<Prestamo> prestamos = new List<Prestamo>();

        int opcion;
        bool bandera = true;

        do
        {
            MostrarMenu();

            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    BuscarPorAutor(libros);
                    break;

                case 2:
                    BuscarPorTitulo(libros);
                    break;

                case 3:
                    RegistrarPrestamo(libros, usuarios, prestamos);
                    break;

                case 4:
                    ConsultarPrestamosActivos(prestamos);
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa");
                    bandera = false;
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

            if (bandera)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar");
                Console.ReadKey();
                Console.Clear();
            }

        } while (bandera);
    }

    public static void MostrarMenu()
    {
        Console.WriteLine("===== MENU BIBLIOTECA =====");
        Console.WriteLine("1. Buscar por autor");
        Console.WriteLine("2. Buscar por titulo");
        Console.WriteLine("3. Registrar prestamo");
        Console.WriteLine("4. Consultar prestamos activos");
        Console.WriteLine("0. Salir");

        Console.Write("\nSeleccione una opcion: ");
    }

    public static void BuscarPorAutor(List<Libro> libros)
    {
        Console.WriteLine("Ingrese el autor:");

        string autor = Console.ReadLine();

        IEnumerable<Libro> libroAutor = libros.Where(c => c.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase));

        foreach (Libro listaLibroAutor in libroAutor)
        {
            Console.WriteLine( $"Id {listaLibroAutor.Id}, Titulo {listaLibroAutor.Titulo}, Autor {listaLibroAutor.Autor}, Año Publicacion {listaLibroAutor.AnioPublicacion}, ISBN {listaLibroAutor.ISBN}, Disponibilidad {listaLibroAutor.Disponible}");
        }
    }

    public static void BuscarPorTitulo(List<Libro> libros)
    {
        Console.WriteLine("Ingrese el titulo:");

        string titulo = Console.ReadLine();

        IEnumerable<Libro> libroTitulo = libros.Where(c => c.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase));

        foreach (Libro listaLibroTitulo in libroTitulo)
        {
            Console.WriteLine($"Id {listaLibroTitulo.Id}, Titulo {listaLibroTitulo.Titulo}, Autor {listaLibroTitulo.Autor}, Año Publicacion {listaLibroTitulo.AnioPublicacion}, ISBN {listaLibroTitulo.ISBN}, Disponibilidad {listaLibroTitulo.Disponible}");
        }
    }

    public static void RegistrarPrestamo(List<Libro> libros,List<Usuario> usuarios, List<Prestamo> prestamos)
    {
        Console.WriteLine("Ingrese ID Usuario:");
        int idUsuario = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese ID Libro:");
        int idLibro = Convert.ToInt32(Console.ReadLine());

        Usuario usuario = usuarios.FirstOrDefault(u => u.Id == idUsuario);

        Libro libro = libros.FirstOrDefault(l => l.Id == idLibro);

        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado");
            return;
        }

        if (libro == null)
        {
            Console.WriteLine("Libro no encontrado");
            return;
        }

        if (!libro.Disponible)
        {
            Console.WriteLine("El libro ya se encuentra prestado");
            return;
        }

        Prestamo prestamo = new Prestamo(
            prestamos.Count + 1,
            usuario,
            libro,
            DateTime.Now,
            true
        );

        prestamos.Add(prestamo);

        libro.Disponible = false;

        Console.WriteLine("Prestamo registrado correctamente");
    }

    public static void ConsultarPrestamosActivos(List<Prestamo> prestamos)
    {
        Console.WriteLine("===== PRESTAMOS ACTIVOS =====");

        var prestamosActivos = prestamos.Where(p => p.Activo);

        foreach (var p in prestamosActivos)
        {
            Console.WriteLine($"Prestamo: {p.Id}, " + $"Usuario: {p.Usuario.Nombre}, " + $"Libro: {p.Libro.Titulo}, " + $"Fecha: {p.FechaPrestamo:dd/MM/yyyy}"
            );
        }
    }

    public static List<Libro> CargarLibros()
    {
        return new List<Libro>
        {
            new Libro(1, "Cien Años de Soledad", "Gabriel Garcia Marquez", 1967, "9780307474728", true),
            new Libro(2, "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, "9788491050291", false),
            new Libro(3, "1984", "George Orwell", 1949, "9780451524935", true),
            new Libro(4, "Rebelion en la Granja", "George Orwell", 1945, "9780451526342", true),
            new Libro(5, "El Principito", "Antoine de Saint-Exupery", 1943, "9780156013987", false),
            new Libro(6, "Harry Potter y la Piedra Filosofal", "J.K. Rowling", 1997, "9788478884452", true),
            new Libro(7, "Harry Potter y la Camara Secreta", "J.K. Rowling", 1998, "9788478884957", true),
            new Libro(8, "Clean Code", "Robert C. Martin", 2008, "9780132350884", true),
            new Libro(9, "The Pragmatic Programmer", "Andrew Hunt", 1999, "9780201616224", false),
            new Libro(10, "Domain Driven Design", "Eric Evans", 2003, "9780321125217", true)
        };
    }

    public static List<Usuario> CargarUsuarios()
    {
        return new List<Usuario>
        {
            new Usuario(1, "Michael"),
            new Usuario(2, "Mauro"),
            new Usuario(3, "Franco")
        };
    }
}