using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestiónDeNómina.Clases
{
    public class empleados_asalariados_con_comisión : Empleados
    {
        /*que reciben un salario base más una comisión por ventas.
         * En este ciclo de pago, la empresa ha decidido otorgar una 
         * bonificación del 10% sobre el salario base a los empleados asalariados con comisión*/

        private const int SalarioFijo = 600;
        private int CantidadEnVentas { get; set; }


        public empleados_asalariados_con_comisión(string nombre, string apellido, int id, int cantidadenventas)
        {
            Nombre = nombre;
            Apellido = apellido;
            ID = id;
            CantidadEnVentas = cantidadenventas;

        }

        public void CalcularSalarioConComision()
        {
            double bonificacion = SalarioFijo * 0.10;
            double SalirioMasComision = SalarioFijo + (CantidadEnVentas * 0.30);

            Console.WriteLine($"el salario total de {Nombre + " " + Apellido} incluyendo su comision por ventas es de: {SalirioMasComision}");
            Console.WriteLine();
            Console.WriteLine($"pero como hemos decido darles un 10% sobre su ssalario base, entonces estaria cobrando un total de : {bonificacion + SalirioMasComision}");
            Console.WriteLine();
            Console.WriteLine($"teniendo en cuenta su salario base sin las comisiones por sus ventas es de: {SalarioFijo}");

        }


    }
}
