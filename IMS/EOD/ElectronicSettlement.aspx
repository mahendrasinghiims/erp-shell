<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ElectronicSettlement.aspx.cs" Inherits="IMS.EOD.ElectronicSettlement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
    <script type="text/jscript">
        $(document).ready(function () {
            // Function to allow only numbers in a textbox
            $("#ContentPlaceHolder1_txtsaleamt").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txtfees").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txttotalLoyalty").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txtdisInvoice").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txtOtherCredit").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txtOtherCharges").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txtCardReimb").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });

            $("#ContentPlaceHolder1_txttotalCollection").keypress(function (event) {
                var keycode = event.which;
                // Allow backspace, delete, tab, and arrows
                if (!(keycode >= 48 && keycode <= 57) && keycode !== 8 && keycode !== 46 && keycode !== 9 && (keycode < 37 || keycode > 40)) {
                    event.preventDefault();
                }
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Settlement Advise</li>
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Settlement Advise</h3>
                        </div>
                        <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                            <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                <ItemTemplate>
                                    <table class="table">
                                        <tr>
                                            <td colspan="2">
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </asp:DataList>
                        </asp:Panel>
                        <div class="col-md-12">
                            1.Settlement Advise
                        </div>
                        <div class="clearfix">&nbsp;</div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b1" runat="server" style="color: red; font-size: 14px">*</b> Entry Date</span>
                                        <asp:TextBox ID="txtEntryDate" runat="server" class="form-control pull-right" ClientIDMode="Static" AutoPostBack="True" OnTextChanged="txtEntryDate_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b8" runat="server" style="color: red; font-size: 14px">*</b> Fuel Sale$</span>
                                        <asp:TextBox ID="txtfuelsalep" runat="server" Text="0" ReadOnly="true" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b9" runat="server" style="color: red; font-size: 14px">*</b>Fuel Sale Liters </span>
                                        <asp:TextBox ID="txtfuelsalel" Text="0" runat="server" ReadOnly="true" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                2. Card Reimbursement
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Debit</span>
                                        <asp:TextBox ID="txtDebit" runat="server" Text="0" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b5" runat="server" style="color: red; font-size: 14px">*</b>Credit</span>
                                        <asp:TextBox ID="txtCredit" runat="server" Text="0" ReadOnly="true" class="form-control pull-right"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b4" runat="server" style="color: red; font-size: 14px">*</b>Total Debit/Credit</span>
                                        <asp:TextBox ID="txtTotaldb" runat="server" Text="0" ReadOnly="true" class="form-control pull-right"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b6" runat="server" style="color: red; font-size: 14px">*</b> Sale Amount</span>
                                        <asp:TextBox ID="txtsaleamt" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtsaleamt_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b3" runat="server" style="color: red; font-size: 14px">*</b>Fees</span>
                                        <asp:TextBox ID="txtfees" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtfees_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b2" runat="server" style="color: red; font-size: 14px">*</b>Total Loyalty</span>
                                        <asp:TextBox ID="txttotalLoyalty" runat="server" Text="0" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b7" runat="server" style="color: red; font-size: 14px">*</b> Total Settlement</span>
                                        <asp:TextBox ID="txtTotalSettlement" runat="server" Text="0" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b10" runat="server" style="color: red; font-size: 14px">*</b>Difference</span>
                                        <asp:TextBox ID="txtDifference" runat="server" Text="0" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                 <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b17" runat="server" style="color: red; font-size: 14px">*</b>Doc No</span>
                                        <asp:TextBox ID="txtDoc" runat="server" Text="0" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                3.Settlement Advise
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b11" runat="server" style="color: red; font-size: 14px">*</b>Gasoline/Diesel Invoice</span>
                                        <asp:TextBox ID="txtdisInvoice" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtdisInvoice_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b12" runat="server" style="color: red; font-size: 14px">*</b>Other Credits</span>
                                        <asp:TextBox ID="txtOtherCredit" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtOtherCredit_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b13" runat="server" style="color: red; font-size: 14px">*</b>Other Charges</span>
                                        <asp:TextBox ID="txtOtherCharges" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtOtherCharges_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b16" runat="server" style="color: red; font-size: 14px">*</b>Card Reimbursement</span>
                                        <asp:TextBox ID="txtCardReimb" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtCardReimb_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b14" runat="server" style="color: red; font-size: 14px">*</b>Total Collection/Credit</span>
                                        <asp:TextBox ID="txttotalCollection" runat="server" Text="0" CssClass="form-control" AutoPostBack="True" OnTextChanged="txttotalCollection_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b15" runat="server" style="color: red; font-size: 14px">*</b>Difference</span>
                                        <asp:TextBox ID="txtdiff" runat="server" Text="0" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">

                                <div class="col-md-4">
                                    <asp:FileUpload ID="flUploadImage" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;"></asp:FileUpload>
                                </div>
                                <div class="col-md-4">
                                    <asp:DropDownList ID="ddltype" runat="server">
                                        <asp:ListItem>Settlement Advise</asp:ListItem>
                                        <asp:ListItem>Combined Settlement Document</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click"></asp:Button>
                                </div>

                            </div>
                            <div class="col-md-12">
                                <div class="box-body table-responsive no-padding">
                                    <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="File Name">
                                                <ItemTemplate>
                                                    <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                        <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label></a>
                                                    <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemove" runat="server"
                                                        OnClientClick="return confirm('Do you want to delete?')"
                                                        Text="Delete" OnClick="DeleteCustomer" CommandName='<%# Eval("SaleLink")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                            </div>
                            
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12" style="overflow: auto;">
                                <asp:GridView ID="gdvElectronicSettlement" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped" OnRowCommand="gdvElectronicSettlement_RowCommand">
                                    <Columns>
                                       
                                        <asp:TemplateField HeaderText="ID">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName="select" Text='<%#Eval("ID") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="TransactionDate">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransactionDate" runat="server" Text='<%# Eval("TransactionDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="FuelSaleAmount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelSaleAmount" runat="server" Text='<%# Eval("FuelSaleAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="FuelSaleQuantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelSaleQuantity" runat="server" Text='<%# Eval("FuelSaleQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Debit" DataField="Debit" />
                                        <asp:BoundField HeaderText="Credit" DataField="Credit" />
                                        <asp:BoundField HeaderText="Total DebitCredit" DataField="TotalDebitCredit" />
                                        <asp:BoundField HeaderText="Sale Amount" DataField="SaleAmount" />
                                        <asp:BoundField HeaderText="Fees" DataField="Fees" />
                                        <asp:BoundField HeaderText="Total Loyalty" DataField="TotalLoyalty" />
                                        <asp:BoundField HeaderText="Total Settlement" DataField="TotalSettlement" />
                                        <asp:BoundField HeaderText="Card Difference" DataField="CardDifference" />
                                        <asp:BoundField HeaderText="Gasoline Invoice" DataField="GasolineInvoice" />
                                        <asp:BoundField HeaderText="Other Credit" DataField="OtherCredit" />
                                        <asp:BoundField HeaderText="Other Charge" DataField="OtherCharge" />
                                        <asp:BoundField HeaderText="Card Reimb" DataField="CardReimb" />
                                        <asp:BoundField HeaderText="Total Collection" DataField="TotalCollection" />
                                        <asp:BoundField HeaderText="Sett Difference" DataField="SettDifference" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtEntryDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
