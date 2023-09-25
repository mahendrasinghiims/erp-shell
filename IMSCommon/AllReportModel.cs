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
}
