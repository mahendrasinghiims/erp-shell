using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon.Interfaces
{
    public interface IReport
    {
        List<DepartmentSalesReportModel> GetDepartmentSalesReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<ElectronicSalesReportModel> GetElectronicSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CStoreReportModel> GetCStoreSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<SkipUberDoordashReportModel> GetSkipUberDoordashSalesReport(int reportType, bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CarWashSalesReportModel> GetCarWashSalesReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<RentReportModel> GetRentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<FuelSaleReportModel> GetFuelSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CashSettlementReportModel> GetCashSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<EmployeePaymentReportModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<EmployeeCommonModel> GetEmployeesClockIn();
        List<CashInvoiceReportModel> GetCashInvoiceReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<SalesComparisonReportModel> GetSalesComparisonReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<DepartmentWiseSalesComparisonReportModel> GetDepartmentwiseSalesComparisonReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<GSTReportModel> GetGSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Get Gift And Phone Card Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<GiftPhoneCardReportModel> GetGiftAndPhoneCardReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        TimesheetReportModel GetTimesheetReport(int companyId, string siteCode,
                                int year=0, int month=0, string empId = "");
        List<PayrollCompanyModel> GetCompanyForDropdown();
        List<SiteCommonModel> GetSiteByCompanyNameForDropdown(string companyName = "");
        List<EmployeeModelDropdown> GetEmployeeFromClockin(int companyId, string siteCode);
        List<PayrollReportModel> GetPayrollReport(int payrollCompanyId, int year, int month, string CompId = "", string empId = "");
    }
}
