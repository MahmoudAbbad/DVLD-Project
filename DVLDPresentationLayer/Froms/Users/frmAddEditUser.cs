using DVLDBusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDPresentationLayer.Froms.Users
{
    public partial class frmAddEditUser : Form
    {
        private int _userId = -1;
        private int _personId = -1;
        private clsUsers _user = new clsUsers(); // الافتراضي: يوزر جديد (Add Mode)

        public frmAddEditUser(int userId)
        {
            InitializeComponent();
            _LoadData(userId);
        }

        private void _ChangeFormTitle()
        {
            if (_userId == -1)
            {
                lblTitle.Text = "Add New User";
            }
            else
            {
                lblTitle.Text = "Update User";
            }
        }

        private void _LoadData(int userId)
        {
            _userId = userId;

            if (_userId > 0)
            {
                clsUsers foundUser = clsUsers.Find(_userId);

                if (foundUser == null)
                {
                    MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _userId = -1; // رجّعه Add Mode
                }
                else
                {
                    _user = foundUser;
                    _personId = _user.userInfo.PersonID;
                    lblUserID.Text = _userId.ToString();
                    tbUserName.Text = _user.userInfo.UserName;
                    tbPassword.Text = _user.userInfo.Password;
                    tbConfirmPassword.Text = _user.userInfo.Password;
                    cbIsActive.Checked = _user.userInfo.IsActive;
                    cntrlShowPersonInfoWithFilter1.LoadPersonInfo(_personId);
                    cntrlShowPersonInfoWithFilter1.DisableFilter();
                }
            }

            _ChangeFormTitle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_personId > 0)
            {
                tabControl1.SelectedIndex = 1;
            }
            else
            {
                MessageBox.Show("Please select a person first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private bool _CheckIfAllDataValid()
        {
            return _personId > 0 && tbUserName.Text.Trim().Length > 0 && tbPassword.Text.Trim().Length > 0 && tbPassword.Text.Trim() == tbConfirmPassword.Text.Trim();
        }

        private void _UpdateLabelByUserId()
        {
            lblUserID.Text = _userId.ToString();
        }

        private bool _IsNoDataChanged()
        {
            return _user.userInfo.UserName == tbUserName.Text.Trim() &&
                   _user.userInfo.Password == tbPassword.Text.Trim() &&
                   _user.userInfo.IsActive == cbIsActive.Checked &&
                   _user.userInfo.PersonID == _personId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_userId > 0 && _IsNoDataChanged())
            {
                MessageBox.Show("No changes detected.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!_CheckIfAllDataValid())
            {
                MessageBox.Show("Please fill all required fields and ensure passwords match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _user.userInfo.PersonID = _personId;
            _user.userInfo.UserName = tbUserName.Text.Trim();
            _user.userInfo.Password = tbPassword.Text.Trim();
            _user.userInfo.IsActive = cbIsActive.Checked;

            if (_user.Save())
            {
                MessageBox.Show("Data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // بعد أول Save ناجح صار اليوزر موجود، فالفورم بتتحول لوضع Update
                _userId = _user.userInfo.UserID;
                _UpdateLabelByUserId();
                _ChangeFormTitle();
                cntrlShowPersonInfoWithFilter1.DisableFilter();
            }
            else
            {
                MessageBox.Show("Failed to save data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cntrlShowPersonInfoWithFilter1_OnPersonSelected(int PersonID)
        {
            _personId = PersonID;
        }

        private void tbUserName_Validated(object sender, EventArgs e)
        {
            if (tbUserName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbUserName, "Username cannot be empty.");
            }
            else
            {
                errorProvider1.SetError(tbUserName, string.Empty);
            }
        }

        private void tbPassword_Validated(object sender, EventArgs e)
        {
            if (tbPassword.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbPassword, "Password cannot be empty.");
            }
            else
            {
                errorProvider1.SetError(tbPassword, string.Empty);
            }
        }

        private void tbConfirmPassword_Validated(object sender, EventArgs e)
        {
            if (tbConfirmPassword.Text.Trim() != tbPassword.Text.Trim())
            {
                errorProvider1.SetError(tbConfirmPassword, "Passwords do not match.");
            }
            else
            {
                errorProvider1.SetError(tbConfirmPassword, string.Empty);
            }
        }
    }
}