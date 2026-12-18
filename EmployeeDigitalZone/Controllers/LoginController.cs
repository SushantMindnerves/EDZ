using BAL;
using EmployeeDigitalZone.DAL;
using EmployeeDigitalZone.Infrastructure;
using EmployeeDigitalZone.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace EmployeeDigitalZone.Controllers
{
    public class LoginController : Controller
    {
        DBMethods objDB = new DBMethods();
        ClsResponse objRes = new ClsResponse();
        public static double Lattitude = 0.0;
        public static double Longitude = 0.0;
        string LogFailed_DomainId = string.Empty;
        string LogFailed_IPAddress = string.Empty;
        string LogFailed_ErrorMsg = string.Empty;
        // GET: Login
        public ActionResult Index(bool isDiffUser = false)
        {
            UserInfoModel _userInfo = new UserInfoModel();
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"].ToString();
                TempData["ResultMessage"] = null;
                // return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            //bool isInternal = NetworkHelper.IsRequestFromInternalNetwork(Request);

            //_userInfo.DomainID = "33890";
            //_userInfo.Password= "a";
            //ValidateUser(_userInfo);

            if (!isDiffUser)
            {
                var user = HttpContext.User.Identity as WindowsIdentity;
                if (user != null)
                {
                    var userName = user.Name;
                    if (userName != null && userName != "")
                    {
                        var arr = userName.Split('\\');
                        if (arr.Length > 0)
                        {
                            _userInfo.DomainID = arr[1];
                        }
                        else
                        {
                            _userInfo.DomainID = arr[0];
                        }

                        _userInfo.Password = ConfigurationManager.AppSettings["MasterPass"].ToString();
                        UserInfoDAL objUser = new UserInfoDAL();
                        bool res = ValidateADUser(_userInfo.DomainID, _userInfo.Password);
                        if (res == true)
                        {
                            var domainId = "";
                            bool isValid = false;
                            if (Request.Cookies["UserDetails"] != null)
                            {
                                domainId = Request.Cookies["UserDetails"]["DomainId"];
                                isValid = Convert.ToBoolean(Request.Cookies["UserDetails"]["IsValid"]);
                            }

                            //if (!isValid)
                            //{
                            //    generateOTP(_userInfo);
                            //}

                            DataTable dt = objUser.CheckIsVendor(_userInfo.DomainID);
                            if (dt.Rows.Count == 0)
                                if (objUser.GetLoggedUserInfoFromHrWorkFlow(_userInfo.DomainID).DomainID != null)
                                {
                                    //if (!isValid)
                                    //{
                                    //    return RedirectToAction("ValidateOTP", "Login");
                                    //}
                                    //else
                                    //{
                                        return RedirectToAction("Index", "Home");
                                    //}
                                }
                                else
                                {
                                    //if (!isValid)
                                    //{
                                    //    return RedirectToAction("ValidateOTP", "Login");
                                    //}
                                    //else
                                    //{
                                        return RedirectToAction("VendorDashboard", "Home");
                                    //}
                                }
                            else
                            {
                                //if (!isValid)
                                //{
                                //    return RedirectToAction("ValidateOTP", "Login");
                                //}
                                //else
                                //{
                                    return RedirectToAction("Index", "Home");
                                //}
                            }
                        }
                        else
                        {
                            return RedirectToAction("Index", "Login", new { isDiffUser = true });
                        }
                    }
                    else
                    {
                        return RedirectToAction("Index", "Login", new { isDiffUser = true });
                    }
                }
                else
                {
                    return RedirectToAction("Index", "Login", new { isDiffUser = true });
                }
            }
            else
            {
                //ViewBag.ResultMsg = "Invalid username or password";
                // return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            //ViewBag.IpClientStr=NetworkHelper.GetClientIpAddress();
            //ViewBag.Ip =NetworkHelper.GetIPAddress();

            return View(_userInfo);
        }


        public ActionResult NewIndex()
        {
            return View();
        }


        public ActionResult ValidateUser(UserInfoModel _userInfo)
        {
            UserInfoDAL objUser = new UserInfoDAL();
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            try
            {
                //string URI = ConfigurationManager.AppSettings["SuzlonActiveUserURL"].ToString();
                //string myParameters = @"domainId=" + Base64Encode(_userInfo.DomainID) + "&password=" + _userInfo.Password + "&appType=";
                //ServicePointManager.Expect100Continue = true;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                //using (WebClient wc = new WebClient())
                //{
                //wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                //string htmlResult = wc.UploadString(URI, myParameters);
                //SuzlonUserApiResult result = JsonConvert.DeserializeObject<SuzlonUserApiResult>(htmlResult);


                //Lattitude = 18.511690;
                //Longitude = 73.935699;
                //var geoResult = GeoUtils.IsInRange(Lattitude, Longitude, 100.0);
                //if (geoResult.InRange)
                //{
                //    Console.WriteLine("Location is In Range");
                //}
                //else
                //{
                //    Console.WriteLine("Location Is Not in Range");
                //}


                //bool canAccess = GeoUtils.IsUserWithinAnyAllowedCenter(Lattitude, Longitude, 500.0);

                //if (canAccess)
                //{
                //    Console.WriteLine("Access allowed: within 500m of an allowed location.");
                //}
                //else
                //{
                //    var closest = GeoUtils.ClosestAllowedCenter(Lattitude, Longitude);
                //    if (closest != null)
                //        Console.WriteLine($"Access denied. Nearest allowed location is {closest.Name} ~{Math.Round(closest.distance)} m away.");
                //    else
                //        Console.WriteLine("Access denied. No allowed locations configured.");
                //}

               // bool isInOffice = NetworkHelper.IsRequestFromInternalNetwork(Request);

                bool res1 = ValidateADUser(_userInfo.DomainID, _userInfo.Password);


                if (res1)
                {
                    UserInfoModel result = Session["__userDetails"] as UserInfoModel;

                    //_userInfo.Roles = objUser.getRoles(_userInfo.DomainID);
                    _userInfo.ManagerCount = objUser.getManagerCount(_userInfo.DomainID);
                    if (_userInfo.Roles == null)
                    {
                        _userInfo.Roles = "0";
                    }
                    var usr = objUser.GetLoggedUserInfo(_userInfo.DomainID);
                    usr.Roles = _userInfo.Roles;
                    usr.DomainID = _userInfo.DomainID;
                    usr.Name = result.Name;
                    usr.EMailId = result.EMailId;
                    //CarBooking_BAL ObjBAL = null;
                    // ObjBAL = new CarBooking_BAL();
                    //DataTable dtAdmin = ObjBAL.USP_Get_Login_User_Details(_userInfo.DomainID.Trim().ToLower());
                    //foreach (DataRow row in dtAdmin.Rows)
                    //{
                    //    usr.UserType = Convert.ToString(row["UserType"]);
                    //}
                    usr.UserType = result.UserType;

                    var domainId = "";
                    bool isValid = false;
                    if (Request.Cookies["UserDetails"] != null)
                    {
                        domainId = Request.Cookies["UserDetails"]["DomainId"];
                        isValid = Convert.ToBoolean(Request.Cookies["UserDetails"]["IsValid"]);
                    }

                    if (usr.UserType == "International")
                    {
                        usr.VorS = "S";
                        usr.IsValidate = true;
                        Session["__userDetails"] = usr;
                        //if (isInOffice)
                        //{
                            return RedirectToAction("InternationalDashboard", "Home");

                        //}
                        //else
                        //{
                        //    generateOTP(_userInfo);
                        //    return RedirectToAction("ValidateOTP", "Login");
                        //}
                    }
                    else if (usr.UserType == "Vendor")
                    {
                        UserInfoModel userInfoModel = objUser.GetLoggedUserInfoFromHrWorkFlow(_userInfo.DomainID);
                        if (userInfoModel.DomainID != null)
                        {
                            usr.UserType = "Suzlon";
                            usr.Name = userInfoModel.Name;
                            usr.DomainID = userInfoModel.DomainID;
                            usr.EMailId = userInfoModel.EMailId;
                            usr.VorS = "S";
                            usr.IsValidate = true;
                            Session["__userDetails"] = usr;
                            //if (isInOffice)
                            //{
                                return RedirectToAction("Index", "Home");
                            //}
                            //else
                            //{ 
                            //   generateOTP(_userInfo);
                            //    return RedirectToAction("ValidateOTP", "Login");
                            //}
                        }
                        else
                        {
                            UserInfoModel userInfoModelSuzniti = objUser.GetLoggedUserInfoFromHrWorkFlowSuzNiti(_userInfo.DomainID);
                            if (userInfoModelSuzniti.DomainID != null)
                            {
                                usr.IsSuznitiAccessToVendor = true;
                            }
                            usr.VorS = "V";
                            usr.IsValidate = true;
                            Session["__userDetails"] = usr;
                            //if (isInOffice)
                            //{
                                return RedirectToAction("VendorDashboard", "Home");
                            //}
                            //else
                            //{
                            //    generateOTP(_userInfo);
                            //    return RedirectToAction("ValidateOTP", "Login");
                            //}
                        }
                       
                    }
                    else if (usr.UserType == "Suzlon")
                    {
                        usr.VorS = "S";
                        usr.IsValidate = true;
                        Session["__userDetails"] = usr;

                        //if (isInOffice)
                        //{
                            return RedirectToAction("Index", "Home");
                        //}
                        //else
                        //{
                        //    generateOTP(_userInfo);
                        //    return RedirectToAction("ValidateOTP", "Login");
                        //}
                        
                    }
                    else
                    {
                        #region ErrorLogLoginFailed
                        LogFailed_IPAddress = GetIPAddress();
                        objUser.ErrorLog_LoginFailed(LogFailed_DomainId = _userInfo.DomainID, LogFailed_IPAddress, LogFailed_ErrorMsg = "Invalid username or password");
                        #endregion

                        TempData["ResultMessage"] = "Invalid username or password";
                        return RedirectToAction("Index", "Login", new { isDiffUser = true });
                    }
                }
                else
                {
                    //objRes.IsWarn = true;
                    //objRes.Msg = "Invalid username or password";
                    //TempData["ResultMessage"] = "Invalid username or password";
                    bool res = ValidateADUser(_userInfo.DomainID, _userInfo.Password);
                    if (res == true)
                    {
                        var usr = Session["__userDetails"] as UserInfoModel;
                        if (usr.UserType == "International")
                        {
                          
                            //if (isInOffice)
                            //{
                                return RedirectToAction("InternationalDashboard", "Home");
                            //}
                            //else
                            //{
                            //    generateOTP(_userInfo);
                            //    return RedirectToAction("ValidateOTP", "Login");
                            //}
                        }
                        else if (usr.UserType == "Vendor")
                        {
                            _userInfo.Name = usr.Name;
                            //if (isInOffice)
                            //{
                                return RedirectToAction("VendorDashboard", "Home");
                            //}
                            //else
                            //{
                            //    generateOTP(_userInfo);
                            //    return RedirectToAction("ValidateOTP", "Login");
                            //}
                            
                        }
                        else if (usr.UserType == "Suzlon")
                        {
                            //if (isInOffice)
                            //{
                                return RedirectToAction("Index", "Home");
                            //}
                            //else
                            //{
                            //    generateOTP(_userInfo);
                            //    return RedirectToAction("ValidateOTP", "Login");
                            //}
                        }
                        else
                        {
                            #region ErrorLogLoginFailed
                            LogFailed_IPAddress = GetIPAddress();
                            objUser.ErrorLog_LoginFailed(LogFailed_DomainId = _userInfo.DomainID, LogFailed_IPAddress, LogFailed_ErrorMsg = "Invalid username or password");
                            #endregion

                            TempData["ResultMessage"] = "Invalid username or password";
                            return RedirectToAction("Index", "Login", new { isDiffUser = true });
                        }
                    }
                    else
                    {
                        #region ErrorLogLoginFailed
                        LogFailed_IPAddress = GetIPAddress();
                        objUser.ErrorLog_LoginFailed(LogFailed_DomainId = _userInfo.DomainID, LogFailed_IPAddress, LogFailed_ErrorMsg = "Invalid username or password");
                        #endregion

                        TempData["ResultMessage"] = "Invalid username or password";
                        return RedirectToAction("Index", "Login", new { isDiffUser = true });
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                #region ErrorLogLoginFailed

                var Msg = ex.Message.Trim();
                if (Msg.Length > 255)
                {
                    Msg = Msg.Substring(0, 255);
                }
                else
                {
                    Msg = ex.Message.Trim();
                }

                LogFailed_IPAddress = GetIPAddress();
                objUser.ErrorLog_LoginFailed(LogFailed_DomainId = _userInfo.DomainID, LogFailed_IPAddress, LogFailed_ErrorMsg = Msg.ToString());
                #endregion

                objRes.IsWarn = false;
                objRes.Msg = "Invalid username or password";
                TempData["ResultMessage"] = "Invalid username or password";
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        public string GetIPAddress()
        {
            string IPAddress = string.Empty;
            string hostName = string.Empty;

            hostName = Dns.GetHostName();
            IPAddress[] ipAddresses = Dns.GetHostAddresses(hostName);
            IPAddress = ipAddresses[1].ToString();

            //new
            hostName = Dns.GetHostEntry(IPAddress).HostName;

            // Extract city information from the hostName
            string[] parts = hostName.Split('.');
            if (parts.Length >= 2)
            {
                string city = parts[0].Trim();
                Console.WriteLine($"City: {city}");
            }
            else
            {
                Console.WriteLine($"City not found for IP address: {IPAddress}");
            }
            //end
            return IPAddress;
        }

        public ActionResult signout()
        {
            Session["__userDetails"] = null;
            Session.Abandon();
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        public bool ValidateADUser(string DomainId, string Password)
        {
            UserInfoModel _user = new UserInfoModel();
            UserInfoDAL objUser = new UserInfoDAL();

            try
            {
                // validate AD authentication
                DirectoryEntry entry = new DirectoryEntry(ConfigurationManager.AppSettings["LDAPPath"].ToString());
                if (ConfigurationManager.AppSettings["MasterPass"].ToString().Equals(Password))
                {
                    entry.Username = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                    entry.Password = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                }
                else
                {
                    entry.Username = DomainId;
                    entry.Password = Password;
                }

                //Search for account name
                string strSearch = "(samaccountname=" + DomainId.Trim().ToLower() + ")";
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);

                //Find the user data
                SearchResult srResult = dsSystem.FindOne();
                _user.DomainID = DomainId;
                _user.EMailId = (srResult.Properties["mail"][0].ToString() == string.Empty ? "" : srResult.Properties["mail"][0].ToString());
                _user.Name = (srResult.Properties["displayName"][0].ToString() == string.Empty ? "" : srResult.Properties["displayName"][0].ToString());

                if (srResult.Properties.Contains("title"))
                    _user.Designation = (srResult.Properties["title"][0].ToString() == string.Empty ? "" : srResult.Properties["title"][0].ToString());
                if (srResult.Properties.Contains("manager"))
                    _user.Manager = (srResult.Properties["manager"][0].ToString() == string.Empty ? "" : srResult.Properties["manager"][0].ToString().Split(',')[0].Trim().Replace("CN=", ""));
                if (srResult.Properties.Contains("department"))
                    _user.Department = (srResult.Properties["department"][0].ToString() == string.Empty ? "" : srResult.Properties["department"][0].ToString());
                if (srResult.Properties.Contains("mobile"))
                    _user.Mobile = (srResult.Properties["mobile"][0].ToString() == string.Empty ? "" : srResult.Properties["mobile"][0].ToString());
                if (srResult.Properties.Contains("employeeid"))
                    _user.EmpCode = (srResult.Properties["employeeid"][0].ToString() == string.Empty ? "" : srResult.Properties["employeeid"][0].ToString());
                if (srResult.Properties.Contains("telephonenumber"))
                    _user.Telephone = (srResult.Properties["telephonenumber"][0].ToString() == string.Empty ? "" : srResult.Properties["telephonenumber"][0].ToString());
                if (srResult.Properties.Contains("employeetype"))
                    _user.Grade = (srResult.Properties["employeetype"][0].ToString() == string.Empty ? "" : srResult.Properties["employeetype"][0].ToString());
                if (srResult.Properties.Contains("physicalDeliveryOfficeName"))
                    _user.location = (srResult.Properties["physicalDeliveryOfficeName"][0].ToString() == string.Empty ? "" : srResult.Properties["physicalDeliveryOfficeName"][0].ToString());

                UserInfoModel _userTemp = new UserInfoModel();

                if (_user.DomainID != null)
                {
                    CarBooking_BAL ObjBAL = null;
                    ObjBAL = new CarBooking_BAL();
                    DataTable dtAdmin = ObjBAL.USP_Get_Login_User_Details(DomainId.Trim().ToLower());
                    foreach (DataRow row in dtAdmin.Rows)
                    {
                        _user.UserType = Convert.ToString(row["UserType"]);
                    }


                    DataSet ds = objDB.GetEmployeeBasic(Convert.ToString(_user.DomainID));
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        DataTable dtUser = ds.Tables[0];
                        if (dtUser != null && dtUser.Rows.Count > 0)
                        {
                            DataRow dr = dtUser.Rows[0];
                            _user.Name = dr["EmpName"].ToString();
                            _user.EmpCode = dr["EmpCode"].ToString();
                            _user.Grade = dr["EmpGrade"].ToString();
                            _user.VorS = "S";
                        }
                        else
                        {
                            UserInfoModel userInfoModel = objUser.GetLoggedUserInfoFromHrWorkFlow(_user.DomainID);
                            if (userInfoModel.DomainID != null)
                            {
                                //_user.Name = userInfoModel.Name;
                                //_user.DomainID = userInfoModel.DomainID;
                                //_user.EMailId = userInfoModel.EMailId;
                                _user.UserType = "Suzlon";
                                _user.VorS = "S";
                            }
                            else
                            {
                                UserInfoModel userInfoModelSuzniti = objUser.GetLoggedUserInfoFromHrWorkFlowSuzNiti(_user.DomainID);
                                if (userInfoModelSuzniti.DomainID != null)
                                {
                                    _user.IsSuznitiAccessToVendor = true;
                                }
                                _user.VorS = "V";
                            }
                        }
                    }
                    else
                    {
                        UserInfoModel userInfoModel = objUser.GetLoggedUserInfoFromHrWorkFlow(_user.DomainID);
                        if (userInfoModel.DomainID != null)
                        {
                            //_user.DomainID = userInfoModel.DomainID;
                            //_user.EMailId = userInfoModel.EMailId;
                            _user.UserType = "Suzlon";
                            _user.VorS = "S";
                        }
                        else
                        {
                            UserInfoModel userInfoModelSuzniti = objUser.GetLoggedUserInfoFromHrWorkFlowSuzNiti(_user.DomainID);
                            if (userInfoModelSuzniti.DomainID != null)
                            {
                                _user.IsSuznitiAccessToVendor = true;
                            }
                            _user.VorS = "V";
                        }
                    }
                }

                //new dashboard redirect
                _user.IsValidate = true;
                Session["__userDetails"] = _user;
                return true;
            }
            catch (Exception)
            {
                //login page          
                return false;
            }
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public ActionResult ValidateOTP()
        {
            return View();
        }

        public ActionResult ValidateOTPAjax(string otp)
        {
            UserInfoModel usr = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (usr != null)
            {
                ClsResponse _Rsp = new ClsResponse();
                try
                {
                    ValidateUserResponse result = validateAPI(otp);

                    if (result.IsValid)
                    {
                        HttpCookie userCookie = new HttpCookie("UserDetails");
                        userCookie["DomainId"] = usr.DomainID;
                        userCookie["IsValid"] = "true";
                        userCookie.Expires = DateTime.Now.AddHours(12);
                        Response.Cookies.Add(userCookie);

                        usr.IsValidate = true;
                        Session["__userDetails"] = usr;
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return RedirectToAction("Index", "Login", new { isDiffUser = true });
                }
            }
            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        void generateOTP(UserInfoModel userInfo)
        {
            string Application = ConfigurationManager.AppSettings["AppName"].ToString();
            string URI = ConfigurationManager.AppSettings["GenrateOTPAPI"].ToString();
            string myParameters = @"DomainId=" + userInfo.DomainID + "&applicationKey=" + Application;
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            string username = ConfigurationManager.AppSettings["BasicAuthUser"].ToString();
            string password = ConfigurationManager.AppSettings["BasicAuthPass"].ToString();
            string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));

            using (WebClient wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                wc.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;
                string htmlResult = wc.UploadString(URI, myParameters);

                // Defensive: trim BOM/zero-width characters if any
                htmlResult = htmlResult.Trim('\uFEFF', '\u200B', ' ', '\r', '\n', '\t');

                // Optional: validate it's valid JSON before deserializing
                JToken parsed = JToken.Parse(htmlResult);

                // Deserialize to your model
                // ValidateUserRequest result = JsonConvert.DeserializeObject<ValidateUserRequest>(htmlResult);

            }
        }

        ValidateUserResponse validateAPI(string otp)
        {
            UserInfoModel userInfo = (UserInfoModel)HttpContext.Session["__userDetails"];
            ValidateUserResponse result;
            string Application = ConfigurationManager.AppSettings["AppName"].ToString();
            string URI = ConfigurationManager.AppSettings["ValidateOTPAPI"].ToString();
            string myParameters = @"DomainId=" + userInfo.DomainID + "&applicationKey=" + Application + "&otp=" + otp;
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            string username = ConfigurationManager.AppSettings["BasicAuthUser"].ToString();
            string password = ConfigurationManager.AppSettings["BasicAuthPass"].ToString();
            string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));

            using (WebClient wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                wc.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;
                string htmlResult = wc.UploadString(URI, myParameters);

                // Defensive: trim BOM/zero-width characters if any
                htmlResult = htmlResult.Trim('\uFEFF', '\u200B', ' ', '\r', '\n', '\t');

                // Optional: validate it's valid JSON before deserializing
                JToken parsed = JToken.Parse(htmlResult);

                // Deserialize to your model
                result = JsonConvert.DeserializeObject<ValidateUserResponse>(htmlResult);

            }
            return result;
        }


        public ActionResult SetLatLongAjax(double lat, double longi)
        {
            ClsResponse result = new ClsResponse();
            LoginController.Lattitude = lat;
            LoginController.Longitude = longi;

            result.IsSuccess = true;

            return Json(result, JsonRequestBehavior.AllowGet);

        }
    }

}