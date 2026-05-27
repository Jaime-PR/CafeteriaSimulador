using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSimulador
{
    internal class BebidaFria : Bebida
    {
        private int CantHielos;

        public int canHielos
        {
            get { return CantHielos; }
            set 
            {
                if (value > 0)
                {
                    CantHielos = value;
                }
                else
                {
                    CantHielos = 0;
                }
            }

        }

        public BebidaFria(string _nombre, string _tamaño, int _cantHielos, float _precio) : base(_nombre, _tamaño, _precio)
        {
            CantHielos = _cantHielos;
        }

        public override string Preparar()
        {
            return "Se esta preparando un : " + Nombre + " Helado, con la cantidad de : " + CantHielos + " cubos de hielo, Tamaño : " + Tamano + ", Precio: " + precio;
        }
    }
}
