using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Clase3
{
    internal class Calculadora
    {
        private double num1 { get; set; }
        private double num2 { get; set; }

        public Calculadora(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
        }
        public double sumar()
        {
            return num1 + num2;
        }

        public double restar()
        {
            return num1 - num2;
        }

        public double multi() => num1 * num2;
        public double divi()
        {
            if (num1 == 0)
            {
                Console.WriteLine("No es posible dividir entre 0");
            }
            return num1 / num2; 
        }
    }
}

