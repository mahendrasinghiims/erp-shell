<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="TenderDetailsNew.aspx.cs" Inherits="IMS.EOD.TenderDetailsNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        function validateDecimal(input) {
            // Replace any non-digit characters with an empty string
            input.value = input.value.replace(/[^0-9.]/g, '');

            // Split the value by decimal point
            let parts = input.value.split('.');

            // Check if there are more than one decimal points
            if (parts.length > 2) {
                input.value = parts[0] + '.' + parts.slice(1).join('');
            }

            // Check if the number has more than two decimal places
            if (parts.length === 2 && parts[1].length > 2) {
                input.value = parts[0] + '.' + parts[1].slice(0, 2);
            }
        }
        function validateDecimalWithNeg(input) {
            // Replace any non-digit or non-minus characters with an empty string
            input.value = input.value.replace(/[^0-9.-]/g, '');

            // Split the value by decimal point
            let parts = input.value.split('.');

            // Check if there are more than one decimal points
            if (parts.length > 2) {
                input.value = parts[0] + '.' + parts.slice(1).join('');
            }

            // Check if the number has more than two decimal places
            if (parts.length === 2 && parts[1].length > 2) {
                input.value = parts[0] + '.' + parts[1].slice(0, 2);
            }
        }
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale</li>
        </ol>
        <div class="row" >
            <div class="col-md-12">
                <div class="box box-primary">
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                            <ItemTemplate>
                                <table class="table">
                                    <tr>
                                        <td colspan="2">
                                            <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <!-- /.box-header -->
                    <div class="box-body" id="form" runat="server">
                        <div class="col-md-12">
                            <div class="col-md-1">NOTE:</div>
                            <div class="col-md-3">Enter Negative Entry in Negative</div>
                            <div class="col-md-3">Enter Positive Entry in Positive</div>
                        </div>
                        <div class="col-md-12">
                            <br />
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 600px;">
                                <div class="col-md-5">
                                    <div class="col-md-12">
                                        <asp:Label ID="Label1" runat="server" Text="PDI Sales Report"></asp:Label>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6" style="pointer-events: none">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                         <div class="input-group">
                                            <span class="input-group-addon"><i>Tobacco Sales</i></span>
                                            <asp:TextBox ID="txtTobaccosale" runat="server" class="form-control ttl2"
                                                Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtTobaccosale_TextChanged"  oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i><b>Total Pos Dept Sales</b></i></span>
                                            <asp:TextBox ID="txtTotalPosSale" runat="server" class="form-control ttl2"
                                                Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtTotalPosSale_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Taxes</i></span>
                                            <asp:TextBox ID="txttaxes" runat="server" class="form-control ttl "
                                                Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txttaxes_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Services</i></span>
                                            <asp:TextBox ID="txtServices" runat="server" class="form-control ttl"
                                                Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtServices_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Lottery Winners</i></span>
                                            <asp:TextBox ID="txtlottrywinners" runat="server" class="form-control ttl"
                                                Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtlottrywinners_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Fuel Sale</i></span>
                                            <asp:TextBox ID="txtfuelsale" runat="server" class="form-control ttl" Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtfuelsale_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Credit/Debit Cards</i></span>
                                            <asp:TextBox ID="txtcreditdebitcards" runat="server" class="form-control ttl" Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtcreditdebitcards_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>AM Cash</i></span>
                                            <asp:TextBox ID="txtamcash" runat="server" class="form-control ttl" Text="0" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtamcash_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Total POS Dpt Sls+Taxes-Services-Lottery Winners</i></span>
                                            <asp:TextBox ID="txtTotalPOS" runat="server" class="form-control ttl" Text="0" Style="text-align: right;"  ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Day Difference</i></span>
                                            <asp:TextBox ID="txtdaydiff" runat="server" class="form-control ttl" Text="0" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Total Store Sales & Tax(73% Of Tobacco)</i></span>
                                            <asp:TextBox ID="txtTotalStore" runat="server" class="form-control ttl" Text="0" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-7">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <table class="table">
                                                <tr>
                                                    <th style="width: 200px; background-color: #DEB886;">Settlement Advise
                                                    </th>
                                                    <th style="width: 100px; text-align: right; background-color: #DEB886;"></th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Customer Invoice</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtCustomerInvoice" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtCustomerInvoice_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Fuel Sale</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTfuelSale" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtTfuelSale_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Card Reimbursements</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtcardreimbt" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtcardreimbt_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Other Credit(Entry will be negative)</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtOtherCredit" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtOtherCredit_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Fair Share(Enter the figures if negative or positive)</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtfairshare" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtfairshare_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Other Debit</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtotherdebit" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtotherdebit_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Credit/Debit Memo(Enter the figures if negative or positive)</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtSettlementCreditDebit" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtSettlementCreditDebit_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Final Settlement</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtfinalSettlement" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Tobacco Sales Weekly Invoice 27% of daily Salies</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTobaccoSaleWeeklyInv" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Push or Pull</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtPushPull" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                        <div class="col-md-6">
                                            <table class="table">
                                                <tr>
                                                    <th style="width: 200px; background-color: #DEB886;">Settlement
                                                    </th>
                                                    <th style="width: 100px; text-align: right; background-color: #DEB886;"></th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Shell Weaver Park</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtShellWeaver" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtShellWeaver_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Shell College Park</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtcollagepark" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtcollagepark_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Shell West</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtShellWest" class="form-control ttltender" runat="server" Text="0" AutoPostBack="True" OnTextChanged="txtShellWest_TextChanged" oninput="validateDecimalWithNeg(this)"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td>
                                                        <span>Total Settlement</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTotal" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table class="table" style="display:none;">
                                                <tr>
                                                    <th style="width: 200px; background-color: #DEB886;">Difference
                                                    </th>
                                                    <th style="width: 100px; text-align: right; background-color: #DEB886;"></th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Sales Difference</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtsalediff" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Fuel Sale Difference</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtFuelSaleDiff" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Card Differene</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtCardDifference" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Difference In Settlement</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtDiffInSettlement" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                                <div class="clearfix">&nbsp;</div>
                                <div class="col-md-12">
                                    <div class="col-md-4">
                                        <asp:FileUpload ID="flUploadImage" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;"></asp:FileUpload>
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

                            </asp:Panel>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Comment"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                                <div class="clearfix"></div>
                                <br />
                            </div>
                            <div class="clearfix"></div>
                            <div class="col-md-4" style="margin-left: 1%">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" OnClick="btnSubmit_Click" Text="Submit"></asp:Button>
                            </div>
                            <div class="col-md-4">
                                <asp:Label ID="lblMsg" runat="server"></asp:Label>
                            </div>
                            <div class="clearfix"></div>
                            <br />
                        </div>
                        <br />
                        <br />
                        <div class="col-md-12">
                            <div class="col-md-4">
                                <asp:Label ID="Label3" runat="server" Text="From Date : "></asp:Label>
                                <div class="input-group date">
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    <asp:TextBox ID="txtFromdate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <asp:Label ID="Label4" runat="server" Text="To Date: "></asp:Label>
                                <div class="input-group date">
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4"><br />
                                <asp:Button ID="btnSearch" runat="server" class="btn btn-primary" OnClick="btnSearch_Click" Text="Search"></asp:Button>
                            </div>
                        </div>
                        <div class="clearfix">&nbsp;</div>
                        <div class="col-md-12" style="overflow: auto;">
                            <asp:GridView ID="gdvTender" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped" OnRowCommand="gdvTender_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="ID">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%#Eval("TenderNewID")%>' CommandName="select" Text='<%#Eval("TenderNewID") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="TransactionDate">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransactionDate" runat="server" Text='<%# Eval("SaleDocDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Tobacco Sale" DataField="TobaccoSale" />
                                    <asp:BoundField HeaderText="Total POS Dept" DataField="TotalPOSDept" />                                    
                                    <asp:BoundField HeaderText="Total Store Sale Tax" DataField="TotalStoreSaleTax" />
                                    <asp:BoundField HeaderText="CustomerInvoice" DataField="CustomerInvoice" />
                                    <asp:BoundField HeaderText="Fuel Sale" DataField="FuelSale" />
                                    <asp:BoundField HeaderText="TFuelSale" DataField="TFuelSale" />
                                    <asp:BoundField HeaderText="CreditDebitCard" DataField="CreditDebitCard" />
                                    <asp:BoundField HeaderText="Card Reimbursement" DataField="CardReimbursement" />
                                    <asp:BoundField HeaderText="Fair Share" DataField="FairShare" />
                                    <asp:BoundField HeaderText="Settlement Debit/Credit" DataField="SettlementDebitCredit" />
                                    <asp:BoundField HeaderText="Tobacco Sale Weekly Inv" DataField="TobaccoSaleWeeklyInv" />
                                    <asp:BoundField HeaderText="Push Pull" DataField="PushPull" />  
                                    <asp:BoundField HeaderText="AMCash" DataField="AMCash" />
                                    <asp:TemplateField HeaderText="Total Pos Sale">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFuelSaleAmount" runat="server" Text='<%# Eval("TotalPosSale") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Taxes">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFuelSaleQuantity" runat="server" Text='<%# Eval("Taxes") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Services" DataField="Services" />                         
                                    <asp:BoundField HeaderText="DayDifference" DataField="DayDifference" />                                
                                    <asp:BoundField HeaderText="Other Credit" DataField="OtherCredit" />                                    
                                    <asp:BoundField HeaderText="Other Debit" DataField="OtherDebit" />  
                                    <asp:BoundField HeaderText="Lottery Winner" DataField="LotteryWinner" />
                                    <asp:BoundField HeaderText="FInal Settlement" DataField="FInalSettlement" />
                                    <asp:BoundField HeaderText="Sales Difference" DataField="SalesDifference" />
                                    <asp:BoundField HeaderText="Fuel Sale Difference" DataField="FuelSaleDifference" />
                                    <asp:BoundField HeaderText="Card Difference" DataField="CardDifference" />
                                    <asp:BoundField HeaderText="Difference In Settlement" DataField="DifferenceInSettlement" />                           
                                    
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtFromdate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <asp:HiddenField ID="hdnTenderId" runat="server" Value="0" />
</asp:Content>
