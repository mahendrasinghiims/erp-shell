

using IMSCommon;
using IMSCommon.Interfaces;
using IMSEntityModel;
using PayrollDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Linq;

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
                        lst= ExecuteCommonReportProcedure<ElectronicSalesReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Electronic Settlement Daily Report
                    if (reportType == ReportTypeEnum.ElectronicSettlementDailyReport)
                        lst= ExecuteCommonReportProcedure<ElectronicSalesReportModel>(reportType, siteCode, "", fromDate, toDate);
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
        public List<SkipUberDoordashReportModel> GetSkipUberDoordashSalesReport(int reportType,bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<SkipUberDoordashReportModel> lst = new List<SkipUberDoordashReportModel>();
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    // This code will send Skip Sales Mothly Report
                    if (isMonthly && reportType == (int)SkipUberDoordashReportTypeEnum.SkipSalesMonthlyReport)
                        return lst;

                    // This code will send Skip Sales Daily Report
                    if (!isMonthly && reportType == (int)SkipUberDoordashReportTypeEnum.SkipSalesDailyReport)
                        return lst;

                    // This code will send Uber Sales Mothly Report
                    if (isMonthly && reportType == (int)SkipUberDoordashReportTypeEnum.UberSalesMonthlyReport)
                        return lst;

                    // This code will send Uber Sales Daily Report
                    if (!isMonthly && reportType == (int)SkipUberDoordashReportTypeEnum.UberSalesDailyReport)
                        return lst;

                    // This code will send Doordash Sales Mothly Report
                    if (isMonthly && reportType == (int)SkipUberDoordashReportTypeEnum.DoordashMonthlyReport)
                        return lst;

                    // This code will send Doordash Sales Daily Report
                    if (!isMonthly && reportType == (int)SkipUberDoordashReportTypeEnum.DoordashDailyReport)
                        return lst;
                    return lst;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SkipUberDoordashReportModel>(); }
        }

    }
}
