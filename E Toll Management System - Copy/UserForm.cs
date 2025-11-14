using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Toll_Management_System
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        

        private void ButtonVehicle_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonVehicle.Height;
            panelStats.Top = buttonVehicle.Top;

            vehicle1.Visible = true;
            settings1.Visible = false;
            toll1.Visible = false;


        }

        private void ButtonToll_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonToll.Height;
            panelStats.Top = buttonToll.Top;

            vehicle1.Visible = false;
            settings1.Visible = false;
            toll1.Visible = true;

        }

        private void ButtonSettings_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonSettings.Height;
            panelStats.Top = buttonSettings.Top;

            vehicle1.Visible = false;
            settings1.Visible = true;
            toll1.Visible = false;

        }

        private void LabelExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ButtonLogOut_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormSignIn signIn = new FormSignIn();
            signIn.ShowDialog();
            this.Close();
        }
    }
}
