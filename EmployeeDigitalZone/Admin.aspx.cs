using BAL;
using EmployeeDigitalZone.Models;
using Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class Admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void lnkUpload_Click(object sender, EventArgs e)
        {
            if (fileuploadcontrol.HasFile)
            {
                string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["CardInsurance"].ToString();
                string fileNameWithOutExt = string.Empty;
                string fileNamExt = string.Empty;
                int count = fileuploadcontrol.PostedFiles.Count;
                foreach (HttpPostedFile uploadedFile in fileuploadcontrol.PostedFiles)
                {
                    fileNameWithOutExt = Path.GetFileNameWithoutExtension(uploadedFile.FileName);
                    fileNamExt = Path.GetExtension(uploadedFile.FileName);

                    string sPath = string.Format("{0}{1}{2}", AttachmentFolder, fileNameWithOutExt, fileNamExt);
                    if (!File.Exists(sPath))
                        SaveFileDB(uploadedFile);
                    uploadedFile.SaveAs(sPath);
                }
            }
        }

        private void SaveFileDB(HttpPostedFile attachment)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string AttachWithoutExt = Path.GetFileNameWithoutExtension(attachment.FileName);
            string[] attach = AttachWithoutExt.Split('-');
            Attachment objAttach = new Attachment();
            objAttach.FileName = attachment.FileName;
            objAttach.DomainId = attach[0];
            objAttach.RefName = attach[1];
            objAttach.ActionBy = Convert.ToString(user.DomainID);
            UserMst_BAL obj = new UserMst_BAL();
            obj.UploadAttachment(objAttach);
        }
    }
}