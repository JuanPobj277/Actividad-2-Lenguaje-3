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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
            private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "12345")
            {
                this.Hide();

                frmMenu menu = new frmMenu();
                menu.ShowDialog(); 

                this.Close();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta");
                txtPassword.Clear();
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

