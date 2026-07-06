using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    /// <summary>
    /// EF6-safe sales doc voucher reads: load child rows by FK instead of navigation collections.
    /// </summary>
    internal static class SalesDocVoucherRetrieval
    {
        internal static List<SalesDocVoucherDetailModel> GetDetails(RetailERPEntities db, decimal salesDocId, bool includeItemInfo = false)
        {
            var details = db.Tbl_SalesDocVoucherDetail
                .Where(d => d.SalesDocID == salesDocId)
                .ToList();

            Dictionary<decimal, tbl_Item> itemsById = null;
            if (includeItemInfo && details.Count > 0)
            {
                var itemIds = details.Select(d => d.Pk_ItemId).Distinct().ToList();
                itemsById = db.tbl_Item
                    .Where(i => itemIds.Contains(i.Pk_ItemId))
                    .ToList()
                    .ToDictionary(i => i.Pk_ItemId);
            }

            return details.Select(dd =>
            {
                tbl_Item item = null;
                if (itemsById != null)
                    itemsById.TryGetValue(dd.Pk_ItemId, out item);

                return new SalesDocVoucherDetailModel
                {
                    SalesDocDetailId = dd.SalesDocDetailID,
                    SalesDocId = dd.SalesDocID,
                    Pk_ItemId = dd.Pk_ItemId,
                    UnitPrice = dd.UnitPrice,
                    Quantity = dd.Quantity,
                    NetAmount = dd.NetAmount,
                    VendorPayout = dd.VendorPayout,
                    LotteryPayout = dd.LotteryPayout,
                    SafeDrop = dd.SafeDrop,
                    UsedOutsideQuantity = dd.UsedOutside,
                    AdjustQty = dd.AdjustQty ?? 0M,
                    ExpiredQty = dd.ExpiredQty ?? 0M,
                    ItemName = item?.Item,
                    Item = item?.Item,
                    SalePricePerUOM = item?.SalePricePerUOM ?? 0M,
                    PackSize = item?.PackSize,
                    CommissionRate = item?.Commission ?? 0M,
                    VoucherQuantity = dd.Quantity,
                    VoucherNetAmount = dd.NetAmount,
                    VoucherUnitPrice = dd.UnitPrice,
                    VoucherVendorPayout = dd.VendorPayout,
                    VoucherSafeDrop = dd.SafeDrop,
                    VoucherLotteryPayout = dd.LotteryPayout,
                };
            }).ToList();
        }

        internal static void MapHeader(Tbl_SalesDocVoucher cc, SalesDocVoucherModel model)
        {
            model.SalesDocId = cc.SalesDocID;
            model.IsTransactionPosted = cc.IsTransactionPosted;
            model.SaleDocNo = cc.SaleDocNo;
            model.SaleDocDate = cc.SaleDocDate;
            model.TotalAmount = cc.TotalAmount;
            model.CompId = cc.CompId;
            model.SiteId = cc.SiteId;
            model.ItemCategoryId = cc.ItemCategoryID;
            model.CreatedDate = cc.CreatedDate;
            model.CreatedBy = 1;
            model.Discount = cc.Discount;
            model.Tax = cc.Tax;
            model.Status = cc.Status ?? 0;
            model.OverShort = cc.OverShort;
            model.ContainerDeposite = cc.ContainerDeposite;
            model.TotalLotteryPayout = cc.TotalLotteryPayout;
            model.TotalSafeDrop = cc.TotalSafeDrop;
            model.TotalVendorPayout = cc.TotalVendorPayout;
            model.App1Comment = cc.App1Comment;
            model.App1 = cc.App1;
            model.IsApproved = Convert.ToBoolean(cc.IsApproved);
            model.LotteryPayout = cc.TotalLotteryPayout;
            model.SafeDrop = cc.TotalSafeDrop;
            model.VendorPayout = cc.TotalVendorPayout;
        }
    }
}
