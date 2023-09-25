using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    class CommonEnum
    {
    }
    public enum ReportTypeEnum
    {
        DepartmentSalesMonthlyReport = 1,
        DepartmentSalesDailyReport = 2,
        ElectronicSettlementMonthlyReport = 3,
        ElectronicSettlementDailyReport = 4,
        CStoreMonthlyReport = 5,
        CStoreDailyReport = 6,
    }
    public enum SkipUberDoordashReportTypeEnum
    {
        SkipSalesMonthlyReport = 2,
        SkipSalesDailyReport = 1,
        UberSalesMonthlyReport = 4,
        UberSalesDailyReport = 3,
        DoordashMonthlyReport = 6,
        DoordashDailyReport = 5,
        CombineMonthlyReport = 8,
        CombineDailyReport = 7
    }


    public enum SkipUberDoordashEnum
    {
        SkipSalesReport = 1,
        UberSalesReport = 2,
        DoordashReport = 3,
        CombineReport = 4,
    }
}
