using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class AllReportModel
    {
    }
    public class ElectronicSettlementReportModel
    {
        public decimal FuelSale { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal TobaccoSale { get; set; }
        public decimal OnlineLottoSale { get; set; }
        public decimal ScratchandWin { get; set; }
        public decimal WWFSale { get; set; }
        public decimal PhoneCardSale { get; set; }
        public decimal GiftCardSale { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal OtherSale { get; set; }
        public decimal TotalOfCategoriesSale { get; set; }
        public decimal DifferenceOfCategory { get; set; }
        public decimal MerchandiseSale { get; set; }
        public decimal Tax { get; set; }
        public decimal ContainerDeposit { get; set; }




        public decimal TotalOfSaleandTax { get; set; }
        public decimal AirmileCollector { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal LotteryWinner { get; set; }
        public decimal Cash { get; set; }
        public decimal UberEats { get; set; }
        public decimal Payout { get; set; }
        public decimal SafeDrop { get; set; }
        public decimal TotalOfTender { get; set; }
        public decimal Shortage { get; set; }
        public decimal CigaretteSales { get; set; }
        public decimal CarWash { get; set; }

        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfTotalFuelSale { get; set; }
        public decimal SumOfCStoreSale { get; set; }
        public decimal SumOfTobaccoSale { get; set; }
    }

    public class CStoreReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string CStoreDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public string TotalCStoreSale { get; set; }
        public string GSTCollected { get; set; }
        public string PSTCollected { get; set; }
        public decimal SumOfTotalCStoreSale { get; set; }
        public decimal SumOfGSTCollected { get; set; }
        public decimal SumOfPSTCollected { get; set; }
    }

    public class DepartmentSalesReportModel
    {
        public int YearNumber { get; set; }
        public string SaleDocDate { get; set; }
        public string SiteName { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal TobaccoSale { get; set; }
        public decimal OnlineLottoSale { get; set; }
        public decimal ScratchandWin { get; set; }
        public decimal MilkSale { get; set; }
        public decimal WWFSale { get; set; }
        public decimal PhoneCardSale { get; set; }
        public decimal GiftCardSale { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal OtherSale { get; set; }
        public decimal CigaretteSales { get; set; }
        public decimal TotalOfCategoriesSale { get; set; }
        public decimal DifferenceOfCategory { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfCStoreSale { get; set; }
        public decimal SumOfTobaccoSale { get; set; }
        public decimal SumOfOnlineLottoSale { get; set; }
        public decimal SumOfScratchandWin { get; set; }
        public decimal SumOfMilkSale { get; set; }
        public decimal SumOfWWFSale { get; set; }
        public decimal SumOfPhoneCardSale { get; set; }
        public decimal SumOfGiftCardSale { get; set; }
        public decimal SumOfActivationFee { get; set; }
        public decimal SumOfOtherSale { get; set; }
        public decimal SumOfCigaretteSales { get; set; }
        public decimal SumOfTotalOfCategoriesSale { get; set; }
        public decimal SumOfDifferenceOfCategory { get; set; }
        public decimal SumOfTax { get; set; }
        public decimal Tax { get; set; }
        public decimal ID { set; get; }
        public string SiteCode { get; set; }
    }
    public class ElectronicSalesReportModel
    {
        public int YearNumber { get; set; }
        public string VoucherDate { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal SumOfDailyStoreRentIncludingGST { get; set; }
        public decimal SumOfGSTPaidOnRent { get; set; }
        public decimal SumOfNetRent { get; set; }
        public decimal SumOfActualCommision { get; set; }
        public decimal SumOfFuelComExcludingGST { get; set; }
        public decimal SumOfRecGSTOnFuel { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfCommisionDiff { get; set; }
        public decimal SumOfCardsReimbursement { get; set; }
        public decimal SumOfDebit { get; set; }
        public decimal SumOfCredit { get; set; }
        public decimal SumOfTotalCrDr { get; set; }
        public decimal SumOfDiffCrDr { get; set; }
        public decimal SumOfActualSettlement { get; set; }
        public decimal SumOfTotalSettlement { get; set; }
        public decimal SumOfFinalSettlement { get; set; }
        public decimal SumOfDiffSettlements { get; set; }
        public decimal SumOfFairShare { get; set; }
        public decimal SumOfOtherCharges { get; set; }
        public decimal SumOfFoodOtherCredits { get; set; }
        public decimal SumOfRunningDiff { get; set; }
        public decimal DailyStoreRentIncludingGST { get; set; }
        public decimal GSTPaidOnRent { get; set; }
        public decimal NetRent { get; set; }
        public decimal ActualCommision { get; set; }
        public decimal FuelComExcludingGST { get; set; }
        public decimal RecGSTOnFuel { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal CommisionDiff { get; set; }
        public decimal CardsReimbursement { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal TotalCrDr { get; set; }
        public decimal DiffCrDr { get; set; }
        public decimal ActualSettlement { get; set; }
        public decimal TotalSettlement { get; set; }
        public decimal FinalSettlement { get; set; }
        public decimal DiffSettlements { get; set; }
        public decimal FairShare { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal FoodOtherCredits { get; set; }
        public decimal RunningDiff { get; set; }
    }
    public class SkipUberDoordashReportModel
    {
        public int YearNumber { get; set; }
        public string MonthName { get; set; }
        public int MonthNumber { get; set; }
        public string StrSaleDocDate { get; set; }
        public string SiteName { get; set; }
        public decimal SalefromReconcillation { get; set; }
        public decimal SaleFromPortal { get; set; }
        public decimal SaleDiff { get; set; }
        public decimal Settlement { get; set; }
        public decimal DiffSettlement { get; set; }

        public decimal SumOfTotalSaleFormEODReconcillation { get; set; }
        public decimal SumOfTotalSaleFromPortal { get; set; }
        public decimal SumOfTotalDifference { get; set; }
        public decimal SumOfTotalSettlement { get; set; }
        public decimal SumOfTotalDifferenceInSettlement { get; set; }
        public int ID { get; set; }
        public string SiteCode { get; set; }
    }
    public class CarWashSalesReportModel
    {
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public decimal SumOfCarWash { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SaleDocDate { get; set; }
        public decimal CarWash { get; set; }
    }
    public class RentReportModel
    {
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public decimal SumOfNetRent { get; set; }
        public decimal SumOfGSTPaidOnRent { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string VoucherDate { get; set; }
        public decimal GSTPaidOnRent { get; set; }
        public decimal NetRent { get; set; }
    }
    public class CreditCadExpReportModel
    {
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public decimal SumOfNetRent { get; set; }
        public decimal SumOfGSTPaidOnRent { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string VoucherDate { get; set; }
        public decimal GSTPaidOnRent { get; set; }
        public decimal NetRent { get; set; }

        public string Company { get; set; }
        public string SiteId { get; set; }
        public string VoucherNo { get; set; }
        public string TransDate { get; set; }
        public string CrCardNm { get; set; }
        public string CrCardNo { get; set; }
        public string Vendor { get; set; }
        public string VendorDocNo { get; set; }
        public decimal TransAmt { get; set; }
        public decimal GST { get; set; }
        public decimal PST { get; set; }
        public decimal NetAmt { get; set; }
        public string Particular { get; set; }
        public string CreateDt { get; set; }
        public string CardStatus { get; set; }
        public string ReconcileStatus { get; set; }
        public string CrCardSNo { get; set; }
        public string EXPLink { get; set; }
        public string Bank { get; set; }
        public string ChequeNo { get; set; }
        public string InvNo { get; set; }
        public int SNO { get; set; }
        public string BankId { get; set; }
    }
    public class FuelSaleReportModel
    {
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public decimal SUMOfTotalFuelSale { get; set; }
        public decimal SUMOfTotalFuelVolume { get; set; }
        public decimal SUMOfFuelComExcludingGST { get; set; }
        public decimal SumOfGSTOnFuel { get; set; }
        public decimal SUMOfTotalFuelCommission { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SaleDocDate { get; set; }
        public decimal TotalFuelSale { get; set; }
        public decimal TotalFuelVolume { get; set; }
        public decimal FuelComExcludingGST { get; set; }
        public decimal GSTOnFuel { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public string SiteCode { get; set; }
    }

    public class CashSettlementReportModel
    {
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SaleDocDate { get; set; }
        public string PaymentBy { get; set; }
        public decimal SumOfCashRecieved { get; set; }
        public decimal SumOfAvailableCashToDepositInBank { get; set; }
        public decimal SumOfActualBankDeposit { get; set; }
        public decimal SumOfCashPayOutFromTill { get; set; }
        public decimal SumOfCashPayoutFromDrawer { get; set; }
        public decimal SumOfCashLottoPayOutFromTill { get; set; }
        public decimal SumOfTotalPayout { get; set; }
        public decimal SumOfCashPaidToStorePurchase { get; set; }
        public decimal SumOfCashPaidToEmployee { get; set; }
        public decimal SumOfCashPaidToManagement { get; set; }
        public decimal SumOfCashShortAddedChange { get; set; }
        public decimal SumOfTotalInternalCashPaid { get; set; }
        public string CashPaidToEmmployeeName { get; set; }
        public string CashPaidToManagementName { get; set; }
        public decimal SumOfGiftCertificateUSDollar { get; set; }
        public decimal SumOfGrandTotalCashPaid { get; set; }
        public decimal SumOfToSafeDrop { get; set; }
        public decimal SumOfCashInHand { get; set; }
        public decimal SumOfDifference { get; set; }
        public decimal SumOfCashOnHand { get; set; }
        public decimal SumOfCashReceivedRentOther { get; set; }
    }
    public class EmployeePaymentReportModel
    {
        public string SiteCode { get; set; }
        public string StrTransactionDocDate { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public int YearNumber { get; set; }
        public string SiteName { get; set; }
        public string PaymentBy { get; set; }
        public string PaymentType { get; set; }
        public string CashPaidToEmmployeeName { get; set; }
        public decimal SumOfCashPaidToEmployee { get; set; }
        public decimal CashPaidToEmployee { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public string InitiateBy { get; set; }
    }
    public class EmployeeCommonModel
    {
        public string EmpId { get; set; }
        public string EmpName { get; set; }
    }
    public class CashInvoiceReportModel
    {
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string InvoiceDate { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
        public decimal InvoiceGSTAmount { get; set; }
    }

    public class SalesComparisonReportModel
    {
        public int CurrentYear { get; set; }
        public string SiteName { get; set; }

        public decimal CurrentYearTotal_CStoreSale { get; set; }
        public decimal PreviousYearTotal_CStoreSale { get; set; }
        public decimal YearlyDifference_CStoreSale { get; set; }
        public string YearlyCStoreSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_FuelSale { get; set; }
        public decimal PreviousYearTotal_FuelSale { get; set; }
        public decimal YearlyDifference_FuelSale { get; set; }
        public string YearlyFuelSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_FuelCommission { get; set; }
        public decimal PreviousYearTotal_FuelCommission { get; set; }
        public decimal YearlyDifference_FuelCommission { get; set; }
        public string YearlyFuelCommissionDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_TotalFuelVolumeLiters { get; set; }
        public decimal PreviousYearTotal_TotalFuelVolumeLiters { get; set; }
        public decimal YearlyDifference_TotalFuelVolumeLiters { get; set; }
        public string YearlyTotalFuelVolumeLitersDifferenceInPercent { get; set; }
    }
    public class DepartmentWiseSalesComparisonReportModel
    {
        public int CurrentYear { get; set; }
        public string SiteName { get; set; }

        public decimal CurrentYearTotal_TobaccoSale { get; set; }
        public decimal PreviousYearTotal_TobaccoSale { get; set; }
        public decimal YearlyDifference_TobaccoSale { get; set; }
        public string YearlyTobaccoSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_OnlineLottoSale { get; set; }
        public decimal PreviousYearTotal_OnlineLottoSale { get; set; }
        public decimal YearlyDifference_OnlineLottoSale { get; set; }
        public string YearlyOnlineLottoSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_ScratchandWin { get; set; }
        public decimal PreviousYearTotal_ScratchandWin { get; set; }
        public decimal YearlyDifference_ScratchandWin { get; set; }
        public string YearlyScratchandWinDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_CigaretteSales { get; set; }
        public decimal PreviousYearTotal_CigaretteSales { get; set; }
        public decimal YearlyDifference_CigaretteSales { get; set; }
        public string YearlyCigaretteSalesDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_OtherSale { get; set; }
        public decimal PreviousYearTotal_OtherSale { get; set; }
        public decimal YearlyDifference_OtherSale { get; set; }
        public string YearlyOtherSaleDifferenceInPercent { get; set; }
    }
    public class GSTReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }

        // Daily Report Properties
        public decimal TotalSaleExcludeGST { get; set; }
        public decimal TotalCarWashSale { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal TotalGSTReceivedOnSale { get; set; }
        public decimal TotalGSTReceivedOnFuelCommission { get; set; }
        public decimal TotalGSTPaidOnInvoice { get; set; }
        public decimal TotalGSTPaidOnRent { get; set; }


        // Monthly Report Properties
        public decimal SumOfTotalSaleExcludeGST { get; set; }
        public decimal SumOfTotalCarWashSale { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfTotalGSTReceivedOnSale { get; set; }
        public decimal SumOfTotalGSTReceivedOnFuelCommission { get; set; }
        public decimal SumOfTotalGSTPaidOnInvoice { get; set; }
        public decimal SumOfTotalGSTPaidOnRent { get; set; }


        public decimal TotalGSTPaid { get; set; }
        public decimal TotalGSTReceived { get; set; }
        public decimal TotalGSTBalance { get; set; }
        public string SiteName { get; set; }
        public string StrDate { get; set; }
        public string SiteCode { get; set; }
        public decimal ID { get; set; }
        public decimal InvoiceID { get; set; }
    }

    public class TimesheetReportModel
    {
        public string ShiftName { get; set; }
        public string CompanyName { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string StrDate { get; set; }
        public string Day { get; set; }
        public string Timings { get; set; }
        public decimal Hours { get; set; }        
        public int NumOfDaysInMonth { get; set; }
        public Int64 RowRank { get; set; }

        public string Remark { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
        public decimal BusinessHours { get; set; }        

        public List<TimesheetEmployeeModel> EmployeeList { get; set; } = new List<TimesheetEmployeeModel>();
        public List<TimesheetDetailReportModel> TimesheetDetail { get; set; } = new List<TimesheetDetailReportModel>();
    }

    public class TimesheetEmployeeModel
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Int64 RowRank { get; set; }
    }
    public class CompanyReportModel
    {
        public string CompanyName { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string SiteAddress { get; set; }
        public string ContactNo { get; set; }
        public string EmailId { get; set; }
        public string EmailPassword { get; set; }

        public string Supervisor1 { get; set; } = string.Empty;
        public string ContacntNo1 { get; set; } = string.Empty;
        public string Supervisor2 { get; set; } = string.Empty;
        public string ContacntNo2 { get; set; } = string.Empty;

    }
    public class TimesheetDetailReportModel
    {
        public string ShiftName { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string Day { get; set; }
        public string StrDate { get; set; }
        public string Timings { get; set; }
        public decimal Hours { get; set; }
        public string StrHours { get; set; }
        public long RowRank { get; set; }
        public int RowDateRank { get; set; }
        public decimal WorkingHours { get; set; }      

        public string Remark { get; set; }
        public string SiteCode { get; set; }
        public string CompanyName { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
        public decimal BusinessHours { get; set; }
        public decimal HoursDifference { get; set; }

    }
    public class PayrollCompanyModel
    {
        public string PayrollCompanyId { get; set; }
        public string PayrollCompanyName { get; set; }
    }    
    public class SiteCommonModel
    {
        public string SiteId { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
    }
    public class EmployeeModelDropdown
    {
        public string EmpId { get; set; }
        public string EmpName { get; set; }
    }

    public class GiftPhoneCardReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }
        public string ItemId { get; set; }
        public decimal SumOfTotalPrice { get; set; }
        public decimal SumOfTotalActivationFee { get; set; }
        public decimal SumOfTotalGST { get; set; }
        public decimal SumOfTotalQuantity { get; set; }
        public decimal SumOfTotalTotal { get; set; }
        public string SiteName { get; set; }


    }
    public class PayrollReportModel
    {
        public string Sitename { get; set; }
        public string EmpName { get; set; }
        public int StatementYear { get; set; }
        public string Months { get; set; }
        public decimal MonthHours { get; set; }
        public decimal WageRate { get; set; }
        public decimal Incentives { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PayrollAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AmountToBePaid { get; set; }
        public decimal PersonalLoan { get; set; }
        public decimal Advance { get; set; }
        public decimal Difference { get; set; }
        public decimal FinalAdjustment { get; set; }
        public decimal PayrollHours { get; set; }
        public decimal OTHours { get; set; }
        public decimal Stathrs_1_5 { get; set; }
        public decimal Stathrs { get; set; }
        public decimal CashRate { get; set; }
        public decimal CashPayment { get; set; }
        public decimal BalanceToBePay { get; set; }
        public string PayrollCompanyName { get; set; }
    }
    public class CashReceivingReportModel
    {
        public string SiteName { get; set; }
        public string StrDate { get; set; }
        public string EmployeeName { get; set; }
        public decimal EmployeeAmount { get; set; }
        public string PaymentType { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public int YearNumber { get; set; }
        public decimal SumOfEmployeeAmount { get; set; }
        public string SiteId { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public string InitiateBy { get; set; }
    }
    public class USDReceiveReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }
    }
    public class BankRecReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string VendorDesc { get; set; }
        public decimal BDebit { get; set; }
        public decimal BCredit { get; set; }
        public string BCheque { get; set; }
        public string SiteId { get; set; }
        public string Bank { get; set; }
        public DateTime FromDt { get; set; }
        public DateTime ToDt { get; set; }
        public DateTime CreateDt { get; set; }
        public string BankTranSNo { get; set; }
        public string BankDropId { get; set; }
        public string BStatus { get; set; }
        public decimal TotalAmt { get; set; }
        public string TransactionType { get; set; }
        public string CreditCardSNo { get; set; }
        public string BankVoucherNo { get; set; }
        public string FrBank { get; set; }
        public string ToBank { get; set; }
        public string ToSiteId { get; set; }
        public string FrSiteId { get; set; }
        public string CCSiteId { get; set; }
        public string SattlementNo { get; set; }
        public string DirConcile { get; set; }
        public string InvoiceId { get; set; }
        public decimal gstCollect { get; set; }
        public decimal gstPaid { get; set; }
        public decimal Diff { get; set; }
        public decimal PrincipalBalanceAmount { get; set; }
        public decimal SetDiff { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal RNetAmount { get; set; }

    }
    public class CreditCardRecReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string VendorDesc { get; set; }
        public decimal BDebit { get; set; }
        public decimal BCredit { get; set; }
        public string BCheque { get; set; }
        public string SiteId { get; set; }
        public string Bank { get; set; }
        public DateTime FromDt { get; set; }
        public DateTime ToDt { get; set; }
        public DateTime CreateDt { get; set; }
        public string BankTranSNo { get; set; }
        public string BankDropId { get; set; }
        public string BStatus { get; set; }
        public decimal TotalAmt { get; set; }
        public string TransactionType { get; set; }
        public string CreditCardSNo { get; set; }
        public string BankVoucherNo { get; set; }
        public string FrBank { get; set; }
        public string ToBank { get; set; }
        public string ToSiteId { get; set; }
        public string FrSiteId { get; set; }
        public string CCSiteId { get; set; }
        public string SattlementNo { get; set; }
        public string DirConcile { get; set; }
        public string InvoiceId { get; set; }
    }
    public class BankReceiveReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public string Bank { get; set; }
        public decimal ActualBankDropAmount { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }
        public string BankDropID { get; set; }
        public decimal? SumOfAvailableCashToDepositInBank { get; set; }
        public decimal? SumOfActualBankDeposit { get; set; }
        public decimal ? SumOfToSafeDrop { get; set; }
        public decimal ? SumOfCashInHand { get; set; }
        public decimal ? SumOfDifference { get; set; }
    }
    public class LoanAccountReportModel
    {
        public string ConsultantName { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public string StrPaymentDate { get; set; }
        public decimal Charges { get; set; }
        public decimal FinalCharges { get; set; }
        public decimal ClientDiscount { get; set; }
        public decimal PaymentAmount { get; set; }
        public string ClientName { get; set; }
        public string Education { get; set; }
        public string IELTS { get; set; }
        public string VisaType { get; set; }
        public string VisaScheme { get; set; }
        public string PaidTo { get; set; }
        public string MOP { get; set; }
        public string PaymentRemark { get; set; }
    }
    public class InventoryReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string ItemCategoryName { get; set; }
        public string Item { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public string StockPointName { get; set; }
        public decimal Quantity { get; set; }
        public decimal DifferenceQuantity { get; set; }
        public decimal ReturnQuantity { get; set; }
    }
    public class GSTPayableReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal TotalGSTPaid { get; set; }
        public decimal TotalGSTReceived { get; set; }
        public decimal TotalGSTPayable { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public string SiteName { get; set; }
        public string Quarter { get; set; }
        public string CompanyName { get; set; }
    }
    public class SmokeMarginReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string ItemCategoryName { get; set; }
        public string Item { get; set; }
        public int PackSize { get; set; }
        public decimal BuyingPrice { get; set; }
        public decimal MarkUp { get; set; }
        public decimal SPOnePk { get; set; }
        public decimal MarginOnePk { get; set; }
        public decimal MarginOnePkDeal { get; set; }
        public decimal SPOnePkDeal { get; set; }
        public decimal SPTwoPk { get; set; }
        public decimal MarginTwoPk { get; set; }
        public decimal MarginTwoPkDeal { get; set; }
        public decimal SPTwoPkDeal { get; set; }
        public decimal RegularCarton { get; set; }
        public decimal MarginRegularCarton { get; set; }
        public decimal DiscountedCarton { get; set; }
        public decimal MarginDiscountedCarton { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
    }
    public class InvoiceRportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteCode { get; set; }
        public decimal InvoiceID { get; set; }
        public string StrReceiptDate { get; set; }
        public decimal SumOfAmountPaidByDrawer { get; set; }
        public decimal SumOfInvoiceGSTAmount { get; set; }
        public string SiteName { get; set; }
        public decimal AmountPaidByDrawer { get; set; }
        public decimal InvoiceGSTAmount { get; set; }
        public string VendorName { get; set; }
        public string InvoiceFileName { get; set; }
        public string SaleLink { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
    }
    public class CarWashModel
    {
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string CarWashDate { get; set; }
        public decimal TotalCarWashSale { get; set; }
        public decimal GSTCollected { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfTotalCarWashSale { get; set; }
        public decimal SumOfTotalGSTCollected { get; set; }
        public string SaleDocDate { get; set; }
        public string CarWash { get; set; }
    }  
    public class AccountModel
    {
        public int ID { get; set; }
        public string SiteId { get; set; }
        public string AccountNo { get; set; }
        public DateTime AccountOpeningDate { get; set; }
        public decimal AccountOpeningBalance { get; set; }
        public string CrCardNm { get; set; }
        public string CrCardNo { get; set; }
        public string Particular { get; set; }
    }
    public class PnlReport
    {
        public int ID { get; set; }
        public string SiteId { get; set; }
        public string SiteName { get; set; }
        public string  MonthName { get; set; }
        public decimal SalePos { get; set; }
        public decimal BankDeposit { get; set; }
        public decimal DepositEFT { get; set; }
        public decimal Purchase { get; set; }
        public decimal PnL { get; set; }
        public decimal VendorPayment { get; set; }
        public decimal CreditCardPayment { get; set; }
        public decimal SettlementCredit { get; set; }
        public decimal SettlementDebit { get; set; }
        public decimal DirectReconsileDebit { get; set; }
        public decimal DirectReconsileCredit { get; set; }
        public decimal FromBank { get; set; }
        public decimal ToBank { get; set; }

    }
    public class CreditCardReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string VendorDesc { get; set; }
        public decimal BDebit { get; set; }
        public decimal BCredit { get; set; }
        public string BCheque { get; set; }
        public string SiteId { get; set; }
        public string Bank { get; set; }
        public DateTime FromDt { get; set; }
        public DateTime ToDt { get; set; }
        public DateTime CreateDt { get; set; }
        public string BankTranSNo { get; set; }
        public string BankDropId { get; set; }
        public string BStatus { get; set; }
        public decimal TotalAmt { get; set; }
        public string TransactionType { get; set; }
        public string CreditCardSNo { get; set; }
        public string BankVoucherNo { get; set; }
        public string FrBank { get; set; }
        public string ToBank { get; set; }
        public string ToSiteId { get; set; }
        public string FrSiteId { get; set; }
        public string CCSiteId { get; set; }
        public string SattlementNo { get; set; }
        public string DirConcile { get; set; }
        public string InvoiceId { get; set; }
        public decimal gstCollect { get; set; }
        public decimal gstPaid { get; set; }
        public decimal Diff { get; set; }
        public decimal PrincipalBalanceAmount { get; set; }
        public int CreditCardExp { get; set; }
        public int CCBankPayment { get; set; }
        public decimal CreditBalance { get; set; }
    }

    public class SiteCompanyModel
    {
        public string PayrollCompanyId { get; set; }
        public string PayrollCompanyName { get; set; }
    }
    public class GSTCollectedPaidReportModel
    {
        public string CompanyName { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public bool IsConsolidated { get; set; }
        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public string StrDate { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }

        public decimal SalesGstCollected { get; set; }
        public decimal PdiGstCollectedReceived { get; set; }
        public decimal OtherGstReceived { get; set; }
        public decimal TotalGstReceived { get; set; }

        /// <summary>Received #3: SUM(BCredit) Shell EFT Deposit (Direct Deposit Accounts Payable).</summary>
        public decimal ShellEftDeposit { get; set; }
        /// <summary>Received #4: SUM(BCredit) Cash Deposit Night.</summary>
        public decimal CashNightDeposit { get; set; }
        /// <summary>Received #5: Bank deposit GST = (ShellEftDeposit + CashNightDeposit) / 105 * 5.</summary>
        public decimal BankDepositGstReceived { get; set; }

        public decimal InvoiceGstPaid { get; set; }
        public decimal PdiGstPaid { get; set; }
        public decimal OtherGstPaid { get; set; }
        public decimal TotalGstPaid { get; set; }

        /// <summary>Paid #3: SUM(BDebit) Shell EFT Withdrawal (Direct Debit Accounts Payable).</summary>
        public decimal ShellEftWithdrawal { get; set; }
        /// <summary>Paid #4: Bank withdrawal GST = ShellEftWithdrawal / 105 * 5.</summary>
        public decimal BankWithdrawalGstPaid { get; set; }

        public decimal TotalGstPayable { get; set; }

        public decimal InvoiceGstAdjust { get; set; }
        public decimal PdiGstAdjust { get; set; }
        public decimal OtherGstAdjust { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalInvoiceAmount { get; set; }
    }

    public class PSTCollectedPaidReportModel
    {
        public string CompanyName { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public bool IsConsolidated { get; set; }
        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public string StrDate { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }

        public decimal SalesPstCollected { get; set; }
        public decimal PdiPstCollectedReceived { get; set; }
        public decimal OtherPstReceived { get; set; }
        public decimal TotalPstReceived { get; set; }

        public decimal InvoicePstPaid { get; set; }
        public decimal PdiPstPaid { get; set; }
        public decimal OtherPstPaid { get; set; }
        public decimal TotalPstPaid { get; set; }

        public decimal TotalPstPayable { get; set; }
    }
}
