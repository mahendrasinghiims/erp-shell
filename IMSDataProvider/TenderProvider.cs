using IMSCommon;
using IMSEntityModel;
using PayrollDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace IMSDataProvider
{
    public class TenderProvider
    {
        #region [Generate DocumentNo By SiteId]
        /// <summary>
        /// Data Provider: Generate DocumentNo By SiteId
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateDocumentNoBySiteId(string str)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    string documentNumber = string.Empty;
                    decimal generateDocNo = db.TenderDetails.Count();
                    if (generateDocNo == 0) documentNumber = $"{str}1";
                    else documentNumber = str + (++generateDocNo);
                    return documentNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Save Update Tender Detail]
        /// <summary>
        /// Data Provider : Save Update Tender Detail
        /// </summary>
        /// <param name="tenderDetailMdel"></param>
        /// <returns></returns>
        public int SaveUpdateTenderDetail(TenderDetailModel tenderDetailMdel)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                TenderDetail tenderDetail = new TenderDetail();
                if (tenderDetailMdel.TenderId > 0)
                {
                    tenderDetail = db.TenderDetails.Where(cc => cc.TenderID == tenderDetailMdel.TenderId).FirstOrDefault();
                }
                if (tenderDetail != null)
                {
                    tenderDetail.TenderID = tenderDetailMdel.TenderId;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.SiteCode = tenderDetailMdel.SiteCode;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    //if (tenderDetailMdel.CStoreSale > 0M)
                    tenderDetail.CStoreSale = tenderDetailMdel.CStoreSale;
                    //if (tenderDetailMdel.TobaccoSale > 0M)
                    tenderDetail.TobaccoSale = tenderDetailMdel.TobaccoSale;
                    //if (tenderDetailMdel.OnlineLottoSale > 0M)
                    tenderDetail.OnlineLottoSale = tenderDetailMdel.OnlineLottoSale;
                    //if (tenderDetailMdel.ScratchandWin > 0M)
                    tenderDetail.ScratchandWin = tenderDetailMdel.ScratchandWin;
                    //if (tenderDetailMdel.MilkSale > 0M)
                    tenderDetail.MilkSale = tenderDetailMdel.MilkSale;
                    //if (tenderDetailMdel.WWFSale > 0M)
                    tenderDetail.WWFSale = tenderDetailMdel.WWFSale;
                    //if (tenderDetailMdel.PhoneCardSale > 0M)
                    tenderDetail.PhoneCardSale = tenderDetailMdel.PhoneCardSale;
                    //if (tenderDetailMdel.GiftCardSale > 0M)
                    tenderDetail.GiftCardSale = tenderDetailMdel.GiftCardSale;
                    //if (tenderDetailMdel.ActivationFee > 0M)
                    tenderDetail.ActivationFee = tenderDetailMdel.ActivationFee;
                    //if (tenderDetailMdel.OtherSale > 0M)
                    tenderDetail.OtherSale = tenderDetailMdel.OtherSale;
                    //if (tenderDetailMdel.TotalOfCategoriesSale > 0M)
                    tenderDetail.TotalOfCategoriesSale = tenderDetailMdel.TotalOfCategoriesSale;
                    //if (tenderDetailMdel.DifferenceOfCategory > 0M)
                    tenderDetail.DifferenceOfCategory = tenderDetailMdel.DifferenceOfCategory;
                    //if (tenderDetailMdel.MerchandiseSale > 0M)
                    tenderDetail.MerchandiseSale = tenderDetailMdel.MerchandiseSale;
                    //if (tenderDetailMdel.FuelSale > 0M)
                    tenderDetail.FuelSale = tenderDetailMdel.FuelSale;
                    //if (tenderDetailMdel.Tax > 0M)
                    tenderDetail.Tax = tenderDetailMdel.Tax;
                    //if (tenderDetailMdel.ContainerDeposit > 0M)
                    tenderDetail.ContainerDeposit = tenderDetailMdel.ContainerDeposit;
                    //if (tenderDetailMdel.Discount > 0M)
                    tenderDetail.Discount = tenderDetailMdel.Discount;
                    //if (tenderDetailMdel.GiftCardActivationFee > 0M)
                    tenderDetail.ActivationFee = tenderDetailMdel.GiftCardActivationFee;
                    //if (tenderDetailMdel.TotalOfSaleandTax > 0M)
                    tenderDetail.TotalOfSaleandTax = tenderDetailMdel.TotalOfSaleandTax;
                    //if (tenderDetailMdel.AirmileCash > 0M)
                    tenderDetail.AirnileCash = tenderDetailMdel.AirmileCash;
                    //if (tenderDetailMdel.AirmileCollector > 0M)
                    tenderDetail.AirmileCollector = tenderDetailMdel.AirmileCollector;
                    //if (tenderDetailMdel.Debit > 0M)
                    tenderDetail.Debit = tenderDetailMdel.Debit;
                    //if (tenderDetailMdel.Credit > 0M)
                    tenderDetail.Credit = tenderDetailMdel.Credit;
                    //if (tenderDetailMdel.LotteryWinner > 0M)
                    tenderDetail.LotteryWinner = tenderDetailMdel.LotteryWinner;
                    //if (tenderDetailMdel.Cash > 0M)
                    tenderDetail.Cash = tenderDetailMdel.Cash;
                    //if (tenderDetailMdel.UberEats > 0M)
                    tenderDetail.UberEats = tenderDetailMdel.UberEats;
                    //if (tenderDetailMdel.Payout > 0M)
                    tenderDetail.Payout = tenderDetailMdel.Payout;
                    //if (tenderDetailMdel.SafeDrop > 0M)
                    tenderDetail.SafeDrop = tenderDetailMdel.SafeDrop;
                    //if (tenderDetailMdel.TotalOfTender > 0M)
                    tenderDetail.TotalOfTender = tenderDetailMdel.TotalOfTender;
                    //if (tenderDetailMdel.CigaretteSales > 0M)
                    tenderDetail.CigaretteSales = tenderDetailMdel.CigaretteSales;
                    tenderDetail.CarWash = tenderDetailMdel.CarWash;
                    tenderDetail.Shortage = tenderDetailMdel.Shortage;
                    tenderDetail.DEOComment = tenderDetailMdel.DEOComment;

                    if (tenderDetailMdel.App1 != null)
                        tenderDetail.App1 = tenderDetailMdel.App1;
                    if (tenderDetailMdel.App2 != null)
                        tenderDetail.App2 = tenderDetailMdel.App2;
                    if (tenderDetailMdel.App3 != null)
                        tenderDetail.App3 = tenderDetailMdel.App3;
                    tenderDetail.Status = tenderDetailMdel.Status;
                    if (tenderDetailMdel.TenderId == 0)
                    {
                        tenderDetail.InitiateBy = tenderDetailMdel.InitiateBy;
                        tenderDetail.InitiateDate = DateTime.Now;
                        db.TenderDetails.AddObject(tenderDetail);
                    }

                    db.SaveChanges();
                }
                return tenderDetailMdel.TenderId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        #endregion

        public decimal GetTenderIdByDate(string strSessionDate, string SiteCode)
        {
            //using (RetailERPEntities db = new RetailERPEntities())
            //{
            //    decimal tenderId = db.TenderDetails.Where(cc => cc.StrSessionDate == strSessionDate && cc.SiteCode == SiteCode)
            //        .Select(cc => cc.TenderID).FirstOrDefault();
            //    return tenderId;
            //}
            decimal tenderId = 0;
            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetTenderId '" + SiteCode + "','" + Convert.ToDateTime(strSessionDate).ToString("yyyy-MM-dd") + "'");
            if (dt.Rows.Count > 0)
            {
                tenderId = Convert.ToDecimal(dt.Rows[0]["TenderID"]);
            }
            return tenderId;
        }

        #region [Get Tender Detail]
        /// <summary>
        /// Data Provider : Get Tender Detail
        /// </summary>
        /// <param name="tenderId"></param>
        /// <returns></returns>
        public TenderDetailModel GetTenderDetailById(decimal tenderId, string SiteCode)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                TenderDetailModel tenderDetail = db.TenderDetails.Where(cc => cc.TenderID == tenderId && cc.SiteCode == SiteCode)
               .Select(cc => new TenderDetailModel
               {
                   TenderId = cc.TenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   CStoreSale = cc.CStoreSale ?? 0M,
                   TobaccoSale = cc.TobaccoSale ?? 0M,
                   OnlineLottoSale = cc.OnlineLottoSale ?? 0M,
                   ScratchandWin = cc.ScratchandWin ?? 0M,
                   MilkSale = cc.MilkSale ?? 0M,
                   WWFSale = cc.WWFSale ?? 0M,
                   PhoneCardSale = cc.PhoneCardSale ?? 0M,
                   GiftCardSale = cc.GiftCardSale ?? 0M,
                   ActivationFee = cc.ActivationFee ?? 0M,
                   OtherSale = cc.OtherSale ?? 0M,
                   TotalOfCategoriesSale = cc.TotalOfCategoriesSale ?? 0M,
                   DifferenceOfCategory = cc.DifferenceOfCategory ?? 0M,
                   MerchandiseSale = cc.MerchandiseSale ?? 0M,
                   FuelSale = cc.FuelSale ?? 0M,
                   Tax = cc.Tax ?? 0M,
                   ContainerDeposit = cc.ContainerDeposit ?? 0M,
                   Discount = cc.Discount ?? 0M,
                   TotalOfSaleandTax = cc.TotalOfSaleandTax ?? 0M,
                   AirmileCash = cc.AirnileCash ?? 0M,
                   AirmileCollector = cc.AirmileCollector ?? 0M,
                   Debit = cc.Debit ?? 0M,
                   Credit = cc.Credit ?? 0M,
                   LotteryWinner = cc.LotteryWinner ?? 0M,
                   Cash = cc.Cash ?? 0M,
                   UberEats = cc.UberEats ?? 0M,
                   Payout = cc.Payout ?? 0M,
                   SafeDrop = cc.SafeDrop ?? 0M,
                   TotalOfTender = cc.TotalOfTender ?? 0M,
                   DEOComment = cc.DEOComment,
                   InitiateBy = cc.InitiateBy,
                   Shortage = cc.Shortage ?? 0M,
                   CigaretteSales = cc.CigaretteSales ?? 0M,
                   CarWash = cc.CarWash ?? 0M,
                   IsApproved = cc.IsApproved ?? false
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        #endregion
        #region Park 
        public int SaveUpdateParkTenderDetail(TenderDetailParkModel tenderDetailMdel)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                TenderDetailsPark tenderDetail = new TenderDetailsPark();
                if (tenderDetailMdel.ParkTenderID > 0) tenderDetail = db.TenderDetailsParks.Where(cc => cc.ParkTenderID == tenderDetailMdel.ParkTenderID).FirstOrDefault();
                if (tenderDetail != null)
                {
                    tenderDetail.ParkTenderID = tenderDetailMdel.ParkTenderID;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    if (tenderDetailMdel.CStoreSale > 0M)
                        tenderDetail.CStoreSale = tenderDetailMdel.CStoreSale;
                    if (tenderDetailMdel.CigaretteSale > 0M)
                        tenderDetail.CigaretteSale = tenderDetailMdel.CigaretteSale;
                    if (tenderDetailMdel.TobaccoSale > 0M)
                        tenderDetail.TobaccoSale = tenderDetailMdel.TobaccoSale;
                    if (tenderDetailMdel.OnlineLottoSale > 0M)
                        tenderDetail.OnlineLottoSale = tenderDetailMdel.OnlineLottoSale;
                    if (tenderDetailMdel.ScratchandWin > 0M)
                        tenderDetail.ScratchandWin = tenderDetailMdel.ScratchandWin;
                    if (tenderDetailMdel.BottleDepositSkipSale > 0M)
                        tenderDetail.BottleDepositSkipSale = tenderDetailMdel.BottleDepositSkipSale;
                    if (tenderDetailMdel.SkipDishesSale > 0M)
                        tenderDetail.SkipDishesSale = tenderDetailMdel.SkipDishesSale;
                    if (tenderDetailMdel.PhoneCardActivationFeesSale > 0M)
                        tenderDetail.PhoneCardActivationFeesSale = tenderDetailMdel.PhoneCardActivationFeesSale;
                    if (tenderDetailMdel.GiftCardSale > 0M)
                        tenderDetail.GiftCardSale = tenderDetailMdel.GiftCardSale;
                    if (tenderDetailMdel.GiftCardGiftCertificates > 0M)
                        tenderDetail.GiftCardGiftCertificates = tenderDetailMdel.GiftCardGiftCertificates;
                    if (tenderDetailMdel.OtherSale > 0M)
                        tenderDetail.OtherSale = tenderDetailMdel.OtherSale;
                    if (tenderDetailMdel.TotalOfCategoriesSale > 0M)
                        tenderDetail.TotalOfCategoriesSale = tenderDetailMdel.TotalOfCategoriesSale;
                    if (tenderDetailMdel.DifferenceOfCategory > 0M)
                        tenderDetail.DifferenceOfCategory = tenderDetailMdel.DifferenceOfCategory;
                    if (tenderDetailMdel.MerchandiseSale > 0M)
                        tenderDetail.MerchandiseSale = tenderDetailMdel.MerchandiseSale;
                    if (tenderDetailMdel.FuelSale > 0M)
                        tenderDetail.FuelSale = tenderDetailMdel.FuelSale;
                    if (tenderDetailMdel.Tax > 0M)
                        tenderDetail.Tax = tenderDetailMdel.Tax;
                    if (tenderDetailMdel.ContainerDeposit > 0M)
                        tenderDetail.ContainerDeposit = tenderDetailMdel.ContainerDeposit;
                    if (tenderDetailMdel.Discount > 0M)
                        tenderDetail.Discount = tenderDetailMdel.Discount;
                    if (tenderDetailMdel.GiftCardActivationFee > 0M)
                        tenderDetail.GiftCardActivationFee = tenderDetailMdel.GiftCardActivationFee;
                    if (tenderDetailMdel.TotalOfSaleandTax > 0M)
                        tenderDetail.TotalOfSaleandTax = tenderDetailMdel.TotalOfSaleandTax;
                    if (tenderDetailMdel.TotalFuelSale > 0M)
                        tenderDetail.TotalFuelSale = tenderDetailMdel.TotalFuelSale;
                    if (tenderDetailMdel.TotalFuelVolume > 0M)
                        tenderDetail.TotalFuelVolume = tenderDetailMdel.TotalFuelVolume;
                    if (tenderDetailMdel.TotalPOS > 0M)
                        tenderDetail.TotalPOS = tenderDetailMdel.TotalPOS;
                    if (tenderDetailMdel.Coupons > 0M)
                        tenderDetail.Coupons = tenderDetailMdel.Coupons;
                    if (tenderDetailMdel.TotalNonCashTransactions > 0M)
                        tenderDetail.TotalNonCashTransactions = tenderDetailMdel.TotalNonCashTransactions;
                    if (tenderDetailMdel.GiftCard > 0M)
                        tenderDetail.GiftCard = tenderDetailMdel.GiftCard;
                    if (tenderDetailMdel.GiftCardActivationFee > 0M)
                        tenderDetail.GiftCardActivationFee = tenderDetailMdel.GiftCardActivationFee;
                    if (tenderDetailMdel.GiftCardGiftCertificates > 0M)
                        tenderDetail.GiftCardGiftCertificates = tenderDetailMdel.GiftCardGiftCertificates;
                    if (tenderDetailMdel.TotalFuelVolume > 0M)
                        tenderDetail.TotalFuelVolume = tenderDetailMdel.TotalFuelVolume;
                    if (tenderDetailMdel.TotalFuelVolumePDI > 0M)
                        tenderDetail.TotalFuelVolumePDI = tenderDetailMdel.TotalFuelVolumePDI;
                    if (tenderDetailMdel.TotalFuelSalePDI > 0M)
                        tenderDetail.TotalFuelSalePDI = tenderDetailMdel.TotalFuelSalePDI;
                    if (tenderDetailMdel.RentableSaleGMRent > 0M)
                        tenderDetail.RentableSaleGMRent = tenderDetailMdel.RentableSaleGMRent;
                    if (tenderDetailMdel.CigaretteGMRent > 0M)
                        tenderDetail.CigaretteGMRent = tenderDetailMdel.CigaretteGMRent;
                    if (tenderDetailMdel.TotalGSTPaid > 0M)
                        tenderDetail.TotalGSTPaid = tenderDetailMdel.TotalGSTPaid;
                    if (tenderDetailMdel.FuelCommission > 0M)
                        tenderDetail.FuelCommission = tenderDetailMdel.FuelCommission;
                    if (tenderDetailMdel.GSTFuelCommision > 0M)
                        tenderDetail.GSTFuelCommision = tenderDetailMdel.GSTFuelCommision;
                    if (tenderDetailMdel.SkipCStoreSaleAndGSTRefund > 0M)
                        tenderDetail.SkipCStoreSaleAndGSTRefund = tenderDetailMdel.SkipCStoreSaleAndGSTRefund;
                    if (tenderDetailMdel.TotalSettlement > 0M)
                        tenderDetail.TotalSettlement = tenderDetailMdel.TotalSettlement;
                    if (tenderDetailMdel.OtherCharges > 0M)
                        tenderDetail.OtherCharges = tenderDetailMdel.OtherCharges;
                    if (tenderDetailMdel.OtherCredits > 0M)
                        tenderDetail.OtherCredits = tenderDetailMdel.OtherCredits;
                    tenderDetail.DEOComment = tenderDetailMdel.DEOComment;
                    tenderDetail.DifferenceSettlements = tenderDetailMdel.DifferenceSettlements;
                    tenderDetail.TotalDailyRent = tenderDetailMdel.TotalDailyRent;
                    tenderDetail.Settlements = tenderDetailMdel.Settlements;
                    tenderDetail.TotalDailyCharges = tenderDetailMdel.TotalDailyCharges;
                    tenderDetail.TotalDailyCredits = tenderDetailMdel.TotalDailyCredits;
                    tenderDetail.DifferenceEFTNotifications = tenderDetailMdel.DifferenceEFTNotifications;
                    tenderDetail.DifferencePOS = tenderDetailMdel.DifferencePOS;
                    tenderDetail.EFTNotification = tenderDetailMdel.EFTNotification;
                    if (tenderDetailMdel.ParkTenderID == 0)
                    {
                        tenderDetail.InitiateBy = tenderDetailMdel.InitiateBy;
                        tenderDetail.InitiateDate = DateTime.Now;
                        db.TenderDetailsParks.AddObject(tenderDetail);
                    }
                    db.SaveChanges();
                }
                return tenderDetailMdel.ParkTenderID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        public decimal GetParkTenderIdByDate(string strSessionDate)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                decimal tenderId = db.TenderDetailsParks.Where(cc => cc.StrSessionDate == strSessionDate)
                    .Select(cc => cc.ParkTenderID).FirstOrDefault();
                return tenderId;
            }
        }
        public TenderDetailParkModel GetParkTenderDetailById(decimal tenderId)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                TenderDetailParkModel tenderDetail = db.TenderDetailsParks.Where(cc => cc.ParkTenderID == tenderId)
               .Select(cc => new TenderDetailParkModel
               {
                   ParkTenderID = cc.ParkTenderID,
                   CigaretteSale = cc.CigaretteSale ?? 0M,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   CStoreSale = cc.CStoreSale ?? 0M,
                   TobaccoSale = cc.TobaccoSale ?? 0M,
                   OnlineLottoSale = cc.OnlineLottoSale ?? 0M,
                   ScratchandWin = cc.ScratchandWin ?? 0M,
                   BottleDepositSkipSale = cc.BottleDepositSkipSale ?? 0M,
                   SkipDishesSale = cc.SkipDishesSale ?? 0M,
                   PhoneCardActivationFeesSale = cc.PhoneCardActivationFeesSale ?? 0M,
                   GiftCardSale = cc.GiftCardSale ?? 0M,
                   GiftCardGiftCertificates = cc.GiftCardGiftCertificates ?? 0M,
                   OtherSale = cc.OtherSale ?? 0M,
                   TotalPOS = cc.TotalPOS ?? 0M,
                   Coupons = cc.Coupons ?? 0M,
                   TotalFuelSale = cc.TotalFuelSale ?? 0M,
                   TotalNonCashTransactions = cc.TotalNonCashTransactions ?? 0M,
                   GiftCardActivationFee = cc.GiftCardActivationFee ?? 0M,
                   RentableSaleGMRent = cc.RentableSaleGMRent ?? 0M,
                   CigaretteGMRent = cc.CigaretteGMRent ?? 0M,
                   TotalGSTPaid = cc.TotalGSTPaid ?? 0M,
                   FuelCommission = cc.FuelCommission ?? 0M,
                   GSTFuelCommision = cc.GSTFuelCommision ?? 0M,
                   SkipCStoreSaleAndGSTRefund = cc.SkipCStoreSaleAndGSTRefund ?? 0M,
                   TotalSettlement = cc.TotalSettlement ?? 0M,
                   EFTNotification = cc.EFTNotification ?? 0M,
                   OtherCharges = cc.OtherCharges ?? 0M,
                   OtherCredits = cc.OtherCredits ?? 0M,
                   DifferencePOS = cc.DifferencePOS ?? 0M,
                   TotalDailyRent = cc.TotalDailyRent ?? 0M,
                   TotalDailyCharges = cc.TotalDailyCharges ?? 0M,
                   TotalDailyCredits = cc.TotalDailyCredits ?? 0M,
                   Settlements = cc.Settlements ?? 0M,
                   DifferenceSettlements = cc.DifferenceSettlements ?? 0M,
                   DifferenceEFTNotifications = cc.DifferenceEFTNotifications ?? 0M,
                   TotalFuelVolume = cc.TotalFuelVolume ?? 0M,
                   TotalFuelSalePDI = cc.TotalFuelSalePDI ?? 0M,
                   TotalFuelVolumePDI = cc.TotalFuelVolumePDI ?? 0M,
                   DEOComment = cc.DEOComment,
                   InitiateBy = cc.InitiateBy,
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        public SalesDocVoucherModel GetTotalFuelSale(string strSessionDate, string docNumber)
        {
            DateTime saleDocDate = Convert.ToDateTime(strSessionDate);
            SalesDocVoucherModel salesDocVoucher = new SalesDocVoucherModel();
            using (RetailERPEntities db = new RetailERPEntities())
            {
                List<Tbl_SalesDocVoucher> salesDocVoucherList = db.Tbl_SalesDocVoucher.Where(cc => cc.SaleDocDate == saleDocDate).ToList();
                if (salesDocVoucherList != null && salesDocVoucherList.Count > 0)
                {
                    foreach (var item in salesDocVoucherList)
                    {
                        if (item.SaleDocNo.ToLower().Contains("fsl-"))
                        {
                            salesDocVoucher.SaleDocNo = item.SaleDocNo;
                            salesDocVoucher.SalesDocId = item.SalesDocID;
                            salesDocVoucher.TotalAmount = item.TotalAmount;
                        }
                    }
                }
                return salesDocVoucher;
            }
        }
        public decimal GetTotalFuelVolume(decimal saleDocID)
        {
            decimal totalVolume = 0M;
            using (RetailERPEntities db = new RetailERPEntities())
            {
                List<Tbl_SalesDocVoucherDetail> salesDocVoucherList = db.Tbl_SalesDocVoucherDetail.Where(cc => cc.SalesDocID == saleDocID).ToList();
                if (salesDocVoucherList != null && salesDocVoucherList.Count > 0)
                {
                    foreach (var item in salesDocVoucherList)
                    {
                        totalVolume = totalVolume + item.Quantity;
                    }
                }
            }
            return totalVolume;
        }
        #endregion

        #region Husky
        public int SaveUpdateHuskyTenderDetail(TenderDetailsHuskyModel tenderDetailMdel)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                TenderDetailsHusky tenderDetail = new TenderDetailsHusky();
                if (tenderDetailMdel.HuskyTenderID > 0) tenderDetail = db.TenderDetailsHuskies.Where(cc => cc.HuskyTenderID == tenderDetailMdel.HuskyTenderID).FirstOrDefault();
                if (tenderDetail != null)
                {
                    tenderDetail.HuskyTenderID = tenderDetailMdel.HuskyTenderID;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    if (tenderDetailMdel.TotalSale > 0M)
                        tenderDetail.TotalSale = tenderDetailMdel.TotalSale;
                    if (tenderDetailMdel.Code100MotorFuelSale > 0M)
                        tenderDetail.Code100MotorFuelSale = tenderDetailMdel.Code100MotorFuelSale;
                    if (tenderDetailMdel.Code2CigaretteSale > 0M)
                        tenderDetail.Code2CigaretteSale = tenderDetailMdel.Code2CigaretteSale;
                    if (tenderDetailMdel.Code3TobaccoSale > 0M)
                        tenderDetail.Code3TobaccoSale = tenderDetailMdel.Code3TobaccoSale;
                    if (tenderDetailMdel.Code27LottoSale > 0M)
                        tenderDetail.Code27LottoSale = tenderDetailMdel.Code27LottoSale;
                    if (tenderDetailMdel.Code32PhonePrepaidCards > 0M)
                        tenderDetail.Code32PhonePrepaidCards = tenderDetailMdel.Code32PhonePrepaidCards;
                    if (tenderDetailMdel.Code34FinancialCards > 0M)
                        tenderDetail.Code34FinancialCards = tenderDetailMdel.Code34FinancialCards;
                    if (tenderDetailMdel.Code89DepositEnvironment > 0M)
                        tenderDetail.Code89DepositEnvironment = tenderDetailMdel.Code89DepositEnvironment;
                    if (tenderDetailMdel.GSTCollected > 0M)
                        tenderDetail.GSTCollected = tenderDetailMdel.GSTCollected;
                    if (tenderDetailMdel.GSTonVape > 0M)
                        tenderDetail.GSTonVape = tenderDetailMdel.GSTonVape;
                    if (tenderDetailMdel.PSTCollected > 0M)
                        tenderDetail.PSTCollected = tenderDetailMdel.PSTCollected;
                    if (tenderDetailMdel.VapePST > 0M)
                        tenderDetail.VapePST = tenderDetailMdel.VapePST;
                    if (tenderDetailMdel.GSTHSTFuel > 0M)
                        tenderDetail.GSTHSTFuel = tenderDetailMdel.GSTHSTFuel;
                    if (tenderDetailMdel.MerchandiseSale > 0M)
                        tenderDetail.MerchandiseSale = tenderDetailMdel.MerchandiseSale;
                    if (tenderDetailMdel.FuelVolumeLitres > 0M)
                        tenderDetail.FuelVolumeLitres = tenderDetailMdel.FuelVolumeLitres;
                    if (tenderDetailMdel.CreditPaymentTypeTotal > 0M)
                        tenderDetail.CreditPaymentTypeTotal = tenderDetailMdel.CreditPaymentTypeTotal;
                    if (tenderDetailMdel.HuskyRewards > 0M)
                        tenderDetail.HuskyRewards = tenderDetailMdel.HuskyRewards;
                    if (tenderDetailMdel.TotalPOS > 0M)
                        tenderDetail.TotalPOS = tenderDetailMdel.TotalPOS;
                    if (tenderDetailMdel.FuelSaleSettlement > 0M)
                        tenderDetail.FuelSaleSettlement = tenderDetailMdel.FuelSaleSettlement;
                    if (tenderDetailMdel.FuelCommissionIncludingGST > 0M)
                        tenderDetail.FuelCommissionIncludingGST = tenderDetailMdel.FuelCommissionIncludingGST;
                    if (tenderDetailMdel.RentAdjustment > 0M)
                        tenderDetail.RentAdjustment = tenderDetailMdel.RentAdjustment;
                    if (tenderDetailMdel.RentAdjustmentGST > 0M)
                        tenderDetail.RentAdjustmentGST = tenderDetailMdel.RentAdjustmentGST;
                    if (tenderDetailMdel.DebitCardPaid > 0M)
                        tenderDetail.DebitCardPaid = tenderDetailMdel.DebitCardPaid;
                    if (tenderDetailMdel.OtherCredits > 0M)
                        tenderDetail.OtherCredits = tenderDetailMdel.OtherCredits;
                    if (tenderDetailMdel.OtherCharges > 0M)
                        tenderDetail.OtherCharges = tenderDetailMdel.OtherCharges;
                    if (tenderDetailMdel.Status > 0M)
                        tenderDetail.C4348Status = tenderDetailMdel.Status;
                    if (tenderDetailMdel.EFTNotification > 0M)
                        tenderDetail.EFTNotification = tenderDetailMdel.EFTNotification;
                    //tenderDetail.DEOComment = tenderDetailMdel.DEOComment;
                    tenderDetail.TotalDailyCredits = tenderDetailMdel.TotalDailyCredits;
                    tenderDetail.DifferenceFuelSale = tenderDetailMdel.DifferenceFuelSale;
                    tenderDetail.DifferencePOS = tenderDetailMdel.DifferencePOS;
                    tenderDetail.DifferenceEFTNotifications = tenderDetailMdel.DifferenceEFTNotifications;
                    tenderDetail.NetRent = tenderDetailMdel.NetRent;
                    tenderDetail.GSTPaidOnRent = tenderDetailMdel.GSTPaidOnRent;
                    tenderDetail.NetFuelCommission = tenderDetailMdel.NetFuelCommission;
                    tenderDetail.GSTReceivedOnFuelCommission = tenderDetailMdel.GSTReceivedOnFuelCommission;
                    tenderDetail.TotalDebit = tenderDetailMdel.TotalDebit;
                    tenderDetail.TotalCredit = tenderDetailMdel.TotalCredit;
                    tenderDetail.Settlement = tenderDetailMdel.Settlement;
                    tenderDetail.SettlementDifference = tenderDetailMdel.SettlementDifference;
                    if (tenderDetailMdel.HuskyTenderID == 0)
                    {
                        tenderDetail.InitiateBy = tenderDetailMdel.InitiateBy;
                        tenderDetail.InitiateDate = DateTime.Now;
                        db.TenderDetailsHuskies.AddObject(tenderDetail);
                    }
                    db.SaveChanges();
                }
                return tenderDetailMdel.HuskyTenderID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        public decimal GetHuskyTenderIdByDate(string strSessionDate)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                decimal tenderId = db.TenderDetailsHuskies.Where(cc => cc.StrSessionDate == strSessionDate)
                    .Select(cc => cc.HuskyTenderID).FirstOrDefault();
                return tenderId;
            }
        }
        public TenderDetailsHuskyModel GetHuskyTenderDetailById(decimal tenderId)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                TenderDetailsHuskyModel tenderDetail = db.TenderDetailsHuskies.Where(cc => cc.HuskyTenderID == tenderId)
               .Select(cc => new TenderDetailsHuskyModel
               {
                   HuskyTenderID = cc.HuskyTenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   TotalSale = cc.TotalSale ?? 0M,
                   Code100MotorFuelSale = cc.Code100MotorFuelSale ?? 0M,
                   Code2CigaretteSale = cc.Code2CigaretteSale ?? 0M,
                   Code3TobaccoSale = cc.Code3TobaccoSale ?? 0M,
                   Code27LottoSale = cc.Code27LottoSale ?? 0M,
                   Code32PhonePrepaidCards = cc.Code32PhonePrepaidCards ?? 0M,
                   Code34FinancialCards = cc.Code34FinancialCards ?? 0M,
                   Code89DepositEnvironment = cc.Code89DepositEnvironment ?? 0M,
                   GSTCollected = cc.GSTCollected ?? 0M,
                   GSTonVape = cc.GSTonVape ?? 0M,
                   PSTCollected = cc.PSTCollected ?? 0M,
                   VapePST = cc.VapePST ?? 0M,
                   GSTHSTFuel = cc.GSTHSTFuel ?? 0M,
                   MerchandiseSale = cc.MerchandiseSale ?? 0M,
                   FuelVolumeLitres = cc.FuelVolumeLitres ?? 0M,
                   CreditPaymentTypeTotal = cc.CreditPaymentTypeTotal ?? 0M,
                   HuskyRewards = cc.HuskyRewards ?? 0M,
                   TotalPOS = cc.TotalPOS ?? 0M,
                   FuelSaleSettlement = cc.FuelSaleSettlement ?? 0M,
                   FuelCommissionIncludingGST = cc.FuelCommissionIncludingGST ?? 0M,
                   RentAdjustment = cc.RentAdjustment ?? 0M,
                   RentAdjustmentGST = cc.RentAdjustmentGST ?? 0M,
                   DebitCardPaid = cc.DebitCardPaid ?? 0M,
                   Status = cc.C4348Status ?? 0M,
                   OtherCredits = cc.OtherCredits ?? 0M,
                   OtherCharges = cc.OtherCharges ?? 0M,
                   EFTNotification = cc.EFTNotification ?? 0M,
                   TotalDailyCredits = cc.TotalDailyCredits ?? 0M,
                   DifferenceFuelSale = cc.DifferenceFuelSale ?? 0M,
                   DifferencePOS = cc.DifferencePOS ?? 0M,
                   DifferenceEFTNotifications = cc.DifferenceEFTNotifications ?? 0M,
                   NetRent = cc.NetRent ?? 0M,
                   GSTPaidOnRent = cc.GSTPaidOnRent ?? 0M,
                   NetFuelCommission = cc.NetFuelCommission ?? 0M,
                   GSTReceivedOnFuelCommission = cc.GSTReceivedOnFuelCommission ?? 0M,
                   TotalDebit = cc.TotalDebit ?? 0M,
                   TotalCredit = cc.TotalCredit ?? 0M,
                   Settlement = cc.Settlement ?? 0M,
                   SettlementDifference = cc.SettlementDifference ?? 0M,
                   InitiateDate = cc.InitiateDate ?? DateTime.Now,
                   //DEOComment = cc.DEOComment,
                   InitiateBy = cc.InitiateBy,
                   ApprovedDate = cc.ApprovedDate ?? DateTime.Now,
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        #endregion

    }
}
