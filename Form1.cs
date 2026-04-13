using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyectofinal
{
    public partial class Form1 : Form
    {
        List<Empleado> listaEmpleados = new List<Empleado>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            int id = int.Parse(txtID.Text);
            String nombre = txtNombre.Text.Trim();
            String puesto = txtPuesto.Text.Trim();
            double SueldoBase = double.Parse(txtSueldoBase.Text);
            String tipoEmpleado = comboBox1.SelectedItem.ToString();

            // Declaramos una variable vacía de tipo Empleado
            Empleado nuevoEmpleado = null;

            // seleccion en el ComboBox
            if (tipoEmpleado == "Tiempo Completo")
            {
                // Usa a la clase hija 1
                TiempoCompleto empTC = new TiempoCompleto();
                empTC.Id = id;
                empTC.Nombre = nombre;
                empTC.Puesto = puesto;
                empTC.SueldoBase = (double)SueldoBase; // Heredado de la clase base
                empTC.BonoDesempeño = double.Parse(txtBono.Text);

                nuevoEmpleado = empTC;
            }
            else if (tipoEmpleado == "Por Horas")
            {
                // Usa la clase hija 2
                PorHoras empPH = new PorHoras();
                empPH.Id = id;
                empPH.Nombre = nombre;
                empPH.Puesto = puesto;
                empPH.TarifaPorHora = (double)SueldoBase;                  
                empPH.HorasTrabajadas = double.Parse(txtHoras.Text);

                nuevoEmpleado = empPH; 
            }

            // se agrega a la memoria y muestra el mensaje
            listaEmpleados.Add(nuevoEmpleado);
            MessageBox.Show("Empleado registrado exitosamente:\n" + nuevoEmpleado.MostrarDetalles());

            


        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPuesto.Text) ||
                string.IsNullOrWhiteSpace(txtSueldoBase.Text) ||
                comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return false;
            }
            if (!int.TryParse(txtID.Text, out _))
            {
                MessageBox.Show("El ID debe ser un número entero.");
                return false;
            }
            if (!decimal.TryParse(txtSueldoBase.Text, out _))
            {
                MessageBox.Show("El sueldo base debe ser un número decimal.");
                return false;
            }
            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
           // limpia  la tabla para que no se amontonen los datos si se picas varias veces
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            //los encabezados de las columnas
            dataGridView1.Columns.Add("colId", "ID");
            dataGridView1.Columns.Add("colNombre", "Nombre");
            dataGridView1.Columns.Add("colPuesto", "Puesto");
            dataGridView1.Columns.Add("colSueldo", "Sueldo Final Calculado");

          
            foreach (Empleado emp in listaEmpleados)
            {
               
                double pagoFinal = emp.CalcularSueldo();

               
                dataGridView1.Rows.Add(emp.Id, emp.Nombre, emp.Puesto, pagoFinal);
            }

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
