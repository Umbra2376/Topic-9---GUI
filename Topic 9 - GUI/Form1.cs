using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_9___GUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnBad_Click(object sender, EventArgs e)
        {
            imgBad.Visible = true;
        }

        private void btnGood_Click(object sender, EventArgs e)
        {
            imgGood.Visible = true;
        }


        private void btnSubtract_MouseEnter(object sender, EventArgs e)
        {
            txtAnswer.Text = "8 - 8 = " + (8 - 8);
            btnQuit.Enabled = true;
        }

        private void btnDivide_MouseLeave(object sender, EventArgs e)
        {
            txtAnswer.Text = "8 / 8 = " + (8 / 8);
            btnQuit.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtAnswer.Text = "8 + 8 = " + (8 + 8);
            btnQuit.Enabled = true;
        }

        private void btnMultiply_MouseUp(object sender, MouseEventArgs e)
        {
            txtAnswer.Text = "8 x 8 = " + (8 * 8);
            btnQuit.Enabled = true;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
                Close();
        }
    }
}
