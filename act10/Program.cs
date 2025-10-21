using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act10
{
    class Cliente
    {
        private string nombre;
        private double cantidadTotal;

        public Cliente(string nombre)
        {
            this.nombre = nombre;
            this.cantidadTotal = 0.0;
        }

        public void Ingresar(double cantidad)
        {
            if (cantidad > 0)
            {
                cantidadTotal += cantidad;
                Console.WriteLine($"Ingresados {cantidad} euros en la cuenta de {nombre}.");
            }
            else
            {
                Console.WriteLine($"Error: No se puede ingresar una cantidad negativa. ({nombre})");
            }
        }

        public void Sacar(double cantidad)
        {
            if (cantidad > 0 && cantidad <= cantidadTotal)
            {
                cantidadTotal -= cantidad;
                Console.WriteLine($"Sacados {cantidad} euros en la cuenta de {nombre}.");

            }
            else
            {
                Console.WriteLine($"Error: No se puede sacar esa cantidad de la cuenta de {nombre}.");
            }
        }

        public double GetCantidadTotal()
        {
            return cantidadTotal;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Cliente: {nombre}, Saldo: {cantidadTotal} euros");
        }
    }

    class Banco
    {
        private Cliente cliente1;
        private Cliente cliente2;
        private Cliente cliente3;

        public Banco()
        {
            cliente1 = new Cliente("Ana");
            cliente2 = new Cliente("Luis");
            cliente3 = new Cliente("Marta");
        }

        public void Operar()
        {
            cliente1.Ingresar(1000);
            cliente2.Ingresar(1500.50);
            cliente3.Ingresar(2000);

            cliente1.Sacar(200);
            cliente2.Sacar(300);
            cliente3.Sacar(500);
        }

        public void ObtenerEstado()
        {
            double totalBanco = cliente1.GetCantidadTotal() +
                                cliente2.GetCantidadTotal() +
                                cliente3.GetCantidadTotal();

            Console.WriteLine("\n=== Estado del Banco ===");
            Console.WriteLine($"Total dinero en el banco: {totalBanco} euros\n");

            cliente1.MostrarInformacion();
            cliente2.MostrarInformacion();
            cliente3.MostrarInformacion();
        }

        static void Main(string[] args)
        {
            Banco miBanco = new Banco();
            miBanco.Operar();
            miBanco.ObtenerEstado();

            Console.WriteLine("\nPulsa cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}