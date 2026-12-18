using System.Configuration;

namespace EmployeeDigitalZone.CommonCls
{
    public class EnumCls
    {
        public enum ActivityActions
        {
            //= 0,
            Requester_Submit_Request = 1,
            Assignee_Change_Status_to_Query_To_User = 2,
            Requester_ReSubmitted_Request = 3,
            Assignee_Change_Status_to_InProgress = 4,
            Requester_Closed_Request = 5,
            Assignee_Closed_Request = 6
        }


        public struct ActivityActionsString
        {
            public const string Requester_Submit_Request = "Request Submitted Successfully";
            public const string Assignee_Change_Status_to_Query_To_User = "Assignee Marked Status as Query To User";
            public const string Requester_ReSubmitted_Request = "Requester Re-Submitted Request";
            public const string Assignee_Change_Status_to_InProgress = "Assignee Marked Status as In-Progress";
            public const string Requester_Closed_Request = "Request Has been Closed by Requester";
            public const string Assignee_Closed_Request = "Request Has been Closed by Assignee";
            public const string Assignee_Transfer_Request = "Request Has been Transferred By Assignee";
        }

        public struct OMSUrl
        {
            //Production URLS

            //public const string NDCUrl = "https://uat-int.suzlon.com/ses/NDC";
            //public const string DezideUrl = "https://suzlon.dezide.com";
            //public const string PTWUrl = "https://www.smartapp.com/";
            //public const string IBHSEUrl = "https://ibhse.suzlon.com/?";
            //public const string OasisUrl = "https://oasis-webapp.azurewebsites.net/Account/Login";
            //public const string SctrinityUrl = "https://scadaind.suzlon.com/SC-SCADA-Trinity/";
            //public const string cReachUrl = "https://suzloncrmmobileapp.suzlon.com/";
            //public const string icrmsUrl = "https://apps.suzlon.com/icrms/";
            //public const string crmsUrl = "https://crms.suzlon.com/";
            //public const string DynamicqueryUrl = "https://apps.suzlon.com/dynamicquery/Login.aspx?param=";
            //public const string EbbillingUrl = "https://apps.suzlon.com/ebbilling";
            //public const string MBDUrl = "https://apps.suzlon.com/EmpSelfServices/Login/Index?Param=";
            //public const string DigitalIdeaBoxUrl = "https://uat-int.suzlon.com/DigitalIdeaBox";
            //public const string PMSeaUrl = "https://apps.suzlon.com/omsreports_sea/";
            //public const string OilFCUrl = "https://apps.suzlon.com/OilAnalysis_FC";
            //public const string OilAnalysisUrl = "https://apps.suzlon.com/oilanalysis";
            //public const string PSIRUrl = "https://apps.suzlon.com/psir?";
            //public const string IDRVUrl = "https://apps.suzlon.com/idrv";
            //public const string PMIndiaUrl = "https://apps.suzlon.com/OMSREPORTS_IN/Auth/Index?DomainId=";
            //public const string SCQDUrl = "https://scqd.suzlon.com/Default.aspx?usr=";
            //public const string HOTOUrl = "https://mob.suzlon.com/hoto_fe/#/";
            //public const string PMBoPUrl = "https://mob.suzlon.com/BOPPM/Login";
            //public const string ISMSChecklistUrl = "https://uat-int.suzlon.com/SES/ISMSChecklist/";

            //public const string OMSDMSUrl = "https://apps.suzlon.com/OMSREPORTS_IN/Authenticate/Index?DomainId=";
            //public const string MISReportUrl = "https://apps.suzlon.com/OMSMISReport/Authenticate/Index?DomainId=";


            //public const string OMSPowerBIDashboard_URL = "https://https://ses.suzlon.com/OMSPowerBIDashboard?DomainId=";


            //UAT URLS

