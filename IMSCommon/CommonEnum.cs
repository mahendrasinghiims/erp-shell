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
        CarWashMonthlyReport = 7,
        CarWashDailyReport = 8,
        RentMonthlyReport = 9,
        RentDailyReport = 10,
        FuelSaleMonthlyReport = 11,
        FuelSaleDailyReport = 12,
        CashSettlementMonthlyReport = 13,
        CashSettlementDailyReport = 14,
        EmployeePaymentMonthlyReport = 15,
        EmployeePaymentDailyReport = 16,
        CashInvoiceMonthlyReport = 17,
        CashInvoiceDailyReport = 18,
        SalesComparisonReport = 19,
        DepartmentWiseSalesComparisonReport = 20,
        GSTMonthlyReport = 21,
        GSTDailyReport = 22,
        GiftPhoneCardMonthlyReport = 23,
        GiftPhoneCardDailyReport = 24,
        EmpPayMonthlyReport = 37,
        EmpPayDailyReport = 38,
        CashReceivedDailyReport = 39,
        CashReceivedMonthlyReport = 40,
        SmokeMarginDailyReport = 41,
        SmokeMarginMonthlyReport = 42,
        InventoryMonthlyReport = 43,
        InventoryYearlyReport = 44,
        InventoryDailyReport = 45,
        USDDailyReport = 46,
        USDMonthlyReport = 47,
        LoanAccountDailyReport = 48,
        LoanAccountMonthlyReport = 49,
        GSTPayableMonthlyReport = 99,
        GSTPayableQuaterlyReport = 98,
        TenderDailyReport = 101,
        TenderMonthlyReport = 102,
        BankDropDailyReport = 103,
        BankDropMonthlyReport = 104,
        BankRecReport = 105,
        PendingBankRecReport = 106,
        CreditCardRecReport = 107,
        PendingCreditCardRecReport = 108,
        CreditCardExpMonthlyReport=109,
        CreditCardExpDailyReport = 110,
        VendorExpMonthlyReport = 111,
        VendorExpDailyReport = 112,
        CCExpMonthlyReport = 113,
        CCExpDailyReport = 114,
        BankCashReport = 115,
        CreditCardReport = 116,
        PSTDailyReport = 30,
        PSTMonthlyReport = 31,
        GSTCollectedPaidDailyReport = 117,
        GSTCollectedPaidMonthlyReport = 118,
        PSTCollectedPaidDailyReport = 119,
        PSTCollectedPaidMonthlyReport = 120,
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
