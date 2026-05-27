using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSimulador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Bebida> pedido = new List<Bebida>();
            pedido.Add(new BebidaCaliente("Cafe Americacno", "Grande", 90.5f, 45.00f));
            pedido.Add(new BebidaCaliente("Capuchino", "Mediano", 75.0f, 40.0f));
            pedido.Add(new BebidaCaliente("Expresso", "Chico", 100.0f, 45.0f));
            pedido.Add(new BebidaFria("Frappe Capuchino", "Mediano", 5, 60.00f));
            pedido.Add(new BebidaFria("Te Healdo", "Chico", 35, 30.00f));

            foreach (Bebida bebida in pedido)
            {
                Console.WriteLine(bebida.Preparar());

                if (bebida is BebidaCaliente caliente && caliente.temperatura > 88)
                {
                    Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                }

            }

            float total = 0;
            foreach (Bebida bebida in pedido)
            {
                total = total + bebida.precio;
            }
            Console.WriteLine("El total a pagar es: $" + total);

            Console.ReadKey();
        }
    }
}
