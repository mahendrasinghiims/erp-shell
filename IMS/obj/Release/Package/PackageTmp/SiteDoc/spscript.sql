


CREATE PROC [dbo].[Usp_GetReturnInventoryListForAudit] --'C11487','2022-01-19 00:00:00.000'
@SiteCode Varchar(20)=NULL,
@PhysicalInventoryDocDate date=null,
@ReturnInventoryID int=null
AS
BEGIN
	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,CASE WHEN tbl_Item.Category=2 then
	CONVERT(decimal(18,2),Tbl_PhysicalInventoryDetail.ReturnQuantity)-[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID) ELSE  
	CONVERT(decimal(18,2),(CONVERT(decimal(18,2),Tbl_PhysicalInventoryDetail.ReturnQuantity)/tbl_UOMMaster.UOMCompoundValue)-([dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)/tbl_UOMMaster.UOMCompoundValue)) END ReturnQuantity,Format(Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID,tbl_Item.Pk_ItemId,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,StockPoint.StockPointID,(CONVERT(decimal(18,2),((CONVERT(decimal(18,2),Tbl_ReturnInventory.ReturnSettleQty)/tbl_UOMMaster.UOMCompoundValue))))AS SetteleQty,Tbl_ReturnInventory.ReturnInventoryID
	,Tbl_ReturnInventory.EODFileID,Tbl_ReturnInventory.InvoiceGST,Tbl_ReturnInventory.InvoiceDate,Tbl_ReturnInventory.InvoiceNo,InvoiceAmount,TotalInvoiceAmount

	FROM tbl_PhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_PhysicalInventoryDetail WITH(NOLOCK) ON tbl_PhysicalInventory.PhysicalInventoryID=Tbl_PhysicalInventoryDetail.PhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.Pk_ItemId=tbl_Item.Pk_ItemId
	INNER JOIN tbl_Site WITH(NOLOCK) ON tbl_PhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON tbl_PhysicalInventory.StockPointID=StockPoint.StockPointID
	INNER JOIN Tbl_ReturnInventory WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID=Tbl_ReturnInventory.PhysicalInventoryDetailID
	WHERE Tbl_PhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_PhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)
	AND tbl_PhysicalInventory.StockPointID=1
	AND tbl_PhysicalInventory.SiteId=@SiteCode
	AND Tbl_ReturnInventory.PhysicalInventoryDocDate= @PhysicalInventoryDocDate
	AND Tbl_ReturnInventory.ReturnInventoryID= @ReturnInventoryID
	UNION
	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,
	(Tbl_PhysicalInventoryDetail.ReturnQuantity-[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)) AS ReturnQuantity,Format(Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID,tbl_Item.Pk_ItemId,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,StockPoint.StockPointID,(CONVERT(decimal(18,2),((CONVERT(decimal(18,2),Tbl_ReturnInventory.ReturnSettleQty)/tbl_UOMMaster.UOMCompoundValue))))AS SetteleQty,Tbl_ReturnInventory.ReturnInventoryID,
	Tbl_ReturnInventory.EODFileID,Tbl_ReturnInventory.InvoiceGST,Tbl_ReturnInventory.InvoiceDate,Tbl_ReturnInventory.InvoiceNo,InvoiceAmount,TotalInvoiceAmount
	FROM tbl_PhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_PhysicalInventoryDetail WITH(NOLOCK) ON tbl_PhysicalInventory.PhysicalInventoryID=Tbl_PhysicalInventoryDetail.PhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.Pk_ItemId=tbl_Item.Pk_ItemId
	INNER JOIN tbl_Site WITH(NOLOCK) ON tbl_PhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON tbl_PhysicalInventory.StockPointID=StockPoint.StockPointID
	INNER JOIN Tbl_ReturnInventory WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID=Tbl_ReturnInventory.PhysicalInventoryDetailID
	WHERE Tbl_PhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_PhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)
	AND tbl_PhysicalInventory.StockPointID=2
	AND tbl_PhysicalInventory.SiteId=@SiteCode
	AND Tbl_ReturnInventory.PhysicalInventoryDocDate= @PhysicalInventoryDocDate
	AND Tbl_ReturnInventory.ReturnInventoryID= @ReturnInventoryID
	UNION 
	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,((Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity)-[dbo].udf_GetReturnSettleQty(Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID))AS ReturnQuantity	,Format(Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,FrontOfficePhysicalInventoryDetailID,tbl_Item.Pk_ItemId,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,StockPoint.StockPointID
	,(CONVERT(decimal(18,2),((CONVERT(decimal(18,2),Tbl_ReturnInventory.ReturnSettleQty)/tbl_UOMMaster.UOMCompoundValue))))AS SetteleQty,Tbl_ReturnInventory.ReturnInventoryID,Tbl_ReturnInventory.EODFileID,Tbl_ReturnInventory.InvoiceGST,Tbl_ReturnInventory.InvoiceDate,Tbl_ReturnInventory.InvoiceNo,InvoiceAmount,TotalInvoiceAmount
	FROM Tbl_FrontOfficePhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_FrontOfficePhysicalInventoryDetail WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.FrontOfficePhysicalInventoryID=Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventoryDetail.ItemSubCategoryID=tbl_Item.SubCategoryID
	INNER JOIN tbl_Site WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.StockPointID=StockPoint.StockPointID
	INNER JOIN Tbl_ReturnInventory WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID=Tbl_ReturnInventory.PhysicalInventoryDetailID
	WHERE Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID)	
	AND Tbl_FrontOfficePhysicalInventory.SiteId=@SiteCode
	AND Tbl_ReturnInventory.PhysicalInventoryDocDate= @PhysicalInventoryDocDate
	AND Tbl_ReturnInventory.ReturnInventoryID= @ReturnInventoryID
	ORDER BY PhysicalInventoryDocDate,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue  DESC

	--SELECT ReturnInventoryID,PhysicalInventoryDetailID,InvoiceFile,InvoiceNo,InvoiceDate,InvoiceGST,InvoiceAmount,TotalInvoiceAmount,CreatedDate,EODFileID,ReturnSettleQty,
	--Pk_ItemId,SiteCode,PhysicalInventoryDocDate,InitiateBy,App1,App1Comment,App1Date,App2,App2Comment,App2Date,AuditStatus,ApprovedDate,IsApproved,ReturnedDate,IsReturn FROM Tbl_ReturnInventory WHERE PhysicalInventoryDocDate=@PhysicalInventoryDocDate
	
