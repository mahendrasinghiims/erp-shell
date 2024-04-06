<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ClientMaster.aspx.cs" Inherits="IMS.Master.ClientMaster" %>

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
                <li class="active">Country</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Client Master</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4" style="display: none;">
                                    <div class="input-group">
                                        <span class="input-group-addon">Client Id</span>
                                        <asp:TextBox ID="txtConsultantId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Consultant Name</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlconsultant" runat="server" class="select2 form-control custom-select"></asp:DropDownList>
                                    </div>
                                </div>
                                    <br /><br />
                                <div class="col-sm-12">
                                    <label class="col-sm-1 col-form-label" style="padding: 0">First Name</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtFirstName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Last Name</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtLastName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Education</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtEducation" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br /><br />    <br /><br />
                                <div class="col-sm-12">
                                    <label class="col-sm-1 col-form-label" style="padding: 0">I E L T S</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtielts" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Visa Type</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtVisaType" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Visa Scheme</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtVisaScheme" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br /><br />    <br /><br />
                                <div class="col-sm-12">
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Loan Amount</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtCharge" runat="server" class="form-control" Text="0"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Final Charges</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtFinalCharge" runat="server" class="form-control" Text="0"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Discount</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="txtDiscont" runat="server" class="form-control" Text="0"></asp:TextBox>
                                    </div>
                                </div>
                                <%--<div class="row" id="dvRow2">
                                    <label class="col-sm-1 col-form-label" style="padding: 0">Upload File</label>
                                    <div class="col-sm-4">
                                        <input type="file" class="form-control-file" id="gstFile" />

                                    </div>
                                    <div>
                                        <a id="gst_FileName" href="#"></a>
                                    </div>
                                </div>--%>
                                <br />
                            </div>
                            <div class="box-footer">
                                <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary pull-left"
                                    OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                                    Style="display: none;"></asp:Button>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                                    OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                                &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                            </div>
                            <asp:GridView ID="gvCountry" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                OnRowCommand="gvCountry_RowCommand">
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
                                            <asp:Label ID="lblClientID" runat="server" Text='<%# Eval("ClientID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consultant Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblconsultantName" runat="server" Text='<%# Eval("ConsultantName") %>'></asp:Label>
                                            <asp:Label ID="lblConsultantId" runat="server" Text='<%# Eval("ConsultantID") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>     
                                     <asp:TemplateField HeaderText="Client First Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblClientFirstName" runat="server" Text='<%# Eval("ClientFirstName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Client Last Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblClientLastName" runat="server" Text='<%# Eval("ClientLastName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Education">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEducation" runat="server" Text='<%# Eval("Education") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="IELTS">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIELTS" runat="server" Text='<%# Eval("IELTS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Visa Type">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisaType" runat="server" Text='<%# Eval("VisaType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="VisaScheme">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisaScheme" runat="server" Text='<%# Eval("VisaScheme") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Charges">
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
                                </Columns>
                            </asp:GridView>
                        </form>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>

