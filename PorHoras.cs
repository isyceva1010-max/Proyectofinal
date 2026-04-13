using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyectofinal
{
    using System;

    
    
        // herencia ':'
        public class PorHoras : Empleado
        {
            // Los dos atributos privados
            private double horasTrabajadas;
            private double tarifaPorHora;

            // Propiedades
            public double HorasTrabajadas
            {
                get { return horasTrabajadas; }
                set { horasTrabajadas = value; }
            }

            public double TarifaPorHora
            {
                get { return tarifaPorHora; }
                set { tarifaPorHora = value; }
            }

            // Metodos 

            // Aplicamos polimorfismo con 'override'
            public override double CalcularSueldo()
            {
                return horasTrabajadas * tarifaPorHora;
            }

            //segundo metodo
            public string RegistrarHorasExtras(double horasExtra)
            {
                horasTrabajadas += horasExtra; // Le sumamos las horas extra al total
                return $"Se agregaron {horasExtra} horas extras al registro.";
            }
        }
    
}
