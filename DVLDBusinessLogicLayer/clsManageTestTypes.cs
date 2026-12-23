using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLogicLayer
{
    public class clsManageTestTypes
    {
        public DataTable GetTestTypes()
        {
            return DVLDDataAccessLayer.Tests.clsManageTestTypes.GetTestTypes();
        }

        public bool UpdateTestType(int testTypeID, string title, string description, decimal fees)
        {
            return DVLDDataAccessLayer.Tests.clsManageTestTypes.UpdateTestType(testTypeID, title, description, fees);
        }
    }
}
