using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoTechLuis
{
    internal class Pelicula
    {
        private string titulo;
        private string director;
        private int anyo;
        private bool disponible;

        public Pelicula(string titulo, string director, int anyo, bool disponible)
        {
            this.titulo = titulo;
            this.director = director;
            this.anyo = anyo;
            this.disponible = disponible;
        }

        public string Titulo { get => titulo; }
        public string Director { get => director; }
        public int Anyo { get => anyo; }
        public bool isDisponible { get => disponible; }
        public override string ToString()
        {
            return $" {titulo} - {director}({anyo})";
        }
    }
}