            //public const string NDCUrl = "https://uat-int.suzlon.com/ses/NDC";
            //public const string DezideUrl = "https://suzlon.dezide.com";
            //public const string PTWUrl = "https://www.smartapp.com/";
            //public const string IBHSEUrl = "https://uat-ext.suzlon.com/ibhse/?";
            //public const string OasisUrl = "https://oasis-webapp.azurewebsites.net/Account/Login";
            //public const string SctrinityUrl = "https://scadaind.suzlon.com/SC-SCADA-Trinity/";
            //public const string cReachUrl = "https://suzloncrmmobileapp.suzlon.com/";
            //public const string icrmsUrl = "https://uat-int.suzlon.com/icrms/iHome.aspx?userid=";
            //public const string crmsUrl = "https://uat-ext.suzlon.com/crms/";
            //public const string DynamicqueryUrl = "https://uat-int.suzlon.com/DYNAMICQUERY/Login.aspx?param=";
            //public const string EbbillingUrl = "https://uat-int.suzlon.com/EBBILLING/Login.aspx?param=";
            //public const string MBDUrl = "https://apps.suzlon.com/EmpSelfServices/Login/Index?Param=";
            //public const string DigitalIdeaBoxUrl = "https://uat-int.suzlon.com/DigitalIdeaBox";
            //public const string PMSeaUrl = "https://uat-int.suzlon.com/omsreport_sea/Login.aspx?param=";
            //public const string OilFCUrl = "https://apps.suzlon.com/OilAnalysis_FC";
            //public const string OilAnalysisUrl = "https://apps.suzlon.com/oilanalysis";
            //public const string PSIRUrl = "https://uat-int.suzlon.com/PSIR?";
            //public const string IDRVUrl = "https://uat-int.suzlon.com/IDRV/Auth/Index?DomainId=";
            //public const string PMIndiaUrl = "https://uat-int.suzlon.com/pmrevised/Auth/Index?DomainId=";
            //public const string SCQDUrl = "https://uat-ext.suzlon.com/SCQD/Default.aspx?usr=";
            //public const string HOTOUrl = "https://mob.suzlon.com/hoto_fe/#/";
            //public const string PMBoPUrl = "https://mob.suzlon.com/BOPPM/Login";
            //public const string ISMSChecklistUrl = "https://uat-int.suzlon.com/SES/ISMSChecklist/";

            //public const string OMSDMSUrl = "https://uat-int.suzlon.com/OMSDMS/Authenticate/Index?DomainId=";
            //public const string MISReportUrl = "https://uat-int.suzlon.com/OMSMISReport/Authenticate/Index?DomainId=";


            //public const string OMSPowerBIDashboard_URL = "https://uat-int.suzlon.com/OMSPowerBIDashboard?DomainId=";


            public static  string NDCUrl = ConfigurationManager.AppSettings["NDCUrl"].ToString();
            public static  string DezideUrl = ConfigurationManager.AppSettings["DezideUrl"].ToString();
            public static  string PTWUrl = ConfigurationManager.AppSettings["PTWUrl"].ToString();
            public static  string IBHSEUrl = ConfigurationManager.AppSettings["IBHSEUrl"].ToString();
            public static  string OasisUrl = ConfigurationManager.AppSettings["OasisUrl"].ToString();
            public static  string SctrinityUrl = ConfigurationManager.AppSettings["SctrinityUrl"].ToString();
            public static  string cReachUrl = ConfigurationManager.AppSettings["cReachUrl"].ToString();
            public static  string icrmsUrl = ConfigurationManager.AppSettings["icrmsUrl"].ToString();
            public static  string crmsUrl = ConfigurationManager.AppSettings["crmsUrl"].ToString();
            public static  string DynamicqueryUrl = ConfigurationManager.AppSettings["DynamicqueryUrl"].ToString();
            public static  string EbbillingUrl = ConfigurationManager.AppSettings["EbbillingUrl"].ToString();
            public static  string MBDUrl = ConfigurationManager.AppSettings["MBDUrl"].ToString();
            public static  string DigitalIdeaBoxUrl = ConfigurationManager.AppSettings["DigitalIdeaBoxUrl"].ToString();
            public static  string PMSeaUrl = ConfigurationManager.AppSettings["PMSeaUrl"].ToString();
            public static  string OilFCUrl = ConfigurationManager.AppSettings["OilFCUrl"].ToString();
            public static  string OilAnalysisUrl = ConfigurationManager.AppSettings["OilAnalysisUrl"].ToString();
            public static  string PSIRUrl = ConfigurationManager.AppSettings["PSIRUrl"].ToString();
            public static  string IDRVUrl = ConfigurationManager.AppSettings["IDRVUrl"].ToString();
            public static  string PMIndiaUrl = ConfigurationManager.AppSettings["PMIndiaUrl"].ToString();
            public static  string SCQDUrl = ConfigurationManager.AppSettings["SCQDUrl"].ToString();
            public static  string HOTOUrl = ConfigurationManager.AppSettings["HOTOUrl"].ToString();
            public static  string PMBoPUrl= ConfigurationManager.AppSettings["PMBoPUrl"].ToString();
            public static  string ISMSChecklistUrl = ConfigurationManager.AppSettings["ISMSChecklistUrl"].ToString();

