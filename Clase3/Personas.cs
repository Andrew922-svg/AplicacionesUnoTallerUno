using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Clase3
{
    internal class Personas
    {
        private string name {  get; set; }
        private string email {  get; set; }
        private string phone { get; set; }

        public Personas(string name, string email, string phone)
        {
            this.name = name;
            this.email = email;
            this.phone = phone;
        }
        public string mostrar()
        {
            return $"\nNombre {name}.\nCorreo:{email}.\nTelefono{phone}.\nANDRES©";
        }
    }
}
