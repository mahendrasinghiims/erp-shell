using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class MiscDocument : System.Web.UI.Page
    {
        SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    Query.FillDDNon(ddlType, "SELECT ID,Name FROM [tbl_EODType] ORDER BY [order] asc", "Name", "ID");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    FillGrid();

                }
                else
                {
                    Response.Redirect("../Default.aspx");
                }
            }
        }
        private void FillGrid()
        {

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' and initBy='" + Session["EId"].ToString() + "' AND DocDirect IN(1,2)");
            if (srch != null && srch.Rows.Count > 0)
            {
                gvMisc.DataSource = srch;
                gvMisc.DataBind();
            }
            else
            {
                DataTable namesTable = new DataTable("Names");
                DataColumn SaleLink = new DataColumn();
                SaleLink.DataType = System.Type.GetType("System.String");
                SaleLink.ColumnName = "SaleLink";
                namesTable.Columns.Add(SaleLink);

                DataColumn EODFileID = new DataColumn();
                EODFileID.DataType = System.Type.GetType("System.String");
                EODFileID.ColumnName = "EODFileID";
                namesTable.Columns.Add(EODFileID);

                DataColumn PhysicalName = new DataColumn();
                PhysicalName.DataType = System.Type.GetType("System.String");
                PhysicalName.ColumnName = "PhysicalName";
                namesTable.Columns.Add(PhysicalName);

                DataRow row;
                row = namesTable.NewRow();
                row["SaleLink"] = "";
                row["PhysicalName"] = "";
                row["EODFileID"] = "0";
                namesTable.Rows.Add(row);

                gvMisc.DataSource = namesTable;
                gvMisc.DataBind();
            }
        }
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlType.SelectedValue == "1")
            {
                pnl1.Visible = true;
                pnl2.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "2")
            {
                pnl2.Visible = true;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "3")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = true;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "4")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = true;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "5")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = true;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "6")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = true;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "7")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = true;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "8")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = true;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "9")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = true;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "10")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = true;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "11")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = true;
                pnl12.Visible = false;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "12")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = true;
                pnl13.Visible = false;
            }
            else if (ddlType.SelectedValue == "13")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
                pnl11.Visible = false;
                pnl12.Visible = false;
                pnl13.Visible = true;
            }
        }
        protected async void btnSaleAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            var fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["Sid"].ToString(), Session["Eid"].ToString(), Session["VId"].ToString(), originalName, "Sale", txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Sale", this, ddlSale.SelectedValue);

                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text)) { /* alert */ return; }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlFSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Fuel", this, ddlFSale.SelectedValue);
            FillGrid();
        }
        protected async void btnTAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (!fu.HasFile) return;
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlFSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_Tobacco_Sale{Path.GetExtension(fu.PostedFile.FileName)}";
            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Tobacco", this, ddlFSale.SelectedValue);
            FillGrid();
        }
        protected async void btnLottoAttach_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtDate.Text)) { /* alert */ return; }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlLSale.SelectedValue.Replace(" ", "_");
            string no = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{no}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Lotto", this, ddlLSale.SelectedValue);
            FillGrid();
        }
        protected async void btnMilkAttach_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtDate.Text)) { /* alert */ return; }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;
            string no = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlLSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{no}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Milk", this, "_Milk_Sale");
            FillGrid();
        }
        protected async void btnWWFAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlLSale.SelectedValue.Replace(" ", "_");
            string no = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{no}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "WWF", this, "_WWF_Sale");
            FillGrid();
        }
        protected async void btnGCAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = "_Gift_Card";
            string no = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{no}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "WWF", this, "_Gift_Card");
            FillGrid();
        }
        protected async void btnPCAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = "_Phone_Card";
            string no = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{no}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Phone Card", this, baseName);
            FillGrid();
        }
        protected async void btnInvAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, ddlInvoiceType.SelectedValue, txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, ddlInvoiceType.SelectedValue, this, ddlInvoiceType.SelectedValue);
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }

        protected async void btnBDAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, "Bank Drops", txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Bank Drops", this, "Bank Drops");
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected void gvMisc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CMDSaleDelete")
            {

                HiddenField hiddenField = (HiddenField)gvMisc.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdneodid");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE EODFileId='" + hiddenField.Value + "' AND DocDirect=1";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    FillGrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('You can not delete saved document');", true);
                    return;
                }
            }
        }
        protected async void btnCreditInvAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, ddlCreditInvoiceType.SelectedValue, txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, ddlCreditInvoiceType.SelectedValue, this, ddlCreditInvoiceType.SelectedValue);
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnPhysiaclCounting_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, "Physical", txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Physical", this, ddlShift.SelectedValue);
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Query.ShowResult.DMLanguage("UPDATE tbl_EODFile SET DocDirect=2 WHERE DocDirect=1 and Siteid='" + Session["SId"].ToString() + "' AND initDate='" + txtDate.Text + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Document saved successfully');", true);
            return;
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            FillGrid();
        }
    }
}