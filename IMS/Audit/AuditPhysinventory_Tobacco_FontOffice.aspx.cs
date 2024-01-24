using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Data_Access;
using System.Web.UI;
using System.Collections.Generic;

namespace IMS.Audit
{
    public partial class AuditPhysinventory_Tobacco_FontOffice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static private int _CategoryId = 0;
        static decimal PhysicalInventoryID = 0M;
        private static string companyId=string.Empty;

        #region [Physical Inventory Voucher Primary Key]
        /// <summary>
        /// Physical Inventory Voucher Primary Key
        /// </summary>
        public decimal Pk_PhysicalInventoryDocId
        {
            get
            {
                decimal id = 0;
                decimal.TryParse(pk_PhysicalInventoryDocId.Value, out id);
                return id;
            }
            set
            {
                pk_PhysicalInventoryDocId.Value = value.ToString();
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
                        Request.QueryString["Siteid"].ToString();
                        BindTransferredItemsGrid();
                        gvbind();
                        BindMilkGrid(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Tobacco, 0, 0);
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
            string saleType = "Tobacco";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        
        private void gvbind()
        {

            txtDocNo.Text = new FrontOfficePhysicalInventoryProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Tobacco, StockPointEnum.FrontOffice);
        }

        private void BindMilkGrid(DateTime dt, int _CategoryId, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                _CategoryId = (int)ItemCategoryEnum.Tobacco;
                var voucherRecord = new FrontOfficePhysicalInventoryProvider().GetPhysicalInventoryForFrontEndVoucher(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Tobacco, Session["SId"].ToString());
                Pk_PhysicalInventoryDocId = voucherRecord.FrontOfficePhysicalInventoryId;

                gvFrontendTobaccoInventory.DataSource = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                        && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFrontendTobaccoInventory.DataBind();

                if (voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFVolume");
                    TextBox lblFTobaccoDifferenceQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoDifferenceQuantity");
                    TextBox lblFTobaccoLastDayInventory = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoLastDayInventory");
                    TextBox lblFTransferredQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTransferredQuantity");
                    TextBox lblFSoldQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFSoldQuantity");
                    foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        txtFVolume.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                        Label lblTobaccoDifferenceQuantity = (Label)rw.FindControl("lblTobaccoDifferenceQuantity");
                        lblFTobaccoDifferenceQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemDifferenceQuantityForDayBefore).ToString();
                    }
                    lblFTobaccoLastDayInventory.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantityForDayBefore).ToString();
                    lblFTransferredQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.TransferredQuantity).ToString();
                    lblFSoldQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.SoldQuantity).ToString();
                }
                if (voucherRecord.FrontOfficePhysicalInventoryVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.FrontOfficePhysicalInventoryDocNo;

                }
                else
                {
                    _flag = false;

                }
                gvbind();
                txtInit.Text = voucherRecord.InitiateComment;
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message;
                //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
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
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App2Comment='" + txtApp2.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ATF", Session["EID"].ToString()); //Forward to management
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
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=1,App1Comment='" + txtApp1.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  FrontOfficePhysicalInventoryID='" + PhysicalInventoryID + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=1,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  FrontOfficePhysicalInventoryID='" + PhysicalInventoryID + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATF", Session["EID"].ToString());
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

        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                
                sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=2 where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "ATF", Session["EID"].ToString()); //Forward to management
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

        private void BindTransferredItemsGrid()
        {
            var result = new FrontOfficePhysicalInventoryProvider().GetTransferredItemsDetail(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            gvStockTransferredItemDetails.DataSource = result;
            gvStockTransferredItemDetails.DataBind();
        }
        protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            for (int i = 0; i <= gvStockTransferredItemDetails.Rows.Count - 1; i++)
            {
                Label lblTransferredQty = (Label)gvStockTransferredItemDetails.Rows[i].FindControl("lblTransferredQty");
                Label lblPackSize = (Label)gvStockTransferredItemDetails.Rows[i].FindControl("lblPackSize");
                Label lblTotal = (Label)gvStockTransferredItemDetails.Rows[i].FindControl("lblTotal");
                decimal itemQty = 0M, total = 0M;
                decimal.TryParse(lblTransferredQty.Text, out itemQty);
                decimal.TryParse(lblTotal.Text, out total);
                if (itemQty > 0M)
                {
                    gvStockTransferredItemDetails.Rows[i].Cells[2].BackColor = Color.LawnGreen;
                    lblTransferredQty.ForeColor = Color.Black;
                }
                if (!string.IsNullOrWhiteSpace(lblPackSize.Text))
                {
                    gvStockTransferredItemDetails.Rows[i].Cells[3].BackColor = Color.LawnGreen;
                    lblTransferredQty.ForeColor = Color.Black;
                }
                if (total > 0M)
                {
                    gvStockTransferredItemDetails.Rows[i].Cells[4].BackColor = Color.LawnGreen;
                    lblTransferredQty.ForeColor = Color.Black;
                }
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FrontOfficePhysicalInventoryModel physicalInventoryModel = new FrontOfficePhysicalInventoryModel();
            physicalInventoryModel.FrontOfficePhysicalInventoryId = Pk_PhysicalInventoryDocId;
            physicalInventoryModel.InitiateBy = Session["EID"].ToString();
            physicalInventoryModel.InitiateComment = txtInit.Text.Trim();
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                DateTime physicalInventoryDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out physicalInventoryDocDate);
                physicalInventoryModel.FrontOfficePhysicalInventoryDocNo = txtDocNo.Text.Trim();
                physicalInventoryModel.PhysicalInventoryDocDate = physicalInventoryDocDate;
                physicalInventoryModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                physicalInventoryModel.SiteId = Session["SId"].ToString();
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='TobaccoFrontOffice' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
                {
                    int subCategoryId = 0;
                    HiddenField hdfItemSubCategoryId = (HiddenField)rw.FindControl("hdfItemSubCategoryId");//itemId
                    int.TryParse(hdfItemSubCategoryId.Value, out subCategoryId);
                    Label lblBalanceQuantity = (Label)rw.FindControl("lblBalanceQuantity");//balance quantity
                    Label lblTransferredQuantity = (Label)rw.FindControl("lblTransferredQuantity");//balance quantity
                    Label lblTobaccoDifferenceQuantity = (Label)rw.FindControl("lblTobaccoDifferenceQuantity");//difference quantity
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    decimal soldAmount = 0, soldQty = 0, diffenceQty = 0M, balanceQty = 0M;
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    //decimal.TryParse(lblDifferenceQuantity.Text, out diffenceQty);
                    decimal.TryParse(lblBalanceQuantity.Text, out balanceQty);
                    diffenceQty = soldQty - balanceQty;
                    if (soldQty > 0 && txtVolume.Enabled)
                    {
                        physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList.Add(new FrontOfficePhysicalInventoryDetailModel
                        {
                            ItemSubCategoryId = subCategoryId,
                            Quantity = soldQty,
                            DifferenceQuantity = diffenceQty,
                        });
                    }
                }

                /**************************** Saving To New Physical Inventory Table ****************************************/
                /*****************************************************************************************************/
                physicalInventoryModel.App1 = arr[0].ToString();
                physicalInventoryModel.App1Comment = txtApp1.Text;
                physicalInventoryModel.App2 = arr[1].ToString();
                physicalInventoryModel.App2Comment = txtApp2.Text;
                physicalInventoryModel.App3 = arr[2].ToString();
                physicalInventoryModel.StockPointId = (int)StockPointEnum.FrontOffice;
                physicalInventoryModel.TotalQuantity = physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList.Sum(cc => cc.Quantity);
                int screenMsgCode = new FrontOfficePhysicalInventoryProvider().SaveFrontOfficePhysicalInventoryVoucher(physicalInventoryModel, (int)ItemCategoryEnum.Tobacco);
                UpdateStatus();
                InsertConversation(1, "ATF", Session["EID"].ToString());
                tran.Commit(); contran.Close();
                lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
            }
            catch (Exception ex)
            {
                throw ex;
                //tran.Rollback();
                //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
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
                    sql = "EXEC [dbo].[usp_InsertConversation] " + PhysicalInventoryID + ",'" + Session["EId"].ToString() + "','" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','ATF'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATF' AND TransactionID=" + PhysicalInventoryID + " ORDER BY Datetime DESC";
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
                foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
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
                sql = "SELECT Status,InitiateBy,App1,App2,App3,App4,App5 FROM Tbl_FrontOfficePhysicalInventory WHERE FrontOfficePhysicalInventoryID=" + PhysicalInventoryID + "";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    if (dt.Rows[0]["Status"].ToString() == "0" || dt.Rows[0]["Status"].ToString() == "" || dt.Rows[0]["Status"].ToString() == "4") // 0 initial status.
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
                            btnReturnAuditor.Visible = true;
                            //btnUpdate.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = true;
                            btnForwardToManagement.Visible = false;
                            EnableDisable();
                            //btnAddCashToManagement.Visible = false;
                            //btnAddEmployee.Visible = false;
                            //txtCashPaidToManagement.Enabled = false;
                            //ddlToManagement.Enabled = false;
                            //txtGiftCerti.Enabled = false;
                            //txtCashLottoPayoutTill.Enabled = false;
                            //txtCashShort.Enabled = false;
                            //txtPayBy.Enabled = false;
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
                        EnableDisable();
                        //btnAddCashToManagement.Visible = false;
                        //btnAddEmployee.Visible = false;
                        //txtCashPaidToManagement.Enabled = false;
                        //ddlToManagement.Enabled = false;
                        //txtGiftCerti.Enabled = false;
                        //txtCashLottoPayoutTill.Enabled = false;
                        //txtCashShort.Enabled = false;
                        //txtPayBy.Enabled = false;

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
                
                sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,InitiateComment='" + txtInit.Text + "', Status=4 where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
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
            { // management return to auditor
               
                if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=4 where  FrontOfficePhysicalInventoryID='" + PhysicalInventoryID + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(3, "ATF", Session["EID"].ToString());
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