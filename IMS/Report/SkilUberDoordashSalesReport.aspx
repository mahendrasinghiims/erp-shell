<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SkilUberDoordashSalesReport.aspx.cs" Inherits="IMS.Report.SkilUberDoordashSalesReport" %>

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
                <li class="active">Skip/Uber/Doordash Sales Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Skip/Uber/Doordash Sales Report</h3>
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
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Company" title="Company" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Skip/Uber/Doordash" title="Skip/Uber/Doordash" style="padding: 5px" class="col-sm-4 col-form-label col-form-label-sm">Skip/Uber/Doordash</label>
                                        <div class="col-sm-8">
                                            <select class="form-control" id="ddl_SkipUberDoordash" onchange="bindTable()">
                                                <option value="1">Skip Sales</option>
                                                <option value="2">Uber Sales</option>
                                                <option value="3">Doordash Sales</option>
                                                <option value="4">Combine</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-3">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="table-responsive div1">
                                    <table id="tblSUDMonthlyReport" class="table1 table table-striped table-hover table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Site</th>
                                                <th class="thead1">Year</th>
                                                <th class="thead1">Month</th>

                                                <th class="thead1">Sales from Reconcilation</th>
                                                <th class="thead1">Sales from Portal</th>
                                                <th class="thead1">Difference</th>
                                                <th class="thead1">Settlement</th>
                                                <th class="thead1">Difference in Settlement</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MSalesfromReconcilation"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MSalesfromPortal"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MDifference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MSettlement"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MDifferenceInSettlement"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                    <table id="tblSUDDailyReport" class="table1 table table-striped table-hover table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Site</th>
                                                <th class="thead1">Date</th>

                                                <th class="thead1">Sales from Reconcilation</th>
                                                <th class="thead1">Sales from Portal</th>
                                                <th class="thead1">Difference</th>
                                                <th class="thead1">Settlement</th>
                                                <th class="thead1">Difference in Settlement</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SalesfromReconcilation"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SalesfromPortal"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Difference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Settlement"></label>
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
        const tblSUDDailyReportBody = $('#tblSUDDailyReport tbody');
        const tblSUDDailyReport = $('#tblSUDDailyReport');
        const tblSUDMonthlyReportBody = $('#tblSUDMonthlyReport tbody');
        const tblSUDMonthlyReport = $('#tblSUDMonthlyReport');

        var GlbReport = {
            SalefromReconcillation: 0,
            SaleFromPortal: 0,
            SaleDiff: 0,
            Settlement: 0,
            DiffSettlement: 0,

            SumOfTotalSaleFormEODReconcillation: 0,
            SumOfTotalSaleFromPortal: 0,
            SumOfTotalDifference: 0,
            SumOfTotalSettlement: 0,
            SumOfTotalDifferenceInSettlement: 0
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
        function bindTable() {
            let isChecked = $("#chkToggle").is(':checked');
            reset();
            var siteId = $("#ddlSite").val() || "";
            let reportTypeVal = $("#ddl_SkipUberDoordash").val();
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                reportType: reportTypeVal,
                isMonthly: isChecked,
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "" && reportTypeVal > 0) {
                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'SkilUberDoordashSalesReport.aspx/GetSkipUberDoordashSalesReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblSUDMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {

                                        GlbReport.SumOfTotalSaleFormEODReconcillation = parseFloat(GlbReport.SumOfTotalSaleFormEODReconcillation || 0) + parseFloat(item.SumOfTotalSaleFormEODReconcillation);
                                        GlbReport.SumOfTotalSaleFromPortal = parseFloat(GlbReport.SumOfTotalSaleFromPortal || 0) + parseFloat(item.SumOfTotalSaleFromPortal);
                                        GlbReport.SumOfTotalDifference = parseFloat(GlbReport.SumOfTotalDifference || 0) + parseFloat(item.SumOfTotalDifference);
                                        GlbReport.SumOfTotalSettlement = parseFloat(GlbReport.SumOfTotalSettlement || 0) + parseFloat(item.SumOfTotalSettlement);
                                        GlbReport.SumOfTotalDifferenceInSettlement = parseFloat(GlbReport.SumOfTotalDifferenceInSettlement || 0) + parseFloat(item.SumOfTotalDifferenceInSettlement);

                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td>' + item.YearNumber + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SumOfTotalSaleFormEODReconcillation).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SumOfTotalSaleFromPortal).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SumOfTotalDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SumOfTotalSettlement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SumOfTotalDifferenceInSettlement).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblSUDMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_MSalesfromReconcilation").text(GlbReport.SumOfTotalSaleFormEODReconcillation.toFixed(2));
                                    $("#lbl_MSalesfromPortal").text(GlbReport.SumOfTotalSaleFromPortal.toFixed(2));
                                    $("#lbl_MDifference").text(GlbReport.SumOfTotalDifference.toFixed(2));
                                    $("#lbl_MSettlement").text(GlbReport.SumOfTotalSettlement.toFixed(2));
                                    $("#lbl_MDifferenceInSettlement").text(GlbReport.SumOfTotalDifferenceInSettlement.toFixed(2));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="9" style="text-align: center;"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblSUDMonthlyReportBody.append(row);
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
                        url: 'SkilUberDoordashSalesReport.aspx/GetSkipUberDoordashSalesReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {

                            tblSUDDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {

                                        GlbReport.SalefromReconcillation = parseFloat(GlbReport.SalefromReconcillation || 0) + parseFloat(item.SalefromReconcillation);
                                        GlbReport.SaleFromPortal = parseFloat(GlbReport.SaleFromPortal || 0) + parseFloat(item.SaleFromPortal);
                                        GlbReport.SaleDiff = parseFloat(GlbReport.SaleDiff || 0) + parseFloat(item.SaleDiff);
                                        GlbReport.Settlement = parseFloat(GlbReport.Settlement || 0) + parseFloat(item.Settlement);
                                        GlbReport.DiffSettlement = parseFloat(GlbReport.DiffSettlement || 0) + parseFloat(item.DiffSettlement);
                                        var form = "";
                                        if ($("#ddl_SkipUberDoordash").val() == "1") {
                                            form = "../EOD/SkipSale.aspx?dt=" + item.StrSaleDocDate + "&sid=" + item.SiteCode + "&tid=" + item.ID + " target = _blank";
                                        }
                                        else if ($("#ddl_SkipUberDoordash").val() == "2") {
                                            form = "../EOD/UberSale.aspx?dt=" + item.StrSaleDocDate + "&sid=" + item.SiteCode + "&tid=" + item.ID + " target = _blank";
                                            
                                        }
                                        else if ($("#ddl_SkipUberDoordash").val() == "3") {
                                            form = "../EOD/DoordashSale.aspx?dt=" + item.StrSaleDocDate + "&sid=" + item.SiteCode + "&tid=" + item.ID + " target = _blank";
                                            
                                        }
                                        else {
                                            form = "#";
                                        }
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                           
                                        //'<td>' + item.StrSaleDocDate + '</td>' +
                                            //'<td style="text-align:center"><a id="aid" href="../EOD/' + form + '?dt=' + item.StrSaleDocDate + '&sid=' + item.SiteCode + '&tid=' + item.ID + '" target="_blank">' + item.StrSaleDocDate + '</a></td>' +
                                            '<td style="text-align:center"><a id="aid" href=' + form+'>' + item.StrSaleDocDate + '</a></td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SalefromReconcillation).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SaleFromPortal).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.SaleDiff).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.Settlement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ">' + parseFloat(item.DiffSettlement).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblSUDDailyReportBody.append(row);
                                    });
                                    $("#lbl_SalesfromReconcilation").text(GlbReport.SalefromReconcillation.toFixed(2));
                                    $("#lbl_SalesfromPortal").text(GlbReport.SaleFromPortal.toFixed(2));
                                    $("#lbl_Difference").text(GlbReport.SaleDiff.toFixed(2));
                                    $("#lbl_Settlement").text(GlbReport.Settlement.toFixed(2));
                                    $("#lbl_DifferenceInSettlement").text(GlbReport.DiffSettlement.toFixed(2));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="8"  style="text-align: center;"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblSUDDailyReportBody.append(row);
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
            $("#lbl_SalesfromReconcilation").text('');
            $("#lbl_SalesfromPortal").text('');
            $("#lbl_Difference").text('');
            $("#lbl_Settlement").text('');
            $("#lbl_DifferenceInSettlement").text('');
            $("#lbl_MSalesfromReconcilation").text('');
            $("#lbl_MSalesfromPortal").text('');
            $("#lbl_MDifference").text('');
            $("#lbl_MSettlement").text('');
            $("#lbl_MDifferenceInSettlement").text('');
            GlbReport = {
                SalefromReconcillation: 0,
                SaleFromPortal: 0,
                SaleDiff: 0,
                Settlement: 0,
                DiffSettlement: 0,

                SumOfTotalSaleFormEODReconcillation: 0,
                SumOfTotalSaleFromPortal: 0,
                SumOfTotalDifference: 0,
                SumOfTotalSettlement: 0,
                SumOfTotalDifferenceInSettlement: 0
            };
        }

        function toggle_Report() {
            tblSUDDailyReportBody.empty();
            tblSUDMonthlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {
            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblSUDDailyReport.hide();
                tblSUDMonthlyReport.show();
            } else {
                tblSUDMonthlyReport.hide();
                tblSUDDailyReport.show();
            }
        }

        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'SkilUberDoordashSalesReport.aspx/GetCompanyForDropdown',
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
                url: 'SkilUberDoordashSalesReport.aspx/GetSiteByCompanyNameForDropdown',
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


