using System;
using System.Linq;

namespace PagilaOperaciones
{
    class Program
    {
        static void Main(string[] args)
        {
 
            Console.WriteLine("Seleccion");
            Console.WriteLine("rating = 'PG-13' AND length > 120");
            SeleccionFilms();

            Console.WriteLine("\n" + new string('=', 80) + "\n");

            Console.WriteLine("Proyeccion");
            Console.WriteLine("first_name, email, activo");
            ProyeccionCustomers();

            Console.WriteLine("\n" + new string('=', 80) + "\n");

            UnionyDiferencia();

            Console.WriteLine("\n" + new string('=', 80) + "\n");

            Console.WriteLine("Manejo de valores nulos");
            ManejoValoresNulos();
        }

        static void SeleccionFilms()
        {
            using (var context = new PagilaContext())
            {
                var seleccion = context.Films
                    .Where(f => f.Rating == "PG-13" && f.Length > 120)
                    .Select(f => new{f.Title,f.Length,f.Rating})
                    .Take(15)
                    .OrderBy(f=>f.Title)
                    .ToList();


                if (seleccion.Count>0)
                {
                    foreach (var film in seleccion)
                    {
                        Console.WriteLine($"-{film.Title} ({film.Length} min) - Rating: {film.Rating}");
                    }
                }
                else
                {
                    Console.WriteLine(" No se encontraron resultados");
                }
            }
        }

        static void ProyeccionCustomers()
        {
            using (var context = new PagilaContext())
            {
                var proyeccion = context.Customers
                    .Select(c => new 
                    {
                        Nombre = c.FirstName,
                        Email = c.Email,
                        Estado = c.Activebool ? "Activo" : "Inactivo"
                    })
                    .Take(15)
                    .OrderBy(c=>c.Nombre)
                    .ToList();


                foreach (var cliente in proyeccion)
                {
                    Console.WriteLine($"-{cliente.Nombre} | {cliente.Email} | {cliente.Estado}");
                }

            }
        }
        static void UnionyDiferencia()
        {
            using (var context = new PagilaContext())
            {
                var ciudadesEspana = context.Cities
                    .Where(c => c.Country.CountryName == "Spain")
                    .Select(c => c.CityName)
                    .ToList();

                var ciudadesM = context.Cities
                    .Where(c => c.CityName.StartsWith("M"))
                    .Select(c => c.CityName)
                    .ToList();

                var union = ciudadesEspana
                    .Union(ciudadesM) 
                    .OrderBy(c => c)
                    .ToList();

                Console.WriteLine("\nUnion");
                Console.WriteLine("  " + string.Join(", ", union));

                var diferencia = ciudadesEspana
                    .Except(ciudadesM)  
                    .OrderBy(c => c)
                    .ToList();

                Console.WriteLine("\nDiferencia");
                Console.WriteLine("  " + string.Join(", ", diferencia));
            }
        }

        static void ManejoValoresNulos()
        {
            using (var context = new PagilaContext())
            {
                var rentasNoDevueltas = context.Rentals
                    .Where(r=>r.ReturnDate==null)
                    .OrderByDescending(r=>r.RentalDate)
                    .Take(15)
                    .Select(r => new
                    {
                       RentaID = r.RentalId,
                       FechaAlquiler = r.RentalDate.ToString("yyyy-MM-dd"),
                       ClienteID = r.CustomerId,
                       Estado = "No devuelta"
                    })
                    .ToList();

                    foreach(var renta in rentasNoDevueltas)
                    {
                        Console.WriteLine($"-Renta #{renta.RentaID} | Cliente {renta.ClienteID} | Fecha rentada: {renta.FechaAlquiler}  ");

                    }


            }
        }
    }
}