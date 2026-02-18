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

namespace IMS.Audit
{
    public partial class AuditTenderNew : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        private static Random random = new Random();
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["Date"] != null && Request.QueryString["vid"] != null)
                    {
                        txtDate.Text = Request.QueryString["Date"].ToString();
                        ViewState["_tenderDetailId"] = Request.QueryString["vid"].ToString();
                        FillTenderSettementdata(Request.QueryString["vid"].ToString(), Request.QueryString["Siteid"].ToString());
                        //DisableEnable();
                        //btnSubmit.Visible = false;
                    }
                    else
                    {
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMddHHmmss") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        if (!string.IsNullOrEmpty(txtDate.Text))
                            ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text, Session["SId"].ToString());
                        decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal TenderID);
                        FillTenderdataList();
                        FillConversation();
                    }
                    fillForwardTo();
                    BindEODfile();

                }
                else { Response.Redirect("../default.aspx"); }
            }

        }
        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','" + Session["SId"].ToString() + "'");
            if (dt.Rows.Count > 0)
            {

                ddlForwardTo.Items.Clear();
                ddlForwardTo.DataSource = dt;
                ddlForwardTo.DataTextField = "EmpName";
                ddlForwardTo.DataValueField = "ForwardedTo";
                ddlForwardTo.DataBind();
                ddlForwardTo.Items.Insert(0, "<-Select->");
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
        private void FillTenderdataList()
        {
            sql = "EXEC usp_GetTenderNewList '" + Session["SId"].ToString() + "'";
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
                GetCurrentStatusOfTransaction(Convert.ToBoolean(dt.Rows[0]["IsApproved"]));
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
                //sql = "EXEC [dbo].[usp_insertupdateTendernew] " + hdnTenderId.Value + ",'" + Session["SId"].ToString() + "','" + txtDocNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "','" + txtTotalPosSale.Text + "','" + txttaxes.Text + "','" + txtServices.Text + "','" + txtlottrywinners.Text + "','" + txtfuelsale.Text + "','" + txtcreditdebitcards.Text + "','" + txtamcash.Text + "','" + txtdaydiff.Text + "','" + txtCustomerInvoice.Text + "','" + txtTfuelSale.Text + "','" + txtcardreimbt.Text + "','" + txtOtherCredit.Text + "','" + txtfairshare.Text + "','" + txtotherdebit.Text + "','" + txtSettlementCreditDebit.Text + "','" + txtfinalSettlement.Text + "','" + txtsalediff.Text + "'," + txtFuelSaleDiff.Text + ",'" + txtCardDifference.Text + "','" + txtDiffInSettlement.Text + "','" + txtInit.Text + "','" + Session["EId"].ToString() + "'";
                //Query.ShowResult.FetchDataTable(sql);

                sql = "EXEC [dbo].[usp_insertupdateTendernew] " + hdnTenderId.Value + ",'" + Session["SId"].ToString() + "','" + txtDocNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "','" + txtTotalPosSale.Text + "','" + txttaxes.Text + "','" + txtServices.Text + "','" + txtlottrywinners.Text + "','" + txtfuelsale.Text + "','" + txtcreditdebitcards.Text + "','" + txtamcash.Text + "','" + txtdaydiff.Text + "','" + txtCustomerInvoice.Text + "','" + txtTfuelSale.Text + "','" + txtcardreimbt.Text + "','" + txtOtherCredit.Text + "','" + txtfairshare.Text + "','" + txtotherdebit.Text + "','" + txtSettlementCreditDebit.Text + "','" + txtfinalSettlement.Text + "','" + txtsalediff.Text + "'," + txtFuelSaleDiff.Text + ",'" + txtCardDifference.Text + "','" + txtDiffInSettlement.Text + "','" + txtInit.Text + "','" + Session["EId"].ToString() + "','" + txtTobaccosale.Text + "','" + txtTotalStore.Text + "','" + txtTobaccoSaleWeeklyInv.Text + "','" + txtPushPull.Text + "','" + txtTotalPOS.Text + "','" + txtShellWest.Text + "','" + txtcollagepark.Text + "','" + txtShellWeaver.Text + "'";
                Query.ShowResult.FetchDataTable(sql);
                //FillTenderdataList();
                //UpdateSalesStatus();
                //FillTenderSettementdata(Request.QueryString["vid"].ToString(), Request.QueryString["Siteid"].ToString());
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
            CalPushPull();
            FuelSaleDiff();
        }

        protected void txtcreditdebitcards_TextChanged(object sender, EventArgs e)
        {
            DayDiff();
            CardSaleDiff();
            CalPushPull();
        }

        protected void txtamcash_TextChanged(object sender, EventArgs e)
        {
            DayDiff();
        }

        protected void txtCustomerInvoice_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            SalesDiff();
        }

        protected void txtTfuelSale_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            FuelSaleDiff();
        }

        protected void txtcardreimbt_TextChanged(object sender, EventArgs e)
        {
            DayDiff();
            FinalSettlement();
            CardSaleDiff();
        }

        protected void txtOtherCredit_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
        }

        protected void txtfairshare_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
            CalPushPull();
        }

        protected void txtotherdebit_TextChanged(object sender, EventArgs e)
        {
            FinalSettlement();
        }

        protected void txtSettlementCreditDebit_TextChanged(object sender, EventArgs e)
        {
            SettlementSaleDiff();
            CalPushPull();
        }
        private void DayDiff()
        {
            txtdaydiff.Text = "0";
            txtdaydiff.Text = (Convert.ToDecimal(txtcardreimbt.Text) - (Convert.ToDecimal(txtcreditdebitcards.Text) + Convert.ToDecimal(txtamcash.Text))).ToString();
        }
        private void FinalSettlement()
        {
            txtfinalSettlement.Text = "0";
            txtfinalSettlement.Text = (Convert.ToDecimal(txtCustomerInvoice.Text) + Convert.ToDecimal(txtTfuelSale.Text) + Convert.ToDecimal(txtcardreimbt.Text) + Convert.ToDecimal(txtfairshare.Text) + Convert.ToDecimal(txtOtherCredit.Text) + Convert.ToDecimal(txtotherdebit.Text)).ToString();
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
            txtCardDifference.Text = (Convert.ToDecimal(txtcardreimbt.Text) - Convert.ToDecimal(txtcreditdebitcards.Text)).ToString();
        }
        private void SettlementSaleDiff()
        {
            txtDiffInSettlement.Text = "0";
            txtDiffInSettlement.Text = (Convert.ToDecimal(txtfinalSettlement.Text) - Convert.ToDecimal(txtSettlementCreditDebit.Text)).ToString();
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (flUploadImage != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (flUploadImage.PostedFile != null)
                {
                    if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                    {
                        string imgType = flUploadImage.PostedFile.ContentType;
                        string imgName = flUploadImage.PostedFile.FileName.ToString();
                        if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {

                                fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','TenderNew','" + file + "','" + imgName + "')");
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
                        }
                    }
                }
            }
        }

        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update TenderDetailNew set IsReturned=0,DEOComment='" + txtInit.Text + "', Status=4 where  TenderNewID=" + ViewState["_tenderDetailId"];
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ATD", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is forward back to auditor.');", true);
                disable();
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
                    sql = "update TenderDetailNew set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderNewID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetailNew set IsReturned=0,App2Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderNewID=" + ViewState["_tenderDetailId"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ATD", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is approved.');", true);
                disable();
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
                    sql = "update TenderDetailNew set IsReturned=1,App1Comments='" + txtInit.Text.Trim() + "',Status=1 where  TenderNewID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetailNew set IsReturned=1,App2Comments='" + txtInit.Text.Trim() + "',Status=1 where TenderNewID=" + ViewState["_tenderDetailId"];
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATD", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is returned back to initiator.');", true);
                disable();
            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void DisableControl()
        {
            btnSubmit.Visible = false;
            btnUpload.Enabled = false;
        }
        //private void GetCurrentStatusOfTransaction()
        //{
        //    try
        //    {
        //        sql = "";
        //        sql = "SELECT Status,InitiateBy,App1,App2 FROM TenderDetailNew WHERE TenderNewID=" + ViewState["_tenderDetailId"];
        //        DataTable dt = Query.ShowResult.FetchDataTable(sql);
        //        if (dt != null)
        //        {
        //            if (dt.Rows[0]["Status"].ToString() == "0" || dt.Rows[0]["Status"].ToString() == "4") // 0 initial status.
        //            {
        //                if (Session["EId"].ToString() == dt.Rows[0]["App1"].ToString())
        //                {
        //                    btnApproved.Visible = true;
        //                    btnReturn.Visible = true;
        //                    btnForwardToManagement.Visible = true;
        //                    //txtInit.Enabled = false;
        //                    btnSubmit.Visible = false;
        //                    DisableControl();
        //                }
        //            }
        //            else if (dt.Rows[0]["Status"].ToString() == "2") // 2 Forward To Management status.
        //            {
        //                if (Session["EId"].ToString() == dt.Rows[0]["App2"].ToString())
        //                {
        //                    btnApproved.Visible = true;
        //                    btnReturn.Visible = true;
        //                    btnSubmit.Visible = false;
        //                    //txtInit.Enabled = false;
        //                    btnForwardToManagement.Visible = false;
        //                    DisableControl();
        //                }
        //                else
        //                {
        //                    btnApproved.Visible = false;
        //                    btnReturn.Visible = false;
        //                    btnSubmit.Visible = false;
        //                    btnForwardToManagement.Visible = false;
        //                    //txtInit.Enabled = false;
        //                    DisableControl();
        //                }
        //            }
        //            else if (dt.Rows[0]["Status"].ToString() == "1")
        //            {
        //                if (Session["EId"].ToString() == dt.Rows[0]["InitiateBy"].ToString())
        //                {
        //                    btnReturn.Visible = false;
        //                    btnApproved.Visible = false;
        //                    btnSubmit.Visible = true;
        //                    btnForwardToManagement.Visible = false;
        //                    //txtInit.Enabled = true;

        //                }
        //                else
        //                {
        //                    btnApproved.Visible = false;
        //                    btnReturn.Visible = false;
        //                    btnSubmit.Visible = false;
        //                    btnForwardToManagement.Visible = false;
        //                    //txtInit.Enabled = false;
        //                    DisableControl();
        //                }
        //            }
        //            else
        //            {
        //                btnApproved.Visible = false;
        //                btnReturn.Visible = false;
        //                btnSubmit.Visible = false;
        //                btnForwardToManagement.Visible = false;
        //                //txtInit.Enabled = false;
        //                DisableControl();
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + ViewState["_tenderDetailId"] + ",'ATD'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true; btnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnSubmit.Visible = false; }
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if (IsApproved)
                {
                    btnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    sql = "update TenderDetailNew set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=2 where  TenderNewID=" + ViewState["_tenderDetailId"];
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ATD", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Details is forward to next level.');", true);
                    disable();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    contran.Close();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            }
        }
        private void disable()
        {
            btnApproved.Visible = false;
            btnForwardToManagement.Visible = false;
            btnSubmit.Visible = false;
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + ViewState["_tenderDetailId"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ATD'";
                bool val = Query.ShowResult.DMLanguage(sql);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        //{
        //    try
        //    {
        //        sql = "";
        //        sql = "SELECT ForwardedTo FROM Tbl_AuditFlow WHERE FlowType='" + FlowType + "' AND ForwardedBy='" + ForwardedBy + "' and AuditStatus=" + Status;
        //        DataTable dtFlow = Query.ShowResult.FetchDataTable(sql);
        //        if (dtFlow.Rows.Count > 0)
        //        {
        //            string Remark = "";
        //            if (txtInit.Enabled == true)
        //            { Remark = txtInit.Text; }
        //            sql = "";
        //            //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
        //            sql = "EXEC [dbo].[usp_InsertConversation]  " + ViewState["_tenderDetailId"] + "," + Session["EId"].ToString() + ",'" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','ATD'";
        //            bool val = Query.ShowResult.DMLanguage(sql);

        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}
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
        private void CalTotalStoreSale()
        {
            double totalC = (Convert.ToDouble(txtTotalPosSale.Text) + Convert.ToDouble(txttaxes.Text)) - (Convert.ToDouble(txtServices.Text) + Convert.ToDouble(txtlottrywinners.Text));
            txtTotalStore.Text = (totalC - Convert.ToDouble(txtTobaccosale.Text) + Convert.ToDouble(txtTobaccosale.Text) * .73).ToString();
            txtTotalPOS.Text = totalC.ToString();
            CalPushPull();
        }
        private void CalPushPull()
        {
            txtPushPull.Text = ((Convert.ToDecimal(txtCustomerInvoice.Text) + Convert.ToDecimal(txtfuelsale.Text) + Convert.ToDecimal(txtTobaccoSaleWeeklyInv.Text)) - (Convert.ToDecimal(txtcardreimbt.Text) + Convert.ToDecimal(txtfairshare.Text) + Convert.ToDecimal(txtSettlementCreditDebit.Text))).ToString();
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