using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BAL
{
    public class BCGBAL
    {
        public Boolean BCGInsertAcceptedRecord(Int32 empCode)
        {
            Boolean response = false;
            try
            {
                BCGDAL objDAL = new BCGDAL();
                response = objDAL.BCGInsertAcceptedRecord(empCode);
            }
            catch (Exception ex)
            {
                response = false;
            }
            return response;
        }

        public Boolean IsBCGAccepted(Int32 empCode)
        {
            Boolean response = false;
            try
            {
                BCGDAL objDAL = new BCGDAL();
                response = objDAL.IsBCGAccepted(empCode);
            }
            catch (Exception ex)
            {
                response = false;
            }
            return response;
        }

        public Boolean IsContractedEmp(Int32 empCode)
        {
            Boolean response = false;
            try
            {
                BCGDAL objDAL = new BCGDAL();
                response = objDAL.IsContractEmployee(empCode);
            }
            catch (Exception ex)
            {
                response = false;
            }
            return response;
        }
    }
}
