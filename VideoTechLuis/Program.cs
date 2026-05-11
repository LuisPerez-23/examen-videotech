namespace VideoTechLuis
{
    public class Program
    {
        public static void guardarPelicula(List<Pelicula> peliculas, string ruta){
            
            StreamWriter escritor = File.CreateText(ruta);

            foreach (Pelicula pelicula in peliculas)
            {
                escritor.WriteLine(pelicula.Titulo + ";" + pelicula.Director + ";" + pelicula.Anyo + ";" + pelicula.isDisponible);
            }
            escritor.Close();
        }
       

          

        static void Main(string[] args)
        {
            List<Pelicula> peliculas = new List<Pelicula>();
            Pelicula pelicula1 = new Pelicula("El Padrino", "Francis Ford Coppola", 1972, true);
            Pelicula pelicula2 = new Pelicula("Pulp Fiction", "Quentin Tarantino", 1994, false);
            Pelicula pelicula3 = new Pelicula("Inception", "Christopher Nolan", 2010, true);
            peliculas.Add(pelicula1);
            peliculas.Add(pelicula2);
            peliculas.Add(pelicula3);
            foreach (Pelicula pelicula in peliculas)
            {
                Console.WriteLine(pelicula);
            }
            foreach (Pelicula pelicula in peliculas)
            {
                if(pelicula.Director.Contains("nolan"))
                {
                    Console.WriteLine($"La película {pelicula.Titulo} es del director {pelicula.Director}");
                    break;
                }
                else
                {
                    Console.WriteLine("No se ha podido encontrar una pelicula de ese director.");
                    break;
                }
                

            }

            string ruta = "D:\\Escritorio\\Progresa\\ENTORNOS DE DESARROLLO\\peliculas.txt";



            guardarPelicula(peliculas, ruta);
            Console.WriteLine("Películas guardadas correctamente.");
            

            DateTime fechaActual = DateTime.Now;
            Console.WriteLine($"La fecha actual es: {fechaActual.ToShortDateString()}");
        }
    }
}
        