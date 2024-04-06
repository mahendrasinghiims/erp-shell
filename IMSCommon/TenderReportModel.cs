using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class TenderReportModel
    {
        public int TenderNewID { get; set; }
        public string TenderNewDocNo { get; set; }
        public string StrSessionDate { get; set; }
        public string SaleDocDate { get; set; }
        public decimal TotalPosSale { get; set; }
        public decimal Taxes { get; set; }
        public decimal Services { get; set; }
        public decimal LotteryWinner { get; set; }
        public decimal FuelSale { get; set; }
        public decimal CreditDebitCard { get; set; }
        public decimal AMCash { get; set; }
        public decimal DayDifference { get; set; }
        public decimal CustomerInvoice { get; set; }
        public decimal TFuelSale { get; set; }
        public decimal TotalOfCategoriesSale { get; set; }
        public decimal CardReimbursement { get; set; }
        public decimal OtherCredit { get; set; }
        public decimal FairShare { get; set; }
        public decimal OtherDebit { get; set; }
        public decimal SettlementDebitCredit { get; set; }
        public decimal FInalSettlement { get; set; }
        public decimal SalesDifference { get; set; }
        public decimal FuelSaleDifference { get; set; }
        public decimal CardDifference { get; set; }
        public decimal DifferenceInSettlement { get; set; }
        public string SiteCode { get; set; }


        public decimal SumTotalPosSale { get; set; }
        public decimal SumTaxes { get; set; }
        public decimal SumServices { get; set; }
        public decimal SumLotteryWinner { get; set; }
        public decimal SumFuelSale { get; set; }
        public decimal SumCreditDebitCard { get; set; }
        public decimal SumAMCash { get; set; }
        public decimal SumDayDifference { get; set; }
        public decimal SumCustomerInvoice { get; set; }
        public decimal SumTFuelSale { get; set; }
        public decimal SumTotalOfCategoriesSale { get; set; }
        public decimal SumCardReimbursement { get; set; }
        public decimal SumOtherCredit { get; set; }
        public decimal SumFairShare { get; set; }
        public decimal SumOtherDebit { get; set; }
        public decimal SumSettlementDebitCredit { get; set; }
        public decimal SumFInalSettlement { get; set; }
        public decimal SumSalesDifference { get; set; }
        public decimal SumFuelSaleDifference { get; set; }
        public decimal SumCardDifference { get; set; }
        public decimal SumDifferenceInSettlement { get; set; }


        public int YearNumber { get; set; }        
        public string SiteName { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
    }
}
