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
    public partial class ManagementForm : Form
    {
        public ManagementForm()
        {
            InitializeComponent();
        }

       private void ButtonToll_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonToll.Height;
            panelStats.Top = buttonToll.Top;

            tollManagement11.Visible = true;
            userList1.Visible = false;
            transactionList1.Visible = false;
            managementSettings1.Visible = false;

        } 

        private void ButtonUser_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonUser.Height;
            panelStats.Top = buttonUser.Top;

            tollManagement11.Visible = false;
            userList1.Visible = true;
            transactionList1.Visible = false;
            managementSettings1.Visible = false;
        }

        private void ButtonTransaction_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonTransaction.Height;
            panelStats.Top = buttonTransaction.Top;

            tollManagement11.Visible = false;
            userList1.Visible = false;
            transactionList1.Visible = true;
            managementSettings1.Visible = false;
        }

        private void ButtonSettings_Click(object sender, EventArgs e)
        {
            panelStats.Height = buttonSettings.Height;
            panelStats.Top = buttonSettings.Top;

            tollManagement11.Visible = false;
            userList1.Visible = false;
            transactionList1.Visible = false;
            managementSettings1.Visible = true;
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

      /*  private void ButtonToll_Click(object sender, EventArgs e)
        {

        }*/

        private void tollManagement11_Load(object sender, EventArgs e)
        {

        }
    }
}
