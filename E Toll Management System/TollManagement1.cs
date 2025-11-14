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
    public partial class TollManagement1 : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public TollManagement1()
        {
            InitializeComponent();
        }

        private void TollManagement1_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }
        private void Initialize()
        {
            txtPlaceName.Text = txtTollFee.Text = txtNewPlace.Text = txtNewToll.Text = txtTollList.Text = "";
            cmbVT.SelectedItem = null; cmbVT2.SelectedItem = null;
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
            catch (Exception ex)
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
                if (string.IsNullOrEmpty(txtTollList.Text) == false)
                {
                    query += " where PlaceName like '%" + txtTollList.Text + "%'";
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
            if (txtPlaceName.Text != "" && txtTollFee.Text != "")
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
                MessageBox.Show("Insert all values");
            }

            this.LoadTMInfos();
        }

        private void buttonManageToll_Click(object sender, EventArgs e)
        {
            if (txtNewPlace.Text != "" && txtNewToll.Text != "" && cmbCurrentName.SelectedItem != null && cmbVT2.SelectedItem != null)
            {
                String pname = txtNewPlace.Text;
                String vt = cmbVT2.SelectedItem.ToString();
                String cname = cmbCurrentName.Text;//SelectedItem.ToString();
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

                       // var id = cmbCurrentName.SelectedItem.ToString());

                        String query = "update Toll set [PlaceName]=@NPlace_Name,[TollFee]=@TollFee,[VehicleType]=@VehicleType where [PlaceName]=@PlaceName and VehicleType=@CVehicleType";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@NPlace_Name", pname);
                        cmd.Parameters.AddWithValue("@TollFee", tf);
                        cmd.Parameters.AddWithValue("@VehicleType", vt);
                        cmd.Parameters.AddWithValue("@PlaceName", cname);
                        cmd.Parameters.AddWithValue("@CVehicleType", vt);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Update Successful");
                        MessageBox.Show(cname);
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

            this.LoadTMInfos();
        }

        private void btnDeleteToll_Click(object sender, EventArgs e)
        {
            String pname = cmbDeletePlace.Text;
            if (pname != "")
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

        private void btnSubmitToll_Click(object sender, EventArgs e)
        {
            this.LoadTMInfos();
        }
    }
}
