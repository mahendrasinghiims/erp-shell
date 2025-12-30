<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditPhysicalInventoryMilk.aspx.cs" Inherits="IMS.Audit.AuditPhysicalInventoryMilk" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            calculateTotal();
            $('.txtVolume').on('change', function (evt) {
                debugger;
                var balanceQty = 0.00;
                var Ftotal = 0.00; var physicalQty = 0.00; var differenceQty = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(10)').text());
                physicalQty = Number($(this).val());
                differenceQty = physicalQty - balanceQty;
                $('.txtFVolume').val(Ftotal.toFixed(3));
                $('#lblDifferenceQuantity').val(differenceQty.toFixed(3));
                $(currow.find('td:eq(12)').html(differenceQty));

                var sumOfColumn12 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn12 += value;
                    }
                });
                $('.lblFTobaccoDifferenceQuantity').val(sumOfColumn12.toFixed(3));
            });
            $('.txtReturnQuantity').on('change', function (evt) {
                var Ftotal = 0.00;
                $('.txtReturnQuantity').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                $('.txtFReturnQuantity').val(Ftotal.toFixed(3));
            });
            function calculateTotal() {
                var sumOfColumn12 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0, sumOfColumn8 = 0, sumOfColumn10 = 0, Ftotal = 0, sumOfColumn5 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn12 += value;
                    }

                    var value = parseFloat($(this).find('td:eq(2)').text());
                    if (!isNaN(value)) {
                        sumOfColumn2 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(3)').text());
                    if (!isNaN(value)) {
                        sumOfColumn3 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(4)').text());
                    if (!isNaN(value)) {
                        sumOfColumn4 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(6)').text());
                    if (!isNaN(value)) {
                        sumOfColumn6 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(8)').text());
                    if (!isNaN(value)) {
                        sumOfColumn8 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(10)').text());
                    if (!isNaN(value)) {
                        sumOfColumn10 += value;
                    }
                });
                $('.lblFTobaccoDifferenceQuantity').val(sumOfColumn12.toFixed(3));

                $('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
                $('.lblPurchasedQuantity').val(sumOfColumn3.toFixed(3));
                $('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
                $('.lblExternalStockTransfer').val(sumOfColumn6.toFixed(3));
                $('.lblExternalstockReceived').val(sumOfColumn8.toFixed(3));
                $('.lblBalanceQuantity').val(sumOfColumn10.toFixed(3));

                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtFVolume').val(Ftotal.toFixed(3));

                $('.txtReturnQuantity').each(function () {
                    sumOfColumn5 = Number($(this).val()) + sumOfColumn5;
                });
                $('.txtFReturnQuantity').val(sumOfColumn5.toFixed(3));
            }
        });
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%-- <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="SSRVAudit.aspx">Physical Inventory</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Physical Inventory</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title"><a href="SSRVAudit.aspx">Physical Inventory</a></h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <itemtemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("InvoiceFileName") %>'></asp:Label>
                                                    </a>
                                                </td>
                                            </tr>
                                        </table>
                                    </itemtemplate>
                                </asp:DataList>
                            </asp:Panel>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">

                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <asp:Label ID="lblDocNo" runat="server" Text="Physical Inventory Doc Id : "></asp:Label>
                                    <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" ReadOnly="true"
                                                runat="server" class="form-control pull-right" AutoPostBack="True" ClientIDMode="Static">
                                            </asp:TextBox>
                                            <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>
                                <%--<div class="col-md-4">
            <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
            <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
            </div>--%>
                            </div>

                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="boldCat" runat="server" style="color: red; font-size: 14px">*</b> Category</span>
                                        <asp:DropDownList ID="ddlCategoryId" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlCategoryId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Category</span>
                                        <asp:DropDownList ID="ddlSubCat" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Sub Category</span>
                                        <asp:DropDownList ID="ddlSubSubCat" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubSubCat_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <hr />
                            <div class="clearfix">&nbsp; </div>
                            <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true" OnRowCommand="gvFuel_RowCommand">
                                <columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <itemtemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </itemtemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item">
                                        <itemtemplate>
                                            <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                            <asp:Label ID="lblFuelGrade" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:Label ID="lblFT" runat="server" Text="Running variance"></asp:Label>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Last Day Physical Inventory">
                                        <itemtemplate>
                                            <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemQuantityForDayBefore") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblTLastDayInventory" runat="server" CssClass="lblLastDayInventory" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Addition">
                                        <itemtemplate>
                                            <asp:Label ID="lblPurchasedQuantity" CssClass="lblPurchasedQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("PurchasedQuantity") %>' Visible="false"></asp:Label>
                                            <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="Invoice" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("PurchasedQuantity") %>'></asp:LinkButton>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblTPurchasedQuantity" runat="server" CssClass="lblPurchasedQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sold Quantity">
                                        <itemtemplate>
                                            <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("SoldQuantity") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblTSoldQuantity" runat="server" CssClass="lblSoldQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Expired & Damage">
                                        <itemtemplate>
                                            <asp:TextBox ID="txtReturnQuantity" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtReturnQuantity" Text='<%# Eval("ReturnQuantity") %>' Width="100px"></asp:TextBox>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="External Stock Transfer">
                                        <itemtemplate>
                                            <asp:Label ID="lblExternalStockTransfer" CssClass="lblExternalStockTransfer" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockTransfered") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblExternalStockTransfer" runat="server" CssClass="lblExternalStockTransfer" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Transfered To">
                                        <itemtemplate>
                                            <asp:Label ID="lblExternalStockTransferSIte" CssClass="lblExternalStockTransferSite" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockTransferedSite") %>'></asp:Label>
                                        </itemtemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="External Stock Received">
                                        <itemtemplate>
                                            <asp:Label ID="lblExternalstockReceived" CssClass="lblExternalstockReceived" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockReceived") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblTExternalstockReceived" runat="server" CssClass="lblExternalstockReceived" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Received From">
                                        <itemtemplate>
                                            <asp:Label ID="lblExternalstockReceivedSite" CssClass="lblExternalstockReceivedSite" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockReceivedSite") %>'></asp:Label>
                                        </itemtemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Balance Quantity">
                                        <itemtemplate>
                                            <asp:Label ID="lblBalanceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblTBalanceQuantity" runat="server" CssClass="lblBalanceQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Quantity">
                                        <itemtemplate>
                                            <asp:TextBox ID="txtVolume" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtVolume" Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                            <%--<asp:FilteredTextBoxExtender ID="fteVolume" runat="server" TargetControlID="txtVolume" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>--%>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Difference Quantity">
                                        <itemtemplate>
                                            <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                        </itemtemplate>
                                        <footertemplate>
                                            <asp:TextBox ID="lblFTobaccoDifferenceQuantity" runat="server" CssClass="lblFTobaccoDifferenceQuantity" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </footertemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Last Day Difference Quantity" Visible="false">
                                        <itemtemplate>
                                            <asp:Label ID="lblTobaccoDifferenceQuantityForFirstDat" CssClass="lblTobaccoDifferenceQuantityForFirstDat" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("Difference1") %>'></asp:Label>
                                        </itemtemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="The Day Before Difference Quantity" Visible="false">
                                        <itemtemplate>
                                            <asp:Label ID="lblTobaccoDifferenceQuantityTheDayBefore" CssClass="lblTobaccoDifferenceQuantityTheDayBefore" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("Difference2") %>'></asp:Label>
                                        </itemtemplate>
                                    </asp:TemplateField>
                                </columns>
                            </asp:GridView>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>

                                       <%-- <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="Audit"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>--%>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-body table-responsive no-padding">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                            <columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <itemtemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </itemtemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="File Name">
                                                    <itemtemplate>
                                                        <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                        </a>
                                                        <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                                    </itemtemplate>
                                                </asp:TemplateField>
                                            </columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Return/Forward To</span>
                                        <asp:DropDownList ID="ddlForwardTo" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="col-md-6">
                                    <div class="box-header with-border" style="color: #00C0EF">
                                        <h3 class="box-title">Conversation On Physical Inventory</h3>
                                    </div>
                                    <div style="height: 150px; width: 100%; overflow: scroll;">
                                        <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                            class="table table-bordered" ShowHeader="true">
                                            <columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <itemtemplate>
                                                        <asp:Label ID="lblIconsno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </itemtemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Forwarded By" DataField="ForwardedBy" />
                                                <asp:BoundField HeaderText="Forwarded To" DataField="ForwardedTo" />
                                                <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                                                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                                            </columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%-- <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Re Submit" OnClick="btnSubmit_Click" Visible="false"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" OnClick="btnApproved_Click" Visible="false"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" OnClick="btnReturn_Click" Visible="false"></asp:Button>&nbsp;
                    <asp:Button ID="btnReturnAuditor" runat="server" class="btn btn-danger"
                        Text="Return To Auditor" Visible="false" OnClick="btnReturnAuditor_Click"></asp:Button>
                            &nbsp; 
                    <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                        Text="Forward To Management" Visible="false" OnClick="btnForwardToManagement_Click"></asp:Button>


                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>--%>
                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Save And Update" OnClick="btnSubmit_Click"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" OnClick="btnApproved_Click"></asp:Button>
                            &nbsp;&nbsp;                        
                    <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                        Text="Forward" OnClick="btnForwardToManagement_Click"></asp:Button>
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>
                </div>

            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtDate').txtDate({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
