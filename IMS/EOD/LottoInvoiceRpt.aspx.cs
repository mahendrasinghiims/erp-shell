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
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollDataAccess;
namespace IMS.EOD
{
    public partial class LottoInvoiceRpt : System.Web.UI.Page
    {
        String sql;
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGrid();
            }
        }

        private void FillGrid()
        {
            sql = "";
            sql = "EXEC usp_GetLottoInvoiceReportList '" + Session["SId"].ToString() + "'";
            cmd = new SqlCommand(sql, contran);
            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetLottoInvoiceReportList '" + Session["SId"].ToString() + "'");
            if (dt.Rows.Count > 0)
            {
                gvLottoInvoiceReport.DataSource = dt;
                gvLottoInvoiceReport.DataBind();
            }
        }
        private void FillReportDetail()
        {
            sql = "";
            sql = "EXEC usp_GetLotoInvoiceData '" + Session["SId"].ToString() + "','" + txtFromDate.Text + "','" + txtToDate.Text + "'";
            cmd = new SqlCommand(sql, contran);
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtTotalLotto.Text = dt.Rows[0]["LottoSale"].ToString();
                txtLottoBookActvation.Text = dt.Rows[0]["LottoBookActvation"].ToString();
                txtLottoCancel.Text = dt.Rows[0]["Cancelled"].ToString();
                txtLottoReturn.Text = dt.Rows[0]["LottoReturn"].ToString();
                txtLottoPayout.Text = dt.Rows[0]["LottoPayout"].ToString();
                txtStockInHand.Text = dt.Rows[0]["StockInHandNonActivated"].ToString();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtFromDate.Text == null || txtFromDate.Text == "" || txtToDate.Text == "")
            {

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Select Date');", true);
            }
            else
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                sql = "";
                sql = "EXEC usp_InsertUpdateLottoInvoiceRpt '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "','" + txtTotalLotto.Text + "','" + txtLottoBookActvation.Text + "','" + txtLottoCancel.Text + "','" + txtLottoReturn.Text + "','" + txtLottoPayout.Text + "','" + txtTotalwclc.Text + "','" + txtAmountDue.Text + "','" + txtBookIssued.Text + "','" + txtOldBalance.Text + "','" + txtPaid.Text + "','" + txtTotalOnline.Text + "','" + txtTotalCurrentActivation.Text + "','" + txtOnlineCancellation.Text + "','" + txtTotalCredit.Text + "','" + txtTotalByBack.Text + "','" + txtTotalRedeem.Text + "','" + txtIssuedBookAvailable.Text + "','" + txtStockInHand.Text + "','" + txtDiffAF.Text + "','" + txtDiffBH.Text + "','" + txtDiffCJ.Text + "','" + txtDiffDM.Text + "','" + txtDiffEO.Text + "','" + txtDiffRQ.Text + "','" + Session["SId"].ToString() + "'";
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                tran.Commit();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "EOD/LottoInvoiceRpt.aspx';", true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            FillReportDetail();
        }

        protected void txtTotalOnline_TextChanged(object sender, EventArgs e)
        {
            txtDiffAF.Text = (Convert.ToDecimal(txtTotalLotto.Text) - Convert.ToDecimal(txtTotalOnline.Text)).ToString();
        }

        protected void txtTotalCurrentActivation_TextChanged(object sender, EventArgs e)
        {
            txtDiffBH.Text = (Convert.ToDecimal(txtLottoBookActvation.Text) - Convert.ToDecimal(txtTotalCurrentActivation.Text)).ToString();
        }

        protected void txtOnlineCancellation_TextChanged(object sender, EventArgs e)
        {
            txtDiffCJ.Text = (Convert.ToDecimal(txtLottoCancel.Text) - Convert.ToDecimal(txtOnlineCancellation.Text)).ToString();
        }

        protected void txtTotalByBack_TextChanged(object sender, EventArgs e)
        {
            txtDiffDM.Text = (Convert.ToDecimal(txtLottoReturn.Text) - Convert.ToDecimal(txtTotalByBack.Text)).ToString();
        }

        protected void txtTotalRedeem_TextChanged(object sender, EventArgs e)
        {
            txtDiffEO.Text = (Convert.ToDecimal(txtLottoPayout.Text) - Convert.ToDecimal(txtTotalRedeem.Text)).ToString();
        }

        protected void txtIssuedBookAvailable_TextChanged(object sender, EventArgs e)
        {
            txtDiffRQ.Text = (Convert.ToDecimal(txtStockInHand.Text) - Convert.ToDecimal(txtIssuedBookAvailable.Text)).ToString();
        }
    }
}