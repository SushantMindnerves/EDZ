using BAL;
using EmployeeDigitalZone.DAL;
using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace EmployeeDigitalZone.Controllers
{
    public class HomeController : Controller
    {

        MobileAPKRepositoryDAL mobileAPKRepositoryDAL;

        // GET: OMS
        public HomeController()
        {
            mobileAPKRepositoryDAL = new MobileAPKRepositoryDAL();
        }

        // GET: Home
        public ActionResult Index()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            DBMethods objDB = new DBMethods();
            BCGBAL objBCGBAL = new BCGBAL();

            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            //else
            //{
            //    if (user.VorS == "S" && !string.IsNullOrEmpty(user.EmpCode))
            //    {
            //        if (objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode.ToString()))))
            //        {
            //            return View();
            //        }
            //        else
            //        {
            //            return Redirect("BCGAcknowledgement.aspx");
            //        }
            //    }
            //    else
            //    {
            //        return View();
            //    }
            //}

            return View();

        }

        public ActionResult homev3()
        {
            return View();
        }

        public ActionResult singlepost()
        {
            return View();
        }

        public ActionResult EmployeeSelfService()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true }); ;
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }

        public ActionResult CorporateServices()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true }); ;
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }

        public ActionResult BusinessApplication()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true }); ;
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }
        public ActionResult ExplorerPortal()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }
        public ActionResult Helpdesk()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }

        public ActionResult VendorDashboard()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }
        public ActionResult InternationalDashboard()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            if (!user.IsValidate)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }

        //public ActionResult MyTask(Boolean isFromOMS = false)
        //{
        //    UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
        //    if (user == null)
        //    {
        //        return RedirectToAction("Index", "Login", new { isDiffUser = true });
        //    }

        //    var tickets = mobileAPKRepositoryDAL.getMYTASK(user.DomainID);
        //    ViewBag.MYTASKLIST = tickets;
        //    ViewBag.isFromOMS = isFromOMS;

        //    return View();
        //}

        public ActionResult MyTask(Boolean isFromOMS = false, string filterType = null)
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            List<ApplicationsCountViewModel> list = new List<ApplicationsCountViewModel>();

            var tickets = mobileAPKRepositoryDAL.getMYTASK(user.DomainID);

            ApplicationsCountViewModel defaultmodel = new ApplicationsCountViewModel();
            defaultmodel.ApplicationName = "All";
            defaultmodel.Count = tickets.Count;
            list.Add(defaultmodel);

            var data = tickets.Select(x => x.Application).Distinct().ToList();
            foreach (var item in data)
            {
                ApplicationsCountViewModel model = new ApplicationsCountViewModel();
                var app = tickets.Where(x => x.Application == item.ToString()).ToList();
                model.ApplicationName = item.ToString();
                model.Count = app.Count;
                list.Add(model);
            }
            if (filterType != null)
            {
                if (filterType != "All")
                {
                    tickets = tickets.Where(x => x.Application == filterType).ToList();
                }
            }
            ViewBag.MYTASKLIST = tickets;
            ViewBag.MYTASKLISTCountwise = list;
            ViewBag.isFromOMS = isFromOMS;

            return View();
        }



        public ActionResult Logout()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                Session["__userDetails"] = null;
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            return View();
        }

        public ActionResult MDMPortals()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                Session["__userDetails"] = null;
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            return View();
        }

        public ActionResult Spectrum()
        {
            return View();
        }
        public ActionResult GLDCalender()
        {
            return View();
        }
        public ActionResult GLDCalenderFull()
        {
            return View();
        }
        public ActionResult PeopleOneManual()
        {
            return View();
        }

        public ActionResult ValidateUser()
        {
            return View();
        }

    }
}