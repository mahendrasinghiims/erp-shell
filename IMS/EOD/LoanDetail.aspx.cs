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
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class LoanDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillConsultantDrop();
                fillModeDrop();
                FillClient();
                FillCLientlist();
            }
        }
        protected void gvClintList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            ddlConsultantName_SelectedIndexChanged(null, null);
            int row = Convert.ToInt32(e.CommandArgument);
            Label lblLoanId = (Label)gvClintList.Rows[row].FindControl("lblLoanId");
            Label lblMODID = (Label)gvClintList.Rows[row].FindControl("lblMODID");
            Label lblConsultantId = (Label)gvClintList.Rows[row].FindControl("lblConsultantId");
            Label lblClientID = (Label)gvClintList.Rows[row].FindControl("lblClientID");
            ddlClient.SelectedValue = lblClientID.Text;
            ddlConsultantName.SelectedValue = lblConsultantId.Text;
            ddlmode.SelectedValue = lblMODID.Text;
            txtAmount.Text= ((Label)gvClintList.Rows[row].FindControl("lblPaymentAmount")).Text;
            txtPaidTo.Text = ((Label)gvClintList.Rows[row].FindControl("lblPaidTo")).Text;
            txtDate.Text = ((Label)gvClintList.Rows[row].FindControl("lblTransactionDate")).Text;

        }

        private void FillCLientlist()
        {
            try
            {
                string sql = "EXEC usp_GetClientAmountList '" + ddlConsultantName.SelectedValue + "','" + ddlClient.SelectedValue + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvClintList.DataSource = dt;
                    gvClintList.DataBind();
                }
                else
                {
                    gvClintList.DataSource = null;
                    gvClintList.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void ddlClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillClient();
            FillCLientlist();
        }
        protected void ddlConsultantName_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillClientDrop(Convert.ToInt32(ddlConsultantName.SelectedValue));
            FillClient();
        }
        private void FillClient()
        {
            try
            {
                string sql = "EXEC usp_GetClientAmountDetails '" + ddlClient.SelectedValue + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    txtdiscount.Text = dt.Rows[0]["ClientDiscount"].ToString();
                    txtFinalTotal.Text = dt.Rows[0]["FinalCharges"].ToString();
                    txtloanamount.Text = dt.Rows[0]["Charges"].ToString();
                    txtTotalPaid.Text = dt.Rows[0]["PaymentAmount"].ToString();
                    txtTotalBalance.Text = dt.Rows[0]["FinalBalance"].ToString();
                }
                else
                {
                    txtdiscount.Text = "0";
                    txtFinalTotal.Text = "0";
                    txtloanamount.Text = "0";
                    txtTotalPaid.Text = "0";
                    txtTotalBalance.Text = "0";
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                uploadFile();
                string sql = "EXEC proc_LoanAccount 0,'" + ddlConsultantName.SelectedValue + "','" + txtloanamount.Text + "','" + txtFinalTotal.Text + "','" + txtRemark.Text + "','" + Session["EId"] + "','" + txtEntryDate.Text + "','" + Session["sid"].ToString() + "','" + ddlClient.SelectedValue + "','" + txtloanamount.Text + "','" + txtFinalTotal.Text + "','" + txtAmount.Text + "','" + txtPaidTo.Text + "','" + ddlmode.SelectedValue + "','" + txtpaymentRematk.Text + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                FillClient();
                FillCLientlist();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        static void SetDirectoryPermissions(string directoryPath)
        {
            DirectorySecurity directorySecurity = new DirectorySecurity();

            // Add a rule allowing full control for the current user
            string currentUser = Environment.UserName;
            FileSystemAccessRule rule = new FileSystemAccessRule(currentUser, FileSystemRights.FullControl, AccessControlType.Allow);
            directorySecurity.AddAccessRule(rule);

            // Apply the new security settings to the directory
            Directory.SetAccessControl(directoryPath, directorySecurity);
        }
        private void uploadFile()
        {

            string filePath = null;
            string file = "";
            string fileName = null;
            if (filedata.PostedFile != null)
            {
                if (filedata.PostedFile.FileName != "" && filedata.PostedFile.FileName != null)
                {
                    string filedir = Server.MapPath("/FileUpload/LoanDetail/" + Session["sid"] + "/");
                    if (!Directory.Exists(filedir))
                    {
                        Directory.CreateDirectory(filedir);
                        Console.WriteLine("Directory created successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Directory already exists.");
                    }
                    SetDirectoryPermissions(filedir);
                    string imgType = filedata.PostedFile.ContentType;
                    string imgName = filedata.PostedFile.FileName.ToString();
                    if (imgName != "" && filedata.PostedFile.FileName != null)
                    {
                        if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                        {
                            fileName = filedata.PostedFile.FileName.ToString().Substring(filedata.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                            filePath = Path.Combine((filedir), fileName);
                            if (File.Exists(filePath))
                                File.Delete(filePath);
                            filedata.PostedFile.SaveAs(filePath);

                        }
                    }
                }
            }

        }
        private void fillModeDrop()
        {
            string sql = " SELECT ID, MOP FROM M_LoanModeOfPayment  ";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                ddlmode.DataSource = dt;
                ddlmode.DataValueField = "ID";
                ddlmode.DataTextField = "MOP";
                ddlmode.DataBind();
                ddlmode.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
        private void fillConsultantDrop()
        {
            string sql = "SELECT ConsultantId,ConsultantName FROM tbl_Consultant";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                ddlConsultantName.DataSource = dt;
                ddlConsultantName.DataValueField = "ConsultantId";
                ddlConsultantName.DataTextField = "ConsultantName";
                ddlConsultantName.DataBind();
                ddlConsultantName.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
        private void fillClientDrop(int consultantId)
        {
            string sql = "EXEC [dbo].usp_GetClientList '" + consultantId + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                ddlClient.DataSource = dt;
                ddlClient.DataValueField = "ClientID";
                ddlClient.DataTextField = "ClientFirstName";
                ddlClient.DataBind();
                ddlClient.Items.Insert(0, new ListItem("ALL", "0"));
            }
        }
    }
}