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
    public partial class FormSignIn : Form
    {
        public FormSignIn()
        {
            InitializeComponent();
        }

        private void LabelExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ButtonSignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormSignUp signUp = new FormSignUp();
            signUp.ShowDialog();
            this.Close();
            
        }

        private void ButtonSignIn_Click(object sender, EventArgs e)
        {
            if(txtUserName.Text != "" && txtPassword.Text != "")
            {
                String query = "select * from UserInfo where [User_Name] ='" + txtUserName.Text + "' and [UPass]='" + txtPassword.Text + "';";
                String q = "select * from Employee where [EUserName] ='" + txtUserName.Text + "' and [EPass]='" + txtPassword.Text + "';";
                String q2 = "select * from Admin where [AUserName] ='" + txtUserName.Text + "' and [APass]='" + txtPassword.Text + "';";
                DataTable dt = DataAccess.Data(query);
                DataTable dt2 = DataAccess.Data(q);
                DataTable dt3 = DataAccess.Data(q2);
                if (dt.Rows.Count == 1)
                {
                    this.Hide();
                    UserForm user = new UserForm();
                    user.ShowDialog();
                    this.Close();
                }

                else if (dt2.Rows.Count == 1)
                {
                    this.Hide();
                    ManagementForm management = new ManagementForm();
                    management.ShowDialog();
                    this.Close();
                }

                else if (dt3.Rows.Count == 1)
                {
                    this.Hide();
                    AdminForm admin = new AdminForm();
                    admin.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong User Name or Password");
                }
            }
            
            else
            {
                MessageBox.Show("Please fillup all the information");
            }
        }
    }
}
