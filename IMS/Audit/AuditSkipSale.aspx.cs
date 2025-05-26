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

namespace IMS.Audit
{
    public partial class AuditSkipSale : System.Web.UI.Page
    {
        private String sql;
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    if (Request.QueryString["Date"] != null)
                    {
                        txtEntryDate.Text = Convert.ToDateTime(Request.QueryString["Date"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        txtEntryDate.Text = System.DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    Convert.ToDecimal(Request.QueryString["VId"]);
                    FillSkipSaleList();
                    fillForwardTo();
                    FillConversation();
                    BindEODfile();
                }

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
        public void BindEODfile()
        {
            string SurveyShift = "EOD Reconciliation";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksBySurveyShift(SurveyShift, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());


            string saleType = "Bulloach";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            string SkipSale = "SkipSale";
            List<EODFileModel> result3 = new SalesDocProvider().GetEodFileLinksByDate(SkipSale, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result1.Concat(result2).Concat(result3).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        private void FillSkipSaleList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_getSkipSaleListAudit] '" + Session["SId"].ToString() + "'," + Convert.ToDecimal(Request.QueryString["VId"]) + "";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                //grdSkipSalelist.DataSource = dt;
                //grdSkipSalelist.DataBind();
                txtSkipSaleReco.Text = dt.Rows[0]["SkipSalefromReconcillation"].ToString();
                txtSkipSaleportal.Text = dt.Rows[0]["SkipSaleFromPortal"].ToString();
                txtDifference.Text = dt.Rows[0]["SkipSaleDiff"].ToString();
                txtSkipSettlement.Text = dt.Rows[0]["SkipSettlement"].ToString();
                txtDiffInsettlement.Text = dt.Rows[0]["DiffSettlement"].ToString();
                txtDate.Text = dt.Rows[0]["TransactionDate"].ToString();
                GetCurrentStatusOfTransaction(Convert.ToBoolean(dt.Rows[0]["IsApproved"]));
            }
        }

        protected void grdSkipSalelist_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdSkipSalelist.PageIndex = e.NewPageIndex;
            FillSkipSaleList();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSkipSaleReco.Text != "" || txtSkipSaleportal.Text != "" || txtSkipSettlement.Text != "")
                {

                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertSkipSale] '" + Session["SId"].ToString() + "'," + txtSkipSaleReco.Text + "," + txtSkipSaleportal.Text + "," + txtDifference.Text + "," + txtSkipSettlement.Text + ",'" + txtDiffInsettlement.Text + "','" + txtDate.Text + "','" + Session["EId"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    FillSkipSaleList();                    
                    clear();

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);

                }
                else
                { ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please enter all details !');", true); }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void txtSkipSaleReco_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtSkipSaleportal.Text) - Convert.ToDecimal(txtSkipSaleReco.Text)).ToString();
        }

        protected void txtSkipSaleportal_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtSkipSaleportal.Text) - Convert.ToDecimal(txtSkipSaleReco.Text)).ToString();
        }
        protected void txtSkipSettlement_TextChanged(object sender, EventArgs e)
        {
            txtDiffInsettlement.Text = ((Convert.ToDouble(txtSkipSaleportal.Text)) * .25 - Convert.ToDouble(txtSkipSettlement.Text)).ToString();
        }
        private void clear()
        {
            txtSkipSaleportal.Text = "0";
            txtSkipSaleReco.Text = "0";
            txtDifference.Text = "0";
            txtSkipSettlement.Text = "0";
            txtDiffInsettlement.Text = "0";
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
                    sql = "update tbl_SkipSale set IsReturned=0, Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_SkipSale set IsReturned=0, Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "SKS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Skips sales is approved.');", true);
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
                    sql = "update tbl_SkipSale set IsReturned=1,Status=1 where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_SkipSale set IsReturned=1,Status=1 where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "SKS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Skip sales is returned back to initiator.');", true);
                disable();
            }
            catch
            {

                tran.Rollback();
                contran.Close();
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

                sql = "update tbl_SkipSale set IsReturned=0, Status=4 where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "SKS", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Skip sales is forward back to auditor.');", true);
                disable();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();

            }
        }
        private void DisableControl()
        {
            txtDifference.Enabled = false;
            txtDiffInsettlement.Enabled = false;
            txtSkipSaleportal.Enabled = false;
            txtSkipSaleReco.Enabled = false;
            txtSkipSettlement.Enabled = false;
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Request.QueryString["vid"] + ",'ASS'";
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

                    sql = "update tbl_SkipSale set IsReturned=0,Status=2 where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "SKS", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Skips sales is forward to management.');", true);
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
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Request.QueryString["vid"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ASS'";
                bool val = Query.ShowResult.DMLanguage(sql);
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='SKS' AND TransactionID=" + Convert.ToDecimal(Request.QueryString["VId"]);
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