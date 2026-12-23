using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLDPresentationLayer.Froms.Applications.ManageApplicationTypes;

namespace DVLDPresentationLayer.Froms.Applications
{
    public partial class frmManageApplicationTypes : Form
    {
        public frmManageApplicationTypes()
        {
            InitializeComponent();
            _LoadData();
        }

        private void _LoadDataToGridView()
        {
            DataTable dt = new DVLDBusinessLogicLayer.clsManageApplicationTypes().GetApplicationTypes();

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["ID"].Width = 100;
            dataGridView1.Columns["Title"].Width = 350;
            dataGridView1.Columns["Fees"].Width = 100;
        }
        private void _LoadData()
        {
            _LoadDataToGridView();
            lblResult.Text = dataGridView1.RowCount.ToString();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("No Data to Edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
            string title = dataGridView1.CurrentRow.Cells["Title"].Value.ToString() ?? string.Empty;
            decimal fees = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Fees"].Value);
          
            using (frmUpdateApplicationTypes frm = new frmUpdateApplicationTypes())
            {
                frm.SetInitialValues(id, title, fees);
                frm.ShowDialog();
            }

            _LoadData();
        }
    }
}
