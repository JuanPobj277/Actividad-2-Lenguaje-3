using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class frmOperaciones : Form
    {
        public frmOperaciones()
        {
            InitializeComponent();
        }
        private double[] ObtenerValores()
        {
            try
            {
                double[] numeros = new double[6];
                numeros[0] = double.Parse(txtNum1.Text);
                numeros[1] = double.Parse(txtNum2.Text);
                numeros[2] = double.Parse(txtNum3.Text);
                numeros[3] = double.Parse(txtNum4.Text);
                numeros[4] = double.Parse(txtNum5.Text);
                numeros[5] = double.Parse(txtNum6.Text);
                return numeros;
            }
            catch
            {
                MessageBox.Show("Error: Asegúrate de llenar los 6 campos solo con números.");
                return null; // Retorna nulo para indicar error
            }
        }

        // 1. BOTÓN SUMA
        private void btnSuma_Click(object sender, EventArgs e)
        {
            double[] n = ObtenerValores(); // Llamamos al ayudante
            if (n != null) // Si no hubo error...
            {
                double total = n[0] + n[1] + n[2] + n[3] + n[4] + n[5];
                txtResultado.Text = total.ToString();
            }
        }

        // 2. BOTÓN RESTA
        private void btnResta_Click(object sender, EventArgs e)
        {
            double[] n = ObtenerValores();
            if (n != null)
            {
                // Al primero le restamos todos los demás
                double total = n[0] - n[1] - n[2] - n[3] - n[4] - n[5];
                txtResultado.Text = total.ToString();
            }
        }

        // 3. BOTÓN MULTIPLICACIÓN
        private void btnMulti_Click(object sender, EventArgs e)
        {
            double[] n = ObtenerValores();
            if (n != null)
            {
                double total = n[0] * n[1] * n[2] * n[3] * n[4] * n[5];
                txtResultado.Text = total.ToString();
            }
        }

        // 4. BOTÓN DIVISIÓN
        private void btnDiv_Click(object sender, EventArgs e)
        {
            double[] n = ObtenerValores();
            if (n != null)
            {
                // Validación especial: No se puede dividir entre cero
                if (n[1] == 0 || n[2] == 0 || n[3] == 0 || n[4] == 0 || n[5] == 0)
                {
                    MessageBox.Show("Matemáticamente no se puede dividir entre cero.");
                    return;
                }

                // Operación en cadena
                double total = n[0] / n[1] / n[2] / n[3] / n[4] / n[5];
                txtResultado.Text = total.ToString();
            }
        }

        // 5. BOTÓN LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            txtNum3.Clear();
            txtNum4.Clear();
            txtNum5.Clear();
            txtNum6.Clear();
            txtResultado.Clear();
            txtNum1.Focus(); // Pone el cursor en la primera caja
        }

        // 6. BOTÓN REGRESAR
        private void BtnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmOperaciones_Load(object sender, EventArgs e)
        {

        }
    }
}