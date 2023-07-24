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
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace IMS.Audit
{
    public partial class AuditWetStockEntry : System.Web.UI.Page
    {
        String sql;
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static decimal WetStockId = 0M; IDataReader DataReader = null;//IDataReader
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                BindWetStock();
                WetStockId = Convert.ToDecimal(Request.QueryString["vid"]);
                fillGrid();
                FillConversation();
                GetCurrentStatusOfTransaction();
            }
        }
        protected void gvWetStock_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "TSSaleDelete")
            {
                int WetStockId = Convert.ToInt32(e.CommandArgument);
                string sql = "";
                sql = "Update tbl_WetStock SET Active=0 WHERE WetStockId=" + WetStockId;
                bool row = Query.ShowResult.DMLanguage(sql);
                if (row == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    //BindEmployeeDoc(txtSiteCodeByVendor.Text);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Found !');", true);
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='WetStockEntry' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                TextBox txtEntryDate = (TextBox)gvWetStock.FooterRow.FindControl("txtEntryDate");
                TextBox txtDiesel = (TextBox)gvWetStock.FooterRow.FindControl("txtDiesel");
                TextBox txtRegularGasoline = (TextBox)gvWetStock.FooterRow.FindControl("txtRegularGasoline");
                TextBox txtVPowerDiesel = (TextBox)gvWetStock.FooterRow.FindControl("txtVPowerDiesel");
                TextBox txtVPowerGasoline = (TextBox)gvWetStock.FooterRow.FindControl("txtVPowerGasoline");
                TextBox txtMidGradeGasoline = (TextBox)gvWetStock.FooterRow.FindControl("txtMidGradeGasoline");
                TextBox txtAccumulation = (TextBox)gvWetStock.FooterRow.FindControl("txtAccumulation");
                TextBox txtConsecutive = (TextBox)gvWetStock.FooterRow.FindControl("txtConsecutive");
                TextBox txtRemark = (TextBox)gvWetStock.FooterRow.FindControl("txtRemark");
                string LossGain = "N";
                //if (Convert.ToDecimal(txtDiesel.Text) >= 500 || Convert.ToDecimal(txtRegularGasoline.Text) >= 500 || Convert.ToDecimal(txtVPowerDiesel.Text) >= 500 || Convert.ToDecimal(txtVPowerGasoline.Text) >= 500 || Convert.ToDecimal(txtMidGradeGasoline.Text) >= 500)
                if (Convert.ToDecimal(txtDiesel.Text) >= 200 || Convert.ToDecimal(txtRegularGasoline.Text) >= 200 || Convert.ToDecimal(txtVPowerDiesel.Text) >= 200 || Convert.ToDecimal(txtVPowerGasoline.Text) >= 200 || Convert.ToDecimal(txtMidGradeGasoline.Text) >= 200)
                {
                    LossGain = "Y";
                }
                Query.ShowResult.DMLanguage("INSERT INTO [tbl_WetStock](EntryDate,Diesel,RegularGasoline,VPowerDiesel,VPowerGasoline,MidGradeGasoline,CreatedDate,Active,LossGain,Consecutive,Accumulation,Remark,SiteCode,CreatedBy,App1,App2,Status) VALUES('" + txtEntryDate.Text + "','" + txtDiesel.Text + "','" + txtRegularGasoline.Text + "','" + txtVPowerDiesel.Text + "','" + txtVPowerGasoline.Text + "','" + txtMidGradeGasoline.Text + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "','1','" + LossGain + "','" + txtConsecutive.Text + "','" + txtAccumulation.Text + "','" + txtRemark.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + arr[0].ToString() + "','" + arr[1].ToString() + "',0)");
                UpdateStatus();
                fillGrid();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void fillGrid()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetWetStockList 1,'"+Session["SId"].ToString()+"'");
            if (srch != null)
            {
                gvWetStock.DataSource = srch;
                gvWetStock.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }
            foreach (GridViewRow item in gvWetStock.Rows)
            {
                if ((item.Cells[7].Text) == "Y")
                {
                    item.Cells[7].ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        private void BindWetStock()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetWetStockList 1,'"+Session["SId"].ToString()+"'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {

                    gvWetStock.DataSource = srch;
                    gvWetStock.DataBind();
                    foreach (GridViewRow item in gvWetStock.Rows)
                    {
                        if ((item.Cells[7].Text) == "Y")
                        {
                            item.Cells[7].ForeColor = System.Drawing.Color.Red;

                        }
                    }
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("EntryDate");
                    dt.Columns.Add("Diesel");
                    dt.Columns.Add("RegularGasoline");
                    dt.Columns.Add("VPowerDiesel");
                    dt.Columns.Add("VPowerGasoline");
                    dt.Columns.Add("MidGradeGasoline");
                    dt.Columns.Add("LossGain");
                    dt.Columns.Add("Consecutive");
                    dt.Columns.Add("Accumulation");
                    dt.Rows.Add("", "", "", "", "", "", "", "", "");
                    gvWetStock.DataSource = dt;
                    gvWetStock.DataBind();
                }
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("EntryDate");
                dt.Columns.Add("Diesel");
                dt.Columns.Add("RegularGasoline");
                dt.Columns.Add("VPowerDiesel");
                dt.Columns.Add("VPowerGasoline");
                dt.Columns.Add("MidGradeGasoline");
                dt.Columns.Add("LossGain");
                dt.Columns.Add("Consecutive");
                dt.Columns.Add("Accumulation");
                dt.Rows.Add("", "", "", "", "", "", "", "", "");
                gvWetStock.DataSource = dt;
                gvWetStock.DataBind();
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            try
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_WetStock set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  WetStockId=" + WetStockId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_WetStock set IsReturn=0,App2Comment='" + txtApp2.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  WetStockId=" + WetStockId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "AWSE", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Wet Stock Entry is approved.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {

            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_WetStock set IsReturn=1,App1Comment='" + txtApp1.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  WetStockId='" + WetStockId + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_WetStock set IsReturn=1,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  WetStockId='" + WetStockId + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "AWSE", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Wet Stock Entry is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch
            { }


        }

        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {

            try
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                sql = "update tbl_WetStock set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=2 where  WetStockId=" + WetStockId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "AWSE", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Wet Stock Entry is forward to management.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {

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
                    sql = "EXEC [dbo].[usp_InsertConversation] " + WetStockId + ",'" + Session["EId"].ToString() + "','" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','AWSE'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AWSE' AND TransactionID=" + WetStockId;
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
                foreach (GridViewRow rw in gvWetStock.Rows)
                {
                    ((Button)rw.FindControl("btnTDel")).Enabled = false;
                    //((Button)rw.FindControl("btnAdd")).Enabled = false;
                }
                (gvWetStock.FooterRow.FindControl("btnAdd") as Button).Enabled = false;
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
                sql = "SELECT Status,CreatedBy,App1,App2 FROM tbl_WetStock WHERE WetStockId=" + WetStockId + "";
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
                            btnResubmit.Visible = false;
                            //btnReturnAuditor.Visible = true;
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
                        if (Session["EId"].ToString() == dt.Rows[0]["CreatedBy"].ToString())
                        {
                            btnReturn.Visible = false;
                            btnApproved.Visible = false;
                            btnResubmit.Visible = true;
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
                        else
                        {
                            btnApproved.Visible = false;
                            btnReturn.Visible = false;
                            btnResubmit.Visible = false;
                            btnForwardToManagement.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = false;
                            EnableDisable();
                        }
                    }
                    else
                    {
                        btnApproved.Visible = false;
                        btnReturn.Visible = false;
                        btnResubmit.Visible = false;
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
            try
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                sql = "update tbl_WetStock set IsReturn=0, Status=4 where  WetStockId=" + WetStockId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Wet Stock Entry is forward back to auditor.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnResubmit.Visible = false;
            }
            catch (Exception ex)
            {

            }
        }
        protected void btnReturnAuditor_Click(object sender, EventArgs e)
        {
            try
            { // management return to auditor
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_WetStock set IsReturn=0,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=4 where  WetStockId='" + WetStockId + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(3, "AWSE", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Wet Stock Entry is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnResubmit.Visible = false;
            }
            catch
            {

            }
        }
        protected void btnResubmit_Click(object sender, EventArgs e)
        {
            UpdateStatus();
            InsertConversation(1, "AWSE", Session["EID"].ToString()); //Forward to Audit
        }
    }
}