            public static  string OMSDMSUrl =    ConfigurationManager.AppSettings["OMSDMSUrl"].ToString();
            public static  string MISReportUrl = ConfigurationManager.AppSettings["MISReportUrl"].ToString();

            public static  string OMSPowerBIDashboard_URL = ConfigurationManager.AppSettings["OMSPowerBIDashboard_URL"].ToString();

        }

        public struct SelfServiceUrl
        {
            //UAT UrlS

            //public const string SAMS_Url = "https://sams.suzlon.com/iSAMS/Login.aspx";
            //public const string IT_Support_Url = "https://ithd.progressive.in/summitweb";
            //public const string TMS_Url = "https://uat-ext.suzlon.com/GLOBALTMS/Login.aspx?isOut=";
            //public const string SuzlonFactUrl = "https://uat-int.suzlon.com/ses/cheatsheet?DomainId=";
            //public const string CQM_DMS_Url = "https://cqm.suzlon.com/Login/ExistingSession?usr=";
            //public const string NCR_Url = "https://uat-ext.suzlon.com/ncrport/Login.aspx?usr=";
            //public const string EPMS_Url = "https://uat-ext.suzlon.com/EPMSINDIA/ePMSLogin.aspx?MzM4OTA=";
            //public const string Stationery_Url = "https://uat-int.suzlon.com/STATIONARY/login.aspx?param=";
            //public const string ITD_Url = "https://uat-int.suzlon.com/ITD/Login.aspx?uname=";
            //public const string Foreign_payment_Url = "https://uat-ext.suzlon.com/FOREIGNPMT/Login.aspx?usr=";
            //public const string Vendor_Invoice_Url = "http://selpunbpm:50002/Account/Login?returnUrl=";
            //public const string VendorMaster_Url = "https://uat-int.suzlon.com/Sez/Dashboard/Index?Param=";
            //public const string Expense_Reimbursement_Url = "https://uat-int.suzlon.com/Sez/Dashboard/Index?Param=";
            //public const string LMS_Url = "http://lms.suzlon.com/login/index.php";
            //public const string IT_Indent_Url = "http://selpunbpm:50002/Account/Login?returnUrl=";
            //public const string Donation_Drive_Url = "https://uat-int.suzlon.com/ses/DonationDrive";
            //public const string Ship_IT_Url = "https://uat-ext.suzlon.com/Sez_External/dashboard/index?param=";
            //public const string IBHSE_Url = "https://uat-ext.suzlon.com/ibhse/?";

            //Production UrlS

            //public const string SAMS_Url = "https://sams.suzlon.com/iSAMS/Login.aspx";
            //public const string IT_Support_Url = "https://ithd.progressive.in/summitweb";
            //public const string TMS_Url = "https://globaltms.suzlon.com//Login.aspx?isOut=";
            //public const string SuzlonFactUrl = "https://ses.suzlon.com/CheatSheet?DomainId=";
            //public const string CQM_DMS_Url = "https://cqm.suzlon.com/Login/ExistingSession?usr=";
            //public const string NCR_Url = "https://ncrport.suzlon.com/Login.aspx?usr=";
            //public const string EPMS_Url = "https://pms.suzlon.com/ePMSLogin.aspx?MzM4OTA=";
            //public const string Stationery_Url = "https://apps.suzlon.com/stationery/login.aspx?param=";
            //public const string ITD_Url = "https://itd.suzlon.com/Login.aspx?Uname=";
            //public const string Foreign_payment_Url = "https://foreignpmt.suzlon.com/Login.aspx?usr=";
            //public const string Vendor_Invoice_Url = "http://vi.suzlon.com/Account/Login?returnUrl=";
            //public const string VendorMaster_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string Expense_Reimbursement_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string LMS_Url = "http://lms.suzlon.com/login/index.php";
            //public const string IT_Indent_Url = "http://vi.suzlon.com/Account/Login?returnUrl=";
            //public const string Donation_Drive_Url = "https://uat-int.suzlon.com/ses/DonationDrive";
            //public const string Ship_IT_Url = "https://shipit.suzlon.com/ShipIT_External/Dashboard/Index?param=";
            //public const string IBHSE_Url = "https://ibhse.suzlon.com/?";


