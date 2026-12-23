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

            _LoadFormData();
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

        private void _LoadFormData()
        {
            _LoadDataIntoGrid();
            lblResult.Text = dgvTestTypes.RowCount.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
