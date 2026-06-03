using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.IO;
using System.Threading.Tasks;

namespace IMS.EOD
{
    public partial class TenderDetailsNew : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        private static Random random = new Random();
        private const string TenderNewSaleType = "TenderNew";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            if (!IsPostBack)
            {
                string sitecode = "";
                if (Session["mRoleID"] != null)
                {
                    DateTime now = DateTime.Now;
                    DateTime firstDate = new DateTime(now.Year, now.Month, 1);
                    txtFromdate.Text = new DateTime(now.Year, now.Month, 1).ToString();
                    txtToDate.Text = firstDate.AddMonths(1).AddDays(-1).ToString();
                    if (Request.QueryString["dt"] != null && Request.QueryString["tid"] != null)
                    {
                        txtDate.Text = Request.QueryString["dt"].ToString();
                        FillTenderdataListByIds(Request.QueryString["tid"].ToString());
                        FillTenderSettementdata(Request.QueryString["tid"].ToString(), Request.QueryString["sid"].ToString());
                        DisableEnable();
                        btnSubmit.Visible = false;
                    }
                    else
                    {
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        if(Request.QueryString["dt"]!=null)
                        {
                            txtDate.Text = Request.QueryString["dt"];
                        }
                        if (Request.QueryString["sid"] != null) {
                            sitecode = Request.QueryString["sid"].ToString();
                        }
                        if (!string.IsNullOrEmpty(Session["SId"].ToString())&& Session["SId"].ToString()!="0")
                        {
                            sitecode = Session["SId"].ToString();
                        }
                        string str = "T" + Session["VId"].ToString() + "/" + sitecode + "/" + DateTime.Now.ToString("yyMMddHHmmss") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        if (!string.IsNullOrEmpty(txtDate.Text))
                            ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text, sitecode);
                        decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderId);

                        FillTenderdataList(sitecode);
                        DisableEnable();

                    }
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }
            }

        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows.Count > 0)
            {
                if (dtCon.Rows[0][0].ToString() != "0")
                {
                    if (Session["mRoleID"].ToString() != "8")
                    {
                        form.Style["pointer-events"] = "none";
                    }
                }
            }
        }
        private void FillTenderdataList(string sitecode)
        {
            sql = "EXEC usp_GetTenderNewList '" + sitecode + "','" + Convert.ToDateTime(txtFromdate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gdvTender.DataSource = dt;
                gdvTender.DataBind();
            }
        }
        private void FillTenderdataListByIds(string TenderNewID)
        {
            sql = "EXEC usp_GetTenderNewListByIds '" + Session["SId"].ToString() + "','" + TenderNewID + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gdvTender.DataSource = dt;
                gdvTender.DataBind();
            }
        }
        private void FillTenderSettementdata(string ID, string siteId)
        {
            sql = "EXEC usp_GetTenderNewDetails '" + ID + "','" + siteId + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtTotalPosSale.Text = dt.Rows[0]["TotalPosSale"].ToString();
                txttaxes.Text = dt.Rows[0]["Taxes"].ToString();
                txtServices.Text = dt.Rows[0]["Services"].ToString();
                txtlottrywinners.Text = dt.Rows[0]["LotteryWinner"].ToString();
                txtfuelsale.Text = dt.Rows[0]["FuelSale"].ToString();
                txtcreditdebitcards.Text = dt.Rows[0]["CreditDebitCard"].ToString();
                txtamcash.Text = dt.Rows[0]["AMCash"].ToString();
                txtdaydiff.Text = dt.Rows[0]["DayDifference"].ToString();
                txtCustomerInvoice.Text = dt.Rows[0]["CustomerInvoice"].ToString();
                txtTfuelSale.Text = dt.Rows[0]["TFuelSale"].ToString();
                txtcardreimbt.Text = dt.Rows[0]["CardReimbursement"].ToString();
                txtOtherCredit.Text = dt.Rows[0]["OtherCredit"].ToString();
                txtfairshare.Text = dt.Rows[0]["FairShare"].ToString();
                txtotherdebit.Text = dt.Rows[0]["OtherDebit"].ToString();
                txtSettlementCreditDebit.Text = dt.Rows[0]["SettlementDebitCredit"].ToString();
                txtDate.Text = dt.Rows[0]["SaleDocDate"].ToString();
                hdnTenderId.Value = dt.Rows[0]["TenderNewID"].ToString();
                txtfinalSettlement.Text = dt.Rows[0]["FInalSettlement"].ToString();
                txtDocNo.Text = dt.Rows[0]["TenderNewDocNo"].ToString();
                txtsalediff.Text = dt.Rows[0]["SalesDifference"].ToString();
                txtFuelSaleDiff.Text = dt.Rows[0]["FuelSaleDifference"].ToString();
                txtCardDifference.Text = dt.Rows[0]["CardDifference"].ToString();
                txtDiffInSettlement.Text = dt.Rows[0]["DifferenceInSettlement"].ToString();
                txtInit.Text = dt.Rows[0]["DEOComment"].ToString();
                txtTobaccosale.Text = dt.Rows[0]["TobaccoSale"].ToString();
                txtTotalStore.Text = dt.Rows[0]["TotalStoreSaleTax"].ToString();
                txtTobaccoSaleWeeklyInv.Text = dt.Rows[0]["TobaccoSaleWeeklyInv"].ToString();
                txtPushPull.Text = dt.Rows[0]["PushPull"].ToString();
                txtTotalPOS.Text = dt.Rows[0]["TotalPOSDept"].ToString();
                txtcollagepark.Text = dt.Rows[0]["ShellCollage"].ToString();
                txtShellWeaver.Text = dt.Rows[0]["ShellWeaver"].ToString();
                txtShellWest.Text = dt.Rows[0]["ShellWest"].ToString();
                TotalSettlement();
                fillDoc();
            }
        }
        private void fillDoc()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }
            else
            {
                gvUpload.DataSource = null;
                gvUpload.DataBind();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "EXEC [dbo].[usp_insertupdateTendernew] " + hdnTenderId.Value + ",'" + Session["SId"].ToString() + "','" + txtDocNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "','" + txtTotalPosSale.Text + "','" + txttaxes.Text + "','" + txtServices.Text + "','" + txtlottrywinners.Text + "','" + txtfuelsale.Text + "','" + txtcreditdebitcards.Text + "','" + txtamcash.Text + "','" + txtdaydiff.Text + "','" + txtCustomerInvoice.Text + "','" + txtTfuelSale.Text + "','" + txtcardreimbt.Text + "','" + txtOtherCredit.Text + "','" + txtfairshare.Text + "','" + txtotherdebit.Text + "','" + txtSettlementCreditDebit.Text + "','" + txtfinalSettlement.Text + "','" + txtsalediff.Text + "'," + txtFuelSaleDiff.Text + ",'" + txtCardDifference.Text + "','" + txtDiffInSettlement.Text + "','" + txtInit.Text + "','" + Session["EId"].ToString() + "','" + txtTobaccosale.Text + "','" + txtTotalStore.Text + "','" + txtTobaccoSaleWeeklyInv.Text + "','" + txtPushPull.Text + "','" + txtTotalPOS.Text + "','" + txtShellWest.Text + "','" + txtcollagepark.Text + "','" + txtShellWeaver.Text + "'";
                Query.ShowResult.FetchDataTable(sql);
                FillTenderdataList(Session["SId"].ToString());
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void gdvTender_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string ID = e.CommandArgument.ToString();
                    FillTenderSettementdata(ID, Session["SId"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void BindEODfile()
        {
            string saleType = "Sale";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            string SummaryReport = "SummaryReport";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksBySurveyShift(SummaryReport, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result.Concat(result1).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        protected void DeleteCustomer(object sender, EventArgs e)
        {
            LinkButton lnkRemove = (LinkButton)sender;
            Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }
            else
            {
                gvUpload.DataSource = null;
                gvUpload.DataBind();

            }
        }

        protected void txtTotalPosSale_TextChanged(object sender, EventArgs e)
        {
            SalesDiff();
            CalTotalStoreSale();
        }
        protected void txtTobaccosale_TextChanged(object sender, EventArgs e)
        {
            SalesDiff();
            CalTotalStoreSale();
            txtTobaccoSaleWeeklyInv.Text = (Convert.ToDecimal(txtTobaccosale.Text) * 27 / 100).ToString();
        }
        protected void txttaxes_TextChanged(object sender, EventArgs e)
        {
            SalesDiff();
            CalTotalStoreSale();
        }
        protected void txtServices_TextChanged(object sender, EventArgs e)
        {
            SalesDiff();
            CalTotalStoreSale();
        }
        protected void txtlottrywinners_TextChanged(object sender, EventArgs e)
        {
            SalesDiff();
            CalTotalStoreSale();
        }

        protected void txtfuelsale_TextChanged(object sender, EventArgs e)
        {
            FuelSaleDiff();
            CalPushPull();
        }

        protected void txtcreditdebitcards_TextChanged(object sender, EventArgs e)
        {
            DayDiff();
            CardSaleDiff();
        }

        protected void txtamcash_TextChanged(object sender, EventArgs e)
        {
            DayDiff();
        }

        protected void txtCustomerInvoice_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            SalesDiff();
            CalPushPull();
        }

        protected void txtTfuelSale_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            FuelSaleDiff();
            CalPushPull();
        }

        protected void txtcardreimbt_TextChanged(object sender, EventArgs e)
        {
            DayDiff();
            FinalSettlement();
            CardSaleDiff();
            CalPushPull();
        }

        protected void txtOtherCredit_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            CalPushPull();
        }

        protected void txtfairshare_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            CalPushPull();
        }

        protected void txtotherdebit_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            CalPushPull();
        }

        protected void txtSettlementCreditDebit_TextChanged(object sender, EventArgs e)
        {
            SettlementSaleDiff();
            CalPushPull();
        }
        private void DayDiff()
        {
            txtdaydiff.Text = "0";
            //txtdaydiff.Text = (Convert.ToDecimal(txtcardreimbt.Text) - (Convert.ToDecimal(txtcreditdebitcards.Text) + Convert.ToDecimal(txtamcash.Text))).ToString();
            txtdaydiff.Text = (Convert.ToDecimal(txtcardreimbt.Text) - Convert.ToDecimal(txtcreditdebitcards.Text)).ToString();
        }
        private void FinalSettlement()
        {
            txtfinalSettlement.Text = "0";
            txtfinalSettlement.Text = (Convert.ToDecimal(txtCustomerInvoice.Text) + Convert.ToDecimal(txtTfuelSale.Text) - Convert.ToDecimal(txtcardreimbt.Text) + Convert.ToDecimal(txtfairshare.Text) + Convert.ToDecimal(txtOtherCredit.Text) + Convert.ToDecimal(txtotherdebit.Text)).ToString();
            SettlementSaleDiff();
        }
        private void SalesDiff()
        {
            txtsalediff.Text = "0";
            txtsalediff.Text = (((Convert.ToDecimal(txtTotalPosSale.Text) + Convert.ToDecimal(txttaxes.Text)) - (Convert.ToDecimal(txtServices.Text) + Convert.ToDecimal(txtlottrywinners.Text))) - Convert.ToDecimal(txtCustomerInvoice.Text)).ToString();
        }
        private void FuelSaleDiff()
        {
            txtFuelSaleDiff.Text = "0";
            txtFuelSaleDiff.Text = (Convert.ToDecimal(txtTfuelSale.Text) - Convert.ToDecimal(txtfuelsale.Text)).ToString();
        }
        private void CardSaleDiff()
        {
            txtCardDifference.Text = "0";
            txtCardDifference.Text = (Convert.ToDecimal(txtcardreimbt.Text) + Convert.ToDecimal(txtcreditdebitcards.Text)).ToString();
        }
        private void SettlementSaleDiff()
        {
            txtDiffInSettlement.Text = "0";
            txtDiffInSettlement.Text = (Convert.ToDecimal(txtfinalSettlement.Text) - Convert.ToDecimal(txtSettlementCreditDebit.Text)).ToString();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string sitecode = "";
            if (Request.QueryString["sid"] != null)
            {
                sitecode = Request.QueryString["sid"].ToString();
            }
            if (!string.IsNullOrEmpty(Session["SId"].ToString()) && Session["SId"].ToString() != "0")
            {
                sitecode = Session["SId"].ToString();
            }
            FillTenderdataList(sitecode);
        }

        private string BuildTenderUploadPath(string originalFileName)
        {
            string siteId = Session["SId"] != null && !string.IsNullOrWhiteSpace(Session["SId"].ToString()) ? Session["SId"].ToString() : "UnknownSite";
            string yearMonth = DateTime.Now.ToString("MMM-yyyy");
            DateTime parsedDate;
            string datePart = DateTime.TryParse(txtDate.Text, out parsedDate) ? parsedDate.ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            string unique = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return string.Format("{0}/{1}/{2}_{3}_TenderNew{4}", siteId, yearMonth, datePart, unique, Path.GetExtension(originalFileName));
        }

        protected async void btnUpload_Click(object sender, EventArgs e)
        {

            if (flUploadImage.PostedFile != null)
            {
                if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                {
                    string imgType = flUploadImage.PostedFile.ContentType;
                    string imgName = flUploadImage.PostedFile.FileName.ToString();
                    if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                    {

                        string originalName = Path.GetFileName(flUploadImage.PostedFile.FileName);                        
                        string generatedName = BuildTenderUploadPath(originalName);

                        await EodOneDriveUploader.UploadAndSaveAsync(new EodUploadSaveRequest
                        {
                            FileUpload = flUploadImage,
                            GeneratedFileName = generatedName,
                            OriginalFileName = originalName,
                            SaleType = TenderNewSaleType,
                            Page = this,
                            StorageTable = EodStorageTable.TblEODLink,
                            SaleDocId = txtDocNo.Text,
                            SaleDocDate = txtDate.Text,
                            LinkName = imgName
                        });

                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
                        if (srch != null)
                        {
                            gvUpload.DataSource = srch;
                            gvUpload.DataBind();
                            srch.Dispose(); srch.Clear(); srch = null;
                        }
                        else
                        {
                            gvUpload.DataSource = null;
                            gvUpload.DataBind();
                        }
                        //}
                    }
                }
            }

        }
        private void CalTotalStoreSale()
        {
            double totalC = (Convert.ToDouble(txtTotalPosSale.Text) + Convert.ToDouble(txttaxes.Text)) - (Convert.ToDouble(txtServices.Text) + Convert.ToDouble(txtlottrywinners.Text));
            txtTotalStore.Text = (totalC - Convert.ToDouble(txtTobaccosale.Text) + Convert.ToDouble(txtTobaccosale.Text) * .73).ToString();
            txtTotalPOS.Text = totalC.ToString();
            CalPushPull();
        }
        private void CalPushPull()
        {
            txtPushPull.Text = ((Convert.ToDecimal(txtCustomerInvoice.Text) + Convert.ToDecimal(txtTfuelSale.Text) + Convert.ToDecimal(txtotherdebit.Text)) - (Convert.ToDecimal(txtcardreimbt.Text) + Convert.ToDecimal(txtfairshare.Text) + Convert.ToDecimal(txtOtherCredit.Text))).ToString();
        }
        protected void txtShellWeaver_TextChanged(object sender, EventArgs e)
        {
            TotalSettlement();
        }
        protected void txtcollagepark_TextChanged(object sender, EventArgs e)
        {
            TotalSettlement();
        }
        protected void txtShellWest_TextChanged(object sender, EventArgs e)
        {
            TotalSettlement();
        }
        private void TotalSettlement()
        {
            txtTotal.Text = (Convert.ToDecimal(txtShellWeaver.Text) + Convert.ToDecimal(txtShellWest.Text) + Convert.ToDecimal(txtcollagepark.Text)).ToString();
        }        
    }
}