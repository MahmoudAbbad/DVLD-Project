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
    }
}
