using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class AuditTenderDetails : System.Web.UI.Page
    {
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
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] != null)
                    {

                        ViewState["_tenderDetailId"] = Request.QueryString["vid"];
                        txtDate.Text = Request.QueryString["Date"].ToString();

                        // txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        BindMerchandisandFuelSaleAmount();
                        BindEODfile();
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        //if (!string.IsNullOrEmpty(txtDate.Text))
                        //    ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text);
                        //decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderId);

                        //if (tenderId > 0M)
                        GetTenderDetails();
                    }
                    else
                    {
                        //Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        //if (Pk_SalesDocId > 0M)
                        //{
                        //    BindSalesDocVoucherDetais();
                        //}
                    }
                    GetCurrentStatusOfTransaction();
                    FillConversation();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        public void BindEODfile()
        {
            string saleType = "Sale";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksBySurveyShift("CarWash", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var list = result.Concat(result1);
            dlImg.DataSource = list;
            dlImg.DataBind();
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                txtMerchandise.Text = model.MerchandiseAmount.ToString();
                txtFuel.Text = model.FuelSaleAmount.ToString();
            }
        }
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

                int msgCode = 0;
                decimal cStoreSale = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                    phoneCardSale = 0M, giftCardSale = 0M, activationFee = 0M, otherSale = 0M, totalofAllCategories = 0M, differenceOfCategories = 0M,
                    merchandiseSale = 0M, fuelSale = 0M, tax = 0M, containerDeposits = 0M, discounts = 0M, totalofSalesandTax = 0M, airmileCash = 0M,
                    airmileCollector = 0M, debit = 0M, credit = 0M, lotteryWinner = 0M, uberEats = 0M, cash = 0M, payouts = 0M, safeDrop = 0M, totalOfTender = 0M,
                    shortage = 0M, giftCardActivation = 0M,CarWash = 0M;
                decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderDetailId);
                decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                decimal.TryParse(txtMilkSale.Text, out milkSale);
                decimal.TryParse(txtWWF.Text, out wwfSale);
                decimal.TryParse(txtPhoneCardSale.Text, out phoneCardSale);
                decimal.TryParse(txtGiftCardSale.Text, out giftCardSale);
                decimal.TryParse(txtActivationFee.Text, out activationFee);
                decimal.TryParse(TextOtherSale.Text, out otherSale);
                decimal.TryParse(txtTotAllCat.Text, out totalofAllCategories);
                decimal.TryParse(txtDifference.Text, out differenceOfCategories);
                decimal.TryParse(txtMerchandise.Text, out merchandiseSale);
                decimal.TryParse(txtFuel.Text, out fuelSale);
                decimal.TryParse(txtTax.Text, out tax);
                decimal.TryParse(txtContainerDep.Text, out containerDeposits);
                decimal.TryParse(txtDiscount.Text, out discounts);
                decimal.TryParse(txtSalesTaxTotal.Text, out totalofSalesandTax);
                decimal.TryParse(txtAirmileCash.Text, out airmileCash);
                decimal.TryParse(txtAirMilesCollector.Text, out airmileCollector);
                decimal.TryParse(txtDebit.Text, out debit);
                decimal.TryParse(txtCredit.Text, out credit);
                decimal.TryParse(txtLottoWinner.Text, out lotteryWinner);
                decimal.TryParse(txtUberEats.Text, out uberEats);
                decimal.TryParse(txtCash.Text, out cash);
                decimal.TryParse(txtPayout.Text, out payouts);
                decimal.TryParse(txtSafeDrop.Text, out safeDrop);
                decimal.TryParse(txttotalTender.Text, out totalOfTender);
                decimal.TryParse(txtOverShort.Text, out shortage);
                decimal.TryParse(txtGiftCardActivation.Text, out giftCardActivation);
                decimal.TryParse(txtCarWash.Text, out CarWash);
                if (totalofSalesandTax > 0M && totalOfTender > 0M)
                {
                    TenderDetailModel tenderDetailModel = new TenderDetailModel();
                    tenderDetailModel.TenderId = tenderDetailId;
                    tenderDetailModel.CStoreSale = cStoreSale;
                    tenderDetailModel.TobaccoSale = tobaccoSale;
                    tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                    tenderDetailModel.ScratchandWin = scratchandwin;
                    tenderDetailModel.MilkSale = milkSale;
                    tenderDetailModel.WWFSale = wwfSale;
                    tenderDetailModel.PhoneCardSale = phoneCardSale;
                    tenderDetailModel.GiftCardSale = giftCardSale;
                    tenderDetailModel.ActivationFee = activationFee;
                    tenderDetailModel.OtherSale = otherSale;
                    tenderDetailModel.TotalOfCategoriesSale = totalofAllCategories;
                    tenderDetailModel.DifferenceOfCategory = differenceOfCategories;
                    tenderDetailModel.MerchandiseSale = merchandiseSale;
                    tenderDetailModel.FuelSale = fuelSale;
                    tenderDetailModel.Tax = tax;
                    tenderDetailModel.ContainerDeposit = containerDeposits;
                    tenderDetailModel.Discount = discounts;
                    tenderDetailModel.GiftCardActivationFee = giftCardActivation;
                    tenderDetailModel.TotalOfSaleandTax = totalofSalesandTax;
                    tenderDetailModel.AirmileCash = airmileCash;
                    tenderDetailModel.AirmileCollector = airmileCollector;
                    tenderDetailModel.Debit = debit;
                    tenderDetailModel.Credit = credit;
                    tenderDetailModel.LotteryWinner = lotteryWinner;
                    tenderDetailModel.UberEats = uberEats;
                    tenderDetailModel.Cash = cash;
                    tenderDetailModel.Payout = payouts;
                    tenderDetailModel.SafeDrop = safeDrop;
                    tenderDetailModel.Shortage = shortage;
                    tenderDetailModel.TotalOfTender = totalOfTender;
                    tenderDetailModel.DEOComment = txtInit.Text.Trim();
                    tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                    tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                    tenderDetailModel.InitiateBy = Session["EId"].ToString();
                    tenderDetailModel.SiteCode = Session["SId"].ToString();
                    tenderDetailModel.App1 = arr[0].ToString();
                    tenderDetailModel.App2 = arr[1].ToString();
                    tenderDetailModel.App3 = arr[2].ToString();
                    tenderDetailModel.Status = 0;
                    tenderDetailModel.CarWash = CarWash;
                    //tenderDetailModel.CigaretteSales = CigaretteSales;
                    msgCode = new TenderProvider().SaveUpdateTenderDetail(tenderDetailModel);

                    UpdateSalesStatus();
                    string msg = ScreenMessage.GetScreenMessage(msgCode);
                    Response.Write(msg);
                    //ClearScreen();
                }
                else msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        void ClearScreen()
        {
            txtDocNo.Text = txtDate.Text = txtCStoreSale.Text = txtTobaccoSale.Text = txtOnlineLottoSale.Text =
                txtScratchandWin.Text = txtMilkSale.Text = txtWWF.Text = txtPhoneCardSale.Text = txtGiftCardSale.Text =
            txtActivationFee.Text = TextOtherSale.Text = txtTotAllCat.Text = txtDifference.Text = txtMerchandise.Text =
            txtFuel.Text = txtTax.Text = txtContainerDep.Text = txtDiscount.Text = txtSalesTaxTotal.Text = txtAirmileCash.Text =
            txtAirMilesCollector.Text = txtDebit.Text = txtCredit.Text = txtLottoWinner.Text = txtUberEats.Text =
            txtCash.Text = txtPayout.Text = txtSafeDrop.Text = txttotalTender.Text = txtOverShort.Text = txtCarWash.Text= string.Empty;
        }
        void GetTenderDetails()
        {
            decimal tenderDetailId = Convert.ToDecimal(ViewState["_tenderDetailId"].ToString());
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderDetailId, Session["SId"].ToString());
            txtDocNo.Text = model.TenderDocNo;
            txtDate.Text = model.StrSessionDate;
            txtCStoreSale.Text = model.CStoreSale.ToString();
            txtTobaccoSale.Text = model.TobaccoSale.ToString();
            txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
            txtScratchandWin.Text = model.ScratchandWin.ToString();
            txtMilkSale.Text = model.MilkSale.ToString();
            txtWWF.Text = model.WWFSale.ToString();
            txtPhoneCardSale.Text = model.PhoneCardSale.ToString();
            txtGiftCardSale.Text = model.GiftCardSale.ToString();
            txtActivationFee.Text = model.ActivationFee.ToString();
            TextOtherSale.Text = model.OtherSale.ToString();
            txtTotAllCat.Text = model.TotalOfCategoriesSale.ToString();
            txtDifference.Text = model.DifferenceOfCategory.ToString();
            txtMerchandise.Text = model.MerchandiseSale.ToString();
            txtFuel.Text = model.FuelSale.ToString();
            txtTax.Text = model.Tax.ToString();
            txtContainerDep.Text = model.ContainerDeposit.ToString();
            txtDiscount.Text = model.Discount.ToString();
            txtSalesTaxTotal.Text = model.TotalOfSaleandTax.ToString();
            txtAirmileCash.Text = model.AirmileCash.ToString();
            txtAirMilesCollector.Text = model.AirmileCollector.ToString();
            txtDebit.Text = model.Debit.ToString();
            txtCredit.Text = model.Credit.ToString();
            txtLottoWinner.Text = model.LotteryWinner.ToString();
            txtUberEats.Text = model.UberEats.ToString();
            txtCash.Text = model.Cash.ToString();
            txtPayout.Text = model.Payout.ToString();
            txtSafeDrop.Text = model.SafeDrop.ToString();
            txttotalTender.Text = model.TotalOfTender.ToString();
            txtOverShort.Text = model.Shortage.ToString();
            txtGiftCardActivation.Text = model.ActivationFee.ToString();
            txtCarWash.Text = model.CarWash.ToString();
            txtInit.Text = "";
        }
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
               
                sql = "update TenderDetail set IsReturned=0,DEOComment='" + txtInit.Text + "', Status=4 where  TenderID=" + ViewState["_tenderDetailId"];
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ATD", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is forward back to auditor.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                
                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update TenderDetail set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=0,App2Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + ViewState["_tenderDetailId"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ATD", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is approved.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                
                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update TenderDetail set IsReturned=1,App1Comments='" + txtInit.Text.Trim() + "',Status=1 where  TenderID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=1,App2Comments='" + txtInit.Text.Trim() + "',Status=1 where TenderID=" + ViewState["_tenderDetailId"];
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATD", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void DisableControl()
        {
            txtDocNo.Enabled = false;
            txtDate.Enabled = false;
            txtCStoreSale.Enabled = false;
            txtTobaccoSale.Enabled = false;
            txtOnlineLottoSale.Enabled = false;
            txtScratchandWin.Enabled = false;
            txtMilkSale.Enabled = false;
            txtWWF.Enabled = false;
            txtPhoneCardSale.Enabled = false;
            txtGiftCardSale.Enabled = false;
            txtActivationFee.Enabled = false;
            TextOtherSale.Enabled = false;
            txtTotAllCat.Enabled = false;
            txtDifference.Enabled = false;
            txtMerchandise.Enabled = false;
            txtFuel.Enabled = false;
            txtTax.Enabled = false;
            txtContainerDep.Enabled = false;
            txtDiscount.Enabled = false;
            txtSalesTaxTotal.Enabled = false;
            txtAirmileCash.Enabled = false;
            txtAirMilesCollector.Enabled = false;
            txtDebit.Enabled = false;
            txtCredit.Enabled = false;
            txtLottoWinner.Enabled = false;
            txtUberEats.Enabled = false;
            txtCash.Enabled = false;
            txtPayout.Enabled = false;
            txtSafeDrop.Enabled = false;
            txttotalTender.Enabled = false;
            txtOverShort.Enabled = false;
            txtGiftCardActivation.Enabled = false;
            txtCarWash.Enabled = false;

        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "SELECT Status,InitiateBy,App1,App2,App3,App4,App5 FROM TenderDetail WHERE TenderID=" + ViewState["_tenderDetailId"];
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    if (dt.Rows[0]["Status"].ToString() == "0" || dt.Rows[0]["Status"].ToString() == "4") // 0 initial status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App1"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            btnForwardToManagement.Visible = true;
                            //txtInit.Enabled = false;
                            btnSubmit.Visible = false;
                            DisableControl();
                        }
                    }
                    else if (dt.Rows[0]["Status"].ToString() == "2") // 2 Forward To Management status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App2"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            btnSubmit.Visible = false;
                            //txtInit.Enabled = false;
                            btnForwardToManagement.Visible = false;
                            DisableControl();
                        }
                        else
                        {
                            btnApproved.Visible = false;
                            btnReturn.Visible = false;
                            btnSubmit.Visible = false;
                            btnForwardToManagement.Visible = false;
                            //txtInit.Enabled = false;
                            DisableControl();
                        }
                    }
                    else if (dt.Rows[0]["Status"].ToString() == "1")
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["InitiateBy"].ToString())
                        {
                            btnReturn.Visible = false;
                            btnApproved.Visible = false;
                            btnSubmit.Visible = true;
                            btnForwardToManagement.Visible = false;
                            //txtInit.Enabled = true;

                        }
                        else
                        {
                            btnApproved.Visible = false;
                            btnReturn.Visible = false;
                            btnSubmit.Visible = false;
                            btnForwardToManagement.Visible = false;
                            //txtInit.Enabled = false;
                            DisableControl();
                        }
                    }
                    else
                    {
                        btnApproved.Visible = false;
                        btnReturn.Visible = false;
                        btnSubmit.Visible = false;
                        btnForwardToManagement.Visible = false;
                        //txtInit.Enabled = false;
                        DisableControl();
                    }

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {                
                sql = "update TenderDetail set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=2 where  TenderID=" + ViewState["_tenderDetailId"];
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "ATD", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Details is forward to management.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }

        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                sql = "SELECT ForwardedTo FROM Tbl_AuditFlow WHERE FlowType='" + FlowType + "' AND ForwardedBy='" + ForwardedBy + "' and AuditStatus=" + Status;
                DataTable dtFlow = Query.ShowResult.FetchDataTable(sql);
                if (dtFlow.Rows.Count > 0)
                {
                    string Remark = "";
                    if (txtInit.Enabled == true)
                    { Remark = txtInit.Text; }
                    sql = "";
                    //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                    sql = "EXEC [dbo].[usp_InsertConversation]  " + ViewState["_tenderDetailId"] + "," + Session["EId"].ToString() + ",'" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','ATD'";
                    bool val = Query.ShowResult.DMLanguage(sql);

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATD' AND TransactionID=" + ViewState["_tenderDetailId"]; ;
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvConversation.DataSource = dt;
                    gvConversation.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}