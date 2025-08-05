using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Clase3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;
            do
            {
                Console.WriteLine("Bienvenido a su gestion de tareas.\nPara continuar ingrese usuario: ");
                string usuario = Console.ReadLine().Trim();
                Console.WriteLine("Ingrese su contraseña: ");
                string contraseña = Console.ReadLine();
                int contraseñaU;


                int contraseñaC = 123456;
                if (int.TryParse(contraseña, out contraseñaU))
                {
                    if (contraseñaU == contraseñaC && usuario == "administrador")
                    {
            
                        Console.WriteLine("¡Bienvenido!");
                        Console.WriteLine("Datos validos.\nQue desea hacer:");
                        Console.WriteLine("1. Para Ingresar a Personas.\n2. Para ingresar a Productos.\n3. Para ingresar a su calculadora.\n4. Salir ");
                        int opEle = int.Parse(Console.ReadLine());

                        switch (opEle)
                        {
                            case 1:
                                int op = 0;
                                List<Personas> personas = new List<Personas>();

                                do
                                {
                                    Console.WriteLine("Aplicacion para Usuarios.");
                                    Console.WriteLine("1.Ingresar usuario.");
                                    Console.WriteLine("2.Consultar usuario.");
                                    Console.WriteLine("3.Salir.");
                                    Console.WriteLine("Digitu su opcion.");
                                    op = int.Parse(Console.ReadLine());

                                    switch (op)
                                    {

                                        case 1:
                                            Console.WriteLine("Ingrese nombre: ");
                                            string nom = Console.ReadLine();
                                            Console.WriteLine("Ingrese Correo: ");
                                            string cor = Console.ReadLine();
                                            Console.WriteLine("Ingrese Telefono:");
                                            string tel = Console.ReadLine();
                                            personas.Add(new Personas(nom, cor, tel));
                                            break;

                                        case 2:
                                            for (int i = 0; i < personas.Count; i++)
                                            {
                                                Console.WriteLine($"Lista de personas ingresadas:\n{personas[i].mostrar()}");

                                            }
                                            break;
                                    }
                                } while (op != 3);
                                break;

                            case 2:
                                int op2 = 0;
                                List <Producto> productos = new List<Producto>();
                                do
                                {
                
                                    Console.WriteLine("1.Ingresar Producto.");
                                    Console.WriteLine("2.Consultar Producto.");
                                    Console.WriteLine("3.Salir.");
                                    Console.WriteLine("Digitu su opcion.");
                                    op2 = int.Parse(Console.ReadLine());
                                    switch (op2)
                                    {
                                        case 1:
                                            Console.WriteLine("Ingrese el nombre del producto: ");
                                            string nomPro = Console.ReadLine();
                                            Console.WriteLine("Ingrese cantidad del producto: ");
                                            int canPro = int.Parse(Console.ReadLine());
                                            Console.WriteLine("Ingrese el valor del producto: ");
                                            double prePro = double.Parse(Console.ReadLine());
                                            productos.Add(new Producto(nomPro, canPro, prePro));
                                            break;
                                        case 2:
                                            for (int i = 0; i < productos.Count; i++)
                                            {
                                                Console.WriteLine($"Lista de productos en el inventario:\n{productos[i].mostrarProd()}.");
                                            }
                                            break;
                                    }

                                }while (op2 != 3);

                                break;

                            case 3:
                                Console.WriteLine("Bienvenido a su calculadora.");
                                string opcion2 = "";

                                do
                                    {
                                        Console.WriteLine("Que opreacion desea hace\n{0} para sumar\n{1} para restar\n{2} para multiplicar\n{3} para dividir",
                                        "+","-","*","/");
                                         string operacion = Console.ReadLine();
                                         Console.WriteLine("Ingre primer numero.");
                                         double nu1 = Convert.ToDouble(Console.ReadLine());

                                         Console.WriteLine("Ingrese segundo numero.");
                                         double nu2 = Convert.ToDouble(Console.ReadLine());

                                         Calculadora cal = new Calculadora(nu1,nu2);

                                         switch (operacion) 
                                         {   
                                             case "+":
                                                 Console.WriteLine($"El resultado de la operacion es: {cal.sumar()}"); ;
                                                 break;

                                             case "-":
                                                 Console.WriteLine($"El resultado de la operacio es: {cal.restar()}");
                                                 break;

                                             case "*":
                                                 Console.WriteLine($"El resultado de la operacio es: {cal.multi()}");
                                                 break;

                                             case "/":
                                                 Console.WriteLine($"El resultado de la operacio es: {cal.divi()}");
                                                 break;
                                             default:
                                                 Console.WriteLine("Valor incorecto");
                                                 break;
                                         }
                                         do
                                         {
                                             Console.WriteLine("Desea continuar\nS para si.\nN para no.");
                                             opcion2 = Console.ReadLine().ToUpper().Trim();
                                             if (opcion2 != "S" && opcion2 != "N")
                                             {
                                                 Console.WriteLine("Opcion invalida.");
                                                 Console.WriteLine("Porfavor selecciones S para si N para no.");

                                             }
                                         }while (opcion2 != "S" && opcion2!="N");

                                     }while(opcion2 != "N");
                                                break;
                            case 4:
                                MostrarCarga("Chaooooooooo.\n");
                                salir = true;
                                break;
                            default:
                                Console.WriteLine("Opcion invalida.");
                                break;
                        }
                    }else
                        Console.WriteLine("Usuario o contraseña invalida.");
                }else
                    Console.WriteLine("Opcion invalida.");
            } while (!salir);
        }
        static void MostrarCarga(string mensaje)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("--------------------------------");
            Console.Write(mensaje);
            Console.WriteLine("--------------------------------");
            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(800);
                Console.WriteLine(".");
            }
            Thread.Sleep(1000);
            Console.WriteLine("Gracias por usar");
        }

    }
}
