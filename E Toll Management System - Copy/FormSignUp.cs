using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace E_Toll_Management_System
{
    public partial class FormSignUp : Form
    {

        String myconnstrng = null;
        SqlConnection conn = null;
        public FormSignUp()
        {
            InitializeComponent();
        }


        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtCPassword.Text != txtPassword.Text) 
            {
                labelNoMatch.Visible = true;

                return;
            }
            else
            {
                labelNoMatch.Visible = false;
            }
        }


        private void txtCPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtCPassword.Text != txtPassword.Text)
            {
                labelNoMatch.Visible = true;

                return;
            }
            else
            {
                labelNoMatch.Visible = false;
            }
        }

        private void LabelExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormSignIn signUp1 = new FormSignIn();
            signUp1.ShowDialog();
            this.Close();
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormSignIn signIn = new FormSignIn();
            signIn.ShowDialog();
            this.Close();
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            if (txtUName.Text != "" && txtPassword.Text != "" && txtFullName.Text != "" && txtPhoneNo.Text != "" && dateTimePickerDOB.Text != "" && (rbtnMale.Checked || rbtnFemale.Checked))
            {
                String uname = txtUName.Text;
                String pass = txtPassword.Text;
                String fname = txtFullName.Text;
                int phone;
                DateTime dob = Convert.ToDateTime(dateTimePickerDOB.Text);
                String gender = "";
                if(rbtnMale.Checked)
                {
                    gender = "Male";
                }
                else if(rbtnFemale.Checked)
                {
                    gender = "Female";
                }
                bool b = Int32.TryParse(txtPhoneNo.Text, out phone);
                if (b == false)
                {
                    labelValidNo.Visible = true;
                }
                else
                {
                    labelValidNo.Visible = false;
                    try
                    {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();

                        String query = "insert into UserInfo([User_Name],[UPass],[Full_Name],[UPhoneNo],[UDob],[Gender]) values(@User_Name,@UPass,@Full_Name,@UPhoneNo,@UDob,@Gender)";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@User_Name", uname);
                        cmd.Parameters.AddWithValue("@UPass", pass);
                        cmd.Parameters.AddWithValue("@Full_Name", fname);
                        cmd.Parameters.AddWithValue("@UPhoneNo", phone);
                        cmd.Parameters.AddWithValue("@UDob", dob);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Signup Successful");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Error");
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please fillup all informations","Note");
            }
        }

        private void txtPhoneNo_TextChanged(object sender, EventArgs e)
        {
            int p;
            bool b = Int32.TryParse(txtPhoneNo.Text, out p);
            if (txtPhoneNo.Text.Length != 11)
            {
                labelValidNo.Visible = true;
            }
            else
            {
                labelValidNo.Visible = false;
            }
        }
    }
}
