using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyectofinal
{
    using System;



    // herencia ':'
    public class TiempoCompleto : Empleado
        {
            // 1. Atributo extra (solo tiempo completo tiene este bono)
            private double bonoDesempeño;

            // 2. Propiedad (Getter/Setter)
            public double BonoDesempeño
            {
                get { return bonoDesempeño; }
                set { bonoDesempeño = value; }
            }

            // 3. Métodos

            // override
            public override double CalcularSueldo()
            {
                // Sumamos el sueldo base (heredado) + el bono
                return sueldoBase + bonoDesempeño;
            }

            // esta ya no!!! xxxx
            public string AsignarBonoPuntualidad()
            {
                bonoDesempeño += 500;
                return "¡Felicidades, eres el mejor de la chamba! Bono de puntualidad asignado.";
            }
        }
    
}
