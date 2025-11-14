using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Toll_Management_System
{
    public partial class TransactionList : UserControl
    {
        public TransactionList()
        {
            InitializeComponent();
        }

        private void TransactionList_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }

        private void Initialize()
        {
            txtTransaction.Text = "";
            this.LoadTrInfos();
        }
        private void LoadTrInfos()
        {
            try
            {
                string query = "SELECT [TID],[UID],[PlaceName],[VehicleNumber],[Price],[Date] FROM TransactionList";
                if (string.IsNullOrEmpty(txtTransaction.Text) == false)
                {
                    query += " where PlaceName like '%" + txtTransaction.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridTransaction.AutoGenerateColumns = false;
                dataGridTransaction.DataSource = dt;
                dataGridTransaction.Refresh();
                dataGridTransaction.ClearSelection();
                dataGridTransaction.Columns[0].DataPropertyName = "TID";
                dataGridTransaction.Columns[1].DataPropertyName = "UID";
                dataGridTransaction.Columns[2].DataPropertyName = "PlaceName";
                dataGridTransaction.Columns[3].DataPropertyName = "VehicleNumber";
                dataGridTransaction.Columns[4].DataPropertyName = "Price";
                dataGridTransaction.Columns[5].DataPropertyName = "Date";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonSearchTransaction_Click(object sender, EventArgs e)
        {
            LoadTrInfos();
        }
    }
}
