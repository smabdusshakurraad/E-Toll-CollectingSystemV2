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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        

        private void ButtonEmployee_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonEmployee.Height;
            panelStats.Top = buttonEmployee.Top;

            employee1.Visible = true;
            tollList1.Visible = false;
            userListAdmin1.Visible = false;
            adminSettings1.Visible = false;

        }

        private void ButtonTollList_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonTollList.Height;
            panelStats.Top = buttonTollList.Top;

            employee1.Visible = false;
            tollList1.Visible = true;
            userListAdmin1.Visible = false;
            adminSettings1.Visible = false;
        }

        private void ButtonUserList_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonUserList.Height;
            panelStats.Top = buttonUserList.Top;

            employee1.Visible = false;
            tollList1.Visible = false;
            userListAdmin1.Visible = true;
            adminSettings1.Visible = false;
        }

        private void ButtonAdminSettings_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonAdminSettings.Height;
            panelStats.Top = buttonAdminSettings.Top;

            employee1.Visible = false;
            tollList1.Visible = false;
            userListAdmin1.Visible = false;
            adminSettings1.Visible = true;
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
