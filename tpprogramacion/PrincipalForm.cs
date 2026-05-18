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
    public partial class PrincipalForm : Form
    {
        public PrincipalForm()
        {
            InitializeComponent();
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            loginforma hijo = new loginforma();
            hijo.MdiParent = this;  
            hijo.Show();

        }

        private void PrincipalForm_Load(object sender, EventArgs e)
        {
            
        }

        private void opToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
