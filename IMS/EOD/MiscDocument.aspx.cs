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
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            //if (Session["EODDt"] != null)
            //{
            //    string dt = Session["EODDt"].ToString();
            //    txtDate.Text = Session["EODDt"].ToString();
            //}
            //else if (Request.QueryString["Date"] != null)
            //{
            //    txtDate.Text = Request.QueryString["Date"].ToString();
            //}
            //else if (Session["DEODt"] != null)
            //{
            //    txtDate.Text = Session["DEODt"].ToString();
            //}
            //else
            //{
            //    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            //}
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
        protected void btnSaleAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                string _shift = "";
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlSale.SelectedValue == "Reconciliation")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Sales_Report" + Path.GetExtension(fileName);// DateTime.Now.ToString("dd-MMM-yyyy")
                                            _shift = "PDI Sales Report";
                                        }
                                        else if (ddlSale.SelectedValue == "PDI Merchandise Sales Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Merchandise_Sales_Report" + Path.GetExtension(fileName);
                                            _shift = "PDI Merchandise Sales Report";
                                        }
                                        else if (ddlSale.SelectedValue == "price Override Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Price_Override_Report" + Path.GetExtension(fileName);
                                            _shift = "Price Override Report";
                                        }
                                        else if (ddlSale.SelectedValue == "Pay In Pay Out")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Pay_In_Pay_Out" + Path.GetExtension(fileName);
                                            _shift = "Pay In Pay Out";
                                        }
                                        else if (ddlSale.SelectedValue == "CarWash")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_CarWash_" + Path.GetExtension(fileName);
                                            _shift = "CarWash";
                                        }
                                        else if (ddlSale.SelectedValue == "SummaryReport")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_SummaryReport_" + Path.GetExtension(fileName);
                                            _shift = "SummaryReport";
                                        }
                                    }
                                    else
                                    {
                                        //file = txtDate.Text.Trim() + "_EOD_Reconsolidation" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        if (ddlSale.SelectedValue == "Reconciliation")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.ToString() + "_EOD_Reconciliation" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                            _shift = "PDI Sales Report";
                                        }
                                        else if (ddlSale.SelectedValue == "PDI Merchandise Sales Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Merchandise_Sales_Report" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                            _shift = "PDI Merchandise Sales Report";
                                        }
                                        else if (ddlSale.SelectedValue == "price Override Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Price_Override_Report" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                            _shift = "Price Override Report";
                                        }
                                        else if (ddlSale.SelectedValue == "Pay In Pay Out")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Pay_In_Pay_Out" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                            _shift = "Pay In Pay Out";
                                        }
                                        else if (ddlSale.SelectedValue == "CarWash")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_CarWash_" + Path.GetExtension(fileName);
                                            _shift = "CarWash";
                                        }
                                        else if (ddlSale.SelectedValue == "SummaryReport")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_SummaryReport_" + Path.GetExtension(fileName);
                                            _shift = "SummaryReport";
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "SLHSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                //filePath = Path.Combine(Server.MapPath("/FileUpload/" + Session["SId"].ToString() + "".Trim()), file);
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('Sale','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + _shift + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlFSale.SelectedValue == "Fuel Sale")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale" + Path.GetExtension(fileName);
                                        //else if (ddlFSale.SelectedValue == "Tank Variance")
                                        //    file = txtDate.Text.Trim() + "_Tank_Variance" + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Delivery")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Delivery" + Path.GetExtension(fileName);
                                        if (ddlFSale.SelectedValue == "Wet Stock")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Wet_Stock" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        if (ddlFSale.SelectedValue == "Fuel Sale")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        //else if (ddlFSale.SelectedValue == "Tank Variance")
                                        //    file = txtDate.Text.Trim() + "_Tank_Variance" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Delivery")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Delivery" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        if (ddlFSale.SelectedValue == "Wet Stock")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Wet_Stock" + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                string fuelType = "Fuel";
                                if (ddlFSale.SelectedValue == "Wet Stock") { fuelType = "WetStock"; }
                                else if (ddlFSale.SelectedValue == "Delivery") { fuelType = "Delivery"; }
                                //else if (ddlFSale.SelectedValue == "Tank Variance") { fuelType = "Tank Variance"; }
                                else { fuelType = "Fuel"; }
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('" + fuelType + "','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnTAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Tobacco_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Tobacco_Sale" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "TSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Tobacco','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
                else
                {
                    //lblMsg.Text = "Please Browse the File...!";
                }
            }
        }
        protected void btnLottoAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1)[EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "LTSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],SurveyShift,DocDirect) VALUES('Lotto','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlLSale.SelectedValue + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnMilkAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Milk_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Milk_Sale" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MLKSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Milk','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnWWFAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_WWF_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_WWF_Sale" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "WWFSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('WWF','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnGCAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Gift_Card" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Gift_Card" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "GCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Gift Card','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnPCAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Phone_Card" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Phone_Card" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "PCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Phone Card','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;

            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlInvoiceType.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + Path.GetExtension(fileName); }
                                        else if (ddlInvoiceType.SelectedValue == "ReturnInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Return_Invoice" + Path.GetExtension(fileName); }
                                        else if (ddlInvoiceType.SelectedValue == "OtherInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Other_Invoice" + Path.GetExtension(fileName); }
                                    }
                                    else
                                    {
                                        if (ddlInvoiceType.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Purchases_Invoices" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "ReturnInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Return_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "OtherInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Other_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlInvoiceType.SelectedItem + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }

        protected void btnBDAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Bank_Drops" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Bank_Drops" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "BDSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Bank Drops','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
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
        protected void btnCreditInvAttach_Click(object sender, EventArgs e)
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlCreditInvoiceType.SelectedValue == "CreditInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + Path.GetExtension(fileName); }

                                    }
                                    else
                                    {
                                        if (ddlCreditInvoiceType.SelectedValue == "CreditInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlInvoiceType.SelectedItem + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnPhysiaclCounting_Click(object sender, EventArgs e)
        {
            FileUpload fu = fileupload;
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlShift.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift1")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Shift_1_" + Path.GetExtension(fileName); }
                                        else if (ddlShift.SelectedValue == "Shift2")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Shift_2_" + Path.GetExtension(fileName); }
                                        else if (ddlShift.SelectedValue == "Shift3")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Shift_3_" + Path.GetExtension(fileName); }
                                    }
                                    else
                                    {
                                        if (ddlShift.SelectedValue == "Shift1")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Shift_1_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift2")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Shift_2_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift3")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Shift_3_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('Physical','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlShift.SelectedItem + "',1)");
                                FillGrid();
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Query.ShowResult.DMLanguage("UPDATE tbl_EODFile SET DocDirect=2 WHERE DocDirect=1 and Siteid='" + Session["SId"].ToString() + "' AND initDate='" + txtDate.Text + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Document saved successfully');", true);
            return;
        }
    }
}