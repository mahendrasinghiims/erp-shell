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
        SkipSalesMonthlyReport = 1,
        SkipSalesDailyReport = 2,
        UberSalesMonthlyReport = 3,
        UberSalesDailyReport = 4,
        DoordashMonthlyReport = 5,
        DoordashDailyReport = 6,
        CombineMonthlyReport = 7,
        CombineDailyReport = 8
    }


    public enum SkipUberDoordashEnum
    {
        SkipSalesReport = 1,
        UberSalesReport = 2,
        DoordashReport = 3,
        CombineReport = 4,
    }
}
