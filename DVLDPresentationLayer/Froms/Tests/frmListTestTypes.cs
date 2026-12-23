using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLDBusinessLogicLayer;
namespace DVLDPresentationLayer.Froms.Tests
{
    public partial class frmListTestTypes : Form
    {
        public frmListTestTypes()
        {
            InitializeComponent();

            _LoadData();
        }

        private void _LoadDataIntoGrid()
        {
            clsManageTestTypes manageTestTypes = new DVLDBusinessLogicLayer.clsManageTestTypes();
            DataTable dtTestTypes = manageTestTypes.GetTestTypes();
            dgvTestTypes.DataSource = dtTestTypes;

            dgvTestTypes.Columns["ID"].Width = 100;
            dgvTestTypes.Columns["Title"].Width = 200;
            dgvTestTypes.Columns["Description"].Width = 350;
            dgvTestTypes.Columns["Fees"].Width = 100;
        }

        private void _LoadData()
        {
            _LoadDataIntoGrid();
            lblResult.Text = dgvTestTypes.RowCount.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvTestTypes.RowCount<=0)
            {
                MessageBox.Show("No Data to Edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int ID = Convert.ToInt32(dgvTestTypes.CurrentRow.Cells["ID"].Value);
            string Title = dgvTestTypes.CurrentRow.Cells["Title"].Value.ToString() ?? string.Empty;
            string Description = dgvTestTypes.CurrentRow.Cells["Description"].Value.ToString() ?? string.Empty;
            decimal Fees = Convert.ToDecimal(dgvTestTypes.CurrentRow.Cells["Fees"].Value);

            using(frmUpdateTestType frm = new frmUpdateTestType())
            {
                frm.SetInitialValues(ID, Title, Description, Fees);
                frm.ShowDialog();
            }

            _LoadData();
        }
    }
}