            public static string SAMS_Url = ConfigurationManager.AppSettings["SAMS_Url"].ToString();
            public static string IT_Support_Url = ConfigurationManager.AppSettings["IT_Support_Url"].ToString();
            public static string TMS_Url = ConfigurationManager.AppSettings["TMS_Url"].ToString();
            public static string SuzlonFactUrl = ConfigurationManager.AppSettings["SuzlonFactUrl"].ToString();
            public static string CQM_DMS_Url = ConfigurationManager.AppSettings["CQM_DMS_Url"].ToString();
            public static string NCR_Url = ConfigurationManager.AppSettings["NCR_Url"].ToString();
            public static string EPMS_Url = ConfigurationManager.AppSettings["EPMS_Url"].ToString();
            public static string Stationery_Url = ConfigurationManager.AppSettings["Stationery_Url"].ToString();
            public static string ITD_Url = ConfigurationManager.AppSettings["ITD_Url"].ToString();
            public static string Foreign_payment_Url = ConfigurationManager.AppSettings["Foreign_payment_Url"].ToString();
            public static string Vendor_Invoice_Url = ConfigurationManager.AppSettings["Vendor_Invoice_Url"].ToString();
            public static string VendorMaster_Url = ConfigurationManager.AppSettings["VendorMaster_Url"].ToString();
            public static string Expense_Reimbursement_Url = ConfigurationManager.AppSettings["Expense_Reimbursement_Url"].ToString();
            public static string LMS_Url = ConfigurationManager.AppSettings["LMS_Url"].ToString();
            public static string IT_Indent_Url = ConfigurationManager.AppSettings["IT_Indent_Url"].ToString();
            public static string Donation_Drive_Url = ConfigurationManager.AppSettings["Donation_Drive_Url"].ToString();
            public static string Ship_IT_Url = ConfigurationManager.AppSettings["Ship_IT_Url"].ToString();
            public static string IBHSE_Url = ConfigurationManager.AppSettings["IBHSE_Url"].ToString();
            public static string Timesheet_Url = ConfigurationManager.AppSettings["Timesheet_Url"].ToString();

        }

        public struct ExplorPortalUrl
        {
            //UAT UrlS

            //public const string SuzNiti_Url = "https://uat-int.suzlon.com/PeoplePolicies?DomainId=";
            //public const string PeoplePolicy_Url = "https://uat-int.suzlon.com/PeoplePolicies/PeoplePolicy?DomainId=";
            //public const string BRAND_Document_Url = "http://explore.suzlon.com/Documents/Suzlon%20Brand%20Identity_24-5-11_Low.pdf";

            //Production UrlS

            //    public const string SuzNiti_Url = "https://ses.suzlon.com/PeoplePolicies/?DomainId=";
            //    public const string PeoplePolicy_Url = "https://ses.suzlon.com/PeoplePolicies/PeoplePolicy?DomainId=";
            //    public const string BRAND_Document_Url = "http://explore.suzlon.com/Documents/Suzlon%20Brand%20Identity_24-5-11_Low.pdf";


            public static string SuzNiti_Url = ConfigurationManager.AppSettings["SuzNiti_Url"].ToString();
            public static string PeoplePolicy_Url = ConfigurationManager.AppSettings["PeoplePolicy_Url"].ToString();
            public static string BRAND_Document_Url = ConfigurationManager.AppSettings["BRAND_Document_Url"].ToString();


        }

        public struct SCMUrl
        {
            //UAT URL's

            //public const string NCR_Url = "https://uat-ext.suzlon.com/ncrport/Login.aspx?usr=";
            //public const string TQS_Url = "https://uat-ext.suzlon.com/TQS/Login.aspx?usr=";
            //public const string SCQD_Url = "https://uat-ext.suzlon.com/SCQD/Default.aspx?usr=";
            //public const string SCQDR_FC_Url = "https://uat-ext.suzlon.com/RFC/Login?usr=";
            //public const string cqm_dms_Url = "https://uat-ext.suzlon.com/CQMDMS/Login/ExistingSession?usr=";
            //public const string ShipIt_Url = "https://uat-ext.suzlon.com/Sez_External/dashboard/index?param=";
            //public const string IBHSE_Url = "https://uat-ext.suzlon.com/ibhse/?";

            //Production URL's

