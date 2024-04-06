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

namespace IMS.EOD
{
    public partial class UberSale : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["dt"] != null)
                {
                    txtEntryDate.Text = Request.QueryString["dt"];
                    FillUberSaleList();
                    btnSubmit.Visible = false;
                }
                else
                {
                    if (Session["DEODt"] != null)
                    {
                        txtEntryDate.Text = Convert.ToDateTime(Session["DEODt"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        txtEntryDate.Text = System.DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    FillUberSaleList();
                }
                BindEODfile();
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
        private void FillUberSaleList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_getUberSaleList] '" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                //grdUberSalelist.DataSource = dt;
                //grdUberSalelist.DataBind();
                txtUberSaleportal.Text = dt.Rows[0]["UberSaleFromPortal"].ToString();
                txtUberSaleReco.Text = dt.Rows[0]["UberSalefromReconcillation"].ToString();
                txtDifference.Text =dt.Rows[0]["UberSaleDiff"].ToString();
                txtUberSettlement.Text = dt.Rows[0]["UberSettlement"].ToString();
                txtDiffInsettlement.Text = dt.Rows[0]["DiffSettlement"].ToString();
                txtEntryDate.Text = dt.Rows[0]["TransactionDate"].ToString();
            }
        }

        protected void grdUberSalelist_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdUberSalelist.PageIndex = e.NewPageIndex;
            FillUberSaleList();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUberSaleReco.Text != "" || txtUberSaleportal.Text != "" || txtUberSettlement.Text != "")
                {

                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertUberSale] '" + Session["SId"].ToString() + "'," + txtUberSaleReco.Text + "," + txtUberSaleportal.Text + "," + txtDifference.Text + "," + txtUberSettlement.Text + ",'" + txtDiffInsettlement.Text + "','" + Session["DEODt"].ToString() + "','" + Session["EId"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    FillUberSaleList();
                    //clear();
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

        protected void txtUberSaleReco_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtUberSaleportal.Text) - Convert.ToDecimal(txtUberSaleReco.Text)).ToString();
        }

        protected void txtUberSaleportal_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtUberSaleportal.Text) - Convert.ToDecimal(txtUberSaleReco.Text)).ToString();
        }
        protected void txtUberSettlement_TextChanged(object sender, EventArgs e)
        {
            txtDiffInsettlement.Text = ((Convert.ToDouble(txtUberSaleportal.Text)) * .25 - Convert.ToDouble(txtUberSettlement.Text)).ToString();
        }
        private void clear()
        {
            txtUberSaleportal.Text = "0";
            txtUberSaleReco.Text = "0";
            txtDifference.Text = "0";
            txtUberSettlement.Text = "0";
            txtDiffInsettlement.Text = "0";
        }
    }
}