using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class InventoryReport : System.Web.UI.Page
    {
        private static IReport report { get { return new AllReportProvider(); } }
        protected void Page_Load(object sender, EventArgs e)
        {
        }
        [WebMethod]
        public static string GetInventoryReport(DateTime fromDate, DateTime toDate, int type,string category,int storePoint,string sitecode)
        {
            var reportEnum = new ReportTypeEnum();
            if (type == 1)
                reportEnum = ReportTypeEnum.InventoryMonthlyReport;
            else if (type == 2)
                reportEnum = ReportTypeEnum.InventoryYearlyReport;
            else
                reportEnum = ReportTypeEnum.InventoryDailyReport;
            List<InventoryReportModel> timesheetReport = report.GetInventoryReport(reportEnum, sitecode, fromDate, toDate, category, storePoint);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(timesheetReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetItemCategoryList(string stockPoint)
        {
            List<ItemCategoryModel> result = report.GetCategoryForDropdown(Convert.ToInt32(stockPoint));
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;            
        }

        #region [Web Method - Get Payroll Companies For Dropdown]
        /// <summary>
        /// Get Company For Dropdown
        /// </summary>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            List<SiteCompanyModel> result = report.GetCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Get Site By CompanyName For Dropdown]
        /// <summary>
        /// Get Site By CompanyName For Dropdown
        /// </summary>
        /// <param name="companyName"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            List<SiteCommonModel> result = report.GetSiteByCompanyNameForDropdown(companyName);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}