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
    public partial class Employee : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public Employee()
        {
            InitializeComponent();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }

        private void Initialize()
        {
            txtEmpNameAdd.Text = txtEmpName.Text = txbUserName.Text = txtEmpCPass.Text = txtEmpSearch.Text = txtPhoneEmp.Text = txbID.Text = txtPassEmp.Text = "";
            dateTimeEmpDOB.Text = DateTime.Now.ToString();
            this.LoadEmpInfos();
        }

        private void LoadEmpInfos()
        {
            try
            {
                string query = "select EID,EName,EDOB,EPN,EUserName,EPass from Employee";
                if (string.IsNullOrEmpty(txtEmpSearch.Text) == false)
                {
                    query += " where EName like '%" + txtEmpSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridEmpList.AutoGenerateColumns = false;
                dataGridEmpList.DataSource = dt;
                dataGridEmpList.Refresh();
                dataGridEmpList.ClearSelection();
                dataGridEmpList.Columns[0].DataPropertyName = "EID";
                dataGridEmpList.Columns[1].DataPropertyName = "EName";
                dataGridEmpList.Columns[2].DataPropertyName = "EDOB";
                dataGridEmpList.Columns[3].DataPropertyName = "EPN";
                dataGridEmpList.Columns[4].DataPropertyName = "EUserName";
                dataGridEmpList.Columns[5].DataPropertyName = "EPass";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dataGridEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string id = dataGridEmpList.Rows[e.RowIndex].Cells["dgvID"].Value.ToString();
            this.LoadEmpInfo(id);
        }

        private void LoadEmpInfo(String id)
        {
            string query = "select * from Employee where EID=" + id;
            DataTable dt = DataAccess.Data(query);
            txbID.Text = dt.Rows[0]["EID"].ToString();
            txtEmpNameAdd.Text = dt.Rows[0]["EName"].ToString();
            txtEmpName.Text = dt.Rows[0]["EName"].ToString();
            txtPassEmp.Text = dt.Rows[0]["EPass"].ToString();
            dateTimeEmpDOB.Text = dt.Rows[0]["EDOB"].ToString();
            txtPhoneEmp.Text = dt.Rows[0]["EPN"].ToString();
            txbUserName.Text = dt.Rows[0]["EUserName"].ToString();
        }

        private void txtPassEmp_TextChanged(object sender, EventArgs e)
        {
            if (txtPassEmp.Text != txtEmpCPass.Text)
            {
                labelInvalidPass.Visible = true;

                return;
            }
            else
            {
                labelInvalidPass.Visible = false;
            }
        }


        private void txtEmpCPass_TextChanged(object sender, EventArgs e)
        {
            if (txtPassEmp.Text != txtEmpCPass.Text)
            {
                labelInvalidPass.Visible = true;

                return;
            }
            else
            {
                labelInvalidPass.Visible = false;
            }
        }

        private void txtPhoneEmp_TextChanged(object sender, EventArgs e)
        {
            if (txtPhoneEmp.Text.Length != 11)
            {
                labelInvalidPhone.Visible = true;
            }
            else
            {
                labelInvalidPhone.Visible = false;
            }
        }

        private void NewEmpInfo()
        {
            if (txtEmpNameAdd.Text != "" && txbUserName.Text != "" && txtPassEmp.Text != "" && txtPhoneEmp.Text != "")
            {
                String fname = txtEmpNameAdd.Text;
                String uname = txbUserName.Text;
                String pass = txtPassEmp.Text;
                DateTime dob = Convert.ToDateTime(dateTimeEmpDOB.Text);
                int phone;
                bool p = Int32.TryParse(txtPhoneEmp.Text, out phone);
                if (p == false)
                {
                    labelInvalidPhone.Visible = true;
                }
                else
                {
                    labelInvalidPhone.Visible = false;
                    try
                    {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();

                        String query = "insert into Employee([EUserName],[EPass],[EName],[EPN],[EDOB]) values(@User_Name,@EPass,@Full_Name,@EPhoneNo,@EDob)";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@User_Name", uname);
                        cmd.Parameters.AddWithValue("@EPass", pass);
                        cmd.Parameters.AddWithValue("@Full_Name", fname);
                        cmd.Parameters.AddWithValue("@EPhoneNo", phone);
                        cmd.Parameters.AddWithValue("@EDob", dob);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Insert Successful");
                        this.Initialize();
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
                MessageBox.Show("Please fillup all informations", "Note");
            }
            this.LoadEmpInfos();
        }

        private void UpdateEmpInfo(string id)
        {
            if (txtEmpNameAdd.Text != null && txbUserName.Text != null && txtPassEmp.Text != null && txtPhoneEmp.Text != null)
            {
                String fname = txtEmpNameAdd.Text;
                String uname = txbUserName.Text;
                String pass = txtPassEmp.Text;
                DateTime dob = Convert.ToDateTime(dateTimeEmpDOB.Text);
                int phone;
                bool p = Int32.TryParse(txtPhoneEmp.Text, out phone);
                if (p == false)
                {
                    labelInvalidPhone.Visible = true;
                }
                else
                {
                    labelInvalidPhone.Visible = false;
                    try
                    {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();

                        String query = "update Employee set [EUserName]=@User_Name,[EPass]=@EPass,[EName]=@Full_Name,[EPN]=@EPhoneNo,[EDOB]=@EDob where EID=@EID";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@EID", id);
                        cmd.Parameters.AddWithValue("@User_Name", uname);
                        cmd.Parameters.AddWithValue("@EPass", pass);
                        cmd.Parameters.AddWithValue("@Full_Name", fname);
                        cmd.Parameters.AddWithValue("@EPhoneNo", phone);
                        cmd.Parameters.AddWithValue("@EDob", dob);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Update Successful");
                        this.Initialize();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                MessageBox.Show("Please fillup all informations", "Note");
            }
            this.LoadEmpInfos();
        }

        private void buttonAddEmp_Click(object sender, EventArgs e)
        {
            String id = txbID.Text;
            if(id != "")
            {
                UpdateEmpInfo(id);
            }
            else
            {
                NewEmpInfo();

            }
        }

        private void buttonSearchEmp_Click(object sender, EventArgs e)
        {
            LoadEmpInfos();
        }

        private void buttonDelEmp_Click(object sender, EventArgs e)
        {
            String id = txbID.Text;
            if (id != "")
            {
                try
                {
                    myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                    conn = new SqlConnection(myconnstrng);
                    conn.Open();
                    String query = "delete from Employee where EID=@EID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EID", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Delete Successful");
                    //MessageBox.Show(id);
                    this.Initialize();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    MessageBox.Show("DB Error");
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a row fisrt");
            }
        }
    }
}
