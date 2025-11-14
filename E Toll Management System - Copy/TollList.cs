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
    public partial class TollList : UserControl
    {
        public TollList()
        {
            InitializeComponent();
        }

        private void TollList_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }
        private void Initialize()
        {
            txtAdminTollSearch.Text = "";
            this.LoadTollInfos();
        }

        private void LoadTollInfos()
        {
            try
            {
                string query = "select TollID,PlaceName,TollFee,VehicleType from Toll";
                if (string.IsNullOrEmpty(txtAdminTollSearch.Text) == false)
                {
                    query += " where PlaceName like '%" + txtAdminTollSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridAdminTollList.AutoGenerateColumns = false;
                dataGridAdminTollList.DataSource = dt;
                dataGridAdminTollList.Refresh();
                dataGridAdminTollList.ClearSelection();
                dataGridAdminTollList.Columns[0].DataPropertyName = "TollID";
                dataGridAdminTollList.Columns[1].DataPropertyName = "PlaceName";
                dataGridAdminTollList.Columns[2].DataPropertyName = "TollFee";
                dataGridAdminTollList.Columns[3].DataPropertyName = "VehicleType";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAdminSearchToll_Click(object sender, EventArgs e)
        {
            LoadTollInfos();
        }
    }
}
