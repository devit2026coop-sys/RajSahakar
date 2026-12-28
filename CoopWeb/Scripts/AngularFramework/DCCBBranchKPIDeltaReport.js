var MasterMod = angular.module('KPIDCCBBranchDeltaReportModule', ['angularUtils.directives.dirPagination']);
MasterMod.controller("KPIDCCBBranchDeltaReportECont", function ($scope, $rootScope, $http) {
    /*------------Paging and Filter-----------------*/
    $scope.DataPaging = {
        searchBoxDivId: 'search-filter',
        currentPageID: 1,
        pageSize: 300,
        sortExpression: '',
        sortDirection: '1',
        searchParameters: []
    }
    $rootScope.pageRequest = function (pageid, callback) {
        $scope.DataPaging.currentPageID = parseInt(pageid);
        $scope.DataPaging.searchParameters.splice(0, $scope.DataPaging.searchParameters.length);
        var ln = $('#' + $scope.DataPaging.searchBoxDivId).find('input:text,select,input:checkbox,input:radio').length;
        var indx = 1;
        $('#' + $scope.DataPaging.searchBoxDivId).find('input:text,select,input:checkbox,input:radio').each(function () {

            if ($(this).attr("type") == "checkbox" && $(this).attr('type') != undefined) {
                if ($(this).is(":checked")) {
                    var parameter = { Key: $(this).attr('name'), Value: $(this).val() }
                    $scope.DataPaging.searchParameters.push(parameter);
                }
            } else if ($(this).attr("type") == "radio" && $(this).attr('type') != undefined) {
                if ($(this).is(":checked")) {
                    var parameter = { Key: $(this).attr('name'), Value: $(this).val() }
                    $scope.DataPaging.searchParameters.push(parameter);
                }
            } else {
                if ($(this).val() != '' && $(this).val() != null && $(this).attr('name') != undefined) {
                    var parameter = { Key: $(this).attr('name'), Value: $(this).val() }
                    $scope.DataPaging.searchParameters.push(parameter);
                }
            }
            if (indx == ln) {
                //  _currentPageID = 1;
                callback();
            }
            ++indx;
        });
    }
    $rootScope.SetDataPaging = function () {
        if ($rootScope.DataPagingDetails.TotalRecords > 0) {
            $rootScope.DataPagingDetails.TotalPages = parseInt(($rootScope.DataPagingDetails.TotalRecords / $rootScope.DataPagingDetails.PageSize)) + (($rootScope.DataPagingDetails.TotalRecords % $rootScope.DataPagingDetails.PageSize == 0) ? 0 : 1);
            $rootScope.DataPagingDetails.StartRecord = ($rootScope.DataPagingDetails.TotalRecords == 0) ? 0 : ((($rootScope.DataPagingDetails.PageNumber - 1) * $rootScope.DataPagingDetails.PageSize) + 1);
            $rootScope.DataPagingDetails.EndRecord = ($rootScope.DataPagingDetails.TotalPages == $rootScope.DataPagingDetails.PageNumber || $rootScope.DataPagingDetails.TotalRecords == 0) ? $rootScope.DataPagingDetails.TotalRecords : ((($rootScope.DataPagingDetails.PageNumber - 1) * $rootScope.DataPagingDetails.PageSize) + $rootScope.DataPagingDetails.PageSize);
            $rootScope.DataPagingDetails.StartPageNumber = 1;
            $rootScope.DataPagingDetails.EndPageNumber = $rootScope.DataPagingDetails.TotalPages;
            if ($rootScope.DataPagingDetails.TotalPages > 5 && $rootScope.DataPagingDetails.PageNumber > 0) {
                $rootScope.DataPagingDetails.StartPageNumber = $rootScope.DataPagingDetails.PageNumber == 1 ? 1 : $rootScope.DataPagingDetails.PageNumber - 1;
                $rootScope.DataPagingDetails.EndPageNumber = $rootScope.DataPagingDetails.StartPageNumber + 4;
                if ($rootScope.DataPagingDetails.EndPageNumber > $rootScope.DataPagingDetails.TotalPages) {
                    $rootScope.DataPagingDetails.EndPageNumber = $rootScope.DataPagingDetails.TotalPages;
                    $rootScope.DataPagingDetails.StartPageNumber = $rootScope.DataPagingDetails.StartPageNumber > 4 ? $rootScope.DataPagingDetails.EndPageNumber - 4 : $rootScope.DataPagingDetails.StartPageNumber;
                }
            }
        }
        $scope.DataPaging.TotalRecords = $rootScope.DataPagingDetails.TotalRecords
    }
    $rootScope.PagingRange = function (startPage, endPage, totalPages, step) {
        step = step || 1;
        var input = [];

        for (var tStart = startPage; tStart <= endPage && tStart <= totalPages; tStart++) {
            input.push(tStart);
        }
        return input;
    };
    $scope.searchRequest = function (callback) {
        //$scope.DataPaging.searchParameters = [];
        $scope.DataPaging.searchParameters.splice(0, $scope.DataPaging.searchParameters.length);
        var ln = $('#' + $scope.DataPaging.searchBoxDivId).find('input:text,select,input:checkbox,input:radio').length;
        var indx = 1;
        $('#' + $scope.DataPaging.searchBoxDivId).find('input:text,select,input:checkbox,input:radio').each(function () {

            if ($(this).attr("type") == "checkbox" && $(this).attr('type') != undefined) {
                if ($(this).is(":checked")) {
                    var parameter = { Key: $(this).attr('name'), Value: $(this).val() }
                    $scope.DataPaging.searchParameters.push(parameter);
                }
            } else if ($(this).attr("type") == "radio" && $(this).attr('type') != undefined) {
                if ($(this).is(":checked")) {
                    var parameter = { Key: $(this).attr('name'), Value: $(this).val() }
                    $scope.DataPaging.searchParameters.push(parameter);
                }
            } else {
                if ($(this).val() != '' && $(this).val() != null && $(this).attr('name') != undefined) {
                    var parameter = { Key: $(this).attr('name'), Value: $(this).val() }
                    $scope.DataPaging.searchParameters.push(parameter);
                }
            }
            if (indx == ln) {
                $scope.DataPaging.currentPageID = 1;
                callback();
            }
            ++indx;
        });
    }

    $scope.SearchText = "";
    $scope.Filter = [];
    $scope.ClearSearch = function () {
        $scope.Month = String($scope.PreviousMonthId);
        $scope.PLDB = {
            PldbId: "0"
        };
        $scope.SelectedKPIAreaId = "0";
        $scope.PLDBReportData = [];
        $scope.ShowPLDBReport = false;
    };

    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 50;
    $scope.ShowSummary = true;
    $scope.ShowDetails = false;

    $scope.DCCBDeltaReport = [];
    $scope.ReportMonths = [];
    $scope.DeltaMonths = [];
    $scope.ShowDCCBDeltaReport = false;

    $scope.SelectedMonthName = "";
    $scope.SelectedYear = "";
    $scope.SelectedYearName = "";
    // Initialize model
    $scope.DCCBkpiModel = {
        LoanBankID: null
    };

    $scope.SetPreviousMonth = function () {

        var currentMonth = new Date().getMonth(); // 0 = January

        if (currentMonth == 0) {
            $scope.PreviousMonthId = 12;
            $scope.PreviousMonth = "December";
        }
        else {
            $scope.PreviousMonthId = currentMonth;
            $scope.PreviousMonth = new Date(new Date().getFullYear(), currentMonth - 1, 1).toLocaleString('default', { month: 'long' });
        }

        $scope.Month = String($scope.PreviousMonthId);
    };

    $scope.GetFinancialYear = function () {
        return $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=FINANCIALYEAR&MasterCode=-1")
            .success(function (data) {
                if (data != null) {
                    $scope.FinancialYearList = data
                        .map(function (item) {
                            return {
                                FinYearId: item.FIN_YEAR_MASTR_ID,
                                FinYearName: item.FIN_YEAR_START + '-' + item.FIN_YEAR_END
                            };
                        })
                        .filter(function (item) {
                            return item.FinYearId == '1086';
                        });

                    if ($scope.FinancialYearList.length > 0) {
                        $scope.FinYear = '1086';
                    }
                }
                else {
                    $scope.FinancialYearList = [];
                }

            }).error(function () {
                $scope.FinancialYearList = [];
            });
    };

    $scope.OnPageLoad = function () {
        $scope._language = _language;
        if (_language == 'en-us') {
            $http.get(SiteUrl + "/Translations/Translation_EN.json").
                success(function (data, status) {
                    $scope.translation = data;
                }).
                error(function (data, status) {
                    alert("Error while translation");
                });
        }
        else {
            $http.get(SiteUrl + "/Translations/Translation_HI.json").
                success(function (data, status) {
                    $scope.translation = data;
                }).
                error(function (data, status) {
                    alert("Error while translation");
                });

            $scope.ClearUnitForm = function () {
                $scope.UnitMaster = null;
            };
        }

        $scope.GetFinancialYear();

        $scope.PLDB = {
            PldbId: 0
        };

        $scope.RoleId = $('#hdnRoleId').val();
        console.log('RoleId', $scope.RoleId);

        $scope.SetPreviousMonth();
        $scope.LoanBankList();
        $scope.ShowPLDBReport = false;
        $scope.ShowViewButton = false;
        $scope.SelectedPLDBName = "";
        //$scope.ShowPLDBDetails = false;
        $scope.ShowPLDBDetails = false;
    };

    $scope.SearchDCCBDeltaReport = function () {

        if (!$scope.FinYear || $scope.FinYear == "0") {
            toastr.warning("Please select Financial Year.");
            return;
        }

        var selectedFY = ($scope.FinancialYearList || []).find(function (item) {
            return String(item.FinYearId) === String($scope.FinYear);
        });

        if (!selectedFY) {
            toastr.warning("Financial Year not found.");
            return;
        }

        var selectedMonth = Number($scope.Month) || (new Date().getMonth() + 1);

        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

        $scope.SelectedMonthName = monthNames[selectedMonth - 1];
        $scope.SelectedYear = selectedFY.FinYearId;
        $scope.SelectedYearName = selectedFY.FinYearName;
        $scope.ccbId = $scope.DCCBkpiModel.LoanBankID ?? 0;
        $scope.ShowDCCBDeltaReport = false;

        $(".se-pre-con").fadeIn("slow");

        $http.get(SiteUrl + "/MIS/GetDCCBBranchDeltaProgressReport", {
            params: { FinancialYearId: selectedFY.FinYearId, Month: selectedMonth, ccbId: $scope.ccbId ?? 0 }
        }).then(function (response) {

            var data = response.data || [];

            if (typeof data === "string") {
                data = JSON.parse(data);
            }

            $scope.DCCBDeltaReport = data;
            $scope.ReportMonths = [];
            $scope.DeltaMonths = [];

            if (data.length > 0) {

                var firstRow = data[0];
                var columns = Object.keys(firstRow);

                // Previous month Marks Obtained columns
                angular.forEach(monthNames, function (monthName) {
                    var marksColumn = monthName + " Marks Obtained";
                    if (columns.indexOf(marksColumn) !== -1) {
                        $scope.ReportMonths.push({
                            name: monthName,
                            column: marksColumn
                        });
                    }
                });

                // Selected month marks column
                var selectedMarksColumn = "Selected Month Marks";
                if (columns.indexOf(selectedMarksColumn) !== -1) {
                    $scope.ReportMonths.push({
                        name: $scope.SelectedMonthName,
                        column: selectedMarksColumn
                    });
                }

                // Previous month Delta columns
                angular.forEach(monthNames, function (monthName) {
                    var deltaColumn = monthName + " Delta";
                    if (columns.indexOf(deltaColumn) !== -1) {
                        $scope.DeltaMonths.push({
                            name: monthName,
                            column: deltaColumn
                        });
                    }
                });
            }

            $scope.ShowDCCBDeltaReport = true;

        }).catch(function (error) {
            console.error("DCCB Delta Report Error:", error);
            $scope.DCCBDeltaReport = [];
            $scope.ReportMonths = [];
            $scope.DeltaMonths = [];
            toastr.error("Unable to get DCCB Delta Progress Report.");

        }).finally(function () {
            $(".se-pre-con").fadeOut("slow");
        });
    };

    $scope.LoanBankList = function () {
        $http.post(SiteUrl + "/GopalCreditCard/Get_CCBList/?id=0").
            success(function (data, status) {
                $scope.BankMasterList = data;
                var districtid = $('#hdnDistrictId').val();
                var levelid = $('#hdnLevelIdId').val();
                var ccbObj = $scope.BankMasterList.filter(function (x) { return x.DistrictId == districtid; })[0];
                var CCBId = ccbObj ? ccbObj.CCBId : null;
                // Bank login
                if (levelid == "7" && districtid) {
                    $scope.IsBankFreezed = true;
                    $scope.DCCBkpiModel.LoanBankID = CCBId.toString();
                }
                else {
                    $scope.IsBankFreezed = false;
                }
            }).
            error(function (data, status) {
                $scope.BankMasterList = [];
            });
    };

    $scope.ClearDCCBDeltaReport = function () {
        $scope.Month = "";
        $scope.DCCBDeltaReport = [];
        $scope.ReportMonths = [];
        $scope.DeltaMonths = [];
        $scope.ShowDCCBDeltaReport = false;
    };


    $scope.ExportDCCBDeltaReportToExcel = async function () {

        if (!$scope.DCCBDeltaReport || $scope.DCCBDeltaReport.length === 0) {
            toastr.warning("No data available for Excel export.");
            return;
        }

        if (typeof ExcelJS === "undefined") {
            toastr.error("ExcelJS library is not loaded.");
            return;
        }

        try {

            var workbook = new ExcelJS.Workbook();
            var worksheet = workbook.addWorksheet("DCCB Delta Report");
            var data = $scope.DCCBDeltaReport;
            var reportMonths = $scope.ReportMonths || [];
            var deltaMonths = $scope.DeltaMonths || [];
            var totalColumns = 3 + reportMonths.length + deltaMonths.length;
            var selectedMonthName = $scope.SelectedMonthName || "";
            var selectedYearName = $scope.SelectedYearName || "";
            var COLORS = { TEAL: "FF1899A0", WHITE: "FFFFFFFF", BLACK: "FF000000", BORDER: "FF777777" };
            worksheet.mergeCells(1, 1, 1, totalColumns);
            var heading = worksheet.getCell(1, 1);
            heading.value = "CCB Rank According to KPI Month " + selectedMonthName + " " + selectedYearName;
            heading.font = { name: "Arial", size: 14, bold: true, color: { argb: COLORS.BLACK } };
            heading.alignment = { horizontal: "center", vertical: "middle" };
            worksheet.getRow(1).height = 30;
            var headers = ["Rank", "Name of CCB", "Name of MD"];

            angular.forEach(reportMonths, function (month) {
                headers.push(month.name + " %");
            });

            angular.forEach(deltaMonths, function (month) {
                headers.push("Delta Progress as compared to " + month.name);
            });

            var headerRow = worksheet.getRow(3);

            headers.forEach(function (header, index) {
                var cell = headerRow.getCell(index + 1);
                cell.value = header;
                cell.fill = { type: "pattern", pattern: "solid", fgColor: { argb: COLORS.TEAL } };
                cell.font = { name: "Arial", size: 10, bold: true, color: { argb: COLORS.WHITE } };
                cell.alignment = { horizontal: "center", vertical: "middle", wrapText: true };

                cell.border = {
                    top: { style: "thin", color: { argb: COLORS.BORDER } },
                    bottom: { style: "thin", color: { argb: COLORS.BORDER } },
                    left: { style: "thin", color: { argb: COLORS.BORDER } },
                    right: { style: "thin", color: { argb: COLORS.BORDER } }
                };
            });

            headerRow.height = 45;
            data.forEach(function (item, index) {

                var rowData = [index + 1, item["Name of CCB"] || "", item["Name of MD"] || ""];

                angular.forEach(reportMonths, function (month) {
                    rowData.push(Number(item[month.column]) || 0);
                });
                angular.forEach(deltaMonths, function (month) {
                    rowData.push(Number(item[month.column]) || 0);
                });

                var row = worksheet.addRow(rowData);

                row.eachCell(function (cell, colNumber) {
                    cell.font = { name: "Arial", size: 10, color: { argb: COLORS.BLACK } };
                    cell.alignment = { horizontal: colNumber <= 3 ? "left" : "center", vertical: "middle" };
                    cell.border = {
                        top: { style: "thin", color: { argb: COLORS.BORDER } },
                        bottom: { style: "thin", color: { argb: COLORS.BORDER } },
                        left: { style: "thin", color: { argb: COLORS.BORDER } },
                        right: { style: "thin", color: { argb: COLORS.BORDER } }
                    };

                    if (colNumber >= 4) {
                        cell.numFmt = "0.00";
                    }
                });

                row.height = 22;

            });

            worksheet.getColumn(1).width = 10;
            worksheet.getColumn(2).width = 32;
            worksheet.getColumn(3).width = 28;

            for (var i = 4; i <= totalColumns; i++) {
                worksheet.getColumn(i).width = 20;
            }

            worksheet.views = [{ state: "frozen", ySplit: 3, xSplit: 3, showGridLines: false }];
            var buffer = await workbook.xlsx.writeBuffer();
            var blob = new Blob([buffer], { type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" });
            var url = window.URL.createObjectURL(blob);
            var link = document.createElement("a");
            link.href = url;
            link.download = "DCCB_Delta_Progress_Report_" + selectedMonthName + ".xlsx";
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            window.URL.revokeObjectURL(url);
            //toastr.success("Excel report exported successfully.");
        }
        catch (error) {
            console.error("DCCB Excel Export Error:", error);
            toastr.error("Unable to export Excel report.");
        }
    };

    $scope.OnPageLoad();

});
function tableToExcel(tableid, filename = '') {

    var table = document.getElementById(tableid);
    var html = table.outerHTML.replace(/ /g, '%20');

    var file = filename ? filename + '.xls' : 'excel_data.xls';

    var downloadlink = document.createElement("a");
    document.body.appendChild(downloadlink);

    downloadlink.href = 'data:application/vnd.ms-excel,' + html;
    downloadlink.download = file;

    downloadlink.click();
    document.body.removeChild(downloadlink);
}

MasterMod.filter('inrCurrency', function () {
    return function (input) {
        if (!input)
            return input;
        var num = parseFloat(input);
        if (isNaN(num)) return input;
        return num.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
    };
});
