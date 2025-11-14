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

    public partial class Settings : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public Settings()
        {
            InitializeComponent();
        }

        private void txtNewPass_TextChanged(object sender, EventArgs e)
        {
            if( txtConfirmPass.Text != txtNewPass.Text)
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
            if (txtConfirmPass.Text != txtNewPass.Text )
            {
                lblPassMatch.Visible = true;
                return;
            }
            else
            {
                lblPassMatch.Visible = false;
            }
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            if (txtCurrentPass.Text != "" && txtConfirmPass.Text != "" && txtNewPass.Text != "")
            {
                String opass = txtCurrentPass.Text;
                String npass = txtNewPass.Text;

                try
                {
                    myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                    conn = new SqlConnection(myconnstrng);
                    conn.Open();
                    String query = "update UserInfo set [UPass]=@Npass where UPass=@pass";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@pass", opass);
                    cmd.Parameters.AddWithValue("@Npass", npass);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Update Successful");
                }
                
                catch(Exception ex)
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