            //public const string NCR_Url = "https://ncrport.suzlon.com/Login.aspx";
            //public const string TQS_Url = "https://tqs.suzlon.com";
            //public const string SCQD_Url = "https://scqd.suzlon.com/Default.aspx";
            //public const string SCQDR_FC_Url = "https://scqdrfc.suzlon.com/Login";
            //public const string cqm_dms_Url = "";
            //public const string ShipIt_Url = "https://shipit.suzlon.com/ShipIT_External/Dashboard/Index?param=";
            //public const string IBHSE_Url = "https://ibhse.suzlon.com/?";


            public static string NCR_Url = ConfigurationManager.AppSettings["NCR_Url"].ToString();
            public static string TQS_Url = ConfigurationManager.AppSettings["TQS_Url"].ToString();
            public static string SCQD_Url = ConfigurationManager.AppSettings["SCQD_Url"].ToString();
            public static string SCQDR_FC_Url = ConfigurationManager.AppSettings["SCQDR_FC_Url"].ToString();
            public static string cqm_dms_Url = ConfigurationManager.AppSettings["cqm_dms_Url"].ToString();
            public static string ShipIt_Url = ConfigurationManager.AppSettings["ShipIt_Url"].ToString();
            public static string IBHSE_Url = ConfigurationManager.AppSettings["IBHSE_Url"].ToString();

        }

        public struct C2CUrl
        {
            //UAT Url

            //public const string PEDMS_Url = "https://uat-int.suzlon.com/ses/PEDMS";
            //public const string Cats_Url = "https://uat-ext.suzlon.com/CATS/Login?usr=";
            //public const string HOTO_Url = "https://mob.suzlon.com/hoto_fe/#/";
            //public const string LIMBS_Url = "https://uat-ext.suzlon.com/CATS/Login?usr=";
            //public const string LAND_DMS_Url = "https://uat-int.suzlon.com/LANDDMS/Login?usr=";
            //public const string SVT_Url = "https://ses.suzlon.com/SVT";
            //public const string WRD_Url = "https://uat-int.suzlon.com/ses/WRD";


            //Prod Url

            //public const string pedms_url = "";
            //public const string cats_url = "https://limbs.suzlon.com/catslimbs";
            //public const string hoto_url = "https://mob.suzlon.com/hoto_fe/#/";
            //public const string limbs_url = "https://limbs.suzlon.com/logistics/";
            //public const string land_dms_url = "http://app.suzlon.com/landdms";
            //public const string svt_url = "https://ses.suzlon.com/svt";
            //public const string wrd_url = "";

            public static string PEDMS_Url = ConfigurationManager.AppSettings["PEDMS_Url"].ToString();
            public static string Cats_Url = ConfigurationManager.AppSettings["Cats_Url"].ToString();
            public static string HOTO_Url = ConfigurationManager.AppSettings["HOTO_Url"].ToString();
            public static string LIMBS_Url = ConfigurationManager.AppSettings["LIMBS_Url"].ToString();
            public static string LAND_DMS_Url = ConfigurationManager.AppSettings["LAND_DMS_Url"].ToString();
            public static string SVT_Url = ConfigurationManager.AppSettings["SVT_Url"].ToString();
            public static string WRD_Url = ConfigurationManager.AppSettings["WRD_Url"].ToString();

        }

        public struct FinanceUrl
        {
            //UAT Url

            //public const string lc_url = "https://uat-int.suzlon.com/lc/login.aspx?usr=";
            //public const string foreign_payment_url = "https://uat-ext.suzlon.com/foreignpmt/login.aspx?usr=";
            //public const string vendor_invoice_url = "http://selpunbpm:50002/account/login?returnurl=";
            //public const string expense_reimbursement_url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string vendor_master_url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string bank_key_url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string glaccount_url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string approvalforexpense_url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string cash_bank_url = "https://uat-int.suzlon.com/suzlonbpp/login.aspx?param=";
            //public const string itd_url = "https://uat-int.suzlon.com/itd/login.aspx?uname=";


            //Prod Url

            //public const string LC_Url = "https://apps.suzlon.com/lc/Login.aspx?usr=";
            //public const string Foreign_Payment_Url = "https://foreignpmt.suzlon.com/Login.aspx?usr=";
            //public const string Vendor_Invoice_Url = "http://vi.suzlon.com/Account/Login?returnUrl=";
            //public const string Expense_Reimbursement_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string Vendor_Master_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string Bank_Key_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string GLAccount_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string ApprovalForExpense_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string Cash_Bank_Url = "https://apps.suzlon.com/Suzlonbpp/Login.aspx?param=";
            //public const string ITD_Url = "https://itd.suzlon.com/Login.aspx?Uname=";


