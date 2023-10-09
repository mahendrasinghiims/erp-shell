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
        public string SiteName { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SaleDocDate { get; set; }
        public string PaymentBy { get; set; }
        public decimal SumOfCashPaidToEmployee { get; set; }
        public string CashPaidToEmmployeeName { get; set; }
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
}
