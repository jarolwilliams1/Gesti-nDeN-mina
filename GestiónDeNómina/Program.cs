using System;
namespace GestiónDeNómina.Clases
{
    class Program
    {
        static void Main(string[] args)
        {
            bool seguir = true;
            int opcion;
            string? menu;

            //
            string? Nombre;
            string? Apellido;
            int id;
            int Horas;
            int cantidaddeventa;



            while (seguir) {
         

                do
                {
                    Console.WriteLine("1) Empleados por horas");
                    Console.WriteLine("2) Empleados por comision");
                    Console.WriteLine("3) Empleados asalariados");
                    Console.WriteLine("4) Empleados asalariados con comision mas bonificacion");
                    Console.WriteLine("5) Salir del sistema");
                    Console.Write("elija una opcion (un numero): ");
                     menu = Console.ReadLine();
                    Console.Clear();

                    if (!int.TryParse(menu, out opcion) || opcion <= 0 || opcion > 5)
                    {
                        Console.WriteLine("opcion invalida!");
                        Console.WriteLine("presione una tecla para volver al menu...");
                        Console.ReadKey();
                        Console.Clear();

                        

                    }


                } while (!int.TryParse(menu, out opcion) || opcion <= 0 || opcion > 5);


              


                switch (opcion) {

                    case 1:
                        Console.WriteLine("Empleados por horas");
                        Console.WriteLine();

                        Console.Write("ingrese el nombre del empleado: ");
                         Nombre = Console.ReadLine();

                        Console.Write("ingrese el apellido del empleado: ");
                         Apellido = Console.ReadLine();

                        Console.Write("ingrese el id del empleado: ");
                         id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("ingrese las horas del empleado: ");
                         Horas = Convert.ToInt32(Console.ReadLine());
                        Console.Clear() ;




                        empleados_por_hora eph = new empleados_por_hora(Nombre, Apellido, id, Horas);

                        eph.CalcularSalarioPorHora();
                        Console.WriteLine() ;

                        Console.WriteLine("presione una tecla para volver al menu..");
                        Console.ReadKey();
                        Console.Clear();
                        

                        break;

                    case 2:
                        Console.WriteLine("Empleados por comision");
                        Console.WriteLine();

                        Console.Write("ingrese el nombre del empleado: ");
                         Nombre = Console.ReadLine();

                        Console.Write("ingrese el apellido del empleado: ");
                         Apellido = Console.ReadLine();

                        Console.Write("ingrese el id del empleado: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("ingrese la cantidad de dinero generado por el emplado en ventas: ");
                         cantidaddeventa = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();




                        empleados_por_comisión epc = new empleados_por_comisión(Nombre, Apellido, id, cantidaddeventa);

                        epc.CalcularSalarioPorComision();
                        Console.WriteLine();

                        Console.WriteLine("presione una tecla para volver al menu..");
                        Console.ReadKey();
                        Console.Clear();
                        Carga.Cargando();


                        break;



                    case 3:

                        Console.WriteLine(" Empleados asalariados");
                        Console.WriteLine();

                        Console.Write("ingrese el nombre del empleado: ");
                        Nombre = Console.ReadLine();

                        Console.Write("ingrese el apellido del empleado: ");
                        Apellido = Console.ReadLine();

                        Console.Write("ingrese el id del empleado: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        
                        Console.Clear();




                        empleados_asalariados eas = new empleados_asalariados(Nombre, Apellido, id);

                        eas.DarSalarioFijo();
                        Console.WriteLine();

                        Console.WriteLine("presione una tecla para volver al menu..");
                        Console.ReadKey();
                        Console.Clear();
                        Carga.Cargando();

                        break;


                    case 4:

                        Console.WriteLine("Empleados por comision mas bonificacion");
                        Console.WriteLine();

                        Console.Write("ingrese el nombre del empleado: ");
                        Nombre = Console.ReadLine();

                        Console.Write("ingrese el apellido del empleado: ");
                        Apellido = Console.ReadLine();

                        Console.Write("ingrese el id del empleado: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("ingrese la cantidad de dinero generado por el emplado en ventas: ");
                         cantidaddeventa = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();




                        empleados_asalariados_con_comisión eacc = new empleados_asalariados_con_comisión(Nombre, Apellido, id, cantidaddeventa);

                        eacc.CalcularSalarioConComision();
                        Console.WriteLine();

                        Console.WriteLine("presione una tecla para volver al menu..");
                        Console.ReadKey();
                        Console.Clear();
                        Carga.Cargando();

                        break;


                    case 5:
                        Console.Write("esta seguro de que quiere salir? (si/no): ");
                        string? salir = Console.ReadLine();

                        if (salir == "si")
                        {
                            Console.Clear();

                            Console.WriteLine();
                            Console.Write("saliendo");

                            for (int i = 0; i < 5; i++)
                            {
                                Console.Write(".");
                                Thread.Sleep(300);

                            }
                            Console.Clear();

                            seguir = false;

                        }
                        else if (salir == "no") {
                            Console.Clear();
                            Carga.Cargando();
                        }



                        break;


                }
            
            }
        }
    }
}
