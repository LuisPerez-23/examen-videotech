using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace VideoTechLuis
{
    public class GestorDB
    {
        private MySqlConnection conexion;

        public GestorDB()
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();

            builder.Server = "localhost";
            builder.UserID = "root";
            builder.Password = "";
            builder.Database = "videotech";

            conexion = new MySqlConnection(builder.ConnectionString);


        }
        public void abrirConexion()
        {
            try
            {
                conexion.Open();
                Console.WriteLine("Conexión abierta correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al abrir la conexión: " + ex.Message);
            }
        }
        public void insertarPelicula(Pelicula pelicula)
        {
            try
            {
                string query = "INSERT INTO peliculas (titulo, director, anyo, disponible) VALUES (@titulo, @director, @anyo, @disponible)";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@titulo", pelicula.Titulo);
                comando.Parameters.AddWithValue("@director", pelicula.Director);
                comando.Parameters.AddWithValue("@anyo", pelicula.Anyo);
                comando.Parameters.AddWithValue("@disponible", pelicula.isDisponible);
                comando.ExecuteNonQuery();
                Console.WriteLine("Película insertada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar la película: " + ex.Message);
            }
        }
        public void cerrarConexion()
        {
            try
            {
                conexion.Close();
                Console.WriteLine("Conexión cerrada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al cerrar la conexión: " + ex.Message);
            }
        }
        public List<Pelicula> leerPeliculas()
        {
            List<Pelicula> peliculas = new List<Pelicula>();
            try
            {
                string query = "SELECT titulo, director, anyo, disponible FROM peliculas";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                MySqlDataReader reader = comando.ExecuteReader();
                while (reader.Read())
                {
                    string titulo = reader.GetString("titulo");
                    string director = reader.GetString("director");
                    int anyo = reader.GetInt32("anyo");
                    bool disponible = reader.GetBoolean("disponible");
                    Pelicula pelicula = new Pelicula(titulo, director, anyo, disponible);
                    peliculas.Add(pelicula);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener las películas: " + ex.Message);
            }
            return peliculas;



        }
    }
}
