using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase3
{
    internal class Producto
    {
        private string nombrePro {  get; set; }
        private int cantidadPro { get; set; }
        private double precioPro { get; set; }


        public Producto(string nombrePro, int cantidadPro, double precioPro)
        {
            this.nombrePro = nombrePro;
            this.cantidadPro = cantidadPro;
            this.precioPro = precioPro;
        }
        public string mostrarProd()
        {
            return $"\nNombre de producto: {nombrePro}.\nPrecio: {precioPro}.\nCantidad: {cantidadPro}.\nANDRES©";
        }
            
    }
}
