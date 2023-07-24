<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="TobaccoStatus.aspx.cs" Inherits="IMS.EOD.TobaccoStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">

        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Tobacco Sale Status</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Tobacco Sales Status</h3>
                        </div>
                        <!-- /.box-header -->

                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblStartDate" runat="server" Text="Start Date : "></asp:Label>

                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtStartDate" runat="server" class="form-control pull-right"
                                                ClientIDMode="Static">
                                            </asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblEndDate" runat="server" Text="End Date : "></asp:Label>

                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtEndDate" runat="server" class="form-control pull-right"
                                                ClientIDMode="Static">
                                            </asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div style="margin-top: 18px">
                                        <asp:Button ID="btnView" runat="server" class="btn btn-primary"
                                            Text="View" onclick="btnView_Click"></asp:Button>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvStatus" runat="server" AutoGenerateColumns="false" class="table table-bordered">
                                    <columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <itemtemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pending Since">
                                            <itemtemplate>
                                                <asp:Label ID="lblPendingSince" runat="server" Text='<%# Eval("StrSaleDocDate") %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sales Doc No">
                                            <itemtemplate>
                                                <a id="alink" href='../EOD/Tobacco.aspx?vid=<%# Eval("SalesDocId") %>'>
                                                    <asp:Label ID="lblDocNo" runat="server" Text='<%# Eval("SaleDocNo") %>'></asp:Label>
                                                </a>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Site">
                                            <itemtemplate>
                                                <asp:Label ID="lblSite" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Qty">
                                            <itemtemplate>
                                                <asp:Label ID="lblTotQty" runat="server" Text='<%# Eval("TotalSoldQuantity") %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Amount">
                                            <itemtemplate>
                                                <asp:Label ID="lblTotAmt" runat="server" Text='<%# Eval("TotalAmount") %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <itemtemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("StrStatus") %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Initiated By">
                                            <itemtemplate>
                                                <asp:Label ID="lblInitBy" runat="server" Text='<%# Eval("InitiateBy") %>'></asp:Label>
                                            </itemtemplate>
                                        </asp:TemplateField>
                                    </columns>
                                    <emptydatatemplate>No Record Available</emptydatatemplate>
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
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtStartDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            //Date picker
            $('#txtEndDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>
