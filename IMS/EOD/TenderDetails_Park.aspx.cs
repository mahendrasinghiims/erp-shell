using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.EOD
{
    public partial class TenderDetails_Park : System.Web.UI.Page
    {
        decimal cStoreSale = 0M, cigarettes = 0M, btlDepositSkipDish = 0M, skipDishes = 0M, phoneCardSaleAndActFees = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                    giftCardSale = 0M, otherSale = 0M, giftCardGiftCertificates = 0M, totalPOS = 0M, coupons = 0M, totalFuelSale = 0M, totalFuelVolume = 0M, totalFuelVolumePDI = 0M, totalNonCash = 0M,
                    giftCardPDI = 0M, rentableSalesGMRent = 0M, cigaretteGMRent = 0M, totalGST = 0M, fuelCommission = 0M, settlement = 0M, eFTNotification = 0M, otherCharges = 0M, otherCredits = 0M,
                    skpiCstoreGSTRefund = 0M, gSTFuelCommission = 0M, totalFuelSalePDI = 0M, diffPOS = 0M, totalDailyRent = 0M, totalDailyCharges = 0M, totalDailyCredits = 0M, totalSettlements = 0M, diffEFTNotification = 0M, diffSettlements = 0M;
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        if (!string.IsNullOrEmpty(txtDate.Text))
                        {
                            SalesDocVoucherModel result = new TenderProvider().GetTotalFuelSale(txtDate.Text, txtDocNo.Text);
                            if (result != null)
                            {
                                txtTotalFuelSale.Text = result.TotalAmount.ToString();
                                txtTotalFuelVolume.Text = new TenderProvider().GetTotalFuelVolume(result.SalesDocId).ToString();
                            }
                            ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text);
                            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                            if (tenderId > 0M)
                            {
                                GetTenderDetails();
                                //btnCalculate.Text = "Update";
                            }
                        }

                    }
                    else
                    {
                        //Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        //if (Pk_SalesDocId > 0M)
                        //{
                        //    BindSalesDocVoucherDetais();
                        //}
                    }
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        //public void BindEODfile()
        //{
        //    string saleType = "Sale";
        //    List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text));
        //    dlImg.DataSource = result;
        //    dlImg.DataBind();
        //}
        //public void BindMerchandisandFuelSaleAmount()
        //{
        //    salesDocDate = txtDate.Text.ToString();
        //    ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate);
        //    if (model != null)
        //    {
        //        txtMerchandise.Text = model.MerchandiseAmount.ToString();
        //        txtFuel.Text = model.FuelSaleAmount.ToString();
        //    }
        //}
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Tender' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    arr.Add(DataReader.GetValue(5).ToString().Trim());
                    arr.Add(DataReader.GetValue(6).ToString().Trim());
                    arr.Add(DataReader.GetValue(7).ToString().Trim());
                    arr.Add(DataReader.GetValue(8).ToString().Trim());
                    arr.Add(DataReader.GetValue(9).ToString().Trim());
                    arr.Add(DataReader.GetValue(10).ToString().Trim());
                    arr.Add(DataReader.GetValue(14).ToString().Trim());
                    arr.Add(DataReader.GetValue(15).ToString().Trim());

                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                    return;
                }
                DataReader.Close();
                if (!string.IsNullOrEmpty(txtDate.Text))
                    ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text);
                decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                int msgCode = 0;
                decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                decimal.TryParse(txtBtlDepositSkipDish.Text, out btlDepositSkipDish);
                decimal.TryParse(txtCigarettes.Text, out cigarettes);
                decimal.TryParse(txtSkipDishes.Text, out skipDishes);
                decimal.TryParse(txtPhoneCardSaleAndActFees.Text, out phoneCardSaleAndActFees);
                decimal.TryParse(txtGiftCardSale.Text, out giftCardSale);
                decimal.TryParse(txtActivationFee.Text, out giftCardGiftCertificates);
                decimal.TryParse(TextOtherSale.Text, out otherSale);
                decimal.TryParse(txtTotalPOS.Text, out totalPOS);
                decimal.TryParse(txtCoupons.Text, out coupons);
                decimal.TryParse(txtTotalFuelSale.Text, out totalFuelSale);
                // decimal.TryParse(txtTotalFuelSalePDI.Text, out totalFuelSalePDI);
                decimal.TryParse(txtTotalFuelVolume.Text, out totalFuelVolume);
                //decimal.TryParse(txtTotalFuelVolumePDI.Text, out totalFuelVolumePDI);
                //decimal.TryParse(txtTotalNonCash.Text, out totalNonCash);
                //decimal.TryParse(txtGiftCardPDI.Text, out giftCardPDI);
                //decimal.TryParse(txtRentableSalesGMRent.Text, out rentableSalesGMRent);
                //decimal.TryParse(txtCigaretteGMRent.Text, out cigaretteGMRent);
                //decimal.TryParse(txtTotalGST.Text, out totalGST);
                //decimal.TryParse(txtFuelCommission.Text, out fuelCommission);
                //decimal.TryParse(txtSettlements.Text, out settlement);
                //decimal.TryParse(txtEFTNotification.Text, out eFTNotification);
                //decimal.TryParse(txtOtherCharges.Text, out otherCharges);
                //decimal.TryParse(txtOtherCredits.Text, out otherCredits);
                //decimal.TryParse(txtDiffPOS.Text, out diffPOS);
                //decimal.TryParse(txtTotalDailyRent.Text, out totalDailyRent);
                //decimal.TryParse(txtTotalDailyCharges.Text, out totalDailyCharges);
                //decimal.TryParse(txtTotalDailyCredits.Text, out totalDailyCredits);
                //decimal.TryParse(txTotalSettlement.Text, out totalSettlements);
                //decimal.TryParse(txtDiffEFTNotification.Text, out diffEFTNotification);
                //decimal.TryParse(txtDiffSettlements.Text, out diffSettlements);
                //decimal.TryParse(txtGSTFuelCommission.Text, out gSTFuelCommission);
                //decimal.TryParse(txtSkpiCstoreGSTRefund.Text, out skpiCstoreGSTRefund);
                if (totalFuelVolume > 0M && totalFuelSale > 0M)
                {
                    TenderDetailParkModel tenderDetailModel = new TenderDetailParkModel();
                    tenderDetailModel.ParkTenderID = tenderId;
                    tenderDetailModel.CStoreSale = cStoreSale;
                    tenderDetailModel.TobaccoSale = tobaccoSale;
                    tenderDetailModel.CigaretteSale = cigarettes;
                    tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                    tenderDetailModel.ScratchandWin = scratchandwin;
                    tenderDetailModel.BottleDepositSkipSale = btlDepositSkipDish;
                    tenderDetailModel.SkipDishesSale = skipDishes;
                    tenderDetailModel.PhoneCardActivationFeesSale = phoneCardSaleAndActFees;
                    tenderDetailModel.GiftCardSale = giftCardSale;
                    tenderDetailModel.GiftCardGiftCertificates = giftCardGiftCertificates;
                    tenderDetailModel.OtherSale = otherSale;
                    //tenderDetailModel.TotalOfCategoriesSale = tot;
                    //tenderDetailModel.DifferenceOfCategory = diff;
                    //tenderDetailModel.MerchandiseSale = merchandiseSale;
                    //tenderDetailModel.FuelSale = fuelsa
                    //tenderDetailModel.Tax = tax;
                    //tenderDetailModel.ContainerDeposit = containerDeposits;
                    //tenderDetailModel.Discount = dis;
                    tenderDetailModel.GiftCardActivationFee = giftCardPDI;
                    //tenderDetailModel.TotalOfSaleandTax = tota;
                    tenderDetailModel.TotalFuelSale = totalFuelSale;
                    tenderDetailModel.TotalFuelVolume = totalFuelVolume;
                    //tenderDetailModel.TotalFuelSalePDI = totalFuelSalePDI;
                    //tenderDetailModel.TotalFuelVolumePDI = totalFuelVolumePDI;
                    tenderDetailModel.TotalPOS = totalPOS;
                    tenderDetailModel.Coupons = coupons;
                    //tenderDetailModel.DifferencePOS = diffPOS;
                    //tenderDetailModel.TotalDailyRent = totalDailyRent;
                    //tenderDetailModel.TotalDailyCharges = totalDailyCharges;
                    //tenderDetailModel.TotalDailyCredits = totalDailyCredits;
                    //tenderDetailModel.Settlements = settlement;
                    //tenderDetailModel.DifferenceSettlements = diffSettlements;
                    //tenderDetailModel.DifferenceEFTNotifications = diffEFTNotification;
                    tenderDetailModel.DEOComment = txtInit.Text.Trim();
                    tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                    tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                    tenderDetailModel.InitiateBy = Session["EId"].ToString();
                    //tenderDetailModel.SiteCode = Session["SId"].ToString();
                    //tenderDetailModel.TotalNonCashTransactions = totalNonCash;
                    tenderDetailModel.GiftCard = giftCardSale;
                    //tenderDetailModel.RentableSaleGMRent = rentableSalesGMRent;
                    //tenderDetailModel.CigaretteGMRent = cigaretteGMRent;
                    //tenderDetailModel.TotalGSTPaid = totalGST;
                    //tenderDetailModel.FuelCommission = fuelCommission;
                    //tenderDetailModel.GSTFuelCommision = gSTFuelCommission;
                    //tenderDetailModel.SkipCStoreSaleAndGSTRefund = skpiCstoreGSTRefund;
                    //tenderDetailModel.TotalSettlement = totalSettlements;
                    //tenderDetailModel.EFTNotification = eFTNotification;
                    //tenderDetailModel.OtherCharges = otherCharges;
                    //tenderDetailModel.OtherCredits = otherCredits;
                    tenderDetailModel.DEOComment = txtInit.Text;
                    tenderDetailModel.InitiateBy = "";
                    tenderDetailModel.InitiateDate = DateTime.Now;
                    tenderDetailModel.ApprovedDate = DateTime.Now;
                    msgCode = new TenderProvider().SaveUpdateParkTenderDetail(tenderDetailModel);
                    string msg = ScreenMessage.GetScreenMessage(msgCode);
                    //Response.Write(msg);
                    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                    //ClearScreen();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Tender Details saved successfully.');", true);
                    Response.Redirect("~/EOD/TenderDetails_Park_PDI.aspx");
                }
                else
                {
                    msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                    lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        //protected void btnCalculate_Click(object sender, EventArgs e)
        //{
        //    decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderDetailId);
        //    decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
        //    decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
        //    decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
        //    decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
        //    decimal.TryParse(txtBtlDepositSkipDish.Text, out btlDepositSkipDish);
        //    decimal.TryParse(txtCigarettes.Text, out cigarettes);
        //    decimal.TryParse(txtSkipDishes.Text, out skipDishes);
        //    decimal.TryParse(txtPhoneCardSaleAndActFees.Text, out phoneCardSaleAndActFees);
        //    decimal.TryParse(txtGiftCardSale.Text, out giftCardSale);
        //    decimal.TryParse(txtActivationFee.Text, out giftCardGiftCertificates);
        //    decimal.TryParse(TextOtherSale.Text, out otherSale);
        //    decimal.TryParse(txtTotalPOS.Text, out totalPOS);
        //    decimal.TryParse(txtCoupons.Text, out coupons);
        //    decimal.TryParse(txtTotalFuelSale.Text, out totalFuelSale);
        //    decimal.TryParse(txtTotalFuelSalePDI.Text, out totalFuelSalePDI);
        //    decimal.TryParse(txtTotalFuelVolume.Text, out totalFuelVolume);
        //    decimal.TryParse(txtTotalFuelVolumePDI.Text, out totalFuelVolumePDI);
        //    decimal.TryParse(txtTotalNonCash.Text, out totalNonCash);
        //    decimal.TryParse(txtGiftCardPDI.Text, out giftCardPDI);
        //    decimal.TryParse(txtRentableSalesGMRent.Text, out rentableSalesGMRent);
        //    decimal.TryParse(txtCigaretteGMRent.Text, out cigaretteGMRent);
        //    decimal.TryParse(txtTotalGST.Text, out totalGST);
        //    decimal.TryParse(txtFuelCommission.Text, out fuelCommission);
        //    decimal.TryParse(txtSettlements.Text, out settlement);
        //    decimal.TryParse(txtEFTNotification.Text, out eFTNotification);
        //    decimal.TryParse(txtOtherCharges.Text, out otherCharges);
        //    decimal.TryParse(txtOtherCredits.Text, out otherCredits);
        //    decimal.TryParse(txtDiffPOS.Text, out diffPOS);
        //    decimal.TryParse(txtTotalDailyRent.Text, out totalDailyRent);
        //    decimal.TryParse(txtTotalDailyCharges.Text, out totalDailyCharges);
        //    decimal.TryParse(txtTotalDailyCredits.Text, out totalDailyCredits);
        //    decimal.TryParse(txTotalSettlement.Text, out totalSettlements);
        //    decimal.TryParse(txtDiffEFTNotification.Text, out diffEFTNotification);
        //    decimal.TryParse(txtDiffSettlements.Text, out diffSettlements);
        //    decimal.TryParse(txtGSTFuelCommission.Text, out gSTFuelCommission);
        //    decimal.TryParse(txtSkpiCstoreGSTRefund.Text, out skpiCstoreGSTRefund);
        //    diffPOS = (totalNonCash + giftCardPDI)-(totalPOS+coupons);
        //    totalDailyRent = rentableSalesGMRent + cigaretteGMRent;
        //    totalDailyCharges = totalFuelSalePDI + totalDailyRent + totalGST + otherCharges;
        //    totalDailyCredits = totalPOS + fuelCommission + gSTFuelCommission + skpiCstoreGSTRefund + otherCredits;
        //    settlement = totalDailyCharges = totalDailyCredits;
        //    diffSettlements = settlement - totalSettlements;
        //    diffEFTNotification = totalSettlements - otherCharges;
        //    txtDiffPOS.Text = diffPOS.ToString();
        //    txtTotalDailyRent.Text = totalDailyRent.ToString();
        //    txtTotalDailyCharges.Text = totalDailyCharges.ToString();
        //    txtTotalDailyCredits.Text = totalDailyCredits.ToString();
        //    txtDiffSettlements.Text = diffSettlements.ToString();
        //    txtDiffEFTNotification.Text = diffEFTNotification.ToString();
        //    btnCalculate.Visible = false;
        //}
        //void ClearScreen()
        //{
        //    txtDocNo.Text = txtDate.Text = txtCStoreSale.Text = txtTobaccoSale.Text = txtOnlineLottoSale.Text =
        //        txtScratchandWin.Text = txtGiftCardSale.Text =
        //    txtActivationFee.Text = TextOtherSale.Text = txtTotAllCat.Text = txtDifference.Text = txtMerchandise.Text =
        //    txtFuel.Text = txtTax.Text = txtContainerDep.Text = txtDiscount.Text = txtSalesTaxTotal.Text = txtAirmileCash.Text =
        //    txtAirMilesCollector.Text = txtDebit.Text = txtCredit.Text = txtLottoWinner.Text = txtUberEats.Text =
        //    txtCash.Text = txtPayout.Text = txtSafeDrop.Text = txttotalTender.Text = txtOverShort.Text = string.Empty;
        //}
        void GetTenderDetails()
        {
            ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text);
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailParkModel model = new TenderProvider().GetParkTenderDetailById(tenderId);
            txtDate.Text = model.StrSessionDate;
            txtCStoreSale.Text = model.CStoreSale.ToString();
            txtCigarettes.Text = model.CigaretteSale.ToString();
            txtTobaccoSale.Text = model.TobaccoSale.ToString();
            txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
            txtScratchandWin.Text = model.ScratchandWin.ToString();
            txtBtlDepositSkipDish.Text = model.BottleDepositSkipSale.ToString();
            txtSkipDishes.Text = model.SkipDishesSale.ToString();
            txtPhoneCardSaleAndActFees.Text = model.PhoneCardActivationFeesSale.ToString();
            txtGiftCardSale.Text = model.GiftCardSale.ToString();
            txtActivationFee.Text = model.GiftCardGiftCertificates.ToString();
            TextOtherSale.Text = model.OtherSale.ToString();
            txtTotalPOS.Text = model.TotalPOS.ToString();
            txtCoupons.Text = model.Coupons.ToString();
            txtTotalFuelSale.Text = model.TotalFuelSale.ToString();
            txtTotalFuelVolume.Text = model.TotalFuelVolume.ToString();
            //txtTotalFuelVolumePDI.Text = model.TotalFuelVolumePDI.ToString();
            //txtTotalFuelSalePDI.Text = model.TotalFuelSalePDI.ToString();
            //txtTotalNonCash.Text = model.TotalNonCashTransactions.ToString();
            //txtGiftCardPDI.Text = model.GiftCardActivationFee.ToString();
            //txtRentableSalesGMRent.Text = model.RentableSaleGMRent.ToString();
            //txtCigaretteGMRent.Text = model.CigaretteGMRent.ToString();
            //txtTotalGST.Text = model.TotalGSTPaid.ToString();
            //txtFuelCommission.Text = model.FuelCommission.ToString();
            //txtGSTFuelCommission.Text = model.GSTFuelCommision.ToString();
            //txtSkpiCstoreGSTRefund.Text = model.SkipCStoreSaleAndGSTRefund.ToString();
            //txTotalSettlement.Text = model.TotalSettlement.ToString();
            //txtSettlements.Text = model.Settlements.ToString();
            //txtEFTNotification.Text = model.EFTNotification.ToString();
            //txtOtherCharges.Text = model.OtherCharges.ToString();
            //txtOtherCredits.Text = model.OtherCredits.ToString();
            //txtDiffPOS.Text = model.DifferencePOS.ToString();
            //txtTotalDailyRent.Text = model.TotalDailyRent.ToString();
            //txtTotalDailyCredits.Text = model.TotalDailyCredits.ToString();
            //txtTotalDailyCharges.Text = model.TotalDailyCharges.ToString();
            //txtDiffSettlements.Text = model.DifferenceSettlements.ToString();
            //txtDiffEFTNotification.Text = model.DifferenceEFTNotifications.ToString();
            txtInit.Text = model.DEOComment;
        }
    }
}