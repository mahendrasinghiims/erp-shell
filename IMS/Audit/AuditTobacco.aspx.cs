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
    public partial class AuditTobacco : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;

        #region [Sales Document Voucher Primary Key]
        /// <summary>
        /// Sales Document Voucher Primary Key
        /// </summary>
        public decimal Pk_SalesDocId
        {
            get
            {
                decimal id = 0;
                decimal.TryParse(pk_SalesDocId.Value, out id);
                return id;
            }
            set
            {
                pk_SalesDocId.Value = value.ToString();
            }
        }
        #endregion

        #region [Page Load Event New]
        /// <summary>
        /// Page Load Event New
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());

            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    BindSubCategory();
                    BindSubSubCategory();
                    //if (Request.QueryString["VId"] == null)
                    //{
                    if (Session["mRoleID"].ToString().Trim() == "1") txtApp1.ReadOnly = false;
                    //btnSubmit.Style["display"] = "inline-block";
                    lblMsg.Text = "";
                    if (Request.QueryString["Date"] != null)
                        txtDate.Text = Request.QueryString["Date"].ToString();
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    BindEODfile();
                    BindTobaccoGrid(Convert.ToDateTime(txtDate.Text));
                    var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Tobacco, Session["SId"].ToString());

                    if (Session["mDesig"].ToString().Trim() == "1")
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        ddlSite.SelectedValue = Session["SId"].ToString();

                    }
                    else
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    }
                    bool _flag = false;
                    if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                    {
                        _flag = true;
                        txtDocNo.Text = voucherRecord.SaleDocNo;
                        btnSubmit.Style["display"] = "none";
                        //btnUpdate.Style["display"] = "inline-block";
                    }
                    else
                    {
                        _flag = false;
                        btnSubmit.Style["display"] = "inline-block";
                        //btnUpdate.Style["display"] = "none";
                    }


                    //End
                    if (!_flag)
                    {
                        GenerateDocNo();
                    }

                    BindUploadedEODfile();
                    //}
                    //else
                    //{
                    //    Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                    //    if (Pk_SalesDocId > 0M)
                    //    {
                    //        BindSalesDocVoucherDetais();
                    //    }
                    //    sql = "";
                    //    sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODFuel] WHERE [SaleType]='Fuel' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                    //    if (DataReader != null) DataReader.Close();
                    //    DataReader = db.ExecuteReader(CommandType.Text, sql);
                    //    if (DataReader.Read())
                    //    {
                    //        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + DataReader["SiteId"].ToString().Trim() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                    //        if (DataReader["Status"].ToString().Trim() == "0" && DataReader["App1"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                    //        {
                    //            txtApp1.ReadOnly = false;
                    //            btnSubmit.Style["display"] = "none";
                    //            btnApproved.Style["display"] = "inline-block";
                    //            btnReturn.Style["display"] = "inline-block";
                    //        }
                    //        else if (DataReader["Status"].ToString().Trim() == "2" && DataReader["App2"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                    //        {
                    //            txtApp2.ReadOnly = false;
                    //            btnSubmit.Style["display"] = "none";
                    //            btnApproved.Style["display"] = "inline-block";
                    //            btnReturn.Style["display"] = "inline-block";
                    //        }
                    //        else if (DataReader["Status"].ToString().Trim() == "3" && DataReader["App3"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                    //        {
                    //            //txtApp3.ReadOnly = false;
                    //            btnSubmit.Style["display"] = "none";
                    //            btnApproved.Style["display"] = "inline-block";
                    //            btnReturn.Style["display"] = "inline-block";
                    //        }
                    //        ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                    //        txtDocNo.Text = Request.QueryString["VId"].ToString();
                    //        txtDate.Text = DataReader["DocDate"].ToString();
                    //        txtInit.Text = DataReader["InitiateComment"].ToString();
                    //        txtApp1.Text = DataReader["App1Comment"].ToString();
                    //        txtApp2.Text = DataReader["App2Comment"].ToString();
                    //        //txtApp3.Text = DataReader["App3Comment"].ToString();
                    //        DataReader.Close();
                    //    }
                    //    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Fuel' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                    //    if (srch != null)
                    //    {
                    //        gvUpload.DataSource = srch;
                    //        gvUpload.DataBind();
                    //        srch.Dispose(); srch.Clear(); srch = null;
                    //    }
                    //}
                }
                else { Response.Redirect("../default.aspx"); }
            } // Is Post Back Ends.
            GetCurrentStatusOfTransaction();
            FillConversation();
        }
        #endregion
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Tobacco, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd-MMM-yyyy");
            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + voucherRecord.SiteId + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            txtDocNo.Text = voucherRecord.SaleDocNo;
            gvTobacco.DataSource = voucherRecord.SalesDocVoucherDetailModelList;
            gvTobacco.DataBind();
            BindEODfile();
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                TextBox txtFVolume = (TextBox)gvTobacco.FooterRow.FindControl("lblFVolume");
                TextBox txtFValueSold = (TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold");
                foreach (GridViewRow rw in gvTobacco.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    txtFVolume.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    txtFValueSold.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                }
            }
            if (Session["mRoleID"].ToString() == "1")
            {
                if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.SaleDocNo;

                }
                else
                {
                    _flag = false;

                }
            }
        }
        private void BindBrandDropdown(List<string> lstBrandNames)
        {
            ddlBrand.DataSource = lstBrandNames;
            ddlBrand.DataBind();
        }

        public void BindEODfile()
        {
            string saleType = "Tobacco";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            List<EODFileModel> resultSurvey = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("PDI Merchandise Sales Report", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result.Concat(resultSurvey).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        public void BindUploadedEODfile()
        {
            string saleType = "Tobacco";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text));
            gvUpload.DataSource = result;
            gvUpload.DataBind();
        }
        #region [Bind Tobacco Grid]
        /// <summary>
        /// Bind Tobacco Grid
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="subCategoryId"></param>
        /// <param name="subSubCategoryId"></param>
        private void BindTobaccoGrid(DateTime dt, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new SubCategoryWiseSaleProvider().GetItemsForDEOSalesBySubcategory(dt, (int)ItemCategoryEnum.Tobacco, Session["SId"].ToString());
                Pk_SalesDocId = voucherRecord.SaleDocId;

                //List<string> lstBrandName = voucherRecord.SalesDocVoucherItemList.Where(cc => !string.IsNullOrEmpty(cc.Brand)).Select(cc => cc.Brand).ToList();
                //lstBrandName.Insert(0, "--Select--");
                //BindBrandDropdown(lstBrandName);
                gvTobacco.DataSource = voucherRecord.SaleVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                        && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvTobacco.DataBind();
                Pk_SalesDocId = voucherRecord.SaleDocId;
                TextBox txtFStockInhand = (TextBox)gvTobacco.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvTobacco.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SaleVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                // txtFBalanceStock.Text = voucherRecord.SaleVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                if (voucherRecord.SaleVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvTobacco.FooterRow.FindControl("lblFVolume");
                    TextBox lblFSoldAmt = (TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold");
                    foreach (GridViewRow rw in gvTobacco.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFSoldQty.Text = voucherRecord.SaleVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SaleVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

        private void BindSubCategory()
        {
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Tobacco).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCat);
        }
        private void BindSubSubCategory()
        {
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }
        private void GenerateDocNo()
        {
            txtDocNo.Text = new SubCategoryWiseSaleProvider().GenerateVoucherNoByItemCategory
                 (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Tobacco);
        }

        #region [Save Button Click Event]
        /// <summary>
        /// Save Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SubCategoryWiseSaleModel salesDocVoucherModel = new SubCategoryWiseSaleModel();
            salesDocVoucherModel.SaleDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtInit.Text))
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Tobacco Sale' and [FromAmount]>='0' and [TOAmount] >='500000'";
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

                salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                salesDocVoucherModel.App1Comment = txtApp1.Text.Trim();


                string NetSale = "", Redn = "", Refunds = "", PackSize = "";
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    //  string txtFValueSold = ((TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold")).Text;
                    string txtTotalSoldQuantity = ((TextBox)gvTobacco.FooterRow.FindControl("lblFVolume")).Text;
                    decimal totalValue = 0M, totalSoldQty = 0M;
                    // decimal.TryParse(txtFValueSold, out totalValue);
                    decimal.TryParse(txtTotalSoldQuantity, out totalSoldQty);
                    DateTime salesDocDate = new DateTime();
                    DateTime.TryParse(txtDate.Text, out salesDocDate);
                    salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                    salesDocVoucherModel.SaleDocDate = salesDocDate;
                    salesDocVoucherModel.TotalAmount = totalValue;
                    salesDocVoucherModel.TotalQuantity = totalSoldQty;
                    salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                    salesDocVoucherModel.SiteId = ddlSite.SelectedValue;
                    foreach (GridViewRow rw in gvTobacco.Rows)
                    {
                        int pk_ItemId = 0;
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        int.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                        Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                        Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                        if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                        NetSale = "0";
                        decimal soldAmount = 0, soldQty = 0;
                        decimal.TryParse(lblValueSold.Text, out soldAmount);
                        decimal.TryParse(txtVolume.Text, out soldQty);
                        if (soldQty > 0)
                        {
                            decimal unitPirce = soldAmount / soldQty;
                            salesDocVoucherModel.SaleVoucherDetailModelList.Add(new SubCategorySaleDocDetailModel
                            {

                                ItemSubCategoryId = pk_ItemId,
                                //UnitPrice = unitPirce,
                                Quantity = soldQty,
                                NetAmount = soldAmount,
                            });
                        }
                    }
                    foreach (GridViewRow rw2 in gvUpload.Rows)
                    {
                        HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                        sql = "";
                        sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Tabacco'";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    if (_RoleId == "1")
                        salesDocVoucherModel.Status = 1;

                    /**************************** Saving To New Sales Doc Table ****************************************/
                    /*****************************************************************************************************/
                    salesDocVoucherModel.StockPointId = (int)StockPointEnum.FrontOffice;
                    salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SaleVoucherDetailModelList.Sum(cc => cc.NetAmount);
                    salesDocVoucherModel.TotalQuantity = salesDocVoucherModel.SaleVoucherDetailModelList.Sum(cc => cc.Quantity);
                    int screenMsgCode = new SubCategoryWiseSaleProvider().SaveSaleDocVoucherBySubcategory(salesDocVoucherModel, (int)ItemCategoryEnum.Tobacco);
                    UpdateSalesStatus();
                    tran.Commit(); contran.Close();
                    btnSubmit.Enabled = false;
                    //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
                }
                catch
                {
                    tran.Rollback();
                    lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
                }

            }

            else
            {
                lblMsg.Text = "Please Enter Comment...!";
                return;
            }
        }
        #endregion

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
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','Tobacco','" + file + "','" + imgName + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
                                if (srch != null)
                                {
                                    gvUpload.DataSource = srch;
                                    gvUpload.DataBind();
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                lblMsg.Text = "File Attached!!";
                                Session["imagename"] = file;
                            }
                        }
                    }
                }
            }
            else
            {
                lblMsg.Text = "Please Browse the File...!";
            }
        }

        protected void DeleteCustomer(object sender, EventArgs e)
        {
            LinkButton lnkRemove = (LinkButton)sender;
            Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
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
                    sql = "update DEOSaleDocVoucher set IsReturned=0,App1Comment='" + txtApp1.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SaleDocID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update DEOSaleDocVoucher set IsReturned=0,App2Comment='" + txtApp2.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SaleDocID=" + Pk_SalesDocId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                string txtTotalSoldQuantity = ((TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold")).Text;
                //sql = "EXEC [dbo].[usp_InsertTobaccoLedgerTransaction] " + txtTotalSoldQuantity + ",0,0,0,'" + txtDocNo.Text + "','" + txtDate.Text + "','" + Session["UserId"].ToString() +"','"+System.DateTime.Now.ToString("yyyy-MM-dd")+"',2";
                //cmd = new SqlCommand(sql, contran);
                //cmd.Transaction = tran;
                //cmd.ExecuteNonQuery();
                InsertConversation(77, "ATS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tobacco sales is approved.');", true);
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
                    sql = "update DEOSaleDocVoucher set IsReturned=1,App1Comment='" + txtApp1.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  SaleDocID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update DEOSaleDocVoucher set IsReturned=1,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  SaleDocID=" + Pk_SalesDocId;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tobacco sales is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }


        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                DateTime dt = new DateTime();
                if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
                BindTobaccoGrid(dt);
                BindEODfile();
                BindUploadedEODfile();
            }
        }

        protected void ddlSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            BindTobaccoGrid(dt, subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }

        protected void ddlSubSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subSubCategoryId = 0;
            int.TryParse(ddlSubSubCat.SelectedValue, out subSubCategoryId);
            BindTobaccoGrid(dt, 0, subSubCategoryId);
        }
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                sql = "update DEOSaleDocVoucher set IsReturned=0,InitiateComment='" + txtInit.Text + "', Status=4 where  SaleDocID=" + Pk_SalesDocId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ATS", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tobacco sales is forward back to auditor.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void DisableControl()
        {
            foreach (GridViewRow item in gvUpload.Rows)
            {
                ((LinkButton)item.FindControl("lnkRemove")).Visible = false;
            }
            flUploadImage.Visible = false;
            btnUpload.Visible = false;
            foreach (GridViewRow item in gvTobacco.Rows)
            {
                ((TextBox)item.FindControl("txtStockInhand")).Enabled = false;
                ((TextBox)item.FindControl("txtVolume")).Enabled = false;
                ((TextBox)item.FindControl("txtBalanceStock")).Enabled = false;
                ((TextBox)item.FindControl("txtValueSold")).Enabled = false;
            }
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "SELECT Status,InitiateBy,App1,App2,App3,App4,App5 FROM DEOSaleDocVoucher WHERE SaleDocID=" + Pk_SalesDocId + "";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["Status"].ToString() == "0" || dt.Rows[0]["Status"].ToString() == "4") // 0 initial status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App1"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            btnForwardToManagement.Visible = true;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = true;
                            txtApp2.Enabled = false;
                            btnSubmit.Visible = false;
                            DisableControl();
                        }
                        else
                        {
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = false;
                            btnSubmit.Visible = false;
                        }
                    }
                    else if (dt.Rows[0]["Status"].ToString() == "2") // 2 Forward To Management status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App2"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            btnSubmit.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = true;
                            btnForwardToManagement.Visible = false;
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
                            txtInit.Enabled = true;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = false;
                        }
                    }
                    else
                    {
                        btnApproved.Visible = false;
                        btnReturn.Visible = false;
                        btnSubmit.Visible = false;
                        btnForwardToManagement.Visible = false;
                        txtInit.Enabled = false;
                        txtApp1.Enabled = false;
                        txtApp2.Enabled = false;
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

                sql = "update DEOSaleDocVoucher set IsReturned=0,App1Comment='" + txtApp1.Text + "', Status=2 where  SaleDocID=" + Pk_SalesDocId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "ATS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tobacco is forward to management.');", true);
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
                    else if (txtApp1.Enabled == true)
                    {
                        Remark = txtApp1.Text;
                    }
                    else if (txtApp2.Enabled == true)
                    { Remark = txtApp2.Text; }
                    sql = "";
                    //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                    sql = "EXEC [dbo].[usp_InsertConversation]  " + Pk_SalesDocId + "," + Session["EId"].ToString() + ",'" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','ATS'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATS' AND TransactionID=" + Pk_SalesDocId;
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