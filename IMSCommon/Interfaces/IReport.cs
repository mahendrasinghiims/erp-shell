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
        List<CashPayoutModel> GetCashSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<EmployeePaymentReportModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null);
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
        List<EmployeeModelDropdown> GetEmployeeFromClockinNew(string siteCode, int month, int year);
        List<SiteCompanyModel> GetCompanyForDropdown();
        List<SiteCommonModel> GetSiteByCompanyNameForDropdown(string companyName = "");
        List<EmployeeModelDropdown> GetEmployeeFromClockin(int companyId, string siteCode);
        List<PayrollReportModel> GetPayrollReport(int payrollCompanyId, int year, int month, string CompId = "", string empId = "");
        List<CashReceivingReportModel> GetCashReceivingReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<SiteCommonModel> GetSiteByCompanyId(int companyId = 0);
        List<SiteCommonModel> GetSiteByEmployeeAttendance(int companyId = 0, int year = 0, int month = 0);
        TimesheetReportModel GetEmpTimesheetReport(int companyId, string siteCode, int year, int month, string empId = "");
        List<USDReceiveReportModel> GetUSDReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankRecReportModel> GetBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankRecReportModel> GetPendingBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CreditCardRecReportModel> GetCreditCardRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CreditCardRecReportModel> GetPendingCreditCardRecReport(string CrCardNm, DateTime? fromDate = null, DateTime? toDate = null);
        List<InventoryReportModel> GetInventoryReportSSVR(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int ItemCategoryId = 0, int StockPointID = 0,int subcategory=0);
        List<LoanAccountReportModel> GetLoanAccountReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<InventoryReportModel> GetInventoryReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null,string category="",int storePoint=0);
        TimesheetReportModel GetSiteHoursReport(string siteCode,int year = 0, int month = 0, string empId = "");
        List<PnlReport> GetSitePnLReport(string siteCode, int year = 0,int Month=0);
        List<BankReceiveReportModel> GetBankReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankRecReportModel> GetBankCashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0,string OpeningBalance="0");
        List<CreditCardReportModel> GetCredirCardReport(ReportTypeEnum reportType, string CrCardNm = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0");
        #region [Get Company Report]
        /// <summary>
        /// Get Company Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <returns></returns>
        List<CompanyReportModel> GetCompanyReport(string siteCode, string companyName);

        #endregion
        #region [Get GST Payable Report]
        /// <summary>
        /// Get GST Payable Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<GSTPayableReportModel> GetGSTPayableReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion
        List<SmokeMarginReportModel> GetSmokeMarginReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        List<ItemCategoryModel> GetCategoryForDropdown(int stockPoint);
        #region [Get Invoice Report]
        /// <summary>
        /// Get Invoice Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<InvoiceRportModel> GetInvoiceReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion

        List<TenderReportModel> GetTenderReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        /// <summary>
        /// Car Wash Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<CarWashModel> GetCarWashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        string GetSiteNameByCode(string code);

        List<CreditCadExpReportModel> GetCreditCardExpReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null,string creditcard="");

        List<CreditCadExpReportModel> GetVendorPaymentExpReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null,string bank="");
        List<CreditCadExpReportModel> GetCCPaymentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null,string creditcard="");
        List<CreditCadExpReportModel> GetCreditCardForDropdown(string SiteCode = "");
        List<CreditCadExpReportModel> GetBankForDropdown(string SiteCode = "");
        List<AccountModel> GetAccountDropdown(string siteCode);
        List<AccountModel> GetCreditCardDropdown(string siteCode);
        List<TenderDetailModel> GetPSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<SiteCompanyModel> GetSiteCompanyForDropdown();
        List<GSTCollectedPaidReportModel> GetGSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<PSTCollectedPaidReportModel> GetPSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

    }
}
