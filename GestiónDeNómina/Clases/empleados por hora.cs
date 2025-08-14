using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestiónDeNómina.Clases
{
    public class empleados_por_hora : Empleados
    {
        /*que ganan según las horas trabajadas y reciben pago adicional
         por horas extras si exceden las 40 horas*/

        private const double SalarioPorHora = 50;
        private int Horas {  get; set; }

    public empleados_por_hora(string nombre, string apellido, int id, int hora )
        {
            Nombre = nombre;
            Apellido = apellido;
            ID = id;
            Horas = hora;
        }

        public void CalcularSalarioPorHora()
        {
            double Acobrar = SalarioPorHora * Horas;
            double Porciento = Acobrar * 0.10;
            


            //double adicional = SalarioPorHora * 4;

            // Console.WriteLine($"el salario de {Nombre + " " + Apellido} es: {Acobrar}");

            if (Horas >= 40)
            {
                Console.WriteLine($"el salario de {Nombre + " " + Apellido} mas el pago adicional del 10% es de: {Acobrar + Porciento}");
                Console.WriteLine($"con una salario base semanal de: {SalarioPorHora}");


            }
            else
            {
                Console.WriteLine($"el salario de {Nombre + " " + Apellido} es de: {Acobrar}");
                Console.WriteLine($"con una salario base semanal de: {SalarioPorHora}");

            }

        }


        }
}
