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
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;

namespace IMS.PhysInventory
{
    public partial class LottoBackReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                if (Session["SId"] != null)
                {
                    ddlSite.SelectedValue = Session["SId"].ToString();
                }
                var fromQs = Request.QueryString["FromDate"] ?? Request.QueryString["fromDate"] ?? Request.QueryString["EODDt"];
                var toQs = Request.QueryString["ToDate"] ?? Request.QueryString["toDate"] ?? fromQs;
                if (!string.IsNullOrWhiteSpace(fromQs))
                {
                    txtFromDate.Text = fromQs;
                    txtToDate.Text = string.IsNullOrWhiteSpace(toQs) ? fromQs : toQs;
                    BindMilkGrid();
                }
            }
        }
        private void BindMilkGrid()
        {
            try
            {
                int _CategoryId = (int)ItemCategoryEnum.Lotto;
                DateTime fromDate, toDate;

                if (!DateTime.TryParse(txtFromDate.Text, out fromDate) || !DateTime.TryParse(txtToDate.Text, out toDate))
                {
                    // Handle invalid date input
                    return;
                }

                var allItems = new List<ItemModel>();

                // Iterate over the date range and fetch data for each date
                for (DateTime currentDate = fromDate; currentDate <= toDate; currentDate = currentDate.AddDays(1))
                {
                    var voucherRecord = new LottoryProvider().GetLottoBackOffPhysicalInventoryVoucherLottoReport(
                        currentDate, _CategoryId, Session["SId"].ToString());

                    if (voucherRecord != null && voucherRecord.PhysicalInventoryVoucherItemList != null)
                    {
                        allItems.AddRange(voucherRecord.PhysicalInventoryVoucherItemList);
                    }
                }

                // Bind the final merged list to GridView
                gvFuel.DataSource = allItems.Where(cc => cc.SubCategoryId != 20).ToList();
                gvFuel.DataBind();

                if (allItems.Count > 0 && gvFuel.FooterRow != null)
                {
                    TextBox txtFVolume = gvFuel.FooterRow.FindControl("lblFVolume") as TextBox;
                    TextBox txtTReturnQty = gvFuel.FooterRow.FindControl("lblTReturnQty") as TextBox;
                    TextBox lblFLastDayInventory = gvFuel.FooterRow.FindControl("lblFLastDayInventory") as TextBox;
                    TextBox lblFActivatedLotteryInventory = gvFuel.FooterRow.FindControl("lblFActivatedLotteryInventory") as TextBox;
                    TextBox lblFVolume = gvFuel.FooterRow.FindControl("lblFVolume") as TextBox;
                    TextBox lblFSoldQuantity = gvFuel.FooterRow.FindControl("lblFSoldQuantity") as TextBox;
                    TextBox lblTReturnQty = gvFuel.FooterRow.FindControl("lblTReturnQty") as TextBox;
                    TextBox lblFBalanceQuantity = gvFuel.FooterRow.FindControl("lblFBalanceQuantity") as TextBox;
                    TextBox lblFTotalDiff = gvFuel.FooterRow.FindControl("lblFTotalDiff") as TextBox;
                    //TextBox lblFBalanceQuantity = gvFuel.FooterRow.FindControl("lblFBalanceQuantity") as TextBox;

                    foreach (GridViewRow rw in gvFuel.Rows)
                    {
                        TextBox txtVolume = rw.FindControl("txtVolume") as TextBox;
                        TextBox txtReturnQuantity = rw.FindControl("txtReturnQuantity") as TextBox;

                        if (txtVolume != null) txtVolume.Enabled = false;
                        if (txtReturnQuantity != null) txtReturnQuantity.Enabled = false;
                    }

                    if (txtFVolume != null) txtFVolume.Text = allItems.Sum(cc => cc.ItemQuantity).ToString();
                    if (txtTReturnQty != null) txtTReturnQty.Text = allItems.Sum(cc => cc.ReturnQuantity).ToString();
                    if (lblFLastDayInventory != null) lblFLastDayInventory.Text = allItems.Sum(cc => cc.ItemPhysicalQuantityForDayBefore).ToString();
                    if (lblFLastDayInventory != null) lblFLastDayInventory.Text = allItems.Sum(cc => cc.ItemPhysicalQuantityForDayBefore).ToString();
                    if (lblFActivatedLotteryInventory != null) lblFActivatedLotteryInventory.Text = allItems.Sum(cc => cc.ActivatedLotteryQuantity).ToString();
                    if (lblFSoldQuantity != null) lblFSoldQuantity.Text = allItems.Sum(cc => cc.TransferredQuantity).ToString();
                    if (lblTReturnQty != null) lblTReturnQty.Text = allItems.Sum(cc => cc.ReturnQuantity).ToString();
                    if (lblFBalanceQuantity != null) lblFBalanceQuantity.Text = allItems.Sum(cc => cc.BalanceQuantity).ToString();
                    if (lblFTotalDiff != null) lblFTotalDiff.Text = allItems.Sum(cc => cc.ItemDifferenceQuantityForDayBefore).ToString();
                    if (lblFVolume != null) lblFVolume.Text = allItems.Sum(cc => cc.VoucherQuantity).ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in BindMilkGrid: " + ex.Message);
            }
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            BindMilkGrid();
        }
    }
}