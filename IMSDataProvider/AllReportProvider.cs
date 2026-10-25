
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
        private List<T> ExecuteCreditCommonReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",
                                                       DateTime? fromDate = null, DateTime? toDate = null, string creditcard = "") where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@Filter",Value=creditcard}
                    };
            var _proc = @"sp_ReportCredit @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate,@Filter";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }

        private List<T> ExecuteBankCashReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",DateTime? fromDate = null, DateTime? toDate = null, int id = 0,string OpeningBalance="0") where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@id",Value=id },
                          new SqlParameter {ParameterName="@OpeningBalance",Value=OpeningBalance}
                    };
            var _proc = @"sp_BankCashReport @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate,@id,@OpeningBalance";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }
        private List<T> ExecuteCreditCardReportProcedure<T>(ReportTypeEnum reportType, string CrCardNm = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0") where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@CrCardNm",Value=CrCardNm},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@id",Value=id },
                          new SqlParameter {ParameterName="@OpeningBalance",Value=OpeningBalance}
                    };
            var _proc = @"sp_CreditCardReport @spTypeId,@CrCardNm,@EmployeeId,@FromDate,@ToDate,@id,@OpeningBalance";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }

        #endregion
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
        private List<T> ExecuteInventoryReportProcedure<T>(ReportTypeEnum reportType, string siteCode, string empId,
                                                       DateTime? fromDate = null, DateTime? toDate = null, string category = "", int storePoint = 0) where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@Categry",Value=category},
                          new SqlParameter {ParameterName="@StoreType",Value=storePoint}
                         };
            var _proc = @"usp_GetInventoryReport @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate,@Categry,@StoreType";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }
        private List<T> ExecuteInventoryCommonReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",
                                                       DateTime? fromDate = null, DateTime? toDate = null, int ItemCategory = 0, int StockPointID = 0, int subcategory = 0) where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@ItemCategory",Value=ItemCategory},
                          new SqlParameter {ParameterName="@StockPointID",Value=StockPointID},
                          new SqlParameter {ParameterName="@SubItemCategory",Value=subcategory}
                    };
            var _proc = @"Get_InventoryReport_V1 @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate,@ItemCategory,@StockPointID,@SubItemCategory";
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

        #region [Get Rent Report]
        /// <summary>
        /// Data Provider - Get Rent Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CreditCadExpReportModel> GetCreditCardExpReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, string creditcard = "")
        {
            try
            {
                List<CreditCadExpReportModel> lst = new List<CreditCadExpReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Rent Mothly Report
                    if (reportType == ReportTypeEnum.CreditCardExpMonthlyReport)
                        lst = ExecuteCreditCommonReportProcedure<CreditCadExpReportModel>(reportType, siteCode, "", fromDate, toDate, creditcard);

                    // This code will send Rent Daily Report
                    if (reportType == ReportTypeEnum.CreditCardExpDailyReport)
                        lst = ExecuteCreditCommonReportProcedure<CreditCadExpReportModel>(reportType, siteCode, "", fromDate, toDate, creditcard);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCadExpReportModel>(); }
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
        public List<CreditCadExpReportModel> GetVendorPaymentExpReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, string bank = "")
        {
            try
            {
                List<CreditCadExpReportModel> lst = new List<CreditCadExpReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Rent Mothly Report
                    if (reportType == ReportTypeEnum.VendorExpMonthlyReport)
                        lst = ExecuteCreditCommonReportProcedure<CreditCadExpReportModel>(reportType, siteCode, "", fromDate, toDate, bank);

                    // This code will send Rent Daily Report
                    if (reportType == ReportTypeEnum.VendorExpDailyReport)
                        lst = ExecuteCreditCommonReportProcedure<CreditCadExpReportModel>(reportType, siteCode, "", fromDate, toDate, bank);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCadExpReportModel>(); }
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
        public List<CreditCadExpReportModel> GetCCPaymentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, string creditcard = "")
        {
            try
            {
                List<CreditCadExpReportModel> lst = new List<CreditCadExpReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Rent Mothly Report
                    if (reportType == ReportTypeEnum.VendorExpMonthlyReport)
                        lst = ExecuteCreditCommonReportProcedure<CreditCadExpReportModel>(reportType, siteCode, "", fromDate, toDate, creditcard);

                    // This code will send Rent Daily Report
                    if (reportType == ReportTypeEnum.VendorExpDailyReport)
                        lst = ExecuteCreditCommonReportProcedure<CreditCadExpReportModel>(reportType, siteCode, "", fromDate, toDate, creditcard);
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCadExpReportModel>(); }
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
        #region [Get CashSettlement Report]
        /// <summary>
        /// Get CashSettlement Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CashPayoutModel> GetCashSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    List<CashPayoutModel> lstResult = new List<CashPayoutModel>();
                    // This code will send Cash Settlement Mothly Report
                    if (reportType == ReportTypeEnum.CashSettlementMonthlyReport)
                        lstResult = ExecuteCommonReportProcedure<CashPayoutModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Cash Settlement Daily Report
                    if (reportType == ReportTypeEnum.CashSettlementDailyReport)
                        lstResult = ExecuteCommonReportProcedure<CashPayoutModel>(reportType, siteCode, "", fromDate, toDate);
                    return lstResult;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashPayoutModel>(); }
        }
        #endregion
        #region [Get Employee Payment Report]
        /// <summary>
        /// Get Employee Payment Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="empId"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<EmployeePaymentReportModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<EmployeePaymentReportModel> lstResult = new List<EmployeePaymentReportModel>();
                // This code will send Employee Payment Mothly Report
                if (reportType == ReportTypeEnum.EmpPayMonthlyReport)
                    lstResult = ExecuteCommonReportProcedure<EmployeePaymentReportModel>(reportType, siteCode, empId, fromDate, toDate);
                // This code will send Employee Payment Daily Report
                if (reportType == ReportTypeEnum.EmpPayDailyReport)
                    lstResult = ExecuteCommonReportProcedure<EmployeePaymentReportModel>(reportType, siteCode, empId, fromDate, toDate);

                return lstResult;
            }
            catch (Exception ex)
            {
                return new List<EmployeePaymentReportModel>();
            }

        }
        #endregion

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

        #region [Get Timesheet Report]
        /// <summary>
        /// Get Timesheet Report
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="empId"></param>
        /// <returns></returns>
        public TimesheetReportModel GetTimesheetReport(int companyId, string siteCode,
                                int year = 0, int month = 0, string empId = "")
        {
            try
            {

                DateTime fromDate = new DateTime(year, month, 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);
                decimal workingHours = 0;

                var result = new TimesheetReportModel();
                var timesheetEmployee = new TimesheetEmployeeModel();
                var timesheetDetail = new TimesheetDetailReportModel();

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };

                var _proc = @"sp_GetTimesheetReport @SiteCode,@CompanyId, @EmployeeId, @FromDate, @ToDate";
                var queryResult = ExecuteSQLQueryToList<TimesheetReportModel>(_proc, sqlparams);
                queryResult.ForEach(cc => cc.StrDate = cc.Date.ToString());


                if (queryResult.Count > 0)
                {
                    Int64 maxRowRank = queryResult.Max(cc => cc.RowRank);
                    int numberOfDaysInMonth = DateTime.DaysInMonth(queryResult[0].Date.Year, queryResult[0].Date.Month);
                    // Get All Employees
                    for (int i = 1; i <= maxRowRank; i++)
                    {
                        timesheetEmployee = new TimesheetEmployeeModel();

                        timesheetEmployee.EmployeeName = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.EmployeeName).FirstOrDefault();
                        timesheetEmployee.RowRank = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.RowRank).FirstOrDefault();
                        result.NumOfDaysInMonth = numberOfDaysInMonth;
                        result.EmployeeList.Add(timesheetEmployee);
                    }

                    for (int j = 1; j <= numberOfDaysInMonth; j++)
                    {
                        workingHours = 0;
                        for (int e = 1; e <= maxRowRank; e++)
                        {
                            timesheetDetail = new TimesheetDetailReportModel();
                            timesheetDetail.Date = new DateTime(year, month, j);
                            timesheetDetail.StrDate = timesheetDetail.Date.ToString("dd-MMM-yy");
                            timesheetDetail.Day = timesheetDetail.Date.DayOfWeek.ToString();
                            timesheetDetail.BusinessHours = queryResult[0].BusinessHours;

                            bool doBlankEntry = false;
                            timesheetEmployee = new TimesheetEmployeeModel();
                            var specificDateList = queryResult.Where(cc => cc.Date == timesheetDetail.Date).ToList();
                            if (specificDateList.Count > 0)
                            {
                                var employeeTimeSheet = specificDateList.Where(cc => cc.RowRank == e).FirstOrDefault();
                                if (employeeTimeSheet != null)
                                {
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = workingHours + employeeTimeSheet.Hours;
                                    timesheetDetail.StrHours = employeeTimeSheet.Hours.ToString();
                                    timesheetDetail.SiteCode = employeeTimeSheet.SiteCode;
                                    timesheetDetail.Remark = employeeTimeSheet.Remark;
                                    timesheetDetail.CompanyName = employeeTimeSheet.CompanyName;
                                    timesheetDetail.OpeningTime = employeeTimeSheet.OpeningTime;
                                    timesheetDetail.ClosingTime = employeeTimeSheet.ClosingTime;
                                    timesheetDetail.RowRank = e;
                                    timesheetDetail.RowDateRank = j;
                                }
                                else doBlankEntry = true;
                            }
                            else doBlankEntry = true;

                            if (doBlankEntry)
                            {
                                timesheetDetail.Timings = "Off";
                                timesheetDetail.Hours = 0;
                                timesheetDetail.HoursDifference = 0;
                                timesheetDetail.StrHours = String.Empty;
                                timesheetDetail.Remark = String.Empty;
                                timesheetDetail.RowDateRank = j;
                                timesheetDetail.RowRank = e;
                                doBlankEntry = false;
                            }
                            //if (workingHours > timesheetDetail.BusinessHours)
                            timesheetDetail.HoursDifference = workingHours - timesheetDetail.BusinessHours;
                            timesheetDetail.WorkingHours = workingHours;
                            result.TimesheetDetail.Add(timesheetDetail);
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new TimesheetReportModel(); }
        }

        public TimesheetReportModel GetEmpTimesheetReport(int companyId, string siteCode,
                int year = 0, int month = 0, string empId = "")
        {
            try
            {

                DateTime fromDate = new DateTime(year, month, 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);
                decimal workingHours = 0;

                var result = new TimesheetReportModel();
                var timesheetEmployee = new TimesheetEmployeeModel();
                var timesheetDetail = new TimesheetDetailReportModel();

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };

                var _proc = @"sp_GetEmpTimesheetReport @SiteCode,@CompanyId, @EmployeeId, @FromDate, @ToDate";
                var queryResult = ExecuteSQLQueryToList<TimesheetReportModel>(_proc, sqlparams);
                queryResult.ForEach(cc => cc.StrDate = cc.Date.ToString());


                if (queryResult.Count > 0)
                {
                    Int64 maxRowRank = queryResult.Max(cc => cc.RowRank);
                    int numberOfDaysInMonth = DateTime.DaysInMonth(queryResult[0].Date.Year, queryResult[0].Date.Month);
                    // Get All Employees
                    for (int i = 1; i <= maxRowRank; i++)
                    {
                        timesheetEmployee = new TimesheetEmployeeModel();

                        timesheetEmployee.EmployeeName = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.EmployeeName).FirstOrDefault();
                        timesheetEmployee.RowRank = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.RowRank).FirstOrDefault();
                        result.NumOfDaysInMonth = numberOfDaysInMonth;
                        result.EmployeeList.Add(timesheetEmployee);
                    }

                    for (int j = 1; j <= numberOfDaysInMonth; j++)
                    {
                        workingHours = 0;
                        for (int e = 1; e <= maxRowRank; e++)
                        {
                            timesheetDetail = new TimesheetDetailReportModel();
                            timesheetDetail.Date = new DateTime(year, month, j);
                            timesheetDetail.StrDate = timesheetDetail.Date.ToString("dd-MMM-yy");
                            timesheetDetail.Day = timesheetDetail.Date.DayOfWeek.ToString();
                            timesheetDetail.BusinessHours = queryResult[0].BusinessHours;

                            bool doBlankEntry = false;
                            timesheetEmployee = new TimesheetEmployeeModel();
                            var specificDateList = queryResult.Where(cc => cc.Date == timesheetDetail.Date).ToList();
                            if (specificDateList.Count > 0)
                            {
                                var employeeTimeSheet = specificDateList.Where(cc => cc.RowRank == e).FirstOrDefault();
                                if (employeeTimeSheet != null)
                                {
                                    timesheetDetail.ShiftName = employeeTimeSheet.ShiftName;
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = workingHours + employeeTimeSheet.Hours;
                                    timesheetDetail.StrHours = employeeTimeSheet.Hours.ToString();
                                    timesheetDetail.SiteCode = employeeTimeSheet.SiteCode;
                                    timesheetDetail.Remark = employeeTimeSheet.Remark;
                                    timesheetDetail.CompanyName = employeeTimeSheet.CompanyName;
                                    timesheetDetail.OpeningTime = employeeTimeSheet.OpeningTime;
                                    timesheetDetail.ClosingTime = employeeTimeSheet.ClosingTime;
                                    timesheetDetail.RowRank = e;
                                    timesheetDetail.RowDateRank = j;
                                }
                                else doBlankEntry = true;
                            }
                            else doBlankEntry = true;

                            if (doBlankEntry)
                            {
                                timesheetDetail.Timings = "Off";
                                timesheetDetail.Hours = 0;
                                timesheetDetail.HoursDifference = 0;
                                timesheetDetail.StrHours = String.Empty;
                                timesheetDetail.Remark = String.Empty;
                                timesheetDetail.RowDateRank = j;
                                timesheetDetail.RowRank = e;
                                doBlankEntry = false;
                            }
                            if (workingHours > timesheetDetail.BusinessHours)
                                timesheetDetail.HoursDifference = workingHours - timesheetDetail.BusinessHours;
                            timesheetDetail.WorkingHours = workingHours;
                            result.TimesheetDetail.Add(timesheetDetail);
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new TimesheetReportModel(); }
        }
        public List<EmployeeModelDropdown> GetEmployeeFromClockinNew(string siteCode, int month, int year)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@Month",Value=month},
                          new SqlParameter {ParameterName="@year",Value=year}
                    };
                var _proc = @"usp_GetEmpFromAttendance @SiteCode,@Month,@year";
                var queryResult = ExecuteSQLQueryToList<EmployeeModelDropdown>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<EmployeeModelDropdown>(); }
        }
        #endregion
        public List<SiteCompanyModel> GetCompanyForDropdown()
        {
            //using (RetailERPEntities db = new RetailERPEntities())
            //{
            //    try
            //    {
            //        List<PayrollCompanyModel> lstEmployee = db.tbl_PayrollCompany
            //                    .Select(cc => new PayrollCompanyModel
            //                    {
            //                        PayrollCompanyId = cc.PayrollCompanyId,
            //                        PayrollCompanyName = cc.PayrollCompanyName
            //                    }).ToList();
            //        return lstEmployee;
            //    }
            //    catch (Exception ex)
            //    {
            //        return new List<PayrollCompanyModel>();
            //    }
            //}

            try
            {
                var _proc = @"usp_GetCompany";
                var queryResult = ExecuteSQLQueryToList<SiteCompanyModel>(_proc);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCompanyModel>(); }

        }
        public List<SiteCommonModel> GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                try
                {
                    List<SiteCommonModel> result = db.tbl_Site.Where(cc => cc.CompanyName == companyName || companyName == "")
                                .Select(cc => new SiteCommonModel
                                {
                                    SiteId = cc.SiteCode,
                                    SiteName = cc.SiteName
                                }).ToList();
                    return result;
                }
                catch (Exception ex)
                {
                    return new List<SiteCommonModel>();
                }
            }
        }
        public List<CreditCadExpReportModel> GetCreditCardForDropdown(string SiteCode = "")
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                try
                {
                    List<CreditCadExpReportModel> result = db.CreditCardMasters.Where(cc => cc.SiteId == SiteCode || SiteCode == "")
                                .Select(cc => new CreditCadExpReportModel
                                {
                                    CrCardNm = cc.CrCardNm,
                                    CrCardNo = cc.CrCardNo
                                }).ToList();
                    return result;
                }
                catch (Exception ex)
                {
                    return new List<CreditCadExpReportModel>();
                }
            }
        }

        public List<CreditCadExpReportModel> GetBankForDropdown(string SiteCode = "")
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                try
                {
                    List<CreditCadExpReportModel> result = db.tbl_Bank.Where(cc => cc.SiteId == SiteCode || SiteCode == "")
                                .Select(cc => new CreditCadExpReportModel
                                {
                                    Bank = cc.BankName,
                                    BankId = cc.BankId
                                }).ToList();
                    return result;
                }
                catch (Exception ex)
                {
                    return new List<CreditCadExpReportModel>();
                }
            }
        }
        public List<EmployeeModelDropdown> GetEmployeeFromClockin(int companyId, string siteCode)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@ProcId",Value=2}
                    };
                var _proc = @"sp_GetCommonData @ProcId,@CompanyId, @SiteCode";
                var queryResult = ExecuteSQLQueryToList<EmployeeModelDropdown>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<EmployeeModelDropdown>(); }
        }
        public List<PayrollReportModel> GetPayrollReport(int payrollCompanyId, int year, int month, string CompId = "", string empId = "")
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@PayrollCompanyId",Value=payrollCompanyId},
                          new SqlParameter {ParameterName="@Year",Value=year},
                          new SqlParameter {ParameterName="@Month",Value=month},
                          new SqlParameter {ParameterName="@SiteCode",Value=CompId},
                          new SqlParameter {ParameterName="@EmpId",Value=empId}
                    };
                var _proc = @"sp_PayrollReport @PayrollCompanyId,@Year, @Month,@SiteCode,@EmpId";
                var queryResult = ExecuteSQLQueryToList<PayrollReportModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<PayrollReportModel>(); }
        }

        #region [Get Cash Received Report]
        /// <summary>
        /// Data Provider - Get Cash Received Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CashReceivingReportModel> GetCashReceivingReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<CashReceivingReportModel>();

                // This code will get Cash Received Monthly Report
                if (reportType == ReportTypeEnum.CashReceivedMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<CashReceivingReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Cash Received Daily Report
                result = ExecuteCommonReportProcedure<CashReceivingReportModel>(ReportTypeEnum.CashReceivedDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashReceivingReportModel>(); }
        }
        #endregion
        public List<SiteCommonModel> GetSiteByCompanyId(int companyId = 0)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@PayrollCompanyId",Value=companyId}
                    };
                var _proc = @"usp_GetSiteByCompanyID @PayrollCompanyId";
                var queryResult = ExecuteSQLQueryToList<SiteCommonModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCommonModel>(); }
        }
        public List<SiteCommonModel> GetSiteByEmployeeAttendance(int companyId = 0, int year = 0, int month = 0)
        {
            try
            {

                DateTime fromDate = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@PayrollCompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };
                var _proc = @"usp_GetSiteByCompanyIDWithAtte @PayrollCompanyId,@FromDate,@ToDate";
                var queryResult = ExecuteSQLQueryToList<SiteCommonModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCommonModel>(); }
        }
        #region [Get USD Receive Report]
        /// <summary>
        /// Data Provider -Get USD Receive Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<USDReceiveReportModel> GetUSDReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<USDReceiveReportModel>();
                // This code will get USD Receive Monthly Report
                if (reportType == ReportTypeEnum.USDMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<USDReceiveReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }
                // This code will get USD Receive Daily Report
                result = ExecuteCommonReportProcedure<USDReceiveReportModel>(ReportTypeEnum.USDDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<USDReceiveReportModel>(); }
        }
        public List<BankRecReportModel> GetBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<BankRecReportModel>();
                result = ExecuteCommonReportProcedure<BankRecReportModel>(ReportTypeEnum.BankCashReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankRecReportModel>(); }
        }
        public List<BankRecReportModel> GetBankCashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0,string OpeningBalance="0")
        {
            try
            {
                var result = new List<BankRecReportModel>();
                result = ExecuteBankCashReportProcedure<BankRecReportModel>(ReportTypeEnum.BankCashReport, siteCode, "", fromDate, toDate, id, OpeningBalance);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankRecReportModel>(); }
        }
        public List<CreditCardReportModel> GetCredirCardReport(ReportTypeEnum reportType, string CrCardNm = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0")
        {
            try
            {
                var result = new List<CreditCardReportModel>();
                result = ExecuteCreditCardReportProcedure<CreditCardReportModel>(ReportTypeEnum.CreditCardReport, CrCardNm, "", fromDate, toDate, id, OpeningBalance);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCardReportModel>(); }
        }
        public List<BankRecReportModel> GetPendingBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<BankRecReportModel>();
                result = ExecuteCommonReportProcedure<BankRecReportModel>(ReportTypeEnum.PendingBankRecReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankRecReportModel>(); }
        }
        public List<CreditCardRecReportModel> GetCreditCardRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<CreditCardRecReportModel>();
                result = ExecuteCommonReportProcedure<CreditCardRecReportModel>(ReportTypeEnum.CreditCardRecReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCardRecReportModel>(); }
        }
        public List<CreditCardRecReportModel> GetPendingCreditCardRecReport(string CrCardNm, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<CreditCardRecReportModel>();
                result = ExecuteCommonReportProcedure<CreditCardRecReportModel>(ReportTypeEnum.PendingCreditCardRecReport, CrCardNm, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCardRecReportModel>(); }
        }
        #endregion

        public List<BankReceiveReportModel> GetBankReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<BankReceiveReportModel>();
                // This code will get USD Receive Monthly Report
                if (reportType == ReportTypeEnum.BankDropMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<BankReceiveReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }
                // This code will get USD Receive Daily Report
                result = ExecuteCommonReportProcedure<BankReceiveReportModel>(ReportTypeEnum.BankDropDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankReceiveReportModel>(); }
        }
        #region [Get Loan Account Report]
        /// <summary>
        /// Data Provider -Get Loan Account Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<LoanAccountReportModel> GetLoanAccountReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<LoanAccountReportModel>();
                // This code will get Loan Account Report Model
                if (reportType == ReportTypeEnum.LoanAccountMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<LoanAccountReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }
                // This code will get Loan Account Daily Report
                result = ExecuteCommonReportProcedure<LoanAccountReportModel>(ReportTypeEnum.LoanAccountDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<LoanAccountReportModel>(); }
        }
        #endregion
        #region [Get Inventory Report]
        /// <summary>
        /// Data Provider - Get Inventory Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<InventoryReportModel> GetInventoryReport(ReportTypeEnum reportType, string siteCode, DateTime? fromDate = null, DateTime? toDate = null, string category = "", int storePoint = 0)
        {
            try
            {
                var result = new List<InventoryReportModel>();

                // This code will get Inventory Monthly Report
                if (reportType == ReportTypeEnum.InventoryMonthlyReport)
                {
                    result = ExecuteInventoryReportProcedure<InventoryReportModel>(reportType, siteCode, "", fromDate, toDate, category, storePoint);
                    return result;
                }
                //Inventory Yearly Report
                else if (reportType == ReportTypeEnum.InventoryYearlyReport)
                {
                    result = ExecuteInventoryReportProcedure<InventoryReportModel>(reportType, siteCode, "", fromDate, toDate, category, storePoint);
                    return result;
                }
                else
                    // This code will get Inventory Daily Report
                    result = ExecuteInventoryReportProcedure<InventoryReportModel>(ReportTypeEnum.InventoryDailyReport, siteCode, "", fromDate, toDate, category, storePoint);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<InventoryReportModel>(); }
        }
        public List<InventoryReportModel> GetInventoryReportSSVR(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int ItemCategoryId = 0, int StockPointID = 0, int subcategory = 0)
        {
            try
            {
                var result = new List<InventoryReportModel>();

                // This code will get Inventory Monthly Report
                if (reportType == ReportTypeEnum.InventoryMonthlyReport)
                {
                    result = ExecuteInventoryCommonReportProcedure<InventoryReportModel>(reportType, siteCode, "", fromDate, toDate, ItemCategoryId, StockPointID, subcategory);
                    return result;
                }
                //Inventory Yearly Report
                else if (reportType == ReportTypeEnum.InventoryYearlyReport)
                {
                    result = ExecuteInventoryCommonReportProcedure<InventoryReportModel>(reportType, siteCode, "", fromDate, toDate, ItemCategoryId, StockPointID, subcategory);
                    return result;
                }
                else
                    // This code will get Inventory Daily Report
                    result = ExecuteInventoryCommonReportProcedure<InventoryReportModel>(ReportTypeEnum.InventoryDailyReport, siteCode, "", fromDate, toDate, ItemCategoryId, StockPointID, subcategory);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<InventoryReportModel>(); }
        }
        #endregion
        public TimesheetReportModel GetSiteHoursReport(string siteCode, int year = 0, int month = 0, string empId = "")
        {
            try
            {

                DateTime fromDate = new DateTime(year, month, 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);
                decimal workingHours = 0;

                var result = new TimesheetReportModel();
                var timesheetEmployee = new TimesheetEmployeeModel();
                var timesheetDetail = new TimesheetDetailReportModel();

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };

                var _proc = @"sp_GetSiteHoursReport @SiteCode, @EmployeeId, @FromDate, @ToDate";
                var queryResult = ExecuteSQLQueryToList<TimesheetReportModel>(_proc, sqlparams);
                queryResult.ForEach(cc => cc.StrDate = cc.Date.ToString());


                if (queryResult.Count > 0)
                {
                    Int64 maxRowRank = queryResult.Max(cc => cc.RowRank);
                    int numberOfDaysInMonth = DateTime.DaysInMonth(queryResult[0].Date.Year, queryResult[0].Date.Month);
                    // Get All Employees
                    for (int i = 1; i <= maxRowRank; i++)
                    {
                        timesheetEmployee = new TimesheetEmployeeModel();

                        timesheetEmployee.EmployeeName = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.EmployeeName).FirstOrDefault();
                        timesheetEmployee.RowRank = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.RowRank).FirstOrDefault();
                        result.NumOfDaysInMonth = numberOfDaysInMonth;
                        result.EmployeeList.Add(timesheetEmployee);
                    }

                    for (int j = 1; j <= numberOfDaysInMonth; j++)
                    {
                        workingHours = 0;
                        for (int e = 1; e <= maxRowRank; e++)
                        {
                            timesheetDetail = new TimesheetDetailReportModel();
                            timesheetDetail.Date = new DateTime(year, month, j);
                            timesheetDetail.StrDate = timesheetDetail.Date.ToString("dd-MMM-yy");
                            timesheetDetail.Day = timesheetDetail.Date.DayOfWeek.ToString();
                            timesheetDetail.BusinessHours = queryResult[0].BusinessHours;

                            bool doBlankEntry = false;
                            timesheetEmployee = new TimesheetEmployeeModel();
                            var specificDateList = queryResult.Where(cc => cc.Date == timesheetDetail.Date).ToList();
                            if (specificDateList.Count > 0)
                            {
                                var employeeTimeSheet = specificDateList.Where(cc => cc.RowRank == e).FirstOrDefault();
                                if (employeeTimeSheet != null)
                                {
                                    timesheetDetail.ShiftName = employeeTimeSheet.ShiftName;
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = workingHours + employeeTimeSheet.Hours;
                                    timesheetDetail.StrHours = employeeTimeSheet.Hours.ToString();
                                    timesheetDetail.SiteCode = employeeTimeSheet.SiteCode;
                                    timesheetDetail.Remark = employeeTimeSheet.Remark;
                                    timesheetDetail.CompanyName = employeeTimeSheet.CompanyName;
                                    timesheetDetail.OpeningTime = employeeTimeSheet.OpeningTime;
                                    timesheetDetail.ClosingTime = employeeTimeSheet.ClosingTime;
                                    timesheetDetail.RowRank = e;
                                    timesheetDetail.RowDateRank = j;
                                }
                                else doBlankEntry = true;
                            }
                            else doBlankEntry = true;

                            if (doBlankEntry)
                            {
                                timesheetDetail.Timings = "Off";
                                timesheetDetail.Hours = 0;
                                timesheetDetail.HoursDifference = 0;
                                timesheetDetail.StrHours = String.Empty;
                                timesheetDetail.Remark = String.Empty;
                                timesheetDetail.RowDateRank = j;
                                timesheetDetail.RowRank = e;
                                doBlankEntry = false;
                            }
                            if (workingHours > timesheetDetail.BusinessHours)
                                timesheetDetail.HoursDifference = workingHours - timesheetDetail.BusinessHours;
                            timesheetDetail.WorkingHours = workingHours;
                            result.TimesheetDetail.Add(timesheetDetail);
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new TimesheetReportModel(); }

        }
        #region [Get Company Report]
        /// <summary>
        /// Get Company Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <returns></returns>
        public List<CompanyReportModel> GetCompanyReport(string siteCode, string companyName)
        {
            try
            {

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyName",Value=companyName}
                    };

                var _proc = @"sp_GetCompanyReport @SiteCode,@CompanyName";
                return ExecuteSQLQueryToList<CompanyReportModel>(_proc, sqlparams);
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CompanyReportModel>(); }
        }
        #endregion
        public List<GSTPayableReportModel> GetGSTPayableReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<GSTPayableReportModel>();

                // This code will get GST Mothly Report
                if (reportType == ReportTypeEnum.GSTPayableMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<GSTPayableReportModel>(reportType, siteCode, "", fromDate, toDate);
                    //result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                    return result;
                }

                // This code will get GST Quaterly Report
                result = ExecuteCommonReportProcedure<GSTPayableReportModel>(ReportTypeEnum.GSTPayableQuaterlyReport, siteCode, "", fromDate, toDate);
                //result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<GSTPayableReportModel>(); }
        }


        #region [Get Smoke Margin Report]
        /// <summary>
        /// Data Provider - Get Smoke Margin Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<SmokeMarginReportModel> GetSmokeMarginReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<SmokeMarginReportModel>();

                // This code will get Smoke MArgin Monthly Report
                if (reportType == ReportTypeEnum.SmokeMarginMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<SmokeMarginReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Smoke MArgin Daily Report
                result = ExecuteCommonReportProcedure<SmokeMarginReportModel>(ReportTypeEnum.SmokeMarginDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SmokeMarginReportModel>(); }
        }
        #endregion
        public List<ItemCategoryModel> GetCategoryForDropdown(int stockPoint)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                try
                {
                    List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdownByStock(stockPoint);

                    if (stockPoint == 2)
                    {
                        result.Insert(0, new ItemCategoryModel
                        {
                            ItemCategoryId = 2,
                            ItemCategoryName = "Lotto",
                        });
                        result.Insert(0, new ItemCategoryModel
                        {
                            ItemCategoryId = 4,
                            ItemCategoryName = "Tobacco",
                        });
                        result.Insert(0, new ItemCategoryModel
                        {
                            ItemCategoryId = 7,
                            ItemCategoryName = "E-Cigarette",
                        });
                    }
                    result.Insert(0, new ItemCategoryModel
                    {
                        ItemCategoryId = 0,
                        ItemCategoryName = "<-Select->"
                    });
                    return result;
                }
                catch (Exception ex)
                {
                    return new List<ItemCategoryModel>();
                }
            }
        }

        #region [Get Invoice Report]
        /// <summary>
        /// Data Provider - Get Invoice Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<InvoiceRportModel> GetInvoiceReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                if (reportType == ReportTypeEnum.CashInvoiceMonthlyReport)
                {
                    using (RetailERPEntities db = new RetailERPEntities())
                    {
                        return ExecuteCommonReportProcedure<InvoiceRportModel>(reportType, siteCode, "", fromDate, toDate);
                    }
                }
                else
                {
                    return ExecuteCommonReportProcedure<InvoiceRportModel>(ReportTypeEnum.CashInvoiceDailyReport, siteCode, "", fromDate, toDate);
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<InvoiceRportModel>(); }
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
        public List<TenderReportModel> GetTenderReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<TenderReportModel>();

                // This code will get Tender Mothly Report
                if (reportType == ReportTypeEnum.TenderMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<TenderReportModel>(reportType, siteCode, "", fromDate, toDate);
                    //result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                    return result;
                }

                // This code will get Tender Daily Report
                result = ExecuteCommonReportProcedure<TenderReportModel>(ReportTypeEnum.TenderDailyReport, siteCode, "", fromDate, toDate);
                //result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TenderReportModel>(); }
        }
        #endregion

        public string GetSiteNameByCode(string code)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                string name = db.tbl_Site.Where(cc => cc.SiteCode == code).Select(cc => cc.SiteName).FirstOrDefault();
                return name;
            }
        }
        #region [Get Car Wash Report]
        /// <summary>
        /// Data Provider - Get Car Wash Report
        /// </summary>
        /// <param name="toDate"></param>
        /// <param name="fromDate"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public List<CarWashModel> GetCarWashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<CarWashModel> lstResult = new List<CarWashModel>();
                // This code will send Fuel Mothly Report
                if (reportType == ReportTypeEnum.CarWashMonthlyReport)
                    lstResult = ExecuteCommonReportProcedure<CarWashModel>(reportType, siteCode, "", fromDate, toDate);

                // This code will send Fuel Daily Report
                if (reportType == ReportTypeEnum.CarWashDailyReport)
                    lstResult = ExecuteCommonReportProcedure<CarWashModel>(reportType, siteCode, "", fromDate, toDate);
                return lstResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CarWashModel>(); }
        }
        #endregion

        public List<AccountModel> GetAccountDropdown(string siteCode)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode}
                    };
                var _proc = @"sp_GetAllAccountOpeningList @SiteCode";
                var queryResult = ExecuteSQLQueryToList<AccountModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountModel>(); }
        }
        public List<PnlReport> GetSitePnLReport(string siteCode, int year = 0,int month=0 )
        {
            try
            {
                var sqlparams = new SqlParameter[]
                {
                    new SqlParameter("@SiteCode", siteCode),
                    new SqlParameter("@Year", year),
                    new SqlParameter("@Month", month)
                };

                string _proc = "EXEC GetPnLReportData @SiteCode, @Year,@Month";

                var result = ExecuteSQLQueryToList<PnlReport>(_proc, sqlparams);
                return result ?? new List<PnlReport>();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<AccountModel> GetCreditCardDropdown(string siteCode)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode}
                    };
                var _proc = @"usp_GetCreditCardList @SiteCode";
                var queryResult = ExecuteSQLQueryToList<AccountModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountModel>(); }
        }
        public List<TenderDetailModel> GetPSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<TenderDetailModel> lstResult = new List<TenderDetailModel>();
                try
                {
                    using (RetailERPEntities db = new RetailERPEntities())
                    {
                        // This code will send PST Mothly Report
                        if (reportType == ReportTypeEnum.PSTMonthlyReport)
                            lstResult = ExecuteCommonReportProcedure<TenderDetailModel>(reportType, siteCode, "", fromDate, toDate);

                        // This code will send PST Daily Report
                        if (reportType == ReportTypeEnum.PSTDailyReport)
                            lstResult = ExecuteCommonReportProcedure<TenderDetailModel>(reportType, siteCode, "", fromDate, toDate);
                        return lstResult;
                    }
                }
                catch (Exception ex)
                { string errorMsg = ex.Message; return new List<TenderDetailModel>(); }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TenderDetailModel>(); }
        }

        public List<SiteCompanyModel> GetSiteCompanyForDropdown()
        {
            try
            {
                var _proc = @"usp_GetCompany";
                var queryResult = ExecuteSQLQueryToList<SiteCompanyModel>(_proc);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCompanyModel>(); }
        }

        #region [Get GST Collected and Paid Report]
        public List<GSTCollectedPaidReportModel> GetGSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    List<string> siteCodes = ParseGstReportSiteCodes(db, siteCode);
                    var siteResults = new List<GSTCollectedPaidReportModel>();

                    foreach (string code in siteCodes)
                    {
                        string siteName = db.tbl_Site.Where(s => s.SiteCode == code).Select(s => s.SiteName).FirstOrDefault() ?? code;

                        if (reportType == ReportTypeEnum.GSTCollectedPaidMonthlyReport && fromDate.HasValue && toDate.HasValue)
                        {
                            var cursor = new DateTime(fromDate.Value.Year, fromDate.Value.Month, 1);
                            var end = new DateTime(toDate.Value.Year, toDate.Value.Month, 1);

                            while (cursor <= end)
                            {
                                var monthStart = cursor;
                                var monthEnd = new DateTime(cursor.Year, cursor.Month, DateTime.DaysInMonth(cursor.Year, cursor.Month));
                                if (monthStart < fromDate.Value) monthStart = fromDate.Value;
                                if (monthEnd > toDate.Value) monthEnd = toDate.Value;

                                siteResults.Add(BuildGstCollectedPaidSummary(db, code, siteName, monthStart, monthEnd, true));
                                cursor = cursor.AddMonths(1);
                            }
                        }
                        else
                        {
                            DateTime start = fromDate ?? DateTime.Today;
                            DateTime endDate = toDate ?? DateTime.Today;
                            siteResults.Add(BuildGstCollectedPaidSummary(db, code, siteName, start, endDate, false));
                        }
                    }

                    if (siteCodes.Count <= 1)
                        return siteResults;

                    var consolidatedResults = new List<GSTCollectedPaidReportModel>();
                    bool isMonthly = reportType == ReportTypeEnum.GSTCollectedPaidMonthlyReport;

                    if (isMonthly)
                    {
                        foreach (var periodGroup in siteResults
                            .GroupBy(r => new { r.YearNumber, r.MonthNumber, r.MonthName, r.StrFromDate, r.StrToDate, r.StrDate })
                            .OrderBy(g => g.Key.YearNumber).ThenBy(g => g.Key.MonthNumber))
                        {
                            consolidatedResults.Add(BuildConsolidatedGstSummary(periodGroup.ToList(), true));
                        }
                    }
                    else
                    {
                        consolidatedResults.Add(BuildConsolidatedGstSummary(siteResults, false));
                    }

                    return consolidatedResults.Concat(siteResults).ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<GSTCollectedPaidReportModel>();
            }
        }

        private static List<string> ParseGstReportSiteCodes(RetailERPEntities db, string siteCode)
        {
            if (!string.IsNullOrWhiteSpace(siteCode))
            {
                return siteCode.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList();
            }

            return db.tbl_Site
                .OrderBy(s => s.SiteName)
                .Select(s => s.SiteCode)
                .Where(c => c != null && c != "")
                .ToList();
        }

        private static GSTCollectedPaidReportModel BuildConsolidatedGstSummary(List<GSTCollectedPaidReportModel> siteItems, bool isMonthly)
        {
            var first = siteItems.First();
            decimal salesGstCollected = siteItems.Sum(x => x.SalesGstCollected);
            decimal invoiceGstPaid = siteItems.Sum(x => x.InvoiceGstPaid);
            decimal shellEftDeposit = siteItems.Sum(x => x.ShellEftDeposit);
            decimal cashNightDeposit = siteItems.Sum(x => x.CashNightDeposit);
            decimal bankDepositGstReceived = siteItems.Sum(x => x.BankDepositGstReceived);
            decimal shellEftWithdrawal = siteItems.Sum(x => x.ShellEftWithdrawal);
            decimal bankWithdrawalGstPaid = siteItems.Sum(x => x.BankWithdrawalGstPaid);
            decimal totalSales = siteItems.Sum(x => x.TotalSales);
            decimal totalInvoiceAmount = siteItems.Sum(x => x.TotalInvoiceAmount);
            decimal totalGstReceived = salesGstCollected + bankDepositGstReceived;
            decimal totalGstPaid = invoiceGstPaid + bankWithdrawalGstPaid;

            return new GSTCollectedPaidReportModel
            {
                IsConsolidated = true,
                SiteCode = "",
                SiteName = "Consolidated",
                StrFromDate = first.StrFromDate,
                StrToDate = first.StrToDate,
                StrDate = first.StrDate,
                YearNumber = first.YearNumber,
                MonthNumber = first.MonthNumber,
                MonthName = isMonthly ? first.MonthName : string.Empty,
                SalesGstCollected = salesGstCollected,
                PdiGstCollectedReceived = bankDepositGstReceived,
                OtherGstReceived = 0M,
                TotalGstReceived = totalGstReceived,
                ShellEftDeposit = shellEftDeposit,
                CashNightDeposit = cashNightDeposit,
                BankDepositGstReceived = bankDepositGstReceived,
                InvoiceGstPaid = invoiceGstPaid,
                PdiGstPaid = bankWithdrawalGstPaid,
                OtherGstPaid = 0M,
                TotalGstPaid = totalGstPaid,
                ShellEftWithdrawal = shellEftWithdrawal,
                BankWithdrawalGstPaid = bankWithdrawalGstPaid,
                TotalGstPayable = totalGstReceived - totalGstPaid,
                TotalSales = totalSales,
                TotalInvoiceAmount = totalInvoiceAmount
            };
        }

        private GSTCollectedPaidReportModel BuildGstCollectedPaidSummary(
            RetailERPEntities db,
            string siteCode,
            string siteName,
            DateTime fromDate,
            DateTime toDate,
            bool isMonthly)
        {
            DateTime rangeStart = fromDate.Date;
            DateTime rangeEnd = toDate.Date;

            decimal salesGstCollected = db.tbl_CStore
                .Where(c => (c.SiteId == siteCode)
                    && c.SaleDocDate >= rangeStart && c.SaleDocDate <= rangeEnd)
                .ToList()
                .Sum(c => c.Tax ?? 0M);

            var tenderRows = db.TenderDetailNews
               .Where(p => (p.SiteCode == siteCode)
                   && p.SaleDocDate >= rangeStart && p.SaleDocDate <= rangeEnd)
               .ToList();

            // TenderDetailNew has no CStoreSale; TotalPosSale is the POS sale total for the day.
            decimal TotalSale = tenderRows.Sum(p =>
                 (p.TotalPosSale ?? 0M));

            decimal invoiceGstPaid = 0M;
            decimal invoiceAmount = 0M;
            try
            {
                // Match Invoice Report (Invoice.aspx): only invoices that have a matching
                // Purchase/Invoice EOD file and valid vendor/payment mode.
                const string invoiceReportFilterSql = @"
                  FROM dbo.tbl_Invoice t1
                  INNER JOIN dbo.tbl_Vendor t2 ON t2.VendorID = t1.VendorID
                  INNER JOIN dbo.ModeOfPayment t3 ON t3.ModeOfPaymentID = t2.MOPID
                  INNER JOIN dbo.tbl_EODFile e
                      ON e.PhysicalName = t1.InvoiceFileName
                     AND e.siteid = t1.siteid
                     AND CONVERT(DATE, e.InitDate) = CONVERT(DATE, t1.InvoiceDate)
                  WHERE e.SaleType = 'Purchase/Invoice'
                    AND t1.SiteId = {0}
                    AND CONVERT(DATE, t1.InvoiceDate) >= {1}
                    AND CONVERT(DATE, t1.InvoiceDate) <= {2}";

                invoiceGstPaid = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(t1.InvoiceGSTAmount, 0))" + invoiceReportFilterSql,
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

                invoiceAmount = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(t1.InvoiceAmount, 0))" + invoiceReportFilterSql,
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;
            }
            catch
            {
                // Fallback: sum invoices by site/date only (same as previous behaviour)
                invoiceGstPaid = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(InvoiceGSTAmount, 0))
                      FROM dbo.tbl_Invoice
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, InvoiceDate) >= {1}
                        AND CONVERT(DATE, InvoiceDate) <= {2}",
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

                invoiceAmount = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(InvoiceAmount, 0))
                      FROM dbo.tbl_Invoice
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, InvoiceDate) >= {1}
                        AND CONVERT(DATE, InvoiceDate) <= {2}",
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;
            }

            // BankTrans – site and date filtered
            // Received:
            //   3. a = SUM(BCredit) Description like %Direct Deposit Accounts Payable%  (Shell EFT Deposit)
            //   4. b = SUM(BCredit) Description like %Deposit Night%                    (Cash Deposit)
            //   5. GST = (a + b) / 105 * 5
            // Paid:
            //   3. a = SUM(BDebit)  Description like %Direct Debit Accounts Payable%   (Shell EFT Withdrawal)
            //   4. GST = a / 105 * 5
            decimal shellEftDeposit = 0M;
            decimal cashNightDeposit = 0M;
            decimal shellEftWithdrawal = 0M;
            try
            {
                shellEftDeposit = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(BCredit, 0))
                      FROM dbo.BankTrans
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, TransactionDate) >= {1}
                        AND CONVERT(DATE, TransactionDate) <= {2}
                        AND Description LIKE {3}",
                    siteCode, rangeStart, rangeEnd, "%Direct Deposit Accounts Payable%").FirstOrDefault() ?? 0M;

                cashNightDeposit = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(BCredit, 0))
                      FROM dbo.BankTrans
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, TransactionDate) >= {1}
                        AND CONVERT(DATE, TransactionDate) <= {2}
                        AND Description LIKE {3}",
                    siteCode, rangeStart, rangeEnd, "%Deposit Night%").FirstOrDefault() ?? 0M;

                shellEftWithdrawal = db.Database.SqlQuery<decimal?>(
                    @"SELECT SUM(ISNULL(BDebit, 0))
                      FROM dbo.BankTrans
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, TransactionDate) >= {1}
                        AND CONVERT(DATE, TransactionDate) <= {2}
                        AND Description LIKE {3}",
                    siteCode, rangeStart, rangeEnd, "%Direct Debit Accounts Payable%").FirstOrDefault() ?? 0M;
            }
            catch
            {
                var bankRows = db.BankTrans
                    .Where(b => b.SiteId == siteCode
                        && b.TransactionDate >= rangeStart
                        && b.TransactionDate <= rangeEnd
                        && b.Description != null)
                    .ToList();

                shellEftDeposit = bankRows
                    .Where(b => b.Description.IndexOf("Direct Deposit Accounts Payable", StringComparison.OrdinalIgnoreCase) >= 0)
                    .Sum(b => b.BCredit ?? 0M);

                cashNightDeposit = bankRows
                    .Where(b => b.Description.IndexOf("Deposit Night", StringComparison.OrdinalIgnoreCase) >= 0)
                    .Sum(b => b.BCredit ?? 0M);

                shellEftWithdrawal = bankRows
                    .Where(b => b.Description.IndexOf("Direct Debit Accounts Payable", StringComparison.OrdinalIgnoreCase) >= 0)
                    .Sum(b => b.BDebit ?? 0M);
            }

            decimal bankDepositGstReceived = Math.Round((shellEftDeposit + cashNightDeposit) / 105M * 5M, 2, MidpointRounding.AwayFromZero);
            decimal bankWithdrawalGstPaid = Math.Round(shellEftWithdrawal / 105M * 5M, 2, MidpointRounding.AwayFromZero);

            decimal totalGstReceived = salesGstCollected + bankDepositGstReceived;
            decimal totalGstPaid = invoiceGstPaid + bankWithdrawalGstPaid;

            return new GSTCollectedPaidReportModel
            {
                SiteCode = siteCode,
                SiteName = siteName,
                StrFromDate = fromDate.ToString("dd-MMM-yyyy"),
                StrToDate = toDate.ToString("dd-MMM-yyyy"),
                StrDate = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy"),
                YearNumber = fromDate.Year,
                MonthNumber = fromDate.Month,
                MonthName = isMonthly
                    ? System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(fromDate.Month)
                    : string.Empty,
                SalesGstCollected = salesGstCollected,
                PdiGstCollectedReceived = bankDepositGstReceived,
                OtherGstReceived = 0M,
                TotalGstReceived = totalGstReceived,
                ShellEftDeposit = shellEftDeposit,
                CashNightDeposit = cashNightDeposit,
                BankDepositGstReceived = bankDepositGstReceived,
                InvoiceGstPaid = invoiceGstPaid,
                PdiGstPaid = bankWithdrawalGstPaid,
                OtherGstPaid = 0M,
                TotalGstPaid = totalGstPaid,
                ShellEftWithdrawal = shellEftWithdrawal,
                BankWithdrawalGstPaid = bankWithdrawalGstPaid,
                TotalGstPayable = totalGstReceived - totalGstPaid,
                TotalSales = TotalSale,
                TotalInvoiceAmount = invoiceAmount
            };
        }
        #endregion

        #region [Get PST Collected and Paid Report]
        public List<PSTCollectedPaidReportModel> GetPSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    List<string> siteCodes = ParseGstReportSiteCodes(db, siteCode);
                    var siteResults = new List<PSTCollectedPaidReportModel>();

                    foreach (string code in siteCodes)
                    {
                        string siteName = db.tbl_Site.Where(s => s.SiteCode == code).Select(s => s.SiteName).FirstOrDefault() ?? code;

                        if (reportType == ReportTypeEnum.PSTCollectedPaidMonthlyReport && fromDate.HasValue && toDate.HasValue)
                        {
                            var cursor = new DateTime(fromDate.Value.Year, fromDate.Value.Month, 1);
                            var end = new DateTime(toDate.Value.Year, toDate.Value.Month, 1);

                            while (cursor <= end)
                            {
                                var monthStart = cursor;
                                var monthEnd = new DateTime(cursor.Year, cursor.Month, DateTime.DaysInMonth(cursor.Year, cursor.Month));
                                if (monthStart < fromDate.Value) monthStart = fromDate.Value;
                                if (monthEnd > toDate.Value) monthEnd = toDate.Value;

                                siteResults.Add(BuildPstCollectedPaidSummary(db, code, siteName, monthStart, monthEnd, true));
                                cursor = cursor.AddMonths(1);
                            }
                        }
                        else
                        {
                            DateTime start = fromDate ?? DateTime.Today;
                            DateTime endDate = toDate ?? DateTime.Today;
                            siteResults.Add(BuildPstCollectedPaidSummary(db, code, siteName, start, endDate, false));
                        }
                    }

                    if (siteCodes.Count <= 1)
                        return siteResults;

                    var consolidatedResults = new List<PSTCollectedPaidReportModel>();
                    bool isMonthly = reportType == ReportTypeEnum.PSTCollectedPaidMonthlyReport;

                    if (isMonthly)
                    {
                        foreach (var periodGroup in siteResults
                            .GroupBy(r => new { r.YearNumber, r.MonthNumber, r.MonthName, r.StrFromDate, r.StrToDate, r.StrDate })
                            .OrderBy(g => g.Key.YearNumber).ThenBy(g => g.Key.MonthNumber))
                        {
                            consolidatedResults.Add(BuildConsolidatedPstSummary(periodGroup.ToList(), true));
                        }
                    }
                    else
                    {
                        consolidatedResults.Add(BuildConsolidatedPstSummary(siteResults, false));
                    }

                    return consolidatedResults.Concat(siteResults).ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<PSTCollectedPaidReportModel>();
            }
        }

        private static PSTCollectedPaidReportModel BuildConsolidatedPstSummary(List<PSTCollectedPaidReportModel> siteItems, bool isMonthly)
        {
            var first = siteItems.First();
            decimal salesPstCollected = siteItems.Sum(x => x.SalesPstCollected);
            decimal pdiPstCollectedReceived = siteItems.Sum(x => x.PdiPstCollectedReceived);
            decimal otherPstReceived = siteItems.Sum(x => x.OtherPstReceived);
            decimal invoicePstPaid = siteItems.Sum(x => x.InvoicePstPaid);
            decimal pdiPstPaid = siteItems.Sum(x => x.PdiPstPaid);
            decimal otherPstPaid = siteItems.Sum(x => x.OtherPstPaid);
            decimal totalPstReceived = salesPstCollected + pdiPstCollectedReceived + otherPstReceived;
            decimal totalPstPaid = invoicePstPaid + pdiPstPaid + otherPstPaid;

            return new PSTCollectedPaidReportModel
            {
                IsConsolidated = true,
                SiteCode = "",
                SiteName = "Consolidated",
                StrFromDate = first.StrFromDate,
                StrToDate = first.StrToDate,
                StrDate = first.StrDate,
                YearNumber = first.YearNumber,
                MonthNumber = first.MonthNumber,
                MonthName = isMonthly ? first.MonthName : string.Empty,
                SalesPstCollected = salesPstCollected,
                PdiPstCollectedReceived = pdiPstCollectedReceived,
                OtherPstReceived = otherPstReceived,
                TotalPstReceived = totalPstReceived,
                InvoicePstPaid = invoicePstPaid,
                PdiPstPaid = pdiPstPaid,
                OtherPstPaid = otherPstPaid,
                TotalPstPaid = totalPstPaid,
                TotalPstPayable = totalPstReceived - totalPstPaid
            };
        }

        private PSTCollectedPaidReportModel BuildPstCollectedPaidSummary(
            RetailERPEntities db,
            string siteCode,
            string siteName,
            DateTime fromDate,
            DateTime toDate,
            bool isMonthly)
        {
            DateTime rangeStart = fromDate.Date;
            DateTime rangeEnd = toDate.Date;

            decimal salesPstCollected = 0;

            // PDI / Tender PST collected (legacy TenderDetail when available for site)
            decimal pdiPstCollectedReceived = db.TenderDetailNews
                .Where(p => p.SiteCode == siteCode
                    && p.SaleDocDate >= rangeStart && p.SaleDocDate <= rangeEnd)
                .ToList()
                .Sum(p => p.Taxes ?? 0M);

            decimal invoicePstPaid = db.Database.SqlQuery<decimal?>(
                @"SELECT SUM(ISNULL(InvoicePSTAmount, 0))
                  FROM dbo.tbl_Invoice
                  WHERE SiteId = {0}
                    AND CONVERT(DATE, InvoiceDate) >= {1}
                    AND CONVERT(DATE, InvoiceDate) <= {2}",
                siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

            decimal totalPstReceived = salesPstCollected + pdiPstCollectedReceived;
            decimal totalPstPaid = invoicePstPaid;

            return new PSTCollectedPaidReportModel
            {
                SiteCode = siteCode,
                SiteName = siteName,
                StrFromDate = fromDate.ToString("dd-MMM-yyyy"),
                StrToDate = toDate.ToString("dd-MMM-yyyy"),
                StrDate = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy"),
                YearNumber = fromDate.Year,
                MonthNumber = fromDate.Month,
                MonthName = isMonthly
                    ? System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(fromDate.Month)
                    : string.Empty,
                SalesPstCollected = salesPstCollected,
                PdiPstCollectedReceived = pdiPstCollectedReceived,
                OtherPstReceived = 0,
                TotalPstReceived = totalPstReceived,
                InvoicePstPaid = invoicePstPaid,
                PdiPstPaid = 0,
                OtherPstPaid = 0,
                TotalPstPaid = totalPstPaid,
                TotalPstPayable = totalPstReceived - totalPstPaid
            };
        }
        #endregion
    }
}
