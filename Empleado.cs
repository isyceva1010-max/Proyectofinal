using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyectofinal
{
    using System;



    public class Empleado
    {
        // Atributos privados (encapsulamiento)
        private int id;
        private String nombre;
        private String puesto;
        protected double sueldoBase;
        // Los getters y setters
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public String Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public String Puesto
        {
            get { return puesto; }
            set { puesto = value; }
        }
        public double SueldoBase
        {
            get { return sueldoBase; }
            set { sueldoBase = value; }
        }
        // Metodos

        // virtual para que las clases hijas puedan modificar como se calcula su propio sueldo
        public virtual double CalcularSueldo()
        {
             return sueldoBase; //El empleado base solo gana su sueldo base 
        }
        public virtual String MostrarDetalles()
        {
            return $"ID: {id} - Nombre: {nombre} - Puesto: {puesto}";
        }

            
        }
    
}
