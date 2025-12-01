<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="VendorPayment.aspx.cs" Inherits="IMS.EOD.VendorPayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Vendor Payment</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Voucher No</b></i></span>
                                    <asp:TextBox ID="txtVNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group date">
                                    <span class="input-group-addon">Voucher Date <span style="color:red">*</span></span>
                                    <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static" Enabled="false"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Bank<span style="color:red">*</span></i></span>
                                    <asp:DropDownList ID="ddlBank" runat="server" class="form-control"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Local Vendor<span style="color:red">*</span></i></span>
                                    <asp:DropDownList ID="ddlVendor" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlVendor_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Cheque No<span style="color:red">*</span></i></span>
                                    <asp:TextBox ID="txtCheque" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon">Cheque Date<span style="color:red">*</span></span>
                                    <asp:TextBox ID="txtToDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:DataList ID="dlforms" runat="server" RepeatColumns="4">
                                    <ItemTemplate>
                                        <table style="border-color: #63AA30;" border="1">
                                            <tr>
                                                <td width="100px" style="border: 0px; padding-left: 5px;">
                                                    <asp:CheckBox ID="chkRow" runat="server" Font-Bold="true" Text='<%#Eval("InvoiceNo")%>' AutoPostBack="true" OnCheckedChanged="chkRow_CheckedChanged" />
                                                </td>
                                                <td width="120px" style="border: 0px">
                                                    <asp:Label ID="lblCDate" runat="server" Text='<%#Eval("InvoiceDate")%>'></asp:Label>
                                                </td>
                                                <td width="80px" style="border: 0px">
                                                    <asp:Label ID="lblCAmount" runat="server" Text='<%#Eval("InvoiceTotalAmount")%>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Amount<span style="color:red">*</span></i></span>
                                    <asp:TextBox ID="txtAmount" runat="server" class="form-control" Text="0.00" Style="text-align: right; padding-right: 10px;" AutoPostBack="true" OnTextChanged="txtAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-8">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Particular<span style="color:red">*</span></i></span>
                                    <asp:TextBox ID="txtParticular" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>GST<span style="color:red">*</span></i></span>
                                    <asp:TextBox ID="txtGST" runat="server" class="form-control" Text="0.00" Style="text-align: right; padding-right: 10px;" AutoPostBack="true" OnTextChanged="txtAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>PST<span style="color:red">*</span></i></span>
                                    <asp:TextBox ID="txtPST" runat="server" class="form-control" Text="0.00" Style="text-align: right; padding-right: 10px;" AutoPostBack="true" OnTextChanged="txtAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Net Amount<span style="color:red">*</span></i></span>
                                    <asp:TextBox ID="txtNetAmt" runat="server" class="form-control" Text="0.00" Style="text-align: right; padding-right: 10px;" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-12">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Upload File<span style="color:red">*</span></i></span>
                                    <asp:FileUpload ID="flUploadImage" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;"></asp:FileUpload>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <asp:HiddenField ID="hfSNo2" runat="server"></asp:HiddenField>
                            <asp:Button ID="btnCreate" runat="server" Text="Create Payment" CssClass="btn btn-primary" OnClick="btnCreate_Click" />
                            <asp:Button ID="btnUpdate" runat="server" Text="Update Card" OnClick="btnUpdate_Click" CssClass="btn btn-success" Style="display: none;" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete Card" OnClick="btnDelete_Click" CssClass="btn btn-danger" Style="display: none;" OnClientClick="return confirm('Are You Sure Want To Delete The Record...!');" />
                        </div>
                        <br />
                        <br />
                    </div>
                    <div class="box-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvVendor" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered"
                                ShowFooter="true" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvVendor_SelectedIndexChanged">
                                <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Voucher No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVNo" runat="server" Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                            <asp:HiddenField ID="hfSNo" runat="server" Value='<%# Eval("SNo") %>' />
                                            <asp:HiddenField ID="hfSite" runat="server" Value='<%# Eval("SiteId") %>' />
                                            <asp:HiddenField ID="hfVendor" runat="server" Value='<%# Eval("Vendor") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Voucher Date" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVDate" runat="server" Text='<%# Eval("VoucherDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Bank" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVBank" runat="server" Text='<%# Eval("Bank") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vendor" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVVendor" runat="server" Text='<%# Eval("VendorNm") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cheque No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChequeNo" runat="server" Text='<%# Eval("ChequeNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cheque Date" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChequeDate" runat="server" Text='<%# Eval("ChequeDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChequeAmt" runat="server" Text='<%# Eval("Amount") %>' Style="text-align: right;"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GST" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgGst" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PST" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgPst" runat="server" Text='<%# Eval("PST") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Net Amtount" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgNetAmt" runat="server" Text='<%# Eval("NetAmount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Particular" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVParti" runat="server" Text='<%# Eval("Particular") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="Invoice" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVInv" runat="server" Text='<%# Eval("InvNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Uploaded File" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <a id="fulink" href='../../FileUpload/<%# Eval("EXPLink") %>' target="_blank">
                                                <asp:Label ID="lblFileName" runat="server" Text="View File"></asp:Label></a>
                                            <asp:HiddenField ID="hfLink" runat="server" Value='<%# Eval("EXPLink") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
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
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
