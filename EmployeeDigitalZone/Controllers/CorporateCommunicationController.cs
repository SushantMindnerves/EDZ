using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeDigitalZone.Controllers
{
    public class CorporateCommunicationController : Controller
    {
        // GET: CorporateCommunication
        public ActionResult Index()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); 
            }
            return View();
        }

        public ActionResult PowerPointTemplate()
        {
            return View();
        }

    }
}