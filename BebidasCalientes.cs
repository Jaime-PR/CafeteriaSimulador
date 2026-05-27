using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSimulador
{
    internal class BebidaCaliente : Bebida
    {
        private float Temperatura;

        public float temperatura
        {
            get { return Temperatura; }
            set { Temperatura = value; }
        }

        public BebidaCaliente(string _nombre, string _tamaño, float _temperatura, float _precio) : base(_nombre, _tamaño, _precio)
        {
            Temperatura = _temperatura;
        }

        public override string Preparar()
        {
            return "Se esta preparando un : " + Nombre + " Caliente, a la temperatura de: " + Temperatura + ", Tamaño : " + Tamano + ", Precio: " + precio;
        }
    }
}