            public static string lc_url = ConfigurationManager.AppSettings["lc_url"].ToString();
            public static string foreign_payment_url = ConfigurationManager.AppSettings["foreign_payment_url"].ToString();
            public static string vendor_invoice_url = ConfigurationManager.AppSettings["vendor_invoice_url"].ToString();
            public static string expense_reimbursement_url = ConfigurationManager.AppSettings["expense_reimbursement_url"].ToString();
            public static string vendor_master_url = ConfigurationManager.AppSettings["vendor_master_url"].ToString();
            public static string bank_key_url = ConfigurationManager.AppSettings["bank_key_url"].ToString();
            public static string glaccount_url = ConfigurationManager.AppSettings["glaccount_url"].ToString();
            public static string approvalforexpense_url = ConfigurationManager.AppSettings["approvalforexpense_url"].ToString();
            public static string cash_bank_url = ConfigurationManager.AppSettings["cash_bank_url"].ToString();
            public static string itd_url = ConfigurationManager.AppSettings["itd_url"].ToString();

        }

        public struct TGGroupUrl
        {
            //UAT Urls

            //public const string DCI_Url = "https://DCM.suzlon.com";
            //public const string Charter_Url = "https://DCM.suzlon.com/CharterPortal";
            //public const string TBS_Url = "https://apps.suzlon.com/tbs/";
            //public const string CN_Url = "https://cn.suzlon.com/";
            //public const string ChangeNote_Url = "https://cn.suzlon.com/ChangeNoteCharter/";
            //public const string TSD_Url = "https://uat-int.suzlon.com/TSD?DomainId=";


            //Prod Url

            //public const string DCI_Url = "https://DCM.suzlon.com";
            //public const string Charter_Url = "https://DCM.suzlon.com/CharterPortal";
            //public const string TBS_Url = "https://apps.suzlon.com/tbs/";
            //public const string CN_Url = "https://cn.suzlon.com/";
            //public const string ChangeNote_Url = "https://cn.suzlon.com/ChangeNoteCharter/";
            //public const string TSD_Url = "https://ses.suzlon.com/TSD?DomainId=";

            public static string DCI_Url = ConfigurationManager.AppSettings["DCI_Url"].ToString();
            public static string Charter_Url = ConfigurationManager.AppSettings["Charter_Url"].ToString();
            public static string TBS_Url = ConfigurationManager.AppSettings["TBS_Url"].ToString();
            public static string CN_Url = ConfigurationManager.AppSettings["CN_Url"].ToString();
            public static string ChangeNote_Url = ConfigurationManager.AppSettings["ChangeNote_Url"].ToString();
            public static string TSD_Url = ConfigurationManager.AppSettings["TSD_Url"].ToString();

        }

        public struct HRUrl
        {
            //UAT Url

            //public const string NDC_Url = "https://uat-int.suzlon.com/ses/ndc";
            //public const string IJP_Url = "https://uat-int.suzlon.com/ses/ijp";
            //public const string EmployeeConfirmation_Url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string FacilityIndent_Url = "https://uat-int.suzlon.com/sez/dashboard/index?param=";
            //public const string OHM_Url = "https://uat-int.suzlon.com/ohm/auth/index?domainid=";
            //public const string SSAMS_Url = "https://uat-int.suzlon.com/ssams";


            //Prod Url

            //public const string NDC_Url = "https://ses.suzlon.com/NDC/NDCClearance";
            //public const string IJP_Url = "https://ses.suzlon.com/IJP/";
            //public const string EmployeeConfirmation_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string FacilityIndent_Url = "https://apps.suzlon.com/EmpSelfServices/Dashboard/Index?Param=";
            //public const string OHM_Url = "https://apps.suzlon.com/ohm/auth/index?DomainId=";
            //public const string SSAMS_Url = "https://ses.suzlon.com/SSAMS/";

            public static string NDC_Url = ConfigurationManager.AppSettings["NDC_Url"].ToString();
            public static string IJP_Url = ConfigurationManager.AppSettings["IJP_Url"].ToString();
            public static string EmployeeConfirmation_Url = ConfigurationManager.AppSettings["EmployeeConfirmation_Url"].ToString();
            public static string FacilityIndent_Url = ConfigurationManager.AppSettings["FacilityIndent_Url"].ToString();
            public static string OHM_Url = ConfigurationManager.AppSettings["OHM_Url"].ToString();
            public static string SSAMS_Url = ConfigurationManager.AppSettings["SSAMS_Url"].ToString();

        }

