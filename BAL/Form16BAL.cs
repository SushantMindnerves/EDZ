using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BAL
{
    public class Form16BAL
    {
        public Boolean CreateForm16Request(string DomainId, int FIYEAR)
        {
            Boolean response = false;
            try
            {
                Form16DAL objDAL = new Form16DAL();
                response = objDAL.CreateForm16Request(DomainId, FIYEAR);
            }
            catch (Exception ex)
            {
                response = false;
            }
            return response;
        }
    }
}
