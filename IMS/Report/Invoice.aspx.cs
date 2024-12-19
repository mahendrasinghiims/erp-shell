using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class Invoice : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["SId"] != null)
                {
                    ddlSite.SelectedValue = Session["SId"].ToString();
                    Query.FillDDNon(ddlVendor, "SELECT [VendorId],[VendorName] FROM [tbl_Vendor] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [VendorName]", "VendorName", "VendorId");
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                {
                    Query.FillDDNon(ddlVendor, "SELECT [VendorId],[VendorName] FROM [tbl_Vendor] ORDER BY [VendorName]", "VendorName", "VendorId");
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                if(Request.QueryString["EODDt"]!=null)
                {
                    txtDate.Text = Request.QueryString["EODDt"];
                    txtToDate.Text = Request.QueryString["EODDt"];
                    btnView_Click(null,null);
                }
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && txtDate.Text.Trim() != "" && txtToDate.Text.Trim() != "")
            {
                lblSite.Text = ddlSite.SelectedItem.Text + "(" + txtDate.Text + " to " + txtToDate.Text + ")";
                DataTable dt = new DataTable();
                string CS = ConfigurationManager.ConnectionStrings["SwiftIMS"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {
                    //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                    //cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    StringBuilder strBuilder = new StringBuilder();
                    if (ddlVendor.SelectedIndex > 0)
                    {
                        strBuilder.Append("SELECT ROW_NUMBER() OVER(ORDER BY InvoiceID ASC) AS Row,[InvoiceNo],FORMAT([InvoiceDate], 'dd-MMM-yyyy') AS [InvoiceDate],convert(varchar(15),[ReceiptDate],106) AS [ReceiptDate],[ReceiptNo],[dbo].[udf_VendorById]([VendorID]) AS [VendorID],[InvoiceAmount],[InvoiceGSTAmount],[InvoiceTotalAmount],[InvoiceID] FROM [tbl_Invoice] WHERE [InvoiceDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND [VendorID]='" + ddlVendor.SelectedValue + "' AND SiteId='" + ddlSite.SelectedValue + "' ORDER BY [InvoiceDate],[InvoiceNo]");
                    }
                    else
                    {
                        strBuilder.Append("SELECT ROW_NUMBER() OVER(ORDER BY InvoiceID ASC) AS Row,[InvoiceNo],FORMAT([InvoiceDate], 'dd-MMM-yyyy') AS [InvoiceDate],convert(varchar(15),[ReceiptDate],106) AS [ReceiptDate],[ReceiptNo],[dbo].[udf_VendorById]([VendorID]) AS [VendorID],[InvoiceAmount],[InvoiceGSTAmount],[InvoiceTotalAmount],[InvoiceID] FROM [tbl_Invoice] WHERE [InvoiceDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND SiteId='" + ddlSite.SelectedValue + "' ORDER BY [InvoiceDate],[InvoiceNo]");
                    }
                    //strBuilder.Append("SELECT convert(varchar(15),[SaleDocDate],106) AS [SaleDocDate],[Bank],[Particular],[ActualBankDropAmount],[BankDropID] FROM [tbl_EODBankDrop] WHERE [SaleDocDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "'");
                    string sqlQuery = strBuilder.ToString();
                    using (SqlCommand command = new SqlCommand(sqlQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(dt);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                            Label lblgvInvAmtF = (Label)GridView1.FooterRow.FindControl("lblgvInvAmtF");
                            Label lblgvGSTAmtF = (Label)GridView1.FooterRow.FindControl("lblgvGSTAmtF");
                            Label lblgvTotAmtF = (Label)GridView1.FooterRow.FindControl("lblgvTotAmtF");
                            double invAmt = 0.00, invGST = 0.00, invTot = 0.00;
                            foreach (GridViewRow rw in GridView1.Rows)
                            {
                                Label lblgvInvAmt = (Label)rw.FindControl("lblgvInvAmt");
                                Label lblgvGSTAmt = (Label)rw.FindControl("lblgvGSTAmt");
                                Label lblgvTotAmt = (Label)rw.FindControl("lblgvTotAmt");
                                lblgvInvAmt.Text = lblgvInvAmt.Text.Trim() != "" ? lblgvInvAmt.Text : "0.00";
                                lblgvGSTAmt.Text = lblgvGSTAmt.Text.Trim() != "" ? lblgvGSTAmt.Text : "0.00";
                                lblgvTotAmt.Text = lblgvTotAmt.Text.Trim() != "" ? lblgvTotAmt.Text : "0.00";
                                invAmt += Convert.ToDouble(lblgvInvAmt.Text);
                                invGST += Convert.ToDouble(lblgvGSTAmt.Text);
                                invTot += Convert.ToDouble(lblgvTotAmt.Text);
                            }
                            lblgvInvAmtF.Text = invAmt.ToString("0.00");
                            lblgvGSTAmtF.Text = invGST.ToString("0.00");
                            lblgvTotAmtF.Text = invTot.ToString("0.00");
                        }
                        else
                        {
                            GridView1.DataSource = GridView1.EmptyDataText;
                            GridView1.DataBind();
                        }
                    }
                }
            }
            else
            {
                GridView1.DataSource = GridView1.EmptyDataText;
                GridView1.DataBind();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "date")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                // Retrieve the control within the cell to get the text value
                LinkButton linkButton = GridView1.Rows[index-1].Cells[2].FindControl("lblgvInDate") as LinkButton;
                string date = linkButton.Text;

                // Similarly, if the VendorId is also a LinkButton, you need to retrieve its value
                int vid = Convert.ToInt32(GridView1.Rows[index-1].Cells[9].Text);
                //int vid = Convert.ToInt32(vendorLinkButton.Text); // Assuming the VendorId is represented as text in the LinkButton

                // Redirect with the retrieved values
                //Response.Redirect("../eod/invoice.aspx?EODDt=" + date + "&SId=" + ddlSite.SelectedValue + "&vid=" + vid+" target=_blank");

                string redirectUrl = "../eod/invoice.aspx?EODDt=" + date + "&SId=" + ddlSite.SelectedValue + "&vid=" + vid;
                string script = "window.open('" + redirectUrl + "', '_blank');";
                ClientScript.RegisterStartupScript(this.GetType(), "openInvoiceInNewTab", script, true);

                //Response.Redirect("../eod/invoice.aspx?EODDt=" + date + "&SId=" + ddlSite.SelectedValue + "&vid=" + vid + "&target=_blank");
            }
        }
    }
}