<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="C-StoreNew.aspx.cs" Inherits="IMS.EOD.C_StoreNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale</li>
        </ol>
        <div class="row" id="form" runat="server">
            <div class="col-md-12">
                <div class="box box-primary">
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <br />
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 1200px;">
                                <div class="col-md-5">
                                    <div class="col-md-6">
                                        <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6" style="pointer-events: none">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                                OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <%--</div>--%>
                                    <%--<div class="col-md-6">
                            <asp:Label ID="lblDocNo" runat="server" Text="Total Merchandiser Sale : "></asp:Label>
            <asp:TextBox ID="txtTotalMerchSale" runat="server" class="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                            <asp:Label ID="Label1" runat="server" Text="Total Fuel Sale : "></asp:Label>
            <asp:TextBox ID="txtTotalFuelSale" runat="server" class="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                            </div>--%>
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>C-Store
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtCStore" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="font-weight: bold; text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tobacco
                                            Sale</i></span>
                                            <asp:TextBox ID="txtTobacco" runat="server" class="form-control" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>


                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Lotto
                                            Sale</i></span>
                                            <asp:TextBox ID="txtLotto" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>

                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Scratch & Win</i></span>
                                            <asp:TextBox ID="txtScratchandWin" runat="server" class="form-control" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>

                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Milk
                                            Sale</i></span>
                                            <asp:TextBox ID="txtMilkSale" runat="server" class="form-control" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>

                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;WWF
                                            Sale</i></span>
                                            <asp:TextBox ID="txtWWF" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>

                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;PhoneCard
                                            Sale</i></span>
                                            <asp:TextBox ID="txtPhoneCardSale" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;GiftCard
                                            Sale</i></span>
                                            <asp:TextBox ID="txtGiftCardSale" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Activation
                                            Fee</i></span>
                                            <asp:TextBox ID="txtActivationFee" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>

                                        <%--<div class="input-group">
                                    <span class="input-group-addon"><i>Deposite & Levies</i></span>
                                    <asp:TextBox ID="txtDNL" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>--%>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;E-Cigarette Sale</i></span>
                                            <asp:TextBox ID="txtCigrate" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group"  style="display:none;">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Other
                                            Sale</i></span>
                                            <asp:TextBox ID="txtOther" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>Total All Categories</b></i></span>
                                            <asp:TextBox ID="txtTotAllCat" runat="server" class="form-control" ReadOnly="true"
                                                Text="0.000" Style="font-weight: bold; text-align: right;"></asp:TextBox>
                                        </div>
                                        <br />
                                        <br />

                                    </div>
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Attendance</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvCS4" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="&nbsp;&nbsp;Employee Name" HeaderStyle-Width="300">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDocNm4" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                        <ItemTemplate>
                                                            <div class="form-group has-success" id="dvattendance" runat="server" style="display: none;">
                                                                <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                            </div>
                                                            <div class="form-group has-error" id="dvattendancew" runat="server" style="display: none;">
                                                                <label class="control-label" for="inputSuccess"><i class="fa fa-warning"></i></label>
                                                            </div>
                                                            <asp:HiddenField ID="hfEmpId" runat="server" Value='<%# Eval("EmpId") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>

                                        </div>
                                    </div>
                                    <br />
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Pending Invoice</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="grdPendingInvoices" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="File Name">
                                                        <ItemTemplate>
                                                            <a id="alink" href='../EOD/Invoice.aspx?date=<%# Eval("StrInitDate")%>&file=<%# Eval("PhysicalName")%>&EODFileID=<%# Eval("EODFileID")%>'>
                                                                <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                            </a>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInitDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Monthly Invoice</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvMonthly" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="File Name">
                                                        <ItemTemplate>
                                                            <a id="alink" href='../EOD/Invoice.aspx?date=<%# Eval("StrReceiptDate")%>&file=<%# Eval("InvoiceFileName")%>&EODFileID=<%# Eval("EODFileID")%>'>
                                                                <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("InvoiceFileName") %>'></asp:Label>
                                                            </a>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrReceiptDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Credit Invoice</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvCreditReturn" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="File Name">
                                                        <ItemTemplate>
                                                            <%--<a id="alink" href='../EOD/Invoice.aspx?date=<%# Eval("StrInitDate")%>&file=<%# Eval("PhysicalName")%>&EODFileID=<%# Eval("EODFileID")%>'>--%>
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                            <%--</a>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInitDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Return Invoice</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvReturnInvoice" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="File Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInitDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Fuel Invoice</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvFuelInvoice" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="File Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("FileName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="clear"></div>
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Other Invoice</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvOtherinvoice" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="File Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInitDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="clear"></div>
                                    <div class="input-group">
                                        <div class="col-md-12" style="text-align: left;">
                                            <span><b>Sales Entry Status</b></span>
                                        </div>
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvSaleEntry" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblentrysno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Form Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("Date") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                </Columns>
                                            </asp:GridView>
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
                                                        <asp:TextBox ID="txtCustomerInvoice" class="form-control ttltender" runat="server" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Fuel Sale</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTfuelSale" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Card Reimbursements</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtcardreimbt" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Other Credit</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtOtherCredit" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Fair Share</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtfairshare" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Other Debit</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtotherdebit" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Settlement Credit/Debit</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtSettlementCreditDebit" class="form-control ttltender" runat="server" Text="0" ReadOnly="true"></asp:TextBox>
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
                                            </table>
                                        </div>
                                        <div class="col-md-6">
                                            <table class="table">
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

                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div id="dvApp" runat="server">                                            
                                            <div>
                                                <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                                <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine"
                                                    Style="width: 450px"></asp:TextBox>
                                            </div>                                            
                                        </div>
                                    </div>
                                    <div class="col-md-6">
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
                                                                <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                                            <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div align="center">
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Consolidate" OnClick="btnSubmit_Click"></asp:Button>
                                </div>
                            </asp:Panel>
                        </div>
                        <br />
                        <br />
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

        });
    </script>
</asp:Content>
