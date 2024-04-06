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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.IO;

namespace IMS.EOD
{
    public partial class ElectronicSettlement : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        private static Random random = new Random();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["DEODt"] != null)
                {
                    txtEntryDate.Text = Convert.ToDateTime(Session["DEODt"]).ToString("dd-MMM-yyyy");
                    FillFueldata();
                    FillTenderdata();
                    BindEODfile();
                    FillElectronicdata();
                    RandomString();
                }
                else
                {
                    Response.Redirect("Dashboard.aspx");
                }
            }
        }
        private void ClearData()
        {
            txtfuelsalep.Text = "0";
            txtfuelsalel.Text = "0";
            txtDebit.Text = "0";
            txtCredit.Text = "0";
            txtTotaldb.Text = "0";
            txtsaleamt.Text = "0";
            txtfees.Text = "0";
            txttotalLoyalty.Text = "0";
            txtTotalSettlement.Text = "0";
            txtDifference.Text = "0";
            txtdisInvoice.Text = "0";
            txtOtherCredit.Text = "0";
            txtOtherCharges.Text = "0";
            txtCardReimb.Text = "0";
            txtdiff.Text = "0";
            //txtEntryDate.Text = "0";
            hdnId.Value = "0";
            txttotalCollection.Text = "0";
            
        }
        private void FillFueldata()
        {
            sql = "EXEC [dbo].[usp_GetFuelSaleData] '" + Session["SId"].ToString() + "',1,'" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MMM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtfuelsalep.Text = dt.Rows[0]["TotalAmt"].ToString();
                txtfuelsalel.Text = dt.Rows[0]["TotalQty"].ToString();
            }
            else
            {
                txtfuelsalep.Text = "0";
                txtfuelsalel.Text = "0";
            }
        }
        private void FillTenderdata()
        {
            sql = "EXEC [dbo].[usp_GetTenderDetailsByDate]'" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MMM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtDebit.Text = dt.Rows[0]["Debit"].ToString();
                txtCredit.Text = dt.Rows[0]["Credit"].ToString();
                txtTotaldb.Text = (Convert.ToDecimal(txtDebit.Text) + Convert.ToDecimal(txtCredit.Text)).ToString();
            }
            else
            {
                txtDebit.Text = "0";
                txtCredit.Text = "0";
                txtTotaldb.Text = "0";
            }
        }
        private void FillElectronicdata()
        {
            sql = "EXEC usp_GetElectronicSettlementList '" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gdvElectronicSettlement.DataSource = dt;
                gdvElectronicSettlement.DataBind();
            }
        }
        private void FillElectronicSettementdata(string ID)
        {
            sql = "EXEC usp_GetElectronicSettlementDetail '" + ID + "','" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtfuelsalep.Text = dt.Rows[0]["FuelSaleAmount"].ToString();
                txtfuelsalel.Text = dt.Rows[0]["FuelSaleQuantity"].ToString();
                txtDebit.Text = dt.Rows[0]["Debit"].ToString();
                txtCredit.Text = dt.Rows[0]["Credit"].ToString();
                txtTotaldb.Text = dt.Rows[0]["TotalDebitCredit"].ToString();
                txtsaleamt.Text= dt.Rows[0]["SaleAmount"].ToString();
                txtfees.Text= dt.Rows[0]["Fees"].ToString();
                txttotalLoyalty.Text = dt.Rows[0]["TotalLoyalty"].ToString();
                txtTotalSettlement.Text = dt.Rows[0]["TotalSettlement"].ToString();
                txtDifference.Text = dt.Rows[0]["CardDifference"].ToString();
                txtdisInvoice.Text = dt.Rows[0]["GasolineInvoice"].ToString();
                txtOtherCredit.Text = dt.Rows[0]["OtherCredit"].ToString();
                txtOtherCharges.Text = dt.Rows[0]["OtherCharge"].ToString();
                txtCardReimb.Text = dt.Rows[0]["CardReimb"].ToString();
                txtdiff.Text = dt.Rows[0]["SettDifference"].ToString();
                txtEntryDate.Text = dt.Rows[0]["TransactionDate"].ToString();
                hdnId.Value = dt.Rows[0]["ID"].ToString();
                txttotalCollection.Text= dt.Rows[0]["TotalCollection"].ToString();
                txtDoc.Text = dt.Rows[0]["DocNo"].ToString();
                fillDoc();
            }
        }
        protected void txtEntryDate_TextChanged(object sender, EventArgs e)
        {
            ClearData();
            FillFueldata();
            FillTenderdata();
            BindEODfile();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                //RandomString();
                sql = "EXEC [dbo].[usp_insertUpdateElectronicSettlement] '" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MMM-dd") + "','" + txtfuelsalep.Text + "','" + txtfuelsalel.Text + "','" + txtDebit.Text + "','" + txtCredit.Text + "','" + txtTotaldb.Text + "','" + txtsaleamt.Text + "','" + txtfees.Text + "','" + txttotalLoyalty.Text + "','" + txtTotalSettlement.Text + "','" + txtDifference.Text + "','" + txtdisInvoice.Text + "','" + txtOtherCredit.Text + "','" + txtOtherCharges.Text + "','" + txtCardReimb.Text + "','" + txttotalCollection.Text + "','" + txtdiff.Text + "','" + Session["EId"].ToString() + "',"+ hdnId.Value+ ",'"+txtDoc.Text+"'";
                Query.ShowResult.FetchDataTable(sql);
                FillElectronicdata();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void txtsaleamt_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtsaleamt.Text) - (Convert.ToDecimal(txtTotaldb.Text) + Convert.ToDecimal(txtfees.Text))).ToString();
        }

        protected void txtfees_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtsaleamt.Text) - (Convert.ToDecimal(txtTotaldb.Text) + Convert.ToDecimal(txtfees.Text))).ToString();
        }
        private void fillDiff()
        {
            txtdiff.Text = (Convert.ToDecimal(txttotalCollection.Text) - ((Convert.ToDecimal(txtdisInvoice.Text) + Convert.ToDecimal(txtOtherCharges.Text)) - (Convert.ToDecimal(txtOtherCredit.Text) + Convert.ToDecimal(txtCardReimb.Text)))).ToString();
        }

        protected void txtdisInvoice_TextChanged(object sender, EventArgs e)
        {
            fillDiff();
        }

        protected void txtOtherCredit_TextChanged(object sender, EventArgs e)
        {
            fillDiff();
        }

        protected void txtOtherCharges_TextChanged(object sender, EventArgs e)
        {
            fillDiff();
        }

        protected void txtCardReimb_TextChanged(object sender, EventArgs e)
        {
            fillDiff();
        }

        protected void txttotalCollection_TextChanged(object sender, EventArgs e)
        {
            fillDiff();
        }

        public void BindEODfile()
        {
            string saleType = "Fuel";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            string SurveyShift = "EOD Reconciliation";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksBySurveyShift(SurveyShift, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result1.Concat(result).ToList();
            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        public void RandomString()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            txtDoc.Text= new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        protected void DeleteCustomer(object sender, EventArgs e)
        {
            LinkButton lnkRemove = (LinkButton)sender;
            Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDoc.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        private void fillDoc()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDoc.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        protected void gdvElectronicSettlement_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string ID = e.CommandArgument.ToString();
                    FillElectronicSettementdata(ID);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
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

                                file = (txtDoc.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDoc.Text + "','" + txtEntryDate.Text + "','" + ddltype.SelectedValue + "','" + file + "','" + imgName + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDoc.Text + "'");
                                if (srch != null)
                                {
                                    gvUpload.DataSource = srch;
                                    gvUpload.DataBind();
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}