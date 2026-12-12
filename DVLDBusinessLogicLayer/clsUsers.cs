using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLDDataAccessLayer.Users;

namespace DVLDBusinessLogicLayer
{
    public class clsUsers
    {
        private enum enMode
        {
            AddNewUser = 1,
            UpdateUser = 2
        }

        private enMode _Mode;

        public clsUserEntity userInfo = new clsUserEntity();

        // كونستركتور فاضي: يوزر جديد -> Add Mode
        public clsUsers()
        {
            userInfo.UserID = -1;
            userInfo.PersonID = -1;
            userInfo.UserName = string.Empty;
            userInfo.Password = string.Empty;
            userInfo.IsActive = false;

            _Mode = enMode.AddNewUser;
        }

        // private: ما بينعمل منه object إلا عن طريق Find -> Update Mode
        private clsUsers(int UserId, int Personid, string UserName, string Password, bool IsActive)
        {
            userInfo.UserID = UserId;
            userInfo.PersonID = Personid;
            userInfo.UserName = UserName;
            userInfo.Password = Password;
            userInfo.IsActive = IsActive;

            _Mode = enMode.UpdateUser;
        }

        public static clsUsers Find(int UserId)
        {
            clsUserEntity user = clsUsersDataAccess.FindUserByID(UserId);

            if (user == null)
                return null;

            return new clsUsers(user.UserID, user.PersonID, user.UserName, user.Password, user.IsActive);
        }

        private bool _AddNewUser()
        {
            userInfo.UserID = clsUsersDataAccess.AddNewUser(userInfo);
            return userInfo.UserID != -1;
        }

        private bool _UpdateUser()
        {
            return clsUsersDataAccess.UpdateUser(userInfo);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNewUser:
                    if (_AddNewUser())
                    {
                        _Mode = enMode.UpdateUser; // بعد الإضافة، أي Save جاي بيكون Update
                        return true;
                    }
                    return false;

                case enMode.UpdateUser:
                    return _UpdateUser();
            }

            return false;
        }

        public clsUserEntity CheckIfUserNameAndPassTrue(string UserName, string Password)
        {
            return (clsUsersDataAccess.FindUserByUserNameAndPass(UserName, Password));
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersDataAccess.GetAllUsers();
        }

        public static bool DeleteUserByUserId(int UserId)
        {
            return clsUsersDataAccess.DeleteUserByUserId(UserId);
        }

        public static string GetPasswordByUserId(int UserId)
        {
            return clsUsersDataAccess.GetPasswordByUserId(UserId);
        }

        public static bool UpdateUserPassword(int UserId, string NewPassword)
        {
            bool isUpdated = clsUsersDataAccess.UpdatePassword(UserId, NewPassword);
            if (UserId == clsGlobalUserInfo.CurrentUser.userInfo.UserID)
            {
                clsGlobalUserInfo.SetCurrentUser(clsUsersDataAccess.FindUserByID(UserId));
            }
            return isUpdated;
        }
    }
}