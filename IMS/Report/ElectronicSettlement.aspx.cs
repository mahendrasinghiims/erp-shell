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
    public partial class ElectronicSettlement : System.Web.UI.Page
    {
        private static IReport report { get { return new AllReportProvider(); } }
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        [WebMethod]
        public static string GetElectronicSettlementReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.ElectronicSettlementDailyReport : ReportTypeEnum.ElectronicSettlementMonthlyReport;
            List<ElectronicSalesReportModel> lstFuel = report.GetElectronicSettlementReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstFuel);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetCurrentMonthDateRange()
        {
            DateTime currentDate = DateTime.Today;
            DateTime firstDateOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            DateTime lastDateOfMonth = firstDateOfMonth.AddMonths(1).AddDays(-1);

            var dateRange = new
            {
                FirstDate = firstDateOfMonth.ToString("dd-MMM-yyyy"),
                LastDate = lastDateOfMonth.ToString("dd-MMM-yyyy")
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(dateRange);
        }
       
        [WebMethod]
        public static string GetSite()
        {
            List<CommonModel> lstSite = new CommonProvider().GetSite();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstSite);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}