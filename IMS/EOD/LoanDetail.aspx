<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="LoanDetail.aspx.cs" Inherits="IMS.EOD.LoanDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Loan Accounts</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-2">
                                    <h3 class="box-title" style="padding: 4%;">Loan Accounts</h3>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Entry Date :</span>
                                        <asp:TextBox ID="txtEntryDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Consultant Name</span>
                                        <asp:DropDownList ID="ddlConsultantName" runat="server" AutoPostBack="True" class="form-control"
                                            OnSelectedIndexChanged="ddlConsultantName_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Loan Amount</span>
                                        <asp:TextBox ID="txtloanamount" runat="server" class="form-control" ReadOnly="true" Text="0"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Discount</span>
                                        <asp:TextBox ID="txtdiscount" runat="server" class="form-control" ReadOnly="true" Text="0"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Final Total</span>
                                        <asp:TextBox ID="txtFinalTotal" runat="server" class="form-control" ReadOnly="true" Text="0" ></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total Paid</span>
                                        <asp:TextBox ID="txtTotalPaid" runat="server" class="form-control" ReadOnly="true" Text="0"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total Balance</span>
                                        <asp:TextBox ID="txtTotalBalance" runat="server" class="form-control" ReadOnly="true" Text="0"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Remark</span>
                                        <asp:TextBox ID="txtRemark" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <span class="input-group-addon" style="text-align: left;">Client Payment Details</span>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Client Name</span>
                                        <asp:DropDownList ID="ddlClient" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlClient_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Date :</span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Amount</span>
                                        <asp:TextBox ID="txtAmount" runat="server" class="form-control" Text="0"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Paid To</span>
                                        <asp:TextBox ID="txtPaidTo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Mode Of Payment</span>
                                        <asp:DropDownList ID="ddlmode" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Remark</span>
                                        <asp:TextBox ID="txtpaymentRematk" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <asp:FileUpload ID="filedata" runat="server" />
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                        Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                                </div>

                            </div>
                            <div  class="col-md-12">
                                <asp:GridView ID="gvClintList" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                OnRowCommand="gvClintList_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="#">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%# Container.DataItemIndex %>'>Select</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ClientID" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoanDetailID" runat="server" Text='<%# Eval("LoanDetailID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consultant Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblconsultantName" runat="server" Text='<%# Eval("ConsultantName") %>'></asp:Label>
                                            <asp:Label ID="lblLoanId" runat="server" Text='<%# Eval("LoanId") %>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblMODID" runat="server" Text='<%# Eval("MODID") %>' Visible="false"></asp:Label>  
                                            <asp:Label ID="lblConsultantId" runat="server" Text='<%# Eval("ConsultantId") %>' Visible="false"></asp:Label>  
                                            <asp:Label ID="lblClientID" runat="server" Text='<%# Eval("ClientID") %>' Visible="false"></asp:Label>  
                                        </ItemTemplate>
                                    </asp:TemplateField>     
                                     <asp:TemplateField HeaderText="Client First Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblClientFirstName" runat="server" Text='<%# Eval("ClientFirstName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Loan Amount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCharges" runat="server" Text='<%# Eval("Charges") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="FinalCharges">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFinalCharges" runat="server" Text='<%# Eval("FinalCharges") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ClientDiscount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblClientDiscount" runat="server" Text='<%# Eval("ClientDiscount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="TransactionDate">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransactionDate" runat="server" Text='<%# Eval("TransactionDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                  <asp:TemplateField HeaderText="Mode">
                                        <ItemTemplate>
                                            <asp:Label ID="lblModeOfPaymentName" runat="server" Text='<%# Eval("MOP") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PaymentAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPaymentAmount" runat="server" Text='<%# Eval("PaymentAmount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PaidTo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPaidTo" runat="server" Text='<%# Eval("PaidTo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--  <asp:TemplateField HeaderText="ClientDiscount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblClientDiscount" runat="server" Text='<%# Eval("ClientDiscount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>  --%>                                 
                                </Columns>
                            </asp:GridView>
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
            $('#txtEntryDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
