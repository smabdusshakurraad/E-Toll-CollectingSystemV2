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
    public partial class Toll : UserControl
    {
        String myconnstrng = null;
        SqlConnection conn = null;
        public Toll()
        {
            InitializeComponent();
        }

        private void Toll_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }
        private void Initialize()
        {
            txtPlace.Text = txtTollVNumber.Text = "";
            this.LoadTTInfos();
        }
        private void LoadTTInfos()
        {
            try
            {
                string query = "select TollID,PlaceName,TollFee,VehicleType from Toll";
                if (string.IsNullOrEmpty(txtTollSearch.Text) == false)
                {
                    query += " where PlaceName like '%" + txtTollSearch.Text + "%'";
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
            try
            {
                string query = "SELECT [PlaceName],[VehicleNumber],[Price],[Date] FROM TransactionList";
                if (string.IsNullOrEmpty(txtTransactionSearch.Text) == false)
                {
                    query += " where VehicleNumber like '%" + txtTransactionSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridTransaction.AutoGenerateColumns = false;
                dataGridTransaction.DataSource = dt;
                dataGridTransaction.Refresh();
                dataGridTransaction.ClearSelection();
                dataGridTransaction.Columns[0].DataPropertyName = "PlaceName";
                dataGridTransaction.Columns[1].DataPropertyName = "VehicleNumber";
                dataGridTransaction.Columns[2].DataPropertyName = "Price";
                dataGridTransaction.Columns[3].DataPropertyName = "Date";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonTollSearch_Click(object sender, EventArgs e)
        {
            LoadTTInfos();
        }

        private void btnTSearch_Click(object sender, EventArgs e)
        {
            LoadTTInfos();
        }

        private void buttonPay_Click(object sender, EventArgs e)
        {
            if (txtPlace.Text != "" && txtTollVNumber.Text != "" )
            {
                String pname = txtPlace.Text;
                String vn = txtTollVNumber.Text;
                String vt = "";
                DateTime dob = DateTime.Now;
                float Price;
                    try
                    {
                        myconnstrng = System.Configuration.ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
                        conn = new SqlConnection(myconnstrng);
                        conn.Open();

                        String q2 = "Select * from VehicleList where [VehicleNumber] = @VehicleNumber";
                        SqlCommand cmd1 = new SqlCommand(q2, conn);
                        cmd1.Parameters.AddWithValue("@VehicleNumber", vn);
                        DataSet ds1 = new DataSet();
                        SqlDataAdapter adp = new SqlDataAdapter(cmd1);
                        adp.Fill(ds1);
                        DataTable dt1 = ds1.Tables[0];
                        vt = dt1.Rows[0]["type"].ToString();

                        String q3 = "select * from Toll where PlaceName=@pn and VehicleType=@VehicleType";
                        SqlCommand cmd2 = new SqlCommand(q3, conn);
                        cmd2.Parameters.AddWithValue("@pn", pname);
                        cmd2.Parameters.AddWithValue("@VehicleType", vt);
                        DataSet ds2 = new DataSet();
                        SqlDataAdapter adp1 = new SqlDataAdapter(cmd2);
                        adp1.Fill(ds2);
                        DataTable dt2 = ds2.Tables[0];
                        Price = float.Parse(dt2.Rows[0]["TollFee"].ToString());

                        String query = "insert into TransactionList([UID],[PlaceName],[VehicleNumber],[Price],[Date]) values(@UID, @PlaceName, @VehicleNumber, @Price, @Date)";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@UID", 1111);
                        cmd.Parameters.AddWithValue("@PlaceName", pname);
                        cmd.Parameters.AddWithValue("@VehicleNumber", vn);
                        cmd.Parameters.AddWithValue("@Price", Price);
                        cmd.Parameters.AddWithValue("@Date", dob);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Payment Successful");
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
            this.LoadTTInfos();
        }
    }
}
