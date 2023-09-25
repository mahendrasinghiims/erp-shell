using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.Report
{
    public partial class CStoreSale : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new AllReportProvider();
        }


        [WebMethod]
        public static string GetCStoreSaleReport(string isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.DepartmentSalesDailyReport : ReportTypeEnum.DepartmentSalesMonthlyReport;
            List<DepartmentSalesReportModel> lstCStoreSale = report.GetDepartmentSalesReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstCStoreSale);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}