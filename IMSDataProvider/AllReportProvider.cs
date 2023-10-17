
#region [ Namespaces ]

using IMSCommon;
using IMSCommon.Interfaces;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

#endregion

namespace IMSDataProvider
{
    public class AllReportProvider : BaseDataProvider, IReport
    {
        #region [Execute Common Report Procedure]
        /// <summary>
        /// Execute Common Report Procedure
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        private List<T> ExecuteCommonReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",
                                                       DateTime? fromDate = null, DateTime? toDate = null) where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };
            var _proc = @"sp_Report @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }
        #endregion
        #region [Get Department Sales Report]
        /// <summary>
        /// Data Provider - Get Department Sales Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<DepartmentSalesReportModel> GetDepartmentSalesReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<DepartmentSalesReportModel> lst = new List<DepartmentSalesReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Electronic Settlement Mothly Report
                    if (reportType == ReportTypeEnum.DepartmentSalesMonthlyReport)
                        lst = ExecuteCommonReportProcedure<DepartmentSalesReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Electronic Settlement Daily Report
                    if (reportType == ReportTypeEnum.DepartmentSalesDailyReport)
                        lst = ExecuteCommonReportProcedure<DepartmentSalesReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<DepartmentSalesReportModel>(); }
        }
        #endregion
        #region [Get Electronic Settlement Report]
        /// <summary>
        /// Data Provider - Get Electronic Settlement Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<ElectronicSalesReportModel> GetElectronicSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<ElectronicSalesReportModel> lst = new List<ElectronicSalesReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Electronic Settlement Mothly Report
                    if (reportType == ReportTypeEnum.ElectronicSettlementMonthlyReport)
                        lst = ExecuteCommonReportProcedure<ElectronicSalesReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Electronic Settlement Daily Report
                    if (reportType == ReportTypeEnum.ElectronicSettlementDailyReport)
                        lst = ExecuteCommonReportProcedure<ElectronicSalesReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<ElectronicSalesReportModel>(); }
        }
        #endregion
        #region [Get CStoreSale Report]
        /// <summary>
        /// Data Provider - Get CStoreSale Report
        /// </summary>
        /// <param name="SiteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CStoreReportModel> GetCStoreSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {

                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send CStore Monthly Report
                    if (reportType == ReportTypeEnum.CStoreMonthlyReport)
                        return ExecuteCommonReportProcedure<CStoreReportModel>(reportType, siteCode, "", fromDate, toDate);


                    // This code will send CStore Daily Report
                    return db.TenderDetails.Where(cc => cc.SiteCode == siteCode || siteCode == "").AsEnumerable()
                                    .Where(cc => (toDate == null || cc.SaleDocDate <= toDate) &&
                                    (fromDate == null || cc.SaleDocDate >= fromDate))
                                    .Select(cc => new CStoreReportModel()
                                    {
                                        SaleDocDate = cc.SaleDocDate,
                                        CStoreDate = cc.SaleDocDate.ToString("yyyy-MMM-dd"),
                                        TotalCStoreSale = cc.CStoreSale.ToString(),
                                        //GSTCollected = cc.GSTCollected.ToString(),
                                        //PSTCollected = cc.PSTCollected.ToString()
                                    })
                                    .OrderBy(cc => cc.SaleDocDate)
                                    .ToList();
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CStoreReportModel>(); }
        }
        #endregion


        #region [Get Skip Uber Doordash Sales Report]
        /// <summary>
        /// Data Provider - Get Skip Uber Doordash Sales Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<SkipUberDoordashReportModel> GetSkipUberDoordashSalesReport(int reportType, bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    SkipUberDoordashReportTypeEnum spReportType = SkipUberDoordashReportTypeEnum.CombineDailyReport;

                    if (reportType == (int)SkipUberDoordashEnum.SkipSalesReport)
                        spReportType = isMonthly ? SkipUberDoordashReportTypeEnum.SkipSalesMonthlyReport :
                                SkipUberDoordashReportTypeEnum.SkipSalesDailyReport;

                    if (reportType == (int)SkipUberDoordashEnum.DoordashReport)
                        spReportType = isMonthly ? SkipUberDoordashReportTypeEnum.DoordashMonthlyReport :
                                SkipUberDoordashReportTypeEnum.DoordashDailyReport;

                    if (reportType == (int)SkipUberDoordashEnum.UberSalesReport)
                        spReportType = isMonthly ? SkipUberDoordashReportTypeEnum.UberSalesMonthlyReport :
                                SkipUberDoordashReportTypeEnum.UberSalesDailyReport;

                    if (reportType == (int)SkipUberDoordashEnum.CombineReport)
                        spReportType = isMonthly ? SkipUberDoordashReportTypeEnum.CombineMonthlyReport :
                                SkipUberDoordashReportTypeEnum.CombineDailyReport;

                    var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@ReportType",Value=(int)spReportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };

                    string _proc = @"sp_DoordashSkipUberReport @ReportType,@SiteCode,@FromDate,@ToDate";
                    return ExecuteSQLQueryToList<SkipUberDoordashReportModel>(_proc, sqlparams);
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SkipUberDoordashReportModel>(); }
        }
        #endregion
        #region [Get CarWash Sales Report]
        /// <summary>
        /// Data Provider - Get CarWash Sales Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CarWashSalesReportModel> GetCarWashSalesReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<CarWashSalesReportModel> lst = new List<CarWashSalesReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Car Wash Mothly Report
                    if (reportType == ReportTypeEnum.CarWashMonthlyReport)
                        lst = ExecuteCommonReportProcedure<CarWashSalesReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Car Wash Daily Report
                    if (reportType == ReportTypeEnum.CarWashDailyReport)
                        lst = ExecuteCommonReportProcedure<CarWashSalesReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CarWashSalesReportModel>(); }
        }
        #endregion

        #region [Get Rent Report]
        /// <summary>
        /// Data Provider - Get Rent Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<RentReportModel> GetRentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<RentReportModel> lst = new List<RentReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Rent Mothly Report
                    if (reportType == ReportTypeEnum.RentMonthlyReport)
                        lst = ExecuteCommonReportProcedure<RentReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Rent Daily Report
                    if (reportType == ReportTypeEnum.RentDailyReport)
                        lst = ExecuteCommonReportProcedure<RentReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<RentReportModel>(); }
        }
        #endregion

        #region [Get Fuel Sale Report]
        /// <summary>
        /// Data Provider - Get Fuel Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<FuelSaleReportModel> GetFuelSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<FuelSaleReportModel> lst = new List<FuelSaleReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Fuel Sale Mothly Report
                    if (reportType == ReportTypeEnum.FuelSaleMonthlyReport)
                        lst = ExecuteCommonReportProcedure<FuelSaleReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Fuel Sale Daily Report
                    if (reportType == ReportTypeEnum.FuelSaleDailyReport)
                        lst = ExecuteCommonReportProcedure<FuelSaleReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<FuelSaleReportModel>(); }
        }
        #endregion
        public List<CashSettlementReportModel> GetCashSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<CashSettlementReportModel> lst = new List<CashSettlementReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Cash Settlement Mothly Report
                    if (reportType == ReportTypeEnum.CashSettlementMonthlyReport)
                        lst = ExecuteCommonReportProcedure<CashSettlementReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Cash Settlement Daily Report
                    if (reportType == ReportTypeEnum.CashSettlementDailyReport)
                        lst = ExecuteCommonReportProcedure<CashSettlementReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashSettlementReportModel>(); }
        }
        public List<EmployeePaymentReportModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<EmployeePaymentReportModel> lst = new List<EmployeePaymentReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Cash Settlement Mothly Report
                    if (reportType == ReportTypeEnum.EmployeePaymentMonthlyReport)
                        lst = ExecuteCommonReportProcedure<EmployeePaymentReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Cash Settlement Daily Report
                    if (reportType == ReportTypeEnum.EmployeePaymentDailyReport)
                        lst = ExecuteCommonReportProcedure<EmployeePaymentReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<EmployeePaymentReportModel>(); }
        }

        public List<EmployeeCommonModel> GetEmployeesClockIn()
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                try
                {
                    List<EmployeeCommonModel> lstEmployee = db.tbl_Employee
                                .Select(cc => new EmployeeCommonModel
                                {
                                    EmpId = cc.EmpId,
                                    EmpName = cc.EmpName
                                }).ToList();
                    return lstEmployee;
                }
                catch (Exception ex)
                {
                    return new List<EmployeeCommonModel>();
                }
            }
        }
        #region [Get Cash Invoice Report]
        /// <summary>
        /// Data Provider - Get Cash Invoice Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CashInvoiceReportModel> GetCashInvoiceReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<CashInvoiceReportModel> lst = new List<CashInvoiceReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Cash Invoice Mothly Report
                    if (reportType == ReportTypeEnum.CashInvoiceMonthlyReport)
                        lst = ExecuteCommonReportProcedure<CashInvoiceReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Cash Invoice Daily Report
                    if (reportType == ReportTypeEnum.CashInvoiceDailyReport)
                        lst = ExecuteCommonReportProcedure<CashInvoiceReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashInvoiceReportModel>(); }
        }
        #endregion
        #region [Get Sales Comparison Report]
        /// <summary>
        /// Get Sales Comparison Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<SalesComparisonReportModel> GetSalesComparisonReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<SalesComparisonReportModel>();
                result = ExecuteCommonReportProcedure<SalesComparisonReportModel>(ReportTypeEnum.SalesComparisonReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SalesComparisonReportModel>(); }
        }
        #endregion
        #region [Get Departmentwise Sales Comparison Report]
        /// <summary>
        /// Get Departmentwise Sales Comparison Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<DepartmentWiseSalesComparisonReportModel> GetDepartmentwiseSalesComparisonReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<DepartmentWiseSalesComparisonReportModel>();
                result = ExecuteCommonReportProcedure<DepartmentWiseSalesComparisonReportModel>(ReportTypeEnum.DepartmentWiseSalesComparisonReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<DepartmentWiseSalesComparisonReportModel>(); }
        }
        #endregion

        #region [Get GST Report]
        /// <summary>
        /// Data Provider - Get GST Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<GSTReportModel> GetGSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<GSTReportModel>();

                // This code will get GST Mothly Report
                if (reportType == ReportTypeEnum.GSTMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<GSTReportModel>(reportType, siteCode, "", fromDate, toDate);
                    result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                    return result;
                }

                // This code will get GST Daily Report
                result = ExecuteCommonReportProcedure<GSTReportModel>(ReportTypeEnum.GSTDailyReport, siteCode, "", fromDate, toDate);
                result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<GSTReportModel>(); }
        }
        #endregion


        #region [Get Gift And Phone Card Report]
        /// <summary>
        /// Data Provider - Get Gift And Phone Card Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<GiftPhoneCardReportModel> GetGiftAndPhoneCardReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                // This code will get Gift And Phone Card Mothly Report
                if (reportType == ReportTypeEnum.GiftPhoneCardMonthlyReport)
                    return ExecuteCommonReportProcedure<GiftPhoneCardReportModel>(reportType, siteCode, "", fromDate, toDate);

                // This code will get Gift And Phone Card Daily Report
                var result = ExecuteCommonReportProcedure<GiftPhoneCardReportModel>(ReportTypeEnum.GiftPhoneCardDailyReport, siteCode, "", fromDate, toDate);
                result.ForEach(cc => cc.StrTransactionDate = cc.TransactionDate.ToString("dd-MM-yyyy"));
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<GiftPhoneCardReportModel>(); }
        }
        #endregion
    }
}
