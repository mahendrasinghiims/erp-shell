<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="TenderDetailReport.aspx.cs" Inherits="IMS.Report.TenderDetailReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <script src="../Scripts/commonReport.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>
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
                <li class="active">Tender Detail Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Tender Detail Report</h3>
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
                                    <div class="row mb-3 col-sm-3">
                                      <div class="col-sm-10">
                                        <input type="button" title="Search" id="btnSearch" onclick="bindTable()" class="btn btn-primary" value="Search" />
                                       </div>
                                   </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <table id="tblFuelCommissionMontlyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Site Name</th>
                                                <th class="thead1">SUM Of Total Pos Sale</th>
                                                <th class="thead1">SUM Of Taxes</th>
                                                <th class="thead1">SUM Of Services</th>
                                                <th class="thead1">SUM Of Lottery Winner</th>
                                                <th class="thead1">SUM Of Fuel Sale</th>
                                                <th class="thead1">SUM Of Credit Debit Card</th>
                                                <th class="thead1">SUM Of AMCash</th>
                                                <th class="thead1">SUM Of Day Difference</th>
                                                <th class="thead1">SUM Of Customer Invoice</th>
                                                <th class="thead1">SUM Of TFuel Sale</th>
                                                <th class="thead1">SUM Of TotalOfCategoriesSale</th>
                                                <th class="thead1">SUM Of Card Reimbursement</th>
                                                <th class="thead1">SUM Of Other Credit</th>
                                                <th class="thead1">SUM Of Fair Share</th>
                                                <th class="thead1">SUM Of Other Debit</th>
                                                <th class="thead1">SUM Of Settlement Debit Credit</th>
                                                <th class="thead1">SUM Of FInal Settlement</th>
                                                <th class="thead1">SUM Of Sales Difference</th>
                                                <th class="thead1">SUM Of Fuel Sale Difference</th>
                                                <th class="thead1">SUM Of Card Difference</th>
                                                <th class="thead1">SUM Of Difference In Settlement</th>

                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumTotalPosSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumTaxes"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumServices"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumLotteryWinner"></label>
                                                </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumFuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumCreditDebitCard"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumAMCash"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumDayDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumTFuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumCustomerInvoice"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumTotalOfCategoriesSale"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumCardReimbursement"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumOtherCredit"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumFairShare"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumOtherDebit"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumSettlementDebitCredit"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumFInalSettlement"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumSalesDifference"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SumFuelSaleDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumCardDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumDifferenceInSettlement"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>

                                    <table id="tblFuelCommissionDailyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Date</th>
                                                <th class="thead1">Site Name</th>
                                                <th class="thead1">Total Pos Sale</th>
                                                <th class="thead1">Taxes</th>
                                                <th class="thead1">Services</th>
                                                <th class="thead1">Lottery Winner</th>
                                                <th class="thead1">Fuel Sale</th>
                                                <th class="thead1">Credit Debit Card</th>
                                                <th class="thead1">AMCash</th>
                                                <th class="thead1">Day Difference</th>
                                                <th class="thead1">Customer Invoice</th>
                                                <th class="thead1">TFuel Sale</th>
                                                <th class="thead1">TotalOfCategoriesSale</th>
                                                <th class="thead1">Card Reimbursement</th>
                                                <th class="thead1">Other Credit</th>
                                                <th class="thead1">Fair Share</th>
                                                <th class="thead1">Other Debit</th>
                                                <th class="thead1">Settlement Debit Credit</th>
                                                <th class="thead1">FInal Settlement</th>
                                                <th class="thead1">Sales Difference</th>
                                                <th class="thead1">Fuel Sale Difference</th>
                                                <th class="thead1">Card Difference</th>
                                                <th class="thead1">Difference In Settlement</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPosSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Taxes"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Services"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_LotteryWinner"></label>
                                                </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_FuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CreditDebitCard"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_AMCash"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DayDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CustomerInvoice"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_TFuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalOfCategoriesSale"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_CardReimbursement"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_OtherCredit"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_FairShare"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_OtherDebit"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SettlementDebitCredit"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_FInalSettlement"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_SalesDifference"></label>
                                                </td>
                                                 <td class="tableAmount">
                                                    <label id="lbl_FuelSaleDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CardDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DifferenceInSettlement"></label>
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

        const tblFuelCommissionMontlyReportBody = $('#tblFuelCommissionMontlyReport tbody');
        const tblFuelCommissionMontlyReport = $("#tblFuelCommissionMontlyReport");
        const tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
        const tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");

        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {

            SumTotalPosSale: 0,
            SumTaxes: 0,
            SumServices: 0,
            SumLotteryWinner: 0,
            SumFuelSale: 0,
            SumCreditDebitCard: 0,
            SumAMCash: 0,
            SumDayDifference: 0,
            SumCustomerInvoice: 0,
            SumTFuelSale: 0,
            SumTotalOfCategoriesSale: 0,
            SumCardReimbursement: 0,
            SumOtherCredit: 0,
            SumFairShare: 0,
            SumOtherDebit: 0,
            SumSettlementDebitCredit: 0,
            SumFInalSettlement: 0,
            SumSalesDifference: 0,
            SumFuelSaleDifference: 0,
            SumCardDifference: 0,
            SumDifferenceInSettlement: 0,

            TotalPosSale: 0,
            Taxes: 0,
            Services: 0,
            LotteryWinner: 0,
            FuelSale: 0,
            CreditDebitCard: 0,
            AMCash: 0,
            DayDifference: 0,
            CustomerInvoice: 0,
            TFuelSale: 0,
            TotalOfCategoriesSale: 0,
            CardReimbursement: 0,
            OtherCredit: 0,
            FairShare: 0,
            OtherDebit: 0,
            SettlementDebitCredit: 0,
            FInalSettlement: 0,
            SalesDifference: 0,
            FuelSaleDifference: 0,
            CardDifference: 0,
            DifferenceInSettlement: 0
        };

        $(document).ready(function () {
            reset();
            getCompantList();
            showHideTables();
            toggle_Report();
        });
        $('#ddlCompany').change(function () {
            getSiteByCompany();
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
                        url: 'TenderDetailReport.aspx/GetTenderReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblFuelCommissionMontlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.SumTotalPosSale = parseFloat(GlbReport.SumTotalPosSale,) + parseFloat(item.SumTotalPosSale);
                                        GlbReport.SumTaxes = parseFloat(GlbReport.SumTaxes) + parseFloat(item.SumTaxes);
                                        GlbReport.SumServices = parseFloat(GlbReport.SumServices) + parseFloat(item.SumServices);
                                        GlbReport.SumLotteryWinner = parseFloat(GlbReport.SumLotteryWinner) + parseFloat(item.SumLotteryWinner);
                                        GlbReport.SumFuelSale = parseFloat(GlbReport.SumFuelSale) + parseFloat(item.SumFuelSale);
                                        GlbReport.SumCreditDebitCard = parseFloat(GlbReport.SumCreditDebitCard) + parseFloat(item.SumCreditDebitCard);
                                        GlbReport.SumAMCash = parseFloat(GlbReport.SumAMCash) + parseFloat(item.SumAMCash);
                                        GlbReport.SumDayDifference = parseFloat(GlbReport.SumDayDifference) + parseFloat(item.SumDayDifference);
                                        GlbReport.SumCustomerInvoice = parseFloat(GlbReport.SumCustomerInvoice) + parseFloat(item.SumCustomerInvoice);
                                        GlbReport.SumTFuelSale = parseFloat(GlbReport.SumTFuelSale) + parseFloat(item.SumTFuelSale);
                                        GlbReport.SumTotalOfCategoriesSale = parseFloat(GlbReport.SumTotalOfCategoriesSale) + parseFloat(item.SumTFuelSale);
                                        GlbReport.SumCardReimbursement = parseFloat(GlbReport.SumCardReimbursement) + parseFloat(item.SumCardReimbursement);
                                        GlbReport.SumOtherCredit = parseFloat(GlbReport.SumOtherCredit) + parseFloat(item.SumOtherCredit);
                                        GlbReport.SumFairShare = parseFloat(GlbReport.SumFairShare) + parseFloat(item.SumFairShare);
                                        GlbReport.SumOtherDebit = parseFloat(GlbReport.SumOtherDebit) + parseFloat(item.SumOtherDebit);
                                        GlbReport.SumSettlementDebitCredit = parseFloat(GlbReport.SumSettlementDebitCredit) + parseFloat(item.SumSettlementDebitCredit);
                                        GlbReport.SumFInalSettlement = parseFloat(GlbReport.SumFInalSettlement) + parseFloat(item.SumFInalSettlement);
                                        GlbReport.SumSalesDifference = parseFloat(GlbReport.SumSalesDifference) + parseFloat(item.SumSalesDifference);
                                        GlbReport.SumFuelSaleDifference = parseFloat(GlbReport.SumFuelSaleDifference) + parseFloat(item.SumFuelSaleDifference);
                                        GlbReport.SumCardDifference = parseFloat(GlbReport.SumCardDifference) + parseFloat(item.SumCardDifference);
                                        GlbReport.SumDifferenceInSettlement = parseFloat(GlbReport.SumDifferenceInSettlement) + parseFloat(item.SumDifferenceInSettlement);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumTotalPosSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumTaxes).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumServices).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumLotteryWinner).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumFuelSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumCreditDebitCard).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumAMCash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumDayDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumCustomerInvoice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumTFuelSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumTotalOfCategoriesSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumCardReimbursement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOtherCredit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumFairShare).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOtherDebit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumSettlementDebitCredit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumFInalSettlement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumSalesDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumFuelSaleDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumCardDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumDifferenceInSettlement).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionMontlyReportBody.append(row);
                                    });

                                    $("#lbl_SumTotalPosSale").text(formatAmount(GlbReport.SumTotalPosSale.toFixed(2)));
                                    $("#lbl_SumTaxes").text(formatAmount(GlbReport.SumTaxes.toFixed(2)));
                                    $("#lbl_SumOfTotalFuelCommission").text(formatAmount(GlbReport.SumOfTotalFuelCommission.toFixed(2)));
                                    $("#lbl_SumLotteryWinner").text(formatAmount(GlbReport.SumLotteryWinner.toFixed(2)));
                                    $("#lbl_SumFuelSale").text(formatAmount(GlbReport.SumFuelSale.toFixed(2)));
                                    $("#lbl_SumCreditDebitCard").text(formatAmount(GlbReport.SumCreditDebitCard.toFixed(2)));
                                    $("#lbl_SumAMCash").text(formatAmount(GlbReport.SumAMCash.toFixed(2)));
                                    $("#lbl_SumDayDifference").text(formatAmount(GlbReport.SumDayDifference.toFixed(2)));
                                    $("#lbl_SumCustomerInvoice").text(formatAmount(GlbReport.SumCustomerInvoice.toFixed(2)));
                                    $("#lbl_SumTFuelSale").text(formatAmount(GlbReport.SumTFuelSale.toFixed(2)));
                                    $("#lbl_SumTotalOfCategoriesSale").text(formatAmount(GlbReport.SumTotalOfCategoriesSale.toFixed(2)));
                                    $("#lbl_SumCardReimbursement").text(formatAmount(GlbReport.SumCardReimbursement.toFixed(2)));
                                    $("#lbl_SumOtherCredit").text(formatAmount(GlbReport.SumOtherCredit.toFixed(2)));
                                    $("#lbl_SumFairShare").text(formatAmount(GlbReport.SumFairShare.toFixed(2)));
                                    $("#lbl_SumSettlementDebitCredit").text(formatAmount(GlbReport.SumSettlementDebitCredit.toFixed(2)));
                                    $("#lbl_SumFInalSettlement").text(formatAmount(GlbReport.SumFInalSettlement.toFixed(2)));
                                    $("#lbl_SumSalesDifference").text(formatAmount(GlbReport.SumSalesDifference.toFixed(2)));
                                    $("#lbl_SumFuelSaleDifference").text(formatAmount(GlbReport.SumFuelSaleDifference.toFixed(2)));
                                    $("#lbl_SumCardDifference").text(formatAmount(GlbReport.SumCardDifference.toFixed(2)));
                                    $("#lbl_SumDifferenceInSettlement").text(formatAmount(GlbReport.SumDifferenceInSettlement.toFixed(2)));

                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblFuelCommissionMontlyReportBody.append(row);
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
                        url: 'TenderDetailReport.aspx/GetTenderReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblFuelCommissionDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.TotalPosSale = parseFloat(GlbReport.TotalPosSale) + parseFloat(item.TotalPosSale);
                                        GlbReport.Taxes = parseFloat(GlbReport.Taxes) + parseFloat(item.Taxes);
                                        GlbReport.Services = parseFloat(GlbReport.Services) + parseFloat(item.Services);
                                        GlbReport.LotteryWinner = parseFloat(GlbReport.LotteryWinner) + parseFloat(item.LotteryWinner);
                                        GlbReport.FuelSale = parseFloat(GlbReport.FuelSale) + parseFloat(item.FuelSale);
                                        GlbReport.CreditDebitCard = parseFloat(GlbReport.CreditDebitCard) + parseFloat(item.CreditDebitCard);
                                        GlbReport.AMCash = parseFloat(GlbReport.AMCash) + parseFloat(item.AMCash);
                                        GlbReport.DayDifference = parseFloat(GlbReport.DayDifference) + parseFloat(item.DayDifference);
                                        GlbReport.CustomerInvoice = parseFloat(GlbReport.CustomerInvoice) + parseFloat(item.CustomerInvoice);
                                        GlbReport.TotalOfCategoriesSale = parseFloat(GlbReport.TotalOfCategoriesSale) + parseFloat(item.TotalOfCategoriesSale);
                                        GlbReport.CardReimbursement = parseFloat(GlbReport.CardReimbursement) + parseFloat(item.CardReimbursement);
                                        GlbReport.OtherCredit = parseFloat(GlbReport.OtherCredit) + parseFloat(item.OtherCredit);
                                        GlbReport.FairShare = parseFloat(GlbReport.FairShare) + parseFloat(item.FairShare);
                                        GlbReport.OtherDebit = parseFloat(GlbReport.OtherDebit) + parseFloat(item.OtherDebit);
                                        GlbReport.SettlementDebitCredit = parseFloat(GlbReport.SettlementDebitCredit) + parseFloat(item.SettlementDebitCredit);
                                        GlbReport.FInalSettlement = parseFloat(GlbReport.FInalSettlement) + parseFloat(item.FInalSettlement);
                                        GlbReport.SalesDifference = parseFloat(GlbReport.SalesDifference) + parseFloat(item.SalesDifference);
                                        GlbReport.FuelSaleDifference = parseFloat(GlbReport.FuelSaleDifference) + parseFloat(item.FuelSaleDifference);
                                        GlbReport.CardDifference = parseFloat(GlbReport.CardDifference) + parseFloat(item.CardDifference);
                                        GlbReport.DifferenceInSettlement = parseFloat(GlbReport.DifferenceInSettlement) + parseFloat(item.DifferenceInSettlement);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.SaleDocDate + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="tableAmount">' + item.TotalPosSale.toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Taxes).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Services).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.LotteryWinner).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.FuelSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CreditDebitCard).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.AMCash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.DayDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CustomerInvoice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TFuelSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalOfCategoriesSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CardReimbursement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.OtherCredit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.FairShare).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.OtherDebit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SettlementDebitCredit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.FInalSettlement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SalesDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.FuelSaleDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CardDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.DifferenceInSettlement).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionDailyReportBody.append(row);
                                    });
                                    $("#lbl_TotalPosSale").text(formatAmount(GlbReport.TotalPosSale.toFixed(2)));
                                    $("#lbl_Taxes").text(formatAmount(GlbReport.Taxes.toFixed(2)));
                                    $("#lbl_Services").text(formatAmount(GlbReport.Services.toFixed(2)));
                                    $("#lbl_LotteryWinner").text(formatAmount(GlbReport.LotteryWinner.toFixed(2)));
                                    $("#lbl_FuelSale").text(formatAmount(GlbReport.FuelSale.toFixed(2)));
                                    $("#lbl_CreditDebitCard").text(formatAmount(GlbReport.CreditDebitCard.toFixed(2)));
                                    $("#lbl_AMCash").text(formatAmount(GlbReport.AMCash.toFixed(2)));
                                    $("#lbl_DayDifference").text(formatAmount(GlbReport.DayDifference.toFixed(2)));
                                    $("#lbl_CustomerInvoice").text(formatAmount(GlbReport.CustomerInvoice.toFixed(2)));
                                    $("#lbl_TFuelSale").text(formatAmount(GlbReport.TFuelSale.toFixed(2)));
                                    $("#lbl_TotalOfCategoriesSale").text(formatAmount(GlbReport.TotalOfCategoriesSale.toFixed(2)));
                                    $("#lbl_CardReimbursement").text(formatAmount(GlbReport.CardReimbursement.toFixed(2)));
                                    $("#lbl_OtherCredit").text(formatAmount(GlbReport.OtherCredit.toFixed(2)));
                                    $("#lbl_FairShare").text(formatAmount(GlbReport.FairShare.toFixed(2)));
                                    $("#lbl_OtherDebit").text(formatAmount(GlbReport.OtherDebit.toFixed(2)));
                                    $("#lbl_SettlementDebitCredit").text(formatAmount(GlbReport.SettlementDebitCredit.toFixed(2)));
                                    $("#lbl_FInalSettlement").text(formatAmount(GlbReport.FInalSettlement.toFixed(2)));
                                    $("#lbl_SalesDifference").text(formatAmount(GlbReport.SalesDifference.toFixed(2)));
                                    $("#lbl_FuelSaleDifference").text(formatAmount(GlbReport.FuelSaleDifference.toFixed(2)));
                                    $("#lbl_CardDifference").text(formatAmount(GlbReport.CardDifference.toFixed(2)));
                                    $("#lbl_DifferenceInSettlement").text(formatAmount(GlbReport.DifferenceInSettlement.toFixed(2)));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblFuelCommissionDailyReportBody.append(row);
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

            $("#lbl_SumTotalPosSale").text('');
            $("#lbl_SumTaxes").text('');
            $("#lbl_SumOfTotalFuelCommission").text('');
            $("#lbl_SumLotteryWinner").text('');
            $("#lbl_SumFuelSale").text('');
            $("#lbl_SumCreditDebitCard").text('');
            $("#lbl_SumAMCash").text('');
            $("#lbl_SumDayDifference").text('');
            $("#lbl_SumCustomerInvoice").text('');
            $("#lbl_SumTFuelSale").text('');
            $("#lbl_SumTotalOfCategoriesSale").text('');
            $("#lbl_SumCardReimbursement").text('');
            $("#lbl_SumOtherCredit").text('');
            $("#lbl_SumFairShare").text('');
            $("#lbl_SumSettlementDebitCredit").text('');
            $("#lbl_SumFInalSettlement").text('');
            $("#lbl_SumSalesDifference").text('');
            $("#lbl_SumFuelSaleDifference").text('');
            $("#lbl_SumCardDifference").text('');
            $("#lbl_SumDifferenceInSettlement").text('');

            GlbReport = {
                   SumTotalPosSale: 0,
                SumTaxes: 0,
                SumServices: 0,
                SumLotteryWinner: 0,
                SumFuelSale: 0,
                SumCreditDebitCard: 0,
                SumAMCash: 0,
                SumDayDifference: 0,
                SumCustomerInvoice: 0,
                SumTFuelSale: 0,
                SumTotalOfCategoriesSale: 0,
                SumCardReimbursement: 0,
                SumOtherCredit: 0,
                SumFairShare: 0,
                SumOtherDebit: 0,
                SumSettlementDebitCredit: 0,
                SumFInalSettlement: 0,
                SumSalesDifference: 0,
                SumFuelSaleDifference: 0,
                SumCardDifference: 0,
                SumDifferenceInSettlement: 0,

                TotalPosSale: 0,
                Taxes: 0,
                Services: 0,
                LotteryWinner: 0,
                FuelSale: 0,
                CreditDebitCard: 0,
                AMCash: 0,
                DayDifference: 0,
                CustomerInvoice: 0,
                TFuelSale: 0,
                TotalOfCategoriesSale: 0,
                CardReimbursement: 0,
                OtherCredit: 0,
                FairShare: 0,
                OtherDebit: 0,
                SettlementDebitCredit: 0,
                FInalSettlement: 0,
                SalesDifference: 0,
                FuelSaleDifference: 0,
                CardDifference: 0,
                DifferenceInSettlement: 0
            };
        }

        function toggle_Report() {

            tblFuelCommissionDailyReportBody.empty();
            tblFuelCommissionMontlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblFuelCommissionDailyReport.hide();
                tblFuelCommissionMontlyReport.show();
            } else {
                tblFuelCommissionMontlyReport.hide();
                tblFuelCommissionDailyReport.show();
            }
        }


        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'TenderDetailReport.aspx/GetCompanyForDropdown',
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
                url: 'TenderDetailReport.aspx/GetSiteByCompanyNameForDropdown',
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
