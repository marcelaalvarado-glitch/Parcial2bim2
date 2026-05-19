using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial2bim2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                if (comboBox1.Items.Contains(textBox1.Text))
                {
                    MessageBox.Show("El nombre ya existe en la lista.");
                }
                else
                {
                    comboBox1.Items.Add(textBox1.Text);
                    MessageBox.Show("El nombre ha sido agregado a la lista.");
                    textBox1.Clear();
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un nombre para agregar a la lista.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Enabled && comboBox1.SelectedItem != null)
            {
                MessageBox.Show("¡Hola " + comboBox1.SelectedItem.ToString() + "! has sido eliminado");
                comboBox1.Items.Remove(comboBox1.SelectedItem);
            }
            else
            {
                MessageBox.Show("Por favor, habilite la casilla y seleccione un nombre.");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                if (comboBox1.SelectedItem.ToString() == "Mario")
                {
                    label1.Text = "Hola Mario, usted es un docente.";
                }
                else
                {
                    label1.Text = "Hola " + comboBox1.SelectedItem.ToString() + ", usted es un estudiante.";
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = checkBox1.Checked;
            if (!checkBox1.Checked)
            {
                label1.Text = "Habilite la casilla para seleccionar un nombre.";
            }

            else
            {
                label1.Text = "Seleccione un nombre de la lista.";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Enabled = checkBox1.Checked;
            label1.Text = "Habilite la casilla para seleccionar un nombre.";
        }
    }
}
