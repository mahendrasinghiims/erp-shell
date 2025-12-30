<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AudtUberSale.aspx.cs" Inherits="IMS.Audit.AudtUberSale" %>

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

            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <a href="DEOAudit.aspx">Uber Sale List</a>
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
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b8" runat="server" style="color: red; font-size: 14px">*</b> Uber Sale Form EOD Reconcillation</span>
                                        <asp:TextBox ID="txtUberSaleReco" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txtUberSaleReco_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b9" runat="server" style="color: red; font-size: 14px">*</b>Uber Sale From Portal</span>
                                        <asp:TextBox ID="txtUberSaleportal" Text="0" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtUberSaleportal_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">Difference
                                        </span>
                                        <asp:TextBox ID="txtDifference" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b5" runat="server" style="color: red; font-size: 14px">*</b>Uber Settlement</span>
                                        <asp:TextBox ID="txtUberSettlement" runat="server" Text="0" class="form-control pull-right" AutoPostBack="True" OnTextChanged="txtUberSettlement_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b6" runat="server" style="color: red; font-size: 14px">*</b> Difference In Settlement</span>
                                        <asp:TextBox ID="txtDiffInsettlement" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b1" runat="server" style="color: red; font-size: 14px">*</b> Entry Date</span>
                                        <asp:TextBox ID="txtEntryDate" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>

                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Return/Forward To</span>
                                        <asp:DropDownList ID="ddlForwardTo" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="DEO"></asp:Label><br />
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>

                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Save" OnClick="btnSubmit_Click" ValidationGroup="save"></asp:Button>
                                <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                    Text="Approved" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;              
                 <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                     Text="Forward" OnClick="btnForwardToManagement_Click"></asp:Button>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-header with-border" style="color: #00C0EF">
                                        <h3 class="box-title">Conversation On Uber Sales</h3>
                                    </div>
                                    <div style="height: 150px; width: 100%; overflow: scroll;">
                                        <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                            class="table table-bordered" ShowHeader="true">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIconsno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Forwarded By" DataField="ForwardedBy" />
                                                <asp:BoundField HeaderText="Forwarded To" DataField="ForwardedTo" />
                                                <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                                                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                            </div>

                            <div class="col-md-12">
                                <asp:GridView ID="grdUberSalelist" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                    AllowPaging="True" OnPageIndexChanging="grdUberSalelist_PageIndexChanging">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Uber Sale Form EOD Reconcillation">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUberSaleFormEODReconcillation" runat="server" Text='<%# Eval("UberSalefromReconcillation") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Uber Sale From Portal">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUberSaleFromPortal" runat="server" Text='<%# Eval("UberSaleFromPortal") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDifference" runat="server" Text='<%# Eval("UberSaleDiff") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Uber Settlement" DataField="UberSettlement" />
                                        <asp:BoundField HeaderText=" Difference In Settlement" DataField="DiffSettlement" />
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
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
