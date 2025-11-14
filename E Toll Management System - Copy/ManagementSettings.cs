using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace E_Toll_Management_System
{

    public partial class ManagementSettings : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public ManagementSettings()
        {
            InitializeComponent();
        }

        private void txtMNewPass_TextChanged(object sender, EventArgs e)
        {
            if (txtMConfirmPass.Text != txtMNewPass.Text)
            {
                lblPassMatch.Visible = true;
                return;
            }
            else
            {
                lblPassMatch.Visible = false;
            }
        }

        private void txtConfirmPass_TextChanged(object sender, EventArgs e)
        {
            if (txtMConfirmPass.Text != txtMNewPass.Text)
            {
                lblPassMatch.Visible = true;
                return;
            }
            else
            {
                lblPassMatch.Visible = false;
            }
        }

        private void buttonMSubmit_Click(object sender, EventArgs e)
        {
            if (txtMCurrentPass.Text != "" && txtMConfirmPass.Text != "" && txtMNewPass.Text != "")
            {
                String opass = txtMCurrentPass.Text;
                String npass = txtMNewPass.Text;

                try
                {
                    myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                    conn = new SqlConnection(myconnstrng);
                    conn.Open();
                    String query = "update Employee set [EPass]=@Npass where EPass=@pass";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@pass", opass);
                    cmd.Parameters.AddWithValue("@Npass", npass);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Update Successful");
                }

                catch (Exception ex)
                {
                    //MessageBox.Show(ex.Message);
                    MessageBox.Show("Enter valid password");
                }
                finally
                {
                    conn.Close();
                }

            }
            else
            {
                MessageBox.Show("Please fillup all informations", "Note");
            }
        }
    }
}
