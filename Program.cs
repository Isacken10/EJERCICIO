using System.Security.Cryptography.X509Certificates;

public class Libro {
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int AnioPublicacion { get; set; }
    public string ISBN { get; set; }
    public bool Disponible { get; set; }

    public Libro (int Id,string Titulo, string Autor, int AnioPublicacion, string ISBN, bool Disponible)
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
    public bool LibroPrestado { get; set; }
public Usuario (int Id, string Nombre, bool LibroPrestado)
{
    this.Id = Id;
    this.Nombre = Nombre;
    this.LibroPrestado = LibroPrestado;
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
        List<Libro> libros = new List<Libro>
    {
    new Libro ( 1, "Cien Años de Soledad", "Gabriel Garcia Marquez", 1967, "9780307474728",  true ),
    new Libro ( 2, "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, "9788491050291", false ),
    new Libro ( 3, "1984", "George Orwell", 1949, "9780451524935", true ),
    new Libro ( 4, "Rebelion en la Granja", "George Orwell", 1945,  "9780451526342", true ),
    new Libro ( 5, "El Principito", "Antoine de Saint-Exupery", 1943,  "9780156013987", false ),
    new Libro ( 6, "Harry Potter y la Piedra Filosofal","J.K. Rowling",  1997, "9788478884452",  true ),
    new Libro ( 7, "Harry Potter y la Camara Secreta",  "J.K. Rowling", 1998,  "9788478884957",  true ),
    new Libro ( 8, "Clean Code", "Robert C. Martin", 2008,  "9780132350884", true ),
    new Libro ( 9, "The Pragmatic Programmer", "Andrew Hunt", 1999,  "9780201616224",  false ),
    new Libro ( 10, "Domain Driven Design", "Eric Evans",2003, "9780321125217",  true )
    };
        List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario (1, "Michael", true),
            new Usuario (2, "Mauro", false),
            new Usuario (3, "Franco", true)
        };

        
        int opcion;
        bool bandera = true;
        do
        {
            Console.WriteLine("===== MENU CLIENTES =====");
            Console.WriteLine("1. Buscar por autor");
            Console.WriteLine("2. Buscar por titulo");
            Console.WriteLine("0. Salir");

            Console.Write("\nSeleccione una opcion: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            //LISTA DE LOS LIBROS
            
            IEnumerable<Libro> librosLista = libros;
            //IEnumerable<Usuario> librosUsuario = librosLista.Concat(usuarios);
            
            
            IEnumerable<Libro> libroListaIsbn = librosLista.DistinctBy(l => l.ISBN);

            /*
            Console.WriteLine("======LIBROS COMPLETOS ======");
            foreach (Libro listLibro in librosLista)
            {
                Console.WriteLine($"Titulo: {listLibro.Id},Titulo {listLibro.Titulo}, Autor {listLibro.Autor}");
            }
            Console.Write("");

            */

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("======LIBROS POR EL AUTOR INDICADO ======");
                    IEnumerable<Libro> libroAutor = libroListaIsbn.Where(c => c.Autor == "George Orwell");

                    foreach (Libro listaLibroAutor in libroAutor)
                    {
                        Console.WriteLine($"Titulo: {listaLibroAutor.Id},Titulo {listaLibroAutor.Titulo}, Autor {listaLibroAutor.Autor}, Año Publicacion {listaLibroAutor.AnioPublicacion}, ISBN {listaLibroAutor.ISBN}, Disponibilidad {listaLibroAutor.Disponible}");
                    }
                    break;

                case 2:
                    Console.WriteLine("======LIBROS POR EL TITULO INDICADO ======");
                    IEnumerable<Libro> librotitulo = libroListaIsbn.Where(c => c.Titulo == "Clean Code");

                    foreach (Libro listaLibroTitulo in librotitulo)
                    {
                        Console.WriteLine($"Titulo: {listaLibroTitulo.Id},Titulo {listaLibroTitulo.Titulo}, Autor {listaLibroTitulo.Autor}, Año Publicacion {listaLibroTitulo.AnioPublicacion}, ISBN {listaLibroTitulo.ISBN}, Disponibilidad {listaLibroTitulo.Disponible}");
                    }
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
            }

        } while (bandera);




    }
    
    public void Prestamo()
    {
        Console.WriteLine("Registre el prestamo al usuario");
        string prestar = Console.ReadLine();
    }
    
}
