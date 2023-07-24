<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="LottoInvoiceRpt.aspx.cs" Inherits="IMS.EOD.LottoInvoiceRpt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Lotto Invoice Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Invoice Report</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-2">
                                    <asp:Label ID="Label24" runat="server" Text="From Date"></asp:Label>
                                </div>
                                <div class="col-md-3">
                                    <asp:TextBox ID="txtFromDate" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:Label ID="Label25" runat="server" Text="To Date"></asp:Label>
                                </div>
                                <div class="col-md-3">
                                    <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:Button ID="btnSearch" runat="server" class="btn btn-info"
                                        Text="Search" OnClick="btnSearch_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="lblBrand" runat="server" Text="Lotto Sale"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalLotto" runat="server" Text="0" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label3" runat="server" Text="Lotto Book Actvation"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtLottoBookActvation" Text="0" runat="server" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label13" runat="server" Text="Canceled"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtLottoCancel" Text="0" runat="server" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label14" runat="server" Text="Return"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtLottoReturn" runat="server" Text="0" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label15" runat="server" Text="Payout"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtLottoPayout" Text="0" runat="server" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label1" runat="server" Text="Total WCLC"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalwclc" Text="0" runat="server" class="form-control pull-right" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label4" runat="server" Text="Amount Due"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtAmountDue" runat="server" Text="0" class="form-control pull-right" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label5" runat="server" Text="Books Issued"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtBookIssued" runat="server" Text="0" class="form-control pull-right" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label2" runat="server" Text="Old Balance"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtOldBalance" runat="server" Text="0" class="form-control pull-right" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label16" runat="server" Text="Paid"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtPaid" runat="server" Text="0" class="form-control pull-right" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label17" runat="server" Text="Toatl Online"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalOnline" runat="server" Text="0" class="form-control pull-right" onkeypress="return isNumberKey(event)" AutoPostBack="True" OnTextChanged="txtTotalOnline_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label18" runat="server" Text="Total Current Actvation"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalCurrentActivation" Text="0" runat="server" class="form-control pull-right" onkeypress="return isNumberKey(event)" AutoPostBack="True" OnTextChanged="txtTotalCurrentActivation_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label19" runat="server" Text="Online Cancellation"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtOnlineCancellation" Text="0" runat="server" class="form-control pull-right" onkeypress="return isNumberKey(event)" AutoPostBack="True" OnTextChanged="txtOnlineCancellation_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label20" runat="server" Text="Total Credit"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalCredit" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label21" runat="server" Text="Total By Back"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalByBack" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right" AutoPostBack="True" OnTextChanged="txtTotalByBack_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label22" runat="server" Text="Total Redeem"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtTotalRedeem" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right" AutoPostBack="True" OnTextChanged="txtTotalRedeem_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label6" runat="server" Text="Issued Book Available"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtIssuedBookAvailable" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right" AutoPostBack="True" OnTextChanged="txtIssuedBookAvailable_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label7" runat="server" Text="Stock In Hand(Non Actvated)"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtStockInHand" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label8" runat="server" Text="G"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtDiffAF" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label9" runat="server" Text="I"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtDiffBH" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label10" runat="server" Text="K"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtDiffCJ" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label11" runat="server" Text="N"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtDiffDM" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label12" runat="server" Text="P"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtDiffEO" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right allow_numeric"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label23" runat="server" Text="S"></asp:Label>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:TextBox ID="txtDiffRQ" runat="server" Text="0" onkeypress="return isNumberKey(event)" class="form-control pull-right"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <br />
                            <div class="col-lg-12" style="text-align: center;">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Submit" OnClick="btnSubmit_Click"></asp:Button>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12" style="overflow: auto;">
                                <asp:GridView ID="gvLottoInvoiceReport" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FromDate" HeaderText="FromDate" />
                                        <asp:BoundField DataField="ToDate" HeaderText="ToDate" />
                                        <asp:BoundField DataField="LottoSale" HeaderText="LottoSale" />
                                        <asp:BoundField DataField="LottoBookActvation" HeaderText="Lotto Book Actvation" />
                                        <asp:BoundField DataField="Canceled" HeaderText="Canceled" />
                                        <asp:BoundField DataField="LottoReturn" HeaderText="Lotto Return" />
                                        <asp:BoundField DataField="Payout" HeaderText="Payout" />
                                        <asp:BoundField DataField="TotalWCLC" HeaderText="TotalWCLC" />
                                        <asp:BoundField DataField="AmountDue" HeaderText="AmountDue" />
                                        <asp:BoundField DataField="BooksIssued" HeaderText="BooksIssued" />
                                        <asp:BoundField DataField="OldBalance" HeaderText="OldBalance" />
                                        <asp:BoundField DataField="Paid" HeaderText="Paid" />
                                        <asp:BoundField DataField="ToatlOnline" HeaderText="ToatlOnline" />
                                        <asp:BoundField DataField="TotalCurrentActvation" HeaderText="Total Current Actvation" />
                                        <asp:BoundField DataField="OnlineCancellation" HeaderText="Online Cancellation" />
                                        <asp:BoundField DataField="TotalCredit" HeaderText="Total Credit" />
                                        <asp:BoundField DataField="TotalByBack" HeaderText="Total ByBack" />
                                        <asp:BoundField DataField="TotalRedeem" HeaderText="Total Redeem" />
                                        <asp:BoundField DataField="IssuedBookAvailable" HeaderText="Issued Book Available" />
                                        <asp:BoundField DataField="StockInHand" HeaderText="StockInHand" />
                                        <asp:BoundField DataField="DiffG" HeaderText="DiffG" />
                                        <asp:BoundField DataField="DiffI" HeaderText="DiffI" />
                                        <asp:BoundField DataField="DiffK" HeaderText="DiffK" />
                                        <asp:BoundField DataField="DiffN" HeaderText="DiffN" />
                                        <asp:BoundField DataField="DiffP" HeaderText="DiffP" />
                                        <asp:BoundField DataField="DiffS" HeaderText="DiffS" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="box-footer">
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtFromDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode != 46 && charCode > 31
                && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }
    </script>
</asp:Content>
