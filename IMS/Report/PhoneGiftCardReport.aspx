<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="PhoneGiftCardReport.aspx.cs" Inherits="IMS.Report.PhoneGiftCardReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <script src="../Scripts/commonReport.js"></script>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#fm_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#to_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <style type="text/css">
        .toggle.ios, .toggle-on.ios, .toggle-off.ios {
            border-radius: 20px;
        }

            .toggle.ios .toggle-handle {
                border-radius: 20px;
            }

        table > thead:first-child > tr:first-child > th {
            border-top: 2px solid #000000 !important;
            border-top: 0px !important;
        }

        .div1 {
            height: 450px;
            overflow: auto
        }

        table th {
            position: -webkit-sticky;
            position: sticky;
            top: 0;
        }

        .thead1 {
            border-top: 2px solid #000000 !important;
            background-color: #3c8dbc !important;
            color: #fff !important;
            text-align: center
        }

        .table-bordered1 thead tr th,
        .table-bordered1 tbody tr th,
        .table-bordered1 tfoot tr th,
        .table-bordered1 thead tr td,
        .table-bordered1 tbody tr td,
        .table-bordered1 tfoot tr td {
            border: 2px solid #000000 !important;
        }

        .tableAmount {
            text-align: right; /* Set the alignment to right */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Phone & Gift Card Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Phone & Gift Card Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-3">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-3">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-3">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-1">
                                        <div class="col-sm-10">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <table id="tblPhoneGiftCardMontlyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Site Name</th>
                                                <th class="thead1">Sum Of Price</th>
                                                <th class="thead1">Sum Of Activation Fee</th>
                                                <th class="thead1">Sum Of GST</th>
                                                <th class="thead1">Sum Of Quantity</th>
                                                <th class="thead1">Sum Of Total Price</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalPrice"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalActivationFee"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalGST"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalQuantity"></label>
                                                </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalTotalPrice"></label>
                                                </td>


                                            </tr>
                                        </tfoot>
                                    </table>

                                    <table id="tblPhoneGiftCardDailyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Date</th>
                                                <th class="thead1">Site Name</th>
                                                <th class="thead1">Item Name</th>
                                                <th class="thead1">Total Price</th>
                                                <th class="thead1">Total Activation Fee</th>
                                                <th class="thead1">Total GST</th>
                                                <th class="thead1">Total Quantity</th>
                                                <th class="thead1">Total Amount</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalPriceDaily"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalActivationFeeDaily"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalGSTDaily"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalQuantityDaily"></label>
                                                </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalTotalPriceDaily"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>

                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">

        const tblPhoneGiftCardMontlyReportBody = $('#tblPhoneGiftCardMontlyReport tbody');
        const tblPhoneGiftCardMontlyReport = $("#tblPhoneGiftCardMontlyReport");
        const tblPhoneGiftCardDailyReportBody = $('#tblPhoneGiftCardDailyReport tbody');
        const tblPhoneGiftCardDailyReport = $("#tblPhoneGiftCardDailyReport");

        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            SumOfTotalPrice: 0,
            SumOfTotalActivationFee: 0,
            SumOfTotalGST: 0,
            SumOfTotalQuantity: 0,
            SumOfTotalTotal: 0,


        };

        $(document).ready(function () {
            reset();
            showHideTables();
            toggle_Report();
        });

        function formatDate(date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }

        function bindTable() {
            let isChecked = $("#chkToggle").is(':checked');
            reset();
            var siteId = $("#ddlSite").val() || "";
            var empId = $("#ddlEmployee").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                isMonthly: isChecked,
                siteCode: siteId,
                empId: empId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'PhoneGiftCardReport.aspx/GetGiftAndPhoneCardReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblPhoneGiftCardMontlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfTotalPrice = parseFloat(GlbReport.SumOfTotalPrice) + parseFloat(item.SumOfTotalPrice);
                                        GlbReport.SumOfTotalActivationFee = parseFloat(GlbReport.SumOfTotalActivationFee) + parseFloat(item.SumOfTotalActivationFee);
                                        GlbReport.SumOfTotalGST = parseFloat(GlbReport.SumOfTotalGST) + parseFloat(item.SumOfTotalGST);
                                        GlbReport.SumOfTotalQuantity = parseFloat(GlbReport.SumOfTotalQuantity) + parseFloat(item.SumOfTotalQuantity);
                                        GlbReport.SumOfTotalTotal = parseFloat(GlbReport.SumOfTotalTotal) + parseFloat(item.SumOfTotalTotal);


                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalPrice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalActivationFee).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalGST).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalQuantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalTotal).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblPhoneGiftCardMontlyReportBody.append(row);
                                    });

                                    $("#lbl_SumOfTotalPrice").text(formatAmount(GlbReport.SumOfTotalPrice.toFixed(2)));
                                    $("#lbl_SumOfTotalActivationFee").text(formatAmount(GlbReport.SumOfTotalActivationFee.toFixed(2)));
                                    $("#lbl_SumOfTotalGST").text(formatAmount(GlbReport.SumOfTotalGST.toFixed(2)));
                                    $("#lbl_SumOfTotalQuantity").text(formatAmount(GlbReport.SumOfTotalQuantity.toFixed(2)));
                                    $("#lbl_SumOfTotalTotalPrice").text(formatAmount(GlbReport.SumOfTotalTotal.toFixed(2)));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblPhoneGiftCardMontlyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
                else {
                    $.ajax({
                        type: 'POST',
                        url: 'PhoneGiftCardReport.aspx/GetGiftAndPhoneCardReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblPhoneGiftCardDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfTotalPrice = parseFloat(GlbReport.SumOfTotalPrice) + parseFloat(item.SumOfTotalPrice);
                                        GlbReport.SumOfTotalActivationFee = parseFloat(GlbReport.SumOfTotalActivationFee) + parseFloat(item.SumOfTotalActivationFee);
                                        GlbReport.SumOfTotalGST = parseFloat(GlbReport.SumOfTotalGST) + parseFloat(item.SumOfTotalGST);
                                        GlbReport.SumOfTotalQuantity = parseFloat(GlbReport.SumOfTotalQuantity) + parseFloat(item.SumOfTotalQuantity);
                                        GlbReport.SumOfTotalTotal = parseFloat(GlbReport.SumOfTotalTotal) + parseFloat(item.SumOfTotalTotal);

                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.StrTransactionDate + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td>' + item.ItemId + '</td>' +
                                            '<td class="tableAmount">' + item.SumOfTotalPrice.toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalActivationFee).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalGST).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalQuantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalTotal).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblPhoneGiftCardDailyReportBody.append(row);
                                    });
                                    $("#lbl_SumOfTotalPriceDaily").text(formatAmount(GlbReport.SumOfTotalPrice.toFixed(2)));
                                    $("#lbl_SumOfTotalActivationFeeDaily").text(formatAmount(GlbReport.SumOfTotalActivationFee.toFixed(2)));
                                    $("#lbl_SumOfTotalGSTDaily").text(formatAmount(GlbReport.SumOfTotalGST.toFixed(2)));
                                    $("#lbl_SumOfTotalQuantityDaily").text(formatAmount(GlbReport.SumOfTotalQuantity.toFixed(2)));
                                    $("#lbl_SumOfTotalTotalPriceDaily").text(formatAmount(GlbReport.SumOfTotalTotal.toFixed(2)));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblPhoneGiftCardDailyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
            }
        }
        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }

        function reset() {

            $("#lbl_SumOfTotalPrice").text('');
            $("#lbl_SumOfTotalActivationFee").text('');
            $("#lbl_SumOfTotalGST").text('');
            $("#lbl_SumOfTotalQuantity").text('');
            $("#lbl_SumOfTotalTotalPrice").text('');

            GlbReport = {
                SumOfTotalPrice: 0,
                SumOfTotalActivationFee: 0,
                SumOfTotalGST: 0,
                SumOfTotalQuantity: 0,
                SumOfTotalTotal: 0,


            };
        }

        function toggle_Report() {

            tblPhoneGiftCardDailyReportBody.empty();
            tblPhoneGiftCardMontlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblPhoneGiftCardDailyReport.hide();
                tblPhoneGiftCardMontlyReport.show();
            } else {
                tblPhoneGiftCardMontlyReport.hide();
                tblPhoneGiftCardDailyReport.show();
            }
        }

    </script>
</asp:Content>
