using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSimulador
{
    internal class Bebida
    {
        protected float Precio;
        protected string Nombre;
        protected string Tamano;

        public float precio
        {
            get { return Precio; }
            set
            {
                if (value > 0)
                {
                    Precio = value;
                }
                else
                {
                    Precio = 0;
                }
            }
        }

        public string tamano
        {
            get { return Tamano; }
            set { Tamano = value; }
        }

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

        public Bebida()
        {
            Nombre = "";
            Tamano = "";
            Precio = 0;
        }

        public Bebida(string _nombre, string _tamano, float _precio)
        {
            this.nombre = _nombre;
            this.tamano = _tamano;
            this.precio = _precio;
        }

        public virtual string Preparar()
        {
            return "Se esta preparando un : " + Nombre + ", Tamaño : " + Tamano;
        }

        public void Descuento(float descuento)
        {
            Precio = Precio - (precio / 100 * descuento);
        }
    }
}
