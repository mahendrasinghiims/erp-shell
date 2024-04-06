<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="CStoreSale.aspx.cs" Inherits="IMS.Report.CStoreSale" %>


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
                <li class="active">CStore Sales Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">CStore Sales Report</h3>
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
                                <div class="div1">
                                    <table id="tblCStoreMonthlyReport" class="table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th style="text-align: center" class="thead1">#</th>
                                                <th style="text-align: center" class="thead1">Year</th>
                                                <th style="text-align: center" class="thead1">Month</th>
                                                <th style="text-align: center" class="thead1">Site</th>

                                                <th style="text-align: center" class="thead1">Sum Of C-Store Sale</th>
                                                <th style="text-align: center" class="thead1">Sum Of GST Tax</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4" style="text-align: center"><strong style="font-size: 18px; font-weight: 700;">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lblM_TotalCStoreSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lblM_GSTCollected"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>

                                    <table id="tblCStoreDayReport" class="table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th style="text-align: center" class="thead1">#</th>
                                                <th style="text-align: center" class="thead1">Date</th>
                                                <th style="text-align: center" class="thead1">Site</th>

                                                <th style="text-align: center" class="thead1">C-Store Sale</th>
                                                <th style="text-align: center" class="thead1">GST Tax</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3" style="text-align: center"><strong style="font-size: 18px; font-weight: 700;">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalCStoreSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GSTCollected"></label>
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
        const tblCStoreMonthlyReportBody = $('#tblCStoreMonthlyReport tbody');
        const tblCStoreMonthlyReport = $("#tblCStoreMonthlyReport");

        const tblCStoreDayReportBody = $('#tblCStoreDayReport tbody');
        const tblCStoreDayReport = $("#tblCStoreDayReport");
        var GlbReport = {
            CStoreSale: 0,
            Tax: 0,
            SumOfTax: 0,
            SumOfCStoreSale: 0
        };
        $(document).ready(function () {
            reset();
            showHideTables();
            getCompantList();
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
                    $.ajax({
                        type: 'POST',
                        url: 'CStoreSale.aspx/GetCStoreSaleReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCStoreMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfCStoreSale = parseFloat(GlbReport.SumOfCStoreSale || 0) + parseFloat(item.SumOfCStoreSale);
                                        GlbReport.SumOfTax = parseFloat(GlbReport.SumOfTax || 0) + parseFloat(item.SumOfTax);
                                        var row = '<tr>' +
                                            '<td style="text-align:center">' + (index + 1) + '</td>' +
                                            '<td style="text-align:center">' + item.YearNumber + '</td>' +
                                            '<td style="text-align:center">' + item.MonthName + '</td>' +
                                            '<td style="text-align:center">' + item.SiteName + '</td>' +
                                            '<td style="text-align:right">' + item.SumOfCStoreSale.toFixed(2) + '</td>' +
                                            '<td style="text-align:right">' + item.SumOfTax.toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCStoreMonthlyReportBody.append(row);
                                    });

                                    $("#lblM_TotalCStoreSale").text(GlbReport.SumOfCStoreSale.toFixed(2));
                                    $("#lblM_GSTCollected").text(GlbReport.SumOfTax.toFixed(2));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="6" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCStoreMonthlyReportBody.append(row);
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
                        url: 'CStoreSale.aspx/GetCStoreSaleReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCStoreDayReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    $.each(data, function (index, item) {
                                        GlbReport.CStoreSale = parseFloat(GlbReport.CStoreSale || 0) + parseFloat(item.CStoreSale);
                                        GlbReport.Tax = parseFloat(GlbReport.Tax || 0) + parseFloat(item.Tax);
                                        var row = '<tr>' +
                                            '<td style="text-align:center">' + (index + 1) + '</td>' +
                                            /*'<td style="text-align:center">' + item.SaleDocDate + '</td>' +*/
                                            '<td style="text-align:center"><a id="aid" href="../EOD/TenderDetailsNew.aspx?dt=' + item.SaleDocDate + '&sid=' + item.SiteCode + '&tid=' + item.ID + '" target="_blank">' + item.SaleDocDate + '</a></td>' +
                                            '<td style="text-align:center">' + item.SiteName + '</td>' +
                                            '<td style="text-align:right">' + item.CStoreSale + '</td>' +
                                            '<td style="text-align:right">' + item.Tax + '</td>' +
                                            '</tr>';
                                        tblCStoreDayReportBody.append(row);
                                    });

                                    $("#lbl_TotalCStoreSale").text(GlbReport.CStoreSale.toFixed(2));
                                    $("#lbl_GSTCollected").text(GlbReport.Tax.toFixed(2));
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="5" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCStoreDayReportBody.append(row);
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
            $("#lbl_TotalCStoreSale").text("");
            $("#lbl_GSTCollected").text("");
            $("#lblM_TotalCStoreSale").text("");
            $("#lblM_GSTCollected").text("");
            GlbReport = {
                CStoreSale: 0,
                Tax: 0,
                SumOfTax: 0,
                SumOfCStoreSale: 0
            };
        }
        function toggle_Report() {
            tblCStoreDayReportBody.empty();
            tblCStoreMonthlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }
        function showHideTables() {
            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblCStoreDayReport.hide();
                tblCStoreMonthlyReport.show();
            } else {
                tblCStoreMonthlyReport.hide();
                tblCStoreDayReport.show();
            }
        }
        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'CStoreSale.aspx/GetCompanyForDropdown',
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
                value: 0,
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
                companyName: $('#ddlCompany option:selected').val() || 0
            };
            $.ajax({
                type: 'POST',
                url: 'CStoreSale.aspx/GetSiteByCompanyNameForDropdown',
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
                    value: item.SiteId != null ? item.SiteId : item.SiteCode,
                    text: item.SiteName
                }));
            });
        }
    </script>
</asp:Content>


