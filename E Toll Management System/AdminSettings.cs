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
    public partial class AdminSettings : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public AdminSettings()
        {
            InitializeComponent();
        }
        private void txtANewPass_TextChanged(object sender, EventArgs e)
        {
            if (txtAConfirmPass.Text != txtANewPass.Text)
            {
                lblPassMatch.Visible = true;
                return;
            }
            else
            {
                lblPassMatch.Visible = false;
            }
        }

        private void txtAConfirmPass_TextChanged(object sender, EventArgs e)
        {
            if (txtAConfirmPass.Text != txtANewPass.Text)
            {
                lblPassMatch.Visible = true;
                return;
            }
            else
            {
                lblPassMatch.Visible = false;
            }
        }

        private void buttonASubmit_Click(object sender, EventArgs e)
        {
            if (txtACurrentPass.Text != "" && txtAConfirmPass.Text != "" && txtANewPass.Text != "")
            {
                String opass = txtACurrentPass.Text;
                String npass = txtANewPass.Text;

                try
                {
                    myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                    conn = new SqlConnection(myconnstrng);
                    conn.Open();
                    String query = "update Admin set [APass]=@Npass where APass=@pass";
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
