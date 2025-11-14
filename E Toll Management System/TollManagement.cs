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
    public partial class TollManagement : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public TollManagement()
        {
            InitializeComponent();
        }

        private void TollManagement_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }

        private void Initialize()
        {
            txtPlaceName.Text = txtTollFee.Text = txtNewPlace.Text = txtNewToll.Text = txtSearch.Text = "";
            try
            {
                string query = "select * from Toll";
                DataTable dt = DataAccess.Data(query);
                cmbDeletePlace.DataSource = dt;
                cmbDeletePlace.DisplayMember = "PlaceName";
                cmbDeletePlace.ValueMember = "TollID";
                cmbDeletePlace.SelectedItem = null;

                cmbCurrentName.DataSource = dt;
                cmbCurrentName.DisplayMember = "PlaceName";
                cmbCurrentName.ValueMember = "TollID";
                cmbCurrentName.SelectedItem = null;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.LoadTMInfos();
        }

        private void LoadTMInfos()
        {
            try
            {
                string query = "select TollID,PlaceName,TollFee,VehicleType from Toll";
                if (string.IsNullOrEmpty(txtSearch.Text) == false)
                {
                    query += " where PlaceName like '%" + txtSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridTollList.AutoGenerateColumns = false;
                dataGridTollList.DataSource = dt;
                dataGridTollList.Refresh();
                dataGridTollList.ClearSelection();
                dataGridTollList.Columns[0].DataPropertyName = "TollID";
                dataGridTollList.Columns[1].DataPropertyName = "PlaceName";
                dataGridTollList.Columns[2].DataPropertyName = "TollFee";
                dataGridTollList.Columns[3].DataPropertyName = "VehicleType";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAddToll_Click(object sender, EventArgs e)
        {
            if(txtPlaceName.Text !=null && txtTollFee.Text != null)
            {
                String pname = txtPlaceName.Text;
                String vt = cmbVT.SelectedItem.ToString();
                float tf;
                bool t = float.TryParse(txtTollFee.Text, out tf);
                if (t == false)
                {
                    MessageBox.Show("Insert valid Toll Fee");
                }
                else
                {
                    try
                    {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();
                        String query = "insert into Toll([PlaceName],[TollFee],[VehicleType]) values(@PlaceName,@TollFee,@VehicleType)";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@PlaceName", pname);
                        cmd.Parameters.AddWithValue("@TollFee", tf);
                        cmd.Parameters.AddWithValue("@VehicleType", vt);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Insert Successful");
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
                MessageBox.Show("Insert all values");
            }

            this.LoadTMInfos();
        }

        private void buttonManageToll_Click(object sender, EventArgs e)
        {
            if (txtNewPlace.Text != null && txtNewToll.Text != null && cmbCurrentName.SelectedItem.ToString() != null && cmbVT2.SelectedItem.ToString() != null)
            {
                String pname = txtNewPlace.Text;
                String vt = cmbVT2.SelectedItem.ToString();
                String cname = cmbCurrentName.SelectedItem.ToString();
                float tf;

                bool p = float.TryParse(txtNewToll.Text, out tf);
                if (p == false)
                {
                    MessageBox.Show("Insert valid Toll Fee");
                }
                else
                {
                    try
                    {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();

                        var id = Convert.ToInt32(cmbCurrentName.SelectedIndex.ToString());

                        String query = "update Toll set [PlaceName]=@Place_Name,[TollFee]=@TollFee,[VehicleType]=@VehicleType where [TollID]=@Tid";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@Place_Name", pname);
                        cmd.Parameters.AddWithValue("@TollFee", tf);
                        cmd.Parameters.AddWithValue("@VehicleType", vt);
                        cmd.Parameters.AddWithValue("@Tid", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Update Successful");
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

            this.LoadTMInfos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String pname = cmbDeletePlace.SelectedIndex.ToString();
            if(pname != null)
            {
                try
                {
                    myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                    conn = new SqlConnection(myconnstrng);
                    conn.Open();
                    String query = "delete from Toll where PlaceName=@pl";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pl", pname);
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
            this.LoadTMInfos();
        }
    }
}
