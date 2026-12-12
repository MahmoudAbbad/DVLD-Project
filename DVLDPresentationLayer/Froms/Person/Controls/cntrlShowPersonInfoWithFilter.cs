using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDPresentationLayer.Froms.Person.Controls
{
    public partial class cntrlShowPersonInfoWithFilter : UserControl
    {
        public delegate void PersonIdDelegate(int PersonID);
        public event PersonIdDelegate OnPersonSelected;
        public cntrlShowPersonInfoWithFilter()
        {
            InitializeComponent();
            _LoadDefaultSettings();
        }

        private void _LoadDefaultSettings()
        {
            cbFilter.SelectedIndex = 0;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            frmAddNewPerson frm = new frmAddNewPerson(-1);
            frm.ShowDialog();

        }

        private void tbSearchValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)//search by person id
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnFindPerson_Click(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                if(cntrlShowPersonInfo1.LoadPersonInfoByPersonId(tbSearchValue.Text.Trim().Length > 0 ? Convert.ToInt32(tbSearchValue.Text.Trim()) : -1))
                {
                    OnPersonSelected?.Invoke(Convert.ToInt32(tbSearchValue.Text.Trim()));
                }
            }
            else if (cbFilter.SelectedIndex == 1)
            {
                int personId = cntrlShowPersonInfo1.LoadPersonInfoByNationalNo(tbSearchValue.Text.Trim());
                if (personId != -1)
                {
                    OnPersonSelected?.Invoke(personId);
                }
            }
        }

        public void DisableFilter()
        {
            gbFilter.Enabled = false;
        }

        public void LoadPersonInfo(int personId)
        {
         if(personId> 0)
            {
                cntrlShowPersonInfo1.LoadPersonInfoByPersonId(personId);
            }
        }
    }
}