        public struct CorpComUrl
        {
            //UAT Url

            //public const string MailerTemplate_Url = "https://uat-int.suzlon.com/ses/MailerTemplate";
            //public const string Policies_Url = "http://explore.suzlon.com/cs/bm/Policy/Forms/AllItems.aspx?RootFolder=%2Fcs%2Fbm%2FPolicy%2FCorp%20com%20Policy&FolderCTID=0x01200042704BE0DE3CC74681F9F1AD9155223F&View={F5A34F81-8249-4627-A0EC-CF77B1EE1114}&InitialTabId=Ribbon%2EDocument&VisibilityContext=WSSTabPersistence";
            //public const string Suzlon_Logo_Url = "http://explore.suzlon.com/cs/bm/Policy/Forms/AllItems.aspx?RootFolder=%2Fcs%2Fbm%2FPolicy%2FSuzlon%20logo%20and%20usage%20guidelines&FolderCTID=0x01200042704BE0DE3CC74681F9F1AD9155223F&View={F5A34F81-8249-4627-A0EC-CF77B1EE1114}&InitialTabId=Ribbon%2EDocument&VisibilityContext=WSSTabPersistence";


            //Prod Url

            //public const string MailerTemplate_Url = "https://ses.suzlon.com/MailerTemplate";
            public const string Policies_Url = "http://explore.suzlon.com/cs/bm/Policy/Forms/AllItems.aspx?RootFolder=%2Fcs%2Fbm%2FPolicy%2FCorp%20com%20Policy&FolderCTID=0x01200042704BE0DE3CC74681F9F1AD9155223F&View={F5A34F81-8249-4627-A0EC-CF77B1EE1114}&InitialTabId=Ribbon%2EDocument&VisibilityContext=WSSTabPersistence";
            public const string Suzlon_Logo_Url = "http://explore.suzlon.com/cs/bm/Policy/Forms/AllItems.aspx?RootFolder=%2Fcs%2Fbm%2FPolicy%2FSuzlon%20logo%20and%20usage%20guidelines&FolderCTID=0x01200042704BE0DE3CC74681F9F1AD9155223F&View={F5A34F81-8249-4627-A0EC-CF77B1EE1114}&InitialTabId=Ribbon%2EDocument&VisibilityContext=WSSTabPersistence";

            public static string MailerTemplate_Url = ConfigurationManager.AppSettings["MailerTemplate_Url"].ToString();          
            public static string Windchimes_Url = ConfigurationManager.AppSettings["Windchimes_Url"].ToString();          
            public static string Digitalsignature_Url = ConfigurationManager.AppSettings["Digitalsignature_Url"].ToString();          
            public static string CHROConnect_Url = ConfigurationManager.AppSettings["CHROConnect_Url"].ToString();          
            public static string CEOConnect_Url = ConfigurationManager.AppSettings["CEOConnect_Url"].ToString();          
           
            public static string SuzlonHelpdesk_URL = ConfigurationManager.AppSettings["SuzlonHelpdesk_URL"].ToString();          
            public static string ITHelpdesk_URL = ConfigurationManager.AppSettings["ITHelpdesk_URL"].ToString();          
          
            public static string CorpComp_Helpdesk_URL = ConfigurationManager.AppSettings["CorpComp_Helpdesk_URL"].ToString();          
           
            public static string CAMS_URL = ConfigurationManager.AppSettings["CAMS_URL"].ToString();          



        }



        public enum RequestStatus
        {
            //= 0,
            Open = 1,
            Closed = 2,
            InProgress = 4,
            Query_To_User = 5,
            Transfer_Call = 6
        }

        public struct UserRoles
        {
            public const string one = "Assignee";
            public const string two = "Requester";
        }

        public enum LoginMode
        {
            Admin = 0,
            Assignee = 1,
            Requester = 1,
        }

        public enum LoginRole
        {
            Admin = 0,
            Assignee = 1,
            Requester = 1,
        }

        public enum TimesheetStatus
        {
            Save = 1,
            Submitted = 2,
            Approved = 3,
            SentBack = 4,
            ReSubmitted = 5
        }
    }
}