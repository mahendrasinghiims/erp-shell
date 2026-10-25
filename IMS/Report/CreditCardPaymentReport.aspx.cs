using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class CreditCardPaymentReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlCreditCardAccount, "SELECT [BankId],[BankName] FROM [tbl_creditcardbank] ORDER BY [BankName]", "BankName", "BankId");
                ddlCreditCardAccount.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCreditCard, "SELECT Particular,CrCardNo FROM [CreditCardMaster] ", "Particular", "CrCardNo");
                ddlCreditCard.Items.Insert(0, new ListItem("---Select---", "0"));

            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering controls
        }
        //private void BindGridview()
        //{
        //    DataTable dtPayment = new DataTable();
        //    dtPayment = Query.ShowResult.FetchDataTable("SELECT [SNo],[SiteId],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],[Bank],[CrCard],[ChequeNo],CONVERT(VARCHAR(20),[ChequeDate],106) AS [ChequeDate],[Amount],[Particular],[InvNo],[CreateDt],[EXPLink],[ReconcileStatus],StatementFrom,StatementTo,StatementBalance,AdvancePayment,DueDate FROM [tbl_CrCardPay] WHERE [CrCard]='" + ddlCreditCard.SelectedValue + "' and bank='" + ddlCreditCardAccount.SelectedValue + "' ORDER BY [CreateDt]");
        //    if (dtPayment.Rows.Count > 0)
        //    {
        //        gvcreditcard.DataSource = dtPayment;
        //        gvcreditcard.DataBind();
        //    }
        //    else
        //    {
        //        gvcreditcard.DataSource = null;
        //        gvcreditcard.DataBind();
        //    }
        //}
        private void BindGridview()
        {
            DataTable dtPayment = new DataTable();
            dtPayment = Query.ShowResult.FetchDataTable("EXEC usp_getcreditcardPaymentlist'" + ddlCreditCard.SelectedValue + "','" + ddlCreditCardAccount.SelectedValue + "'");
            if (dtPayment.Rows.Count > 0)
            {
                gvcreditcard.DataSource = dtPayment;
                gvcreditcard.DataBind();
            }
            else
            {
                gvcreditcard.DataSource = null;
                gvcreditcard.DataBind();
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            BindGridview();
        }        
        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    // Remove controls like buttons, links, etc.
                    gvcreditcard.AllowPaging = false;

                    gvcreditcard.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }
    }
}