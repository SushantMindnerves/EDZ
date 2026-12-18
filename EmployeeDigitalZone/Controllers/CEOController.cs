using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone.Controllers
{
    public class CEOController : Controller
    {
        // GET: CEO
        public ActionResult Index()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            string year = DateTime.Now.Year.ToString();
            ViewBag.CEOCount=GetCEO_COUNT(year);
            ViewBag.CHROCount = GetCHRO_COUNT(year);
            ViewBag.Month = GetMonthList();
            ViewBag.Year = GetYearList();

            return View();
        }

        public List<CEO_Count> GetCHRO_COUNT(string year=null,string month = null)
        {
            List<CEO_Count> chro_Counts = new List<CEO_Count>();
            DBConnectionHRWork hRWorkConn=new DBConnectionHRWork();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@year", SqlDbType=SqlDbType.VarChar, Value=year },
              new SqlParameter { ParameterName="@month", SqlDbType=SqlDbType.VarChar, Value=month },
            };
            DataTable dt=hRWorkConn.ExecuteReader("GET_CHRO_Connect_Count", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        CEO_Count _ceo = new CEO_Count();                       
                        _ceo.year = dr["Year"].ToString();  
                        _ceo.month = dr["Month"].ToString();  
                        _ceo.count = dr["Count"].ToString();
                        chro_Counts.Add(_ceo);
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return chro_Counts;
        }
   
        public List<CEO_Count> GetCEO_COUNT(string year = null, string month = null)
        {
            List<CEO_Count> cEO_Counts = new List<CEO_Count>();
            DBConnectionHRWork hRWorkConn=new DBConnectionHRWork();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@year", SqlDbType=SqlDbType.VarChar, Value=year },
              new SqlParameter { ParameterName="@month", SqlDbType=SqlDbType.VarChar, Value=month },
            };
            DataTable dt=hRWorkConn.ExecuteReader("GET_CEO_Connect_Count", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        CEO_Count _ceo = new CEO_Count();                       
                        _ceo.year = dr["Year"].ToString();  
                        _ceo.month = dr["Month"].ToString();  
                        _ceo.count = dr["Count"].ToString();  
                        cEO_Counts.Add(_ceo);
                    }
                }
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
            }
            return cEO_Counts;
        }

        public JsonResult GetCEO_COUNTJSON(string year = null, string month = null)
        {
            List<CEO_Count> cEO_Counts = GetCEO_COUNT(year,month);            
            return Json(cEO_Counts, JsonRequestBehavior.AllowGet);            
        }

        public JsonResult GetCHRO_COUNTJSON(string year = null, string month = null)
        {
            List<CEO_Count> chro_Counts = GetCHRO_COUNT(year, month);
            return Json(chro_Counts, JsonRequestBehavior.AllowGet);
        }

        public FileResult DownloadCEOExcel(string year = null, string month = null)
        {
            string FileName = "G_CEO_DUMP_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            DBConnectionHRWork hRWorkConn = new DBConnectionHRWork();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@year", SqlDbType=SqlDbType.VarChar, Value=year },
              new SqlParameter { ParameterName="@month", SqlDbType=SqlDbType.VarChar, Value=month },
            };            
            var gv = new GridView();
            gv.DataSource = hRWorkConn.ExecuteReader("GET_CEO_Connect_Count", lstparam);
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
        

        public FileResult DownloadCHROExcel(string year = null, string month = null)
        {
            string FileName = "G_CHRO_DUMP_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            DBConnectionHRWork hRWorkConn = new DBConnectionHRWork();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@year", SqlDbType=SqlDbType.VarChar, Value=year },
              new SqlParameter { ParameterName="@month", SqlDbType=SqlDbType.VarChar, Value=month },
            };            
            var gv = new GridView();
            gv.DataSource = hRWorkConn.ExecuteReader("GET_CHRO_Connect_Count", lstparam);
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }

        public List<SelectListItem> GetMonthList()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();

            for (int i = 1; i <= 12; i++)
            {
                selectListItems.Add(new SelectListItem
                {
                    Text = new DateTime(1, i, 1).ToString("MMMM"),
                    Value = i.ToString()
                });
            }

            return selectListItems;
        }

        public List<SelectListItem> GetYearList()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();
            int currentYear = DateTime.Now.Year;

            for (int year = 2020; year <= currentYear; year++)
            {
                selectListItems.Add(new SelectListItem
                {
                    Text = year.ToString(),
                    Value = year.ToString(),
                    Selected = (year == currentYear)
                });
            }

            return selectListItems;
        }

    }
}