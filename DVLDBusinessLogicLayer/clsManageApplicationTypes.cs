using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLogicLayer
{
    public class clsManageApplicationTypes
    {
        public DataTable GetApplicationTypes()
        {
            return DVLDDataAccessLayer.Applications.clsManageApplicationTypes.GetApplicationTypes();
        }

        public bool UpdateApplicationType(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            return DVLDDataAccessLayer.Applications.clsManageApplicationTypes.UpdateApplicationType(applicationTypeID, applicationTypeTitle, applicationFees);
        }
    }
}
