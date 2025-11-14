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
    public partial class Vehicle : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public Vehicle()
        {
            InitializeComponent();
        }

        private void Vehicle_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }
        private void Initialize()
        {
            txtBrandName.Text = txtVehicleModel.Text = txtVehicleNumber.Text =  "";
            comboVClass.SelectedItem = null; comboVType.SelectedItem = null;
            this.LoadVInfos();
        }
        private void LoadVInfos()
        {
            try
            {
                string query = "Select [BrandName],[Model],[VehicleNumber],[class],[type] from vehicleList";
                if (string.IsNullOrEmpty(txtSearch.Text) == false)
                {
                    query += " where [Model] like '%" + txtSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridVehicleList.AutoGenerateColumns = false;
                dataGridVehicleList.DataSource = dt;
                dataGridVehicleList.Refresh();
                dataGridVehicleList.ClearSelection();
                dataGridVehicleList.Columns[0].DataPropertyName = "BrandName";
                dataGridVehicleList.Columns[1].DataPropertyName = "Model";
                dataGridVehicleList.Columns[2].DataPropertyName = "VehicleNumber";
                dataGridVehicleList.Columns[3].DataPropertyName = "class";
                dataGridVehicleList.Columns[4].DataPropertyName = "type";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridVehicleList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string vn = dataGridVehicleList.Rows[e.RowIndex].Cells["dgvNum"].Value.ToString();
            txtVehicleNumber.Text = vn;
        }

        private void buttonAddVehicle_Click(object sender, EventArgs e)
        {
            if (txtBrandName.Text != "" && txtVehicleModel.Text != "" && txtVehicleNumber.Text != "" )
            {
                String bname = txtBrandName.Text;
                String mname = txtVehicleModel.Text;
                String num = txtVehicleNumber.Text;
                String cl = comboVClass.SelectedItem.ToString();
                String t1 = comboVType.SelectedItem.ToString();
                try
                {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();

                        String query = "insert into VehicleList([UID],[BrandName],[Model],[VehicleNumber],[class],[type]) values(@UID,@BrandName,@Model,@VehicleNumber,@class,@type)";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@UID", 1111);
                        cmd.Parameters.AddWithValue("@BrandName", bname);
                        cmd.Parameters.AddWithValue("@Model", mname);
                        cmd.Parameters.AddWithValue("@VehicleNumber", num);
                        cmd.Parameters.AddWithValue("@class", cl);
                        cmd.Parameters.AddWithValue("@type", t1);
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
            else
            {
                MessageBox.Show("Please fillup all informations", "Note");
            }
            this.LoadVInfos();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            this.LoadVInfos();
        }

        private void buttonDeleteVehicle_Click(object sender, EventArgs e)
        {
            String nm = txtVehicleNumber.Text;
            if(nm !="")
            {
                try
                {
                    myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                    conn = new SqlConnection(myconnstrng);
                    conn.Open();
                    String query = "delete from VehicleList where VehicleNumber=@VehicleNumber";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@VehicleNumber", nm);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Delete Successful");
                    //MessageBox.Show(id);
                    this.Initialize();
                }
                catch (Exception ex)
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
