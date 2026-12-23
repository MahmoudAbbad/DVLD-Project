using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDPresentationLayer.Froms.Tests
{
    public partial class frmUpdateTestType : Form
    {
        private int _ID;
        private string _Title;
        private string _Description;
        private decimal _Fees;


        public frmUpdateTestType()
        {
            InitializeComponent();
        }

        private void _LoadDataToControls()
        {
            lblID.Text = _ID.ToString();
            tbTitle.Text = _Title;
            tbFees.Text = _Fees.ToString();
            textBox1.Text = _Description;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Description is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(tbFees.Text, out decimal fees) || fees < 0)
            {
                MessageBox.Show("Please enter valid fees.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool result = new DVLDBusinessLogicLayer.clsManageTestTypes().UpdateTestType(_ID, tbTitle.Text, textBox1.Text, Convert.ToDecimal(tbFees.Text));
            if (result)
            {
                MessageBox.Show("Test type updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update test type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void SetInitialValues(int ID, string Title, string Description, decimal Fees)
        {
            _ID = ID;
            _Title = Title;
            _Description = Description;
            _Fees = Fees;
            _LoadDataToControls();
        }
    }
}
