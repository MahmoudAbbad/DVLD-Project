using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDPresentationLayer.Froms.Applications.ManageApplicationTypes
{
    public partial class frmUpdateApplicationTypes : Form
    {
        private int _ID;
        private string _Title;
        private decimal _Fees;

        public frmUpdateApplicationTypes()
        {
            InitializeComponent();

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _LoadDataToControls()
        {
            lblID.Text = _ID.ToString();
            tbTitle.Text = _Title;
            tbFees.Text = _Fees.ToString();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(tbFees.Text, out decimal fees) || fees < 0)
            {
                MessageBox.Show("Please enter valid fees.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool result = new DVLDBusinessLogicLayer.clsManageApplicationTypes().UpdateApplicationType(_ID, tbTitle.Text, Convert.ToDecimal(tbFees.Text));
            if (result)
            {
                MessageBox.Show("Application type updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update application type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void SetInitialValues(int ID, string Title, decimal Fees)
        {
            if (ID <= 0)
            {
                MessageBox.Show("Invalid ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _ID = ID;
            _Title = Title;
            _Fees = Fees;

            _LoadDataToControls();
        }

    }
}