END
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROC [dbo].[Usp_GetReturnInventoryList]
@SiteCode Varchar(20)=NULL
AS
BEGIN
	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,CASE WHEN tbl_Item.Category=2 then
	CONVERT(decimal(18,2),Tbl_PhysicalInventoryDetail.ReturnQuantity)-[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID) ELSE  
	CONVERT(decimal(18,2),(CONVERT(decimal(18,2),Tbl_PhysicalInventoryDetail.ReturnQuantity)/tbl_UOMMaster.UOMCompoundValue)-([dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)/tbl_UOMMaster.UOMCompoundValue)) END ReturnQuantity,Format(Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,PhysicalInventoryDetailID,tbl_Item.Pk_ItemId,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,StockPoint.StockPointID,
	(CONVERT(decimal(18,2),CONVERT(DECIMAL(18,2),ReturnQuantity)/tbl_UOMMaster.UOMCompoundValue))ReturnQuantityActual,
	(CONVERT(decimal(18,2),([dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)/tbl_UOMMaster.UOMCompoundValue)))SetteleQty
	,Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate AS EntryDate
	FROM tbl_PhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_PhysicalInventoryDetail WITH(NOLOCK) ON tbl_PhysicalInventory.PhysicalInventoryID=Tbl_PhysicalInventoryDetail.PhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.Pk_ItemId=tbl_Item.Pk_ItemId
	INNER JOIN tbl_Site WITH(NOLOCK) ON tbl_PhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON tbl_PhysicalInventory.StockPointID=StockPoint.StockPointID
	WHERE Tbl_PhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID NOT IN (SELECT PhysicalInventoryDetailID FROM Tbl_ReturnInventory)
	AND Tbl_PhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)
	AND tbl_PhysicalInventory.StockPointID=1
	AND tbl_PhysicalInventory.SiteId=@SiteCode
	AND tbl_Item.Category NOT IN(3,6)
	AND [dbo].[udf_GetPhysicalInventoryRetQtyByDate](Tbl_PhysicalInventoryDetail.pk_itemid,tbl_PhysicalInventory.PhysicalInventoryDocDate,1,tbl_PhysicalInventory.SiteId)>0
	--AND Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate='2021-07-21'
	UNION
	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,
	(Tbl_PhysicalInventoryDetail.ReturnQuantity-[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)) AS ReturnQuantity,Format(Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,PhysicalInventoryDetailID,tbl_Item.Pk_ItemId,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,StockPoint.StockPointID
	,(CONVERT(decimal(18,2),Tbl_PhysicalInventoryDetail.ReturnQuantity)) AS ReturnQuantityActual,(CONVERT(decimal(18,2),[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)))SetteleQty
	,Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate AS EntryDate
	FROM tbl_PhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_PhysicalInventoryDetail WITH(NOLOCK) ON tbl_PhysicalInventory.PhysicalInventoryID=Tbl_PhysicalInventoryDetail.PhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.Pk_ItemId=tbl_Item.Pk_ItemId
	INNER JOIN tbl_Site WITH(NOLOCK) ON tbl_PhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON tbl_PhysicalInventory.StockPointID=StockPoint.StockPointID
	WHERE Tbl_PhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID NOT IN (SELECT PhysicalInventoryDetailID FROM Tbl_ReturnInventory)
	AND Tbl_PhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)
	AND tbl_PhysicalInventory.StockPointID=2
	AND tbl_PhysicalInventory.SiteId=@SiteCode
	AND tbl_Item.Category NOT IN(3,6)
	AND [dbo].[udf_GetPhysicalInventoryRetQtyByDate](Tbl_PhysicalInventoryDetail.pk_itemid,tbl_PhysicalInventory.PhysicalInventoryDocDate,2,tbl_PhysicalInventory.SiteId)>0
	--AND Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate='2021-07-21'
	UNION 
	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,((Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity)-[dbo].udf_GetReturnSettleQty(Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID))AS ReturnQuantity	,Format(Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,FrontOfficePhysicalInventoryDetailID,tbl_Item.Pk_ItemId,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,StockPoint.StockPointID
	,CONVERT(decimal(18,2),Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity) AS ReturnQuantityActual,(CONVERT(decimal(18,2),[dbo].udf_GetReturnSettleQty(Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID)))SetteleQty
	,Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate AS EntryDate
	FROM Tbl_FrontOfficePhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_FrontOfficePhysicalInventoryDetail WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.FrontOfficePhysicalInventoryID=Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventoryDetail.ItemSubCategoryID=tbl_Item.SubCategoryID
	INNER JOIN tbl_Site WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.StockPointID=StockPoint.StockPointID
	WHERE Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID NOT IN (SELECT PhysicalInventoryDetailID FROM Tbl_ReturnInventory)
	AND Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID)	
	AND Tbl_FrontOfficePhysicalInventory.SiteId=@SiteCode
	AND tbl_Item.Category NOT IN(3,6)
	and [dbo].[udf_GetFrontOfficePhysicalInventoryRetQtyByDate](Tbl_FrontOfficePhysicalInventoryDetail.ItemSubCategoryID,Tbl_FrontOfficePhysicalInventory.PhysicalInventoryDocDate,2,Tbl_FrontOfficePhysicalInventory.SiteId)>0
	--AND Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate='2021-07-21'
	--ORDER BY PhysicalInventoryDocDate,StockPoint.StockPointName,tbl_UOMMaster.UOMCompoundValue  DESC

	union	

	SELECT tbl_Site.SiteName,CAST(tbl_Item.ItemDescript AS Nvarchar(max))ItemDescript,((Tbl_LottoReturn.OutwardQuantity)-[dbo].udf_GetReturnSettleQty(Tbl_LottoReturn.LottoReturnID))AS ReturnQuantity	,Format(Tbl_LottoReturn.ReturnDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,LottoReturnID as FrontOfficePhysicalInventoryDetailID,tbl_Item.Pk_ItemId,'Back Office' StockPointName,tbl_UOMMaster.UOMCompoundValue ,tbl_Item.Category,1 StockPointID
	,CONVERT(decimal(18,2),Tbl_LottoReturn.OutwardQuantity) AS ReturnQuantityActual,(CONVERT(decimal(18,2),[dbo].udf_GetReturnSettleQty(Tbl_LottoReturn.LottoReturnID)))SetteleQty
	,Tbl_LottoReturn.ReturnDate AS EntryDate
	FROM Tbl_LottoReturn WITH(NOLOCK)
	--INNER JOIN Tbl_FrontOfficePhysicalInventoryDetail WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.FrontOfficePhysicalInventoryID=Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_LottoReturn.pk_itemid=tbl_Item.pk_itemid
	INNER JOIN tbl_Site WITH(NOLOCK) ON Tbl_LottoReturn.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	--INNER JOIN StockPoint WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.StockPointID=StockPoint.StockPointID
	WHERE Tbl_LottoReturn.OutwardQuantity>0
	--AND Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID NOT IN (SELECT PhysicalInventoryDetailID FROM Tbl_ReturnInventory)
	AND Tbl_LottoReturn.OutwardQuantity>[dbo].udf_GetReturnSettleQty(Tbl_LottoReturn.LottoReturnID)	
	AND Tbl_LottoReturn.SiteId=@SiteCode
	AND [dbo].[udf_GetReturnQtyByDate](Tbl_LottoReturn.Pk_ItemID,Tbl_LottoReturn.ReturnDate)>0

	ORDER BY EntryDate  DESC

	CREATE TABLE #tempDataNew(ID INT IDENTITY(1,1),Pk_ItemId int,ItemDescript varchar(100),PhysicalInventoryDocDate Datetime,UOMCompoundValue decimal(18,2),SiteId Varchar(20),TotalQty decimal(18,2))
	INSERT INTO #tempDataNew(ItemDescript,PhysicalInventoryDocDate,Pk_ItemId,UOMCompoundValue,SiteId,TotalQty)
	
	SELECT tbl_Item.Item,Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,tbl_Item.Pk_ItemId,tbl_UOMMaster.UOMCompoundValue,tbl_PhysicalInventory.SiteId,
	(SUM(Tbl_PhysicalInventoryDetail.ReturnQuantity)-[dbo].[udf_GetReturnSettleQtyByItem](tbl_Item.Pk_ItemId,Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,tbl_PhysicalInventory.SiteId)) ReturnQuantity
	FROM tbl_PhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_PhysicalInventoryDetail WITH(NOLOCK) ON tbl_PhysicalInventory.PhysicalInventoryID=Tbl_PhysicalInventoryDetail.PhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_PhysicalInventoryDetail.Pk_ItemId=tbl_Item.Pk_ItemId
	INNER JOIN tbl_Site WITH(NOLOCK) ON tbl_PhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON tbl_PhysicalInventory.StockPointID=StockPoint.StockPointID
	WHERE Tbl_PhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID NOT IN (SELECT PhysicalInventoryDetailID FROM Tbl_ReturnInventory)
	AND Tbl_PhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_PhysicalInventoryDetail.PhysicalInventoryDetailID)
	AND tbl_PhysicalInventory.SiteId=@SiteCode
	AND tbl_Item.Category NOT IN(3,6)
	AND [dbo].[udf_GetPhysicalInventoryRetQtyByDate](Tbl_PhysicalInventoryDetail.pk_itemid,tbl_PhysicalInventory.PhysicalInventoryDocDate,1,tbl_PhysicalInventory.SiteId)>0
	--AND Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate='2021-07-21'
	GROUP BY tbl_Item.Item,Tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate,tbl_Item.Pk_ItemId,tbl_UOMMaster.UOMCompoundValue,tbl_PhysicalInventory.SiteId

	UNION

	SELECT tbl_Item.Item,Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate,tbl_Item.Pk_ItemId,tbl_UOMMaster.UOMCompoundValue,Tbl_FrontOfficePhysicalInventory.SiteId,
	(SUM(Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity)-[dbo].[udf_GetReturnSettleQtyByItem](tbl_Item.Pk_ItemId,Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate,Tbl_FrontOfficePhysicalInventory.SiteId))ReturnQuantity
	FROM Tbl_FrontOfficePhysicalInventory WITH(NOLOCK)
	INNER JOIN Tbl_FrontOfficePhysicalInventoryDetail WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.FrontOfficePhysicalInventoryID=Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryID
	INNER JOIN tbl_Item WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventoryDetail.ItemSubCategoryID=tbl_Item.SubCategoryID
	INNER JOIN tbl_Site WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.SiteId=tbl_Site.SiteCode
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	INNER JOIN StockPoint WITH(NOLOCK) ON Tbl_FrontOfficePhysicalInventory.StockPointID=StockPoint.StockPointID
	WHERE Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity>0
	--AND Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID NOT IN (SELECT PhysicalInventoryDetailID FROM Tbl_ReturnInventory)
	AND Tbl_FrontOfficePhysicalInventoryDetail.ReturnQuantity>[dbo].udf_GetReturnSettleQty(Tbl_FrontOfficePhysicalInventoryDetail.FrontOfficePhysicalInventoryDetailID)	
	AND Tbl_FrontOfficePhysicalInventory.SiteId=@SiteCode
	AND tbl_Item.Category NOT IN(3,6)
	and [dbo].[udf_GetFrontOfficePhysicalInventoryRetQtyByDate](Tbl_FrontOfficePhysicalInventoryDetail.ItemSubCategoryID,Tbl_FrontOfficePhysicalInventory.PhysicalInventoryDocDate,2,Tbl_FrontOfficePhysicalInventory.SiteId)>0
	--AND Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate='2021-07-21'
	GROUP BY tbl_Item.Item,Tbl_FrontOfficePhysicalInventoryDetail.PhysicalInventoryDocDate,tbl_Item.Pk_ItemId,tbl_UOMMaster.UOMCompoundValue,Tbl_FrontOfficePhysicalInventory.SiteId

	union

	select tbl_item.Item,Tbl_LottoReturn.ReturnDate,tbl_item.pk_itemid,tbl_UOMMaster.UOMCompoundValue,Tbl_LottoReturn.SiteId
	,(SUM(Tbl_LottoReturn.OutwardQuantity)-[dbo].[udf_GetReturnSettleQtyByItem](tbl_Item.Pk_ItemId,Tbl_LottoReturn.ReturnDate,Tbl_LottoReturn.SiteId)) ReturnQuantity
	from Tbl_LottoReturn
	inner join tbl_item on Tbl_LottoReturn.pk_itemid=tbl_Item.pk_itemid
	INNER JOIN tbl_UOMMaster WITH(NOLOCK) ON tbl_Item.UOMID=tbl_UOMMaster.UOMID
	and Tbl_LottoReturn.siteid=@SiteCode
	AND [dbo].[udf_GetReturnQtyByDate](Tbl_LottoReturn.Pk_ItemID,Tbl_LottoReturn.ReturnDate)>0
	GROUP BY tbl_Item.Item,Tbl_LottoReturn.ReturnDate,tbl_Item.Pk_ItemId,tbl_UOMMaster.UOMCompoundValue,Tbl_LottoReturn.SiteId

	SELECT temp.Pk_ItemId,temp.ItemDescript,FORMAT(PhysicalInventoryDocDate,'dd-MMM-yyyy')PhysicalInventoryDocDate,UOMCompoundValue,tbl_Item.Category,
	CASE WHEN tbl_Item.Category=2 then
	CONVERT(decimal(18,2),SUM(TotalQty)) ELSE  
	CONVERT(decimal(18,2),(SUM(TotalQty)/UOMCompoundValue)) END TotalQty

	--(CONVERT(decimal(18,2),(SUM(TotalQty)/UOMCompoundValue)))TotalQty 
	FROM #tempDataNew Temp
	INNER JOIN tbl_Item WITH(NOLOCK) ON Temp.Pk_ItemId=tbl_Item.Pk_ItemId
	WHERE  Temp.SiteId=@SiteCode
	GROUP BY temp.Pk_ItemId,temp.ItemDescript,PhysicalInventoryDocDate,UOMCompoundValue,tbl_Item.Category
	order by FORMAT(PhysicalInventoryDocDate,'dd-MMM-yyyy') desc
END
GO
CREATE FUNCTION [dbo].[udf_Brand](@BId varchar(50))
RETURNS VarChar(100)
AS
BEGIN
	DECLARE @BName VarChar(100)
	SELECT	@BName =[BrandName]
	FROM	[tbl_Brand]
	WHERE	[BrandId] = @BId
	
	RETURN ISNULL(@BName ,'')
	
END
GO
CREATE VIEW [dbo].[vCompliance]
AS
SELECT * FROM [tbl_Brand]
GO