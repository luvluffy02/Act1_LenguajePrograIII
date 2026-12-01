using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] estadosMexico =
            {
                "Aguascalientes", "Baja California", "Baja California Sur", "Campeche",
                "Chiapas", "Chihuahua", "Ciudad de México", "Coahuila",
                "Colima", "Durango", "Estado de México", "Guanajuato",
                "Guerrero", "Hidalgo", "Jalisco", "Michoacán",
                "Morelos", "Nayarit", "Nuevo León", "Oaxaca",
                "Puebla", "Querétaro", "Quintana Roo", "San Luis Potosí",
                "Sinaloa", "Sonora", "Tabasco", "Tamaulipas",
                "Tlaxcala", "Veracruz", "Yucatán", "Zacatecas"
            };

            lstEstados.Items.Clear();
            lstEstados.Items.AddRange(estadosMexico);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreCompleto.Text.Trim();
            string fechaNac = txtFechaNacimiento.Text.Trim();
            string direccion = txtDireccion.Text.Trim();
            string estado = lstEstados.SelectedItem != null ? lstEstados.SelectedItem.ToString() : "No seleccionado";

            string horario = "No seleccionado";
            if (rbMatutino.Checked)
                horario = "Matutino";
            else if (rbVespertino.Checked)
                horario = "Vespertino";

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(fechaNac) || string.IsNullOrEmpty(direccion))
            {
                MessageBox.Show("Completa nombre completo, fecha de nacimiento y dirección.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mensaje = $"Expediente registrado:\n\n" +
                             $"Nombre completo: {nombre}\n" +
                             $"Fecha de nacimiento: {fechaNac}\n" +
                             $"Dirección: {direccion}\n" +
                             $"Estado: {estado}\n" +
                             $"Horario: {horario}";

            MessageBox.Show(mensaje, "Expediente de alumno", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnGuardar.Enabled = false;
        }
    }
}