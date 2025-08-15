using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestiónDeNómina.Clases
{
    public class empleados_asalariados : Empleados
    {
        /*que reciben un sueldo fijo semanal sin considerar las horas trabajadas*/

        private const int SalarioFijo = 300;

        public empleados_asalariados(string nombre, string apellido, int id)
        {
            Nombre = nombre;
            Apellido = apellido;
            ID = id;
          
        }

        public override void CalcularSalario()
        {
            Console.WriteLine($"el salario de {Nombre + " " + Apellido} semanal es de: {SalarioFijo}");

        }
       
    }
}
