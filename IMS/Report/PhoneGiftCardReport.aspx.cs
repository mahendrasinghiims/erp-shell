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
    public partial class PhoneGiftCardReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e) { report = new AllReportProvider(); }

        #region [Web Method - Get Gift And Phone Card Report]
        /// <summary>
        /// Get GST Report
        /// </summary>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetGiftAndPhoneCardReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.GiftPhoneCardDailyReport : ReportTypeEnum.GiftPhoneCardMonthlyReport;
            List<GiftPhoneCardReportModel> lstGiftPhoneCardReport = report.GetGiftAndPhoneCardReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstGiftPhoneCardReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}