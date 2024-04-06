<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="CashSettlementReport.aspx.cs" Inherits="IMS.Report.CashSettlementReport" %>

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
                <li class="active">Cash Settlement Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Cash Settlement Report</h3>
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
                                        <label for="Company" title="Company" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Site" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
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
                                    <table id="tblCashSettlementMonthlyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Year</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Site</th>
                                                <th class="thead1">Payment By</th>
                                                <th class="thead1">Sum Of Cash Recieved</th>
                                                <th class="thead1">Sum Of Available Cash To Deposit In Bank</th>
                                                <th class="thead1">Sum Of Actual Bank Deposit</th>
                                                <th class="thead1">Sum Of Cash Payout From Till</th>
                                                <th class="thead1">Sum Of Cash Payout From Drawer</th>
                                                <th class="thead1">Sum Of Cash Lotto Payout From Till</th>
                                                <th class="thead1">Sum Of Total Payout</th>
                                                <th class="thead1">Sum Of Cash Paid To Store Purchase</th>
                                                <th class="thead1">Sum Of Cash Paid To Employee Name</th>
                                                <th class="thead1">Sum Of Cash Paid To Employee</th>
                                                <th class="thead1">Sum Of Cash Paid To Management Name</th>
                                                <th class="thead1">Sum Of Cash Paid To Management</th>
                                                <th class="thead1">Sum Of Cash Short Added Change</th>
                                                <th class="thead1">Sum Of Total Cash Internal Paid</th>
                                                <th class="thead1">Sum Of Gift Certificate($)</th>
                                                <th class="thead1">Sum Of Grand Total Cash Paid</th>
                                                <th class="thead1">Sum Of Safe Drop</th>
                                                <th class="thead1">Sum Of Cash In Hand</th>
                                                <th class="thead1">Sum Of Difference</th>
                                                <th class="thead1">Sum Of Cash On Hand</th>
                                                <th class="thead1">Sum Of Other</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="5"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_MCashRecieved"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MAvailableCashToDepositInBank"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MActualBankDeposit"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashPayOutFromTill"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashPayoutFromDrawer"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashLottoPayOutFromTill"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalPayout"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashPaidToStorePurchase"></label>
                                                </td>
                                                <td>
                                                    <label id="lbl_MCashPaidToEmmployeeName"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashPaidToEmployee"></label>
                                                </td>
                                                <td>
                                                    <label id="lbl_MCashPaidToManagementName"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashPaidToManagement"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashShortAddedChange"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalInternalCashPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MGiftCertificateUSDollar"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MGrandTotalCashPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MToSafeDrop"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashInHand"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashOnHand"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MCashReceivedRentOther"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>

                                    <table id="tblCashSettlementDailyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Date</th>
                                                <th class="thead1">Site</th>
                                                <th class="thead1">Payment By</th>
                                                <th class="thead1">Cash Recieved</th>
                                                <th class="thead1">Available Cash To Deposit In Bank</th>
                                                <th class="thead1">Actual Bank Deposit</th>
                                                <th class="thead1">Cash Payout From Till</th>
                                                <th class="thead1">Cash Payout From Drawer</th>
                                                <th class="thead1">Cash Lotto Payout From Till</th>
                                                <th class="thead1">Total Payout</th>
                                                <th class="thead1">Cash Paid To Store Purchase</th>

                                                <th class="thead1">Cash Paid To Employee Name</th>
                                                <th class="thead1">Cash Paid To Employee</th>
                                                <th class="thead1">Cash Paid To Management Name</th>
                                                <th class="thead1">Cash Paid To Management</th>

                                                <th class="thead1">Cash Short Added Change</th>
                                                <th class="thead1">Total Cash Internal Paid</th>
                                                <th class="thead1">Gift Certificate($)</th>
                                                <th class="thead1">Grand Total Cash Paid</th>
                                                <th class="thead1">Safe Drop</th>
                                                <th class="thead1">Cash In Hand</th>
                                                <th class="thead1">Difference</th>
                                                <th class="thead1">Cash On Hand</th>
                                                <th class="thead1">Other</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_CashRecieved"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_AvailableCashToDepositInBank"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_ActualBankDeposit"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPayOutFromTill"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPayoutFromDrawer"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashLottoPayOutFromTill"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPayout"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToStorePurchase"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToEmmployeeName"></label>
                                                </td>
                                                <td>
                                                    <label id="lbl_CashPaidToEmployee"></label>
                                                </td>
                                                <td>
                                                    <label id="lbl_CashPaidToManagementName"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToManagement"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashShortAddedChange"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalInternalCashPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GiftCertificateUSDollar"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GrandTotalCashPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_ToSafeDrop"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashInHand"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Difference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashOnHand"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashReceivedRentOther"></label>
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

        const tblCashSettlementMonthlyReportBody = $('#tblCashSettlementMonthlyReport tbody');
        const tblCashSettlementMonthlyReport = $("#tblCashSettlementMonthlyReport");

        const tblCashSettlementDailyReportBody = $('#tblCashSettlementDailyReport tbody');
        const tblCashSettlementDailyReport = $("#tblCashSettlementDailyReport");
        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            SumOfCashRecieved: 0,
            SumOfAvailableCashToDepositInBank: 0,
            SumOfActualBankDeposit: 0,
            SumOfCashPayOutFromTill: 0,
            SumOfCashPayoutFromDrawer: 0,
            SumOfCashLottoPayOutFromTill: 0,
            SumOfTotalPayout: 0,
            SumOfCashPaidToStorePurchase: 0,
            SumOfCashPaidToEmployee: 0,
            SumOfCashPaidToManagement: 0,
            SumOfCashShortAddedChange: 0,
            SumOfTotalInternalCashPaid: 0,
            SumOfGiftCertificateUSDollar: 0,
            SumOfGrandTotalCashPaid: 0,
            SumOfToSafeDrop: 0,
            SumOfCashInHand: 0,
            SumOfDifference: 0,
            SumOfCashOnHand: 0,
            SumOfCashReceivedRentOther: 0,
        };
        $(document).ready(function () {
            reset();
            getCompantList();
            showHideTables();
            getCurrentMonthDateRange();
            toggle_Report();
        });
        $('#ddlCompany').change(function () {
            getSiteByCompany();
        });
        function bindTable() {

            let isChecked = $("#chkToggle").is(':checked');
            reset();
            var siteId = $("#ddlSite").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                isMonthly: isChecked,
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                if (isChecked) {
                    reset();
                    $.ajax({
                        type: 'POST',
                        url: 'CashSettlementReport.aspx/GetCashSettlementReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            reset();
                            tblCashSettlementMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfCashRecieved = parseFloat(GlbReport.SumOfCashRecieved) + parseFloat(item.SumOfCashRecieved);
                                        GlbReport.SumOfAvailableCashToDepositInBank = parseFloat(GlbReport.SumOfAvailableCashToDepositInBank) + parseFloat(item.SumOfAvailableCashToDepositInBank);
                                        GlbReport.SumOfActualBankDeposit = parseFloat(GlbReport.SumOfActualBankDeposit) + parseFloat(item.SumOfActualBankDeposit);
                                        GlbReport.SumOfCashPayOutFromTill = parseFloat(GlbReport.SumOfCashPayOutFromTill) + parseFloat(item.SumOfCashPayOutFromTill);
                                        GlbReport.SumOfCashPayoutFromDrawer = parseFloat(GlbReport.SumOfCashPayoutFromDrawer) + parseFloat(item.SumOfCashPayoutFromDrawer);
                                        GlbReport.SumOfCashLottoPayOutFromTill = parseFloat(GlbReport.SumOfCashLottoPayOutFromTill) + parseFloat(item.SumOfCashLottoPayOutFromTill);
                                        GlbReport.SumOfTotalPayout = parseFloat(GlbReport.SumOfTotalPayout) + parseFloat(item.SumOfTotalPayout);
                                        GlbReport.SumOfCashPaidToStorePurchase = parseFloat(GlbReport.SumOfCashPaidToStorePurchase) + parseFloat(item.SumOfCashPaidToStorePurchase);
                                        GlbReport.SumOfCashPaidToEmployee = parseFloat(GlbReport.SumOfCashPaidToEmployee) + parseFloat(item.SumOfCashPaidToEmployee);
                                        GlbReport.SumOfCashPaidToManagement = parseFloat(GlbReport.SumOfCashPaidToManagement) + parseFloat(item.SumOfCashPaidToManagement);
                                        GlbReport.SumOfCashShortAddedChange = parseFloat(GlbReport.SumOfCashShortAddedChange) + parseFloat(item.SumOfCashShortAddedChange);
                                        GlbReport.SumOfTotalInternalCashPaid = parseFloat(GlbReport.SumOfTotalInternalCashPaid) + parseFloat(item.SumOfTotalInternalCashPaid);
                                        GlbReport.SumOfGiftCertificateUSDollar = parseFloat(GlbReport.SumOfGiftCertificateUSDollar) + parseFloat(item.SumOfGiftCertificateUSDollar);
                                        GlbReport.SumOfGrandTotalCashPaid = parseFloat(GlbReport.SumOfGrandTotalCashPaid||0) + parseFloat(item.SumOfGrandTotalCashPaid);
                                        GlbReport.SumOfToSafeDrop = parseFloat(GlbReport.SumOfToSafeDrop) + parseFloat(item.SumOfToSafeDrop);
                                        GlbReport.SumOfCashInHand = parseFloat(GlbReport.SumOfCashInHand) + parseFloat(item.SumOfCashInHand);
                                        GlbReport.SumOfDifference = parseFloat(GlbReport.SumOfDifference||0) + parseFloat(item.SumOfDifference);
                                        GlbReport.SumOfCashOnHand = parseFloat(GlbReport.SumOfCashOnHand) + parseFloat(item.SumOfCashOnHand);
                                        GlbReport.SumOfCashReceivedRentOther = parseFloat(GlbReport.SumOfCashReceivedRentOther) + parseFloat(item.SumOfCashReceivedRentOther);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.YearNumber + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="TotalVolume PaymentBy">' + item.PaymentBy + '</td>' +
                                            '<td class="tableAmount CashRecieved">' + parseFloat(item.SumOfCashRecieved).toFixed(2) + '</td>' +
                                            '<td class="tableAmount AvailableCashToDepositInBank">' + parseFloat(item.SumOfAvailableCashToDepositInBank).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ActualBankDeposit">' + parseFloat(item.SumOfActualBankDeposit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayOutFromTill">' + parseFloat(item.SumOfCashPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayoutFromDrawer">' + parseFloat(item.SumOfCashPayoutFromDrawer).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashLottoPayOutFromTill">' + parseFloat(item.SumOfCashLottoPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalPayout">' + parseFloat(item.SumOfTotalPayout).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToStorePurchase">' + parseFloat(item.SumOfCashPaidToStorePurchase).toFixed(2) + '</td>' +

                                            '<td class="tableAmount CashPaidToEmmployeeName">' + item.CashPaidToEmmployeeName + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfCashPaidToEmployee).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToManagementName">' + item.CashPaidToManagementName + '</td>' +
                                            '<td class="tableAmount CashPaidToManagement">' + parseFloat(item.SumOfCashPaidToManagement).toFixed(2) + '</td>' +

                                            '<td class="tableAmount CashShortAddedChange">' + parseFloat(item.SumOfCashShortAddedChange).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalInternalCashPaid">' + parseFloat(item.SumOfTotalInternalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount GiftCertificateUSDollar">' + parseFloat(item.SumOfGiftCertificateUSDollar).toFixed(2) + '</td>' +
                                            '<td class="tableAmount GrandTotalCashPaid">' + parseFloat(item.SumOfGrandTotalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ToSafeDrop">' + parseFloat(item.SumOfToSafeDrop).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashInHand">' + parseFloat(item.SumOfCashInHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount Difference">' + parseFloat(item.SumOfDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashOnHand">' + parseFloat(item.SumOfCashOnHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashReceivedRentOther">' + parseFloat(item.SumOfCashReceivedRentOther).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCashSettlementMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_MCashRecieved").text(GlbReport.SumOfCashRecieved.toFixed(2));
                                    $("#lbl_MAvailableCashToDepositInBank").text(GlbReport.SumOfAvailableCashToDepositInBank.toFixed(2));
                                    $("#lbl_MActualBankDeposit").text(GlbReport.SumOfActualBankDeposit.toFixed(2));
                                    $("#lbl_MCashPayOutFromTill").text(GlbReport.SumOfCashPayOutFromTill.toFixed(2));
                                    $("#lbl_MCashPayoutFromDrawer").text(GlbReport.SumOfCashPayoutFromDrawer.toFixed(2));
                                    $("#lbl_MCashLottoPayOutFromTill").text(GlbReport.SumOfCashLottoPayOutFromTill.toFixed(2));
                                    $("#lbl_MTotalPayout").text(GlbReport.SumOfTotalPayout.toFixed(2));
                                    $("#lbl_MCashPaidToStorePurchase").text(GlbReport.SumOfCashPaidToStorePurchase.toFixed(2));
                                    $("#lbl_MCashPaidToEmployee").text(GlbReport.SumOfCashPaidToEmployee.toFixed(2));
                                    $("#lbl_MCashPaidToManagement").text(GlbReport.SumOfCashPaidToManagement.toFixed(2));
                                    $("#lbl_MCashShortAddedChange").text(GlbReport.SumOfCashShortAddedChange.toFixed(2));
                                    $("#lbl_MTotalInternalCashPaid").text(GlbReport.SumOfTotalInternalCashPaid.toFixed(2));
                                    $("#lbl_MGiftCertificateUSDollar").text(GlbReport.SumOfGiftCertificateUSDollar.toFixed(2));
                                    $("#lbl_MGrandTotalCashPaid").text(GlbReport.SumOfGrandTotalCashPaid.toFixed(2));
                                    $("#lbl_MToSafeDrop").text(GlbReport.SumOfToSafeDrop.toFixed(2));
                                    $("#lbl_MCashInHand").text(GlbReport.SumOfCashInHand.toFixed(2));
                                    $("#lbl_MDifference").text(GlbReport.SumOfDifference.toFixed(2));
                                    $("#lbl_MCashOnHand").text(GlbReport.SumOfCashOnHand.toFixed(2));
                                    $("#lbl_MCashReceivedRentOther").text(GlbReport.SumOfCashReceivedRentOther.toFixed(2));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="26" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCashSettlementMonthlyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
                else {
                    reset();
                    $.ajax({
                        type: 'POST',
                        url: 'CashSettlementReport.aspx/GetCashSettlementReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCashSettlementDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfCashRecieved = parseFloat(GlbReport.SumOfCashRecieved) + parseFloat(item.SumOfCashRecieved);
                                        GlbReport.SumOfAvailableCashToDepositInBank = parseFloat(GlbReport.SumOfAvailableCashToDepositInBank) + parseFloat(item.SumOfAvailableCashToDepositInBank);
                                        GlbReport.SumOfActualBankDeposit = parseFloat(GlbReport.SumOfActualBankDeposit) + parseFloat(item.SumOfActualBankDeposit);
                                        GlbReport.SumOfCashPayOutFromTill = parseFloat(GlbReport.SumOfCashPayOutFromTill) + parseFloat(item.SumOfCashPayOutFromTill);
                                        GlbReport.SumOfCashPayoutFromDrawer = parseFloat(GlbReport.SumOfCashPayoutFromDrawer) + parseFloat(item.SumOfCashPayoutFromDrawer);
                                        GlbReport.SumOfCashLottoPayOutFromTill = parseFloat(GlbReport.SumOfCashLottoPayOutFromTill) + parseFloat(item.SumOfCashLottoPayOutFromTill);
                                        GlbReport.SumOfTotalPayout = parseFloat(GlbReport.SumOfTotalPayout) + parseFloat(item.SumOfTotalPayout);
                                        GlbReport.SumOfCashPaidToStorePurchase = parseFloat(GlbReport.SumOfCashPaidToStorePurchase) + parseFloat(item.SumOfCashPaidToStorePurchase);
                                        GlbReport.SumOfCashPaidToEmployee = parseFloat(GlbReport.SumOfCashPaidToEmployee) + parseFloat(item.SumOfCashPaidToEmployee);
                                        GlbReport.SumOfCashPaidToManagement = parseFloat(GlbReport.SumOfCashPaidToManagement) + parseFloat(item.SumOfCashPaidToManagement);
                                        GlbReport.SumOfCashShortAddedChange = parseFloat(GlbReport.SumOfCashShortAddedChange) + parseFloat(item.SumOfCashShortAddedChange);
                                        GlbReport.SumOfTotalInternalCashPaid = parseFloat(GlbReport.SumOfTotalInternalCashPaid) + parseFloat(item.SumOfTotalInternalCashPaid);
                                        GlbReport.SumOfGiftCertificateUSDollar = parseFloat(GlbReport.SumOfGiftCertificateUSDollar) + parseFloat(item.SumOfGiftCertificateUSDollar);
                                        GlbReport.SumOfGrandTotalCashPaid = parseFloat(GlbReport.SumOfGrandTotalCashPaid) + parseFloat(item.SumOfGrandTotalCashPaid);
                                        GlbReport.SumOfToSafeDrop = parseFloat(GlbReport.SumOfToSafeDrop) + parseFloat(item.SumOfToSafeDrop);
                                        GlbReport.SumOfCashInHand = parseFloat(GlbReport.SumOfCashInHand) + parseFloat(item.SumOfCashInHand);
                                        GlbReport.SumOfDifference = parseFloat(GlbReport.SumOfDifference||0) + parseFloat(item.SumOfDifference);
                                        GlbReport.SumOfCashOnHand = parseFloat(GlbReport.SumOfCashOnHand) + parseFloat(item.SumOfCashOnHand);
                                        GlbReport.SumOfCashReceivedRentOther = parseFloat(GlbReport.SumOfCashReceivedRentOther) + parseFloat(item.SumOfCashReceivedRentOther);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.SaleDocDate + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td>' + item.PaymentBy + '</td>' +
                                            '<td class="tableAmount CashRecieved">' + parseFloat(item.SumOfCashRecieved).toFixed(2) + '</td>' +
                                            '<td class="tableAmount AvailableCashToDepositInBank">' + parseFloat(item.SumOfAvailableCashToDepositInBank).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ActualBankDeposit">' + parseFloat(item.SumOfActualBankDeposit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayOutFromTill">' + parseFloat(item.SumOfCashPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayoutFromDrawer">' + parseFloat(item.SumOfCashPayoutFromDrawer).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashLottoPayOutFromTill">' + parseFloat(item.SumOfCashLottoPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalPayout">' + parseFloat(item.SumOfTotalPayout).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToStorePurchase">' + parseFloat(item.SumOfCashPaidToStorePurchase).toFixed(2) + '</td>' +

                                            '<td class="CashPaidToEmmployeeName">' + item.CashPaidToEmmployeeName + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfCashPaidToEmployee).toFixed(2) + '</td>' +
                                            '<td class="CashPaidToManagementName">' + item.CashPaidToManagementName + '</td>' +
                                            '<td class="tableAmount CashPaidToManagement">' + parseFloat(item.SumOfCashPaidToManagement).toFixed(2) + '</td>' +

                                            '<td class="tableAmount CashShortAddedChange">' + parseFloat(item.SumOfCashShortAddedChange).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalInternalCashPaid">' + parseFloat(item.SumOfTotalInternalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount GiftCertificateUSDollar">' + parseFloat(item.SumOfGiftCertificateUSDollar).toFixed(2) + '</td>' +
                                            '<td class="tableAmount GrandTotalCashPaid">' + parseFloat(item.SumOfGrandTotalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ToSafeDrop">' + parseFloat(item.SumOfToSafeDrop).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashInHand">' + parseFloat(item.SumOfCashInHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount Difference">' + parseFloat(item.SumOfDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashOnHand">' + parseFloat(item.SumOfCashOnHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashReceivedRentOther">' + parseFloat(item.SumOfCashReceivedRentOther).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCashSettlementDailyReportBody.append(row);
                                    });
                                    $("#lbl_CashRecieved").text(GlbReport.SumOfCashRecieved.toFixed(2));
                                    $("#lbl_AvailableCashToDepositInBank").text(GlbReport.SumOfAvailableCashToDepositInBank.toFixed(2));
                                    $("#lbl_ActualBankDeposit").text(GlbReport.SumOfActualBankDeposit.toFixed(2));
                                    $("#lbl_CashPayOutFromTill").text(GlbReport.SumOfCashPayOutFromTill.toFixed(2));
                                    $("#lbl_CashPayoutFromDrawer").text(GlbReport.SumOfCashPayoutFromDrawer.toFixed(2));
                                    $("#lbl_CashLottoPayOutFromTill").text(GlbReport.SumOfCashLottoPayOutFromTill.toFixed(2));
                                    $("#lbl_TotalPayout").text(GlbReport.SumOfTotalPayout.toFixed(2));
                                    $("#lbl_CashPaidToStorePurchase").text(GlbReport.SumOfCashPaidToStorePurchase.toFixed(2));
                                    $("#lbl_CashPaidToEmployee").text(GlbReport.SumOfCashPaidToEmployee.toFixed(2));
                                    $("#lbl_CashPaidToManagement").text(GlbReport.SumOfCashPaidToManagement.toFixed(2));
                                    $("#lbl_CashShortAddedChange").text(GlbReport.SumOfCashShortAddedChange.toFixed(2));
                                    $("#lbl_TotalInternalCashPaid").text(GlbReport.SumOfTotalInternalCashPaid.toFixed(2));
                                    $("#lbl_GiftCertificateUSDollar").text(GlbReport.SumOfGiftCertificateUSDollar.toFixed(2));
                                    $("#lbl_GrandTotalCashPaid").text(GlbReport.SumOfGrandTotalCashPaid.toFixed(2));
                                    $("#lbl_ToSafeDrop").text(GlbReport.SumOfToSafeDrop.toFixed(2));
                                    $("#lbl_CashInHand").text(GlbReport.SumOfCashInHand.toFixed(2));
                                    $("#lbl_Difference").text(GlbReport.SumOfDifference.toFixed(2));
                                    $("#lbl_CashOnHand").text(GlbReport.SumOfCashOnHand.toFixed(2));
                                    $("#lbl_CashReceivedRentOther").text(GlbReport.SumOfCashReceivedRentOther.toFixed(2));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="25" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCashSettlementDailyReportBody.append(row);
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
        function reset() {
            $("#lbl_CashRecieved").text("");
            $("#lbl_AvailableCashToDepositInBank").text("");
            $("#lbl_ActualBankDeposit").text("");
            $("#lbl_CashPayOutFromTill").text("");
            $("#lbl_CashPayoutFromDrawer").text("");
            $("#lbl_CashLottoPayOutFromTill").text("");
            $("#lbl_TotalPayout").text("");
            $("#lbl_CashPaidToStorePurchase").text("");
            $("#lbl_CashPaidToEmployee").text("");
            $("#lbl_CashPaidToManagement").text("");
            $("#lbl_CashShortAddedChange").text("");
            $("#lbl_TotalInternalCashPaid").text("");
            $("#lbl_GiftCertificateUSDollar").text("");
            $("#lbl_GrandTotalCashPaid").text("");
            $("#lbl_ToSafeDrop").text("");
            $("#lbl_CashInHand").text("");
            $("#lbl_Difference").text("");
            $("#lbl_CashOnHand").text("");
            $("#lbl_CashReceivedRentOther").text("");

            $("#lbl_MCashRecieved").text("");
            $("#lbl_MAvailableCashToDepositInBank").text("");
            $("#lbl_MActualBankDeposit").text("");
            $("#lbl_MCashPayOutFromTill").text("");
            $("#lbl_MCashPayoutFromDrawer").text("");
            $("#lbl_MCashLottoPayOutFromTill").text("");
            $("#lbl_MTotalPayout").text("");
            $("#lbl_MCashPaidToStorePurchase").text("");
            $("#lbl_MCashPaidToEmployee").text("");
            $("#lbl_MCashPaidToManagement").text("");
            $("#lbl_MCashShortAddedChange").text("");
            $("#lbl_MTotalInternalCashPaid").text("");
            $("#lbl_MGiftCertificateUSDollar").text("");
            $("#lbl_MGrandTotalCashPaid").text("");
            $("#lbl_MToSafeDrop").text("");
            $("#lbl_MCashInHand").text("");
            $("#lbl_MDifference").text('');
            $("#lbl_MCashOnHand").text("");
            $("#lbl_MCashReceivedRentOther").text("");
            GlbReport = {
                SumOfCashRecieved: 0,
                SumOfAvailableCashToDepositInBank: 0,
                SumOfActualBankDeposit: 0,
                SumOfCashPayOutFromTill: 0,
                SumOfCashPayoutFromDrawer: 0,
                SumOfCashLottoPayOutFromTill: 0,
                SumOfTotalPayout: 0,
                SumOfCashPaidToStorePurchase: 0,
                SumOfCashPaidToEmployee: 0,
                SumOfCashPaidToManagement: 0,
                SumOfCashShortAddedChange: 0,
                SumOfTotalInternalCashPaid: 0,
                SumOfGiftCertificateUSDollar: 0,
                SumOfGrandTotalCashPaid: 0,
                SumOfToSafeDrop: 0,
                SumOfCashInHand: 0,
                SumOfDifference: 0,
                SumOfCashOnHand: 0,
                SumOfCashReceivedRentOther: 0,
            };
        }

        function toggle_Report() {
            tblCashSettlementDailyReportBody.empty();
            tblCashSettlementMonthlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {
            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblCashSettlementDailyReport.hide();
                tblCashSettlementMonthlyReport.show();
            } else {
                tblCashSettlementMonthlyReport.hide();
                tblCashSettlementDailyReport.show();
            }
        }
        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlementReport.aspx/GetCompanyForDropdown',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateCompanyDropdown(data);
                        }
                        else {
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function populateCompanyDropdown(data) {
            const dropdown = $('#ddlCompany');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.PayrollCompanyId,
                    text: item.PayrollCompanyName
                }));
            });
        }

        function getSiteByCompany() {
            var dataToSend = {
                companyName: $('#ddlCompany option:selected').text() || ""
            };
            $.ajax({
                type: 'POST',
                url: 'CashSettlementReport.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateSiteDropdown(data);
                        }
                        else {
                            const dropdown = $('#ddlSite');
                            dropdown.empty();
                            dropdown.append($('<option>', {
                                value: '',
                                text: 'Select an option'
                            }));
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function populateSiteDropdown(data) {
            const dropdown = $('#ddlSite');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.SiteId,
                    text: item.SiteName
                }));
            });
        }
    </script>
</asp:Content>

