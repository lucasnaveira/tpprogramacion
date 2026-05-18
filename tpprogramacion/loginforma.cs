using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tpprogramacion
{
    public partial class loginforma : PrincipalForm
    {
        public loginforma()
        {
            InitializeComponent();
        }

        private void Usuariolbl_Click(object sender, EventArgs e)
        {

        }

        private void ingresobtn_Click(object sender, EventArgs e)
        {
            string user = txtuser.Text;
            string contraseña = txtcontraseña.Text;

        } // Cierra el método ingresobtn_Click

    } // Cierra la clase loginforma
} // Cierra el namespace tpprogramacion