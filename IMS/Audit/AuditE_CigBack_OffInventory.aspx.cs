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
using System.Web.UI.WebControls;
using Data_Access;
using System.Web.UI;

namespace IMS.Audit
{
    public partial class AuditE_CigBack_OffInventory : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static private int _CategoryId = 0;
        static decimal PhysicalInventoryID = 0M;
        private static string companyId, siteId, _EmployeeId = string.Empty;
        #region [Physical Inventory Voucher Primary Key]
        /// <summary>
        /// Physical Inventory Voucher Primary Key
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["vid"] != null)
                    {
                        txtDate.Text = Request.QueryString["Date"];
                        PhysicalInventoryID = Convert.ToDecimal(Request.QueryString["vid"]);
                        siteId = Request.QueryString["Siteid"].ToString();
                        BindSubCategory();
                        gvbind();
                        BindMilkGrid(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.ECigarette, 0, 0);
                        GetCurrentStatusOfTransaction();
                        FillConversation();
                        BindEODfile();
                    }
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        public void BindEODfile()
        {
            sql = "EXEC usp_GetInvoiceFile '" + txtDate.Text + "',7,'"+Session["SId"].ToString()+"'"; 
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                dlImg.DataSource = dt;
                dlImg.DataBind();
            }
        }
        private void gvbind()
        {

            txtDocNo.Text = new PhysicalInventoryProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.ECigarette, StockPointEnum.Store);
        }

        private void BindMilkGrid(DateTime dt, int _CategoryId, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new PhysicalInventoryProvider().GetPhysicalInventoryVoucher(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.ECigarette, Session["SId"].ToString());

                Pk_SalesDocId = voucherRecord.PhysicalInventoryId;
                gvFuel.DataSource = voucherRecord.PhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFuel.DataBind();

                if (voucherRecord.PhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                    TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                    foreach (GridViewRow rw in gvFuel.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFVolume.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                    }
                }
                if (voucherRecord.PhysicalInventoryVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.PhysicalInventoryDocNo;

                }
                else
                {
                    _flag = false;

                }
                txtApp1.Text = voucherRecord.App1Comment;
                txtApp2.Text = voucherRecord.App2Comment;
                txtInit.Text = voucherRecord.InitiateComment;
                gvbind();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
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
        private void BindSubCategory()
        {
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.ECigarette).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCat);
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
                    sql = "update tbl_PhysicalInventory set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  PhysicalInventoryID=" + PhysicalInventoryID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_PhysicalInventory set IsReturn=0,App2Comment='" + txtApp2.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  PhysicalInventoryID=" + PhysicalInventoryID;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "AECB", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is approved.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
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
                sql = "update tbl_PhysicalInventory set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=2 where  PhysicalInventoryID=" + PhysicalInventoryID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "AECB", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is forward to management.');", true);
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
                    sql = "update tbl_PhysicalInventory set IsReturn=1,App1Comment='" + txtApp1.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  PhysicalInventoryID='" + PhysicalInventoryID + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_PhysicalInventory set IsReturn=1,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  PhysicalInventoryID='" + PhysicalInventoryID + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "AECB", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
            physicalInventoryModel.PhysicalInventoryId = Pk_SalesDocId;

            physicalInventoryModel.InitiateBy = _EmployeeId;
            physicalInventoryModel.InitiateComment = txtInit.Text.Trim();

            string NetSale = "", Redn = "", Refunds = "", PackSize = "";
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());

                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='E_CigBack_OffInventory' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                //string txtFValueSold = ((TextBox)gvFuel.FooterRow.FindControl("lblFValueSold")).Text;
                decimal totalValue = 0;
                //decimal.TryParse(txtFValueSold, out totalValue);
                DateTime physicalInventoryDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out physicalInventoryDocDate);
                physicalInventoryModel.PhysicalInventoryDocNo = txtDocNo.Text.Trim();
                physicalInventoryModel.PhysicalInventoryDocDate = physicalInventoryDocDate;
                physicalInventoryModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                physicalInventoryModel.SiteId = siteId;

                foreach (GridViewRow rw in gvFuel.Rows)
                {
                    decimal pk_ItemId = 0;
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                    Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                    Label lblBalanceQuantity = (Label)rw.FindControl("lblBalanceQuantity");//balance quantity
                    Label lblTransferredQuantity = (Label)rw.FindControl("lblTransferredQuantity");//balance quantity
                    Label lblDifferenceQuantity = (Label)rw.FindControl("lblDifferenceQuantity");//difference quantity
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    NetSale = "0";
                    decimal soldAmount = 0, soldQty = 0, diffenceQty = 0M, balanceQty = 0M;
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    //decimal.TryParse(lblDifferenceQuantity.Text, out diffenceQty);
                    decimal.TryParse(lblBalanceQuantity.Text, out balanceQty);
                    diffenceQty = soldQty - balanceQty;
                    string uomId = (rw.FindControl("lblUOMId") as Label).Text; ;
                    string itemCompoundQty = (rw.FindControl("lblCompoundValue") as Label).Text;
                    decimal.TryParse(itemCompoundQty, out decimal itemCompoundQuantity);
                    if (soldQty > 0 && txtVolume.Enabled)
                    {
                        if (itemCompoundQuantity > 0M)
                        {
                            physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Add(new PhysicalInventoryDetailModel
                            {
                                Pk_ItemId = pk_ItemId,
                                Quantity = soldQty * itemCompoundQuantity,
                                DifferenceQuantity = diffenceQty * itemCompoundQuantity,
                            });
                        }
                        else
                        {
                            physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Add(new PhysicalInventoryDetailModel
                            {
                                Pk_ItemId = pk_ItemId,
                                Quantity = soldQty,
                                DifferenceQuantity = diffenceQty,
                            });
                        }
                    }
                }

                /**************************** Saving To New Physical Inventory Table ****************************************/
                /*****************************************************************************************************/
                physicalInventoryModel.StockPointId = (int)StockPointEnum.Store;

                physicalInventoryModel.InitiateBy = Session["EId"].ToString();
                if (!string.IsNullOrEmpty(txtInit.Text))
                    physicalInventoryModel.InitiateComment = txtInit.Text.Trim();
                physicalInventoryModel.App1 = arr[0].ToString();
                if (!string.IsNullOrEmpty(txtApp1.Text))
                    physicalInventoryModel.App1Comment = txtApp1.Text.Trim();
                physicalInventoryModel.App2 = arr[1].ToString();
                if (!string.IsNullOrEmpty(txtApp2.Text))
                    physicalInventoryModel.App2Comment = txtApp2.Text.Trim();              


                physicalInventoryModel.TotalQuantity = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Sum(cc => cc.Quantity);
                int screenMsgCode = new PhysicalInventoryProvider().SavePhysicalInventoryVoucher(physicalInventoryModel, (int)ItemCategoryEnum.ECigarette);
                BindMilkGrid(physicalInventoryDocDate, Convert.ToInt32((int)ItemCategoryEnum.ECigarette));
                tran.Commit(); contran.Close();
                lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                UpdateStatus();
                InsertConversation(0, "AECB", Session["EID"].ToString());
                lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
            }
            catch (Exception ex)
            {
                throw ex;
                //tran.Rollback();
                //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }

        }
        protected void ddlSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            // BindMilkGrid(dt, subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
            BindSubSubCategory();
            BindMilkGrid(dt, (int)ItemCategoryEnum.ECigarette, subCategoryId, 0);
        }
        protected void ddlSubSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subSubCategoryId = 0;
            int.TryParse(ddlSubSubCat.SelectedValue, out subSubCategoryId);
            BindMilkGrid(dt, (int)ItemCategoryEnum.ECigarette, 0, subSubCategoryId);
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
                    sql = "EXEC [dbo].[usp_InsertConversation] " + PhysicalInventoryID + ",'" + Session["EId"].ToString() + "','" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','AECB'";
                    bool val = Query.ShowResult.DMLanguage(sql);

                }


            }
            catch (Exception ex)
            {

                throw ex ;
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AECB' AND TransactionID=" + PhysicalInventoryID+ " ORDER BY Datetime DESC";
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
        private void EnableDisable()
        {
            try
            {
                foreach (GridViewRow  rw in gvFuel.Rows)
                {
                    ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "SELECT Status,InitiateBy,App1,App2,App3,App4,App5 FROM tbl_PhysicalInventory WHERE PhysicalInventoryID=" + PhysicalInventoryID + "";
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
                            //btnUpdate.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = true;
                            txtApp2.Enabled = false;
                            EnableDisable();
                            //btnAddCashToManagement.Visible = false;
                            //btnAddEmployee.Visible = false;
                            //ddlThirdPartyEmp.Enabled = false;
                            //txtPaidtoEmployee.Enabled = false;

                            //txtCashPaidToManagement.Enabled = false;
                            //ddlToManagement.Enabled = false;
                            //txtGiftCerti.Enabled = false;
                            //txtCashLottoPayoutTill.Enabled = false;
                            //txtCashShort.Enabled = false;
                            // txtPayBy.Enabled = false;

                        }
                    }
                    else if (dt.Rows[0]["Status"].ToString() == "2") // 2 Forward To Management status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App2"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            //btnUpdate.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = true;
                            btnForwardToManagement.Visible = false;
                            btnReturnAuditor.Visible = true;
                            //btnAddCashToManagement.Visible = false;
                            //btnAddEmployee.Visible = false;
                            //txtCashPaidToManagement.Enabled = false;
                            //ddlToManagement.Enabled = false;
                            //txtGiftCerti.Enabled = false;
                            //txtCashLottoPayoutTill.Enabled = false;
                            //txtCashShort.Enabled = false;
                            //txtPayBy.Enabled = false;
                            EnableDisable();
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
                            //btnAddCashToManagement.Visible = true;
                            //btnAddEmployee.Visible = true;
                            //txtCashPaidToManagement.Enabled = true;
                            //ddlToManagement.Enabled = true;
                            //txtGiftCerti.Enabled = true;
                            //txtCashLottoPayoutTill.Enabled = true;
                            //txtCashShort.Enabled = true;
                            //txtPayBy.Enabled = true;
                            //EnableDisable();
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
                        //btnAddCashToManagement.Visible = false;
                        //btnAddEmployee.Visible = false;
                        //txtCashPaidToManagement.Enabled = false;
                        //ddlToManagement.Enabled = false;
                        //txtGiftCerti.Enabled = false;
                        //txtCashLottoPayoutTill.Enabled = false;
                        //txtCashShort.Enabled = false;
                        //txtPayBy.Enabled = false;
                        EnableDisable();

                    }

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void UpdateStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                
                sql = "update tbl_PhysicalInventory set IsReturn=0,InitiateComment='" + txtInit.Text + "', Status=4 where  PhysicalInventoryID=" + PhysicalInventoryID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is forward back to auditor.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
            }
        }

        protected void btnReturnAuditor_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            { 
                if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_PhysicalInventory set IsReturn=0,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=4 where  PhysicalInventoryID='" + PhysicalInventoryID + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(3, "AECB", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch
            {

                tran.Rollback();
                contran.Close();
            }
        }
    }
}