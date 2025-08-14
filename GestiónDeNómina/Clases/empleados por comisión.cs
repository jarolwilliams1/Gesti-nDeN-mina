using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestiónDeNómina.Clases
{
    public class empleados_por_comisión : Empleados
    {
        /*que obtienen un porcentaje de sus ventas*/

        private int CantidadEnVentas { get; set; }

        public empleados_por_comisión(string nombre, string apellido, int id, int cantidadenventas)
        {
            Nombre = nombre;
            Apellido = apellido;
            ID = id;
            CantidadEnVentas = cantidadenventas;
        }
        public void CalcularSalarioPorComision() {

            double Porcentaje = CantidadEnVentas * 0.35;
            Console.WriteLine($"el salario de {Nombre + " " + Apellido} con una porcentaje de sus ventas del 35% es de: {Porcentaje}");

        }

    }
}
