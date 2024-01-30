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
                    GetCurrentStatusOfTransaction();
                    FillConversation();
                    BindEODfile();
                }
                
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
            sql = "EXEC [dbo].[usp_getSkipSaleListAudit] '" + Session["SId"].ToString() + "',"+ Convert.ToDecimal(Request.QueryString["VId"]) + "";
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
                txtDate.Text= dt.Rows[0]["TransactionDate"].ToString();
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
                    UpdateSalesStatus();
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
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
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
                btnApproved.Visible = false;
                btnReturn.Visible = false;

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
            txtDifference.Enabled = false;
            txtDiffInsettlement.Enabled = false;
            txtSkipSaleportal.Enabled = false;
            txtSkipSaleReco.Enabled = false;
            txtSkipSettlement.Enabled = false;
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "SELECT Status,InitiateBy,App1,App2 FROM tbl_SkipSale WHERE SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]) + "";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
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

                sql = "update tbl_SkipSale set IsReturned=0,Status=2 where  SkipId=" + Convert.ToDecimal(Request.QueryString["VId"]);
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "SKS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Skips sales is forward to management.');", true);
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
                    sql = "EXEC [dbo].[usp_InsertConversation]  " + Convert.ToDecimal(Request.QueryString["VId"]) + "," + Session["EId"].ToString() + ",'" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','SKS'";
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