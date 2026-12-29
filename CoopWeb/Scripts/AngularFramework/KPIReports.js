var MasterMod = angular.module('SocietyKPIReportModule', ['angularUtils.directives.dirPagination']);
MasterMod.controller("SocietKPIReportECont", function ($scope, $rootScope, $http, $timeout) {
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
        $scope.FinYear = "0";
        $scope.KPIFor = "0";
        $scope.Month = "";
        $scope.showSearchDate = false;
        $scope.showSearchText = true;
        $scope.DataPaging.currentPageID = 1;
        $scope.DataPaging.searchParameters = [];
        window.location = "../MIS/KPIReports";
    }
    /*------------End Paging and Filter-----------------*/
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 50;
    $scope.ShowSummary = true;
    $scope.ShowDetails = false;
    $scope.AppliedKPIFor = "";


    $scope.KPIChanged = function () {
        $scope.Offices = [];
    };

    $scope.KPITypeChanged = function () {
        $scope.Offices = [];
        $scope.OfficeId = null;

        //$scope.PLDB = [];
        $scope.PldbId = null;


        if (!$scope.Month) {
            alert("Please select Month.");
            return;
        }

        if (!$scope.KPIFor) {
            alert("Please select KPI Report Type.");
            return;
        }

        if ($scope.KPIFor == 'RAO' || $scope.KPIFor == 'SA' || $scope.KPIFor == 'UpbhoktaBhandars' || $scope.KPIFor == 'PACS' || $scope.KPIFor == "PLDB" || $scope.KPIFor == "UnitOffice" || $scope.KPIFor == "DCCB" || $scope.KPIFor == "DCCBBranch") {
            $scope.GetKPIOffices($scope.KPIFor, $scope.Month, $scope.FinYear);
        }
    };

    $scope.GetKPIOffices = function (kpiFor, Month, FinYear) {
        $http.get('/MIS/GetKPIOffices', {
            params: { KPIFor: kpiFor, Month: Month, FinancialYearId: FinYear }
        }).then(function (response) {
            $scope.Offices = response.data;
        }, function (error) {
            console.log(error);
        });

    };

    $scope.SearchPLDB = function () {

        if (!$scope.PldbId || !$scope.PldbId || $scope.PldbId == "0") {
            alert("Please select PLDB.");
            return;
        }
        var selectedPLDB = $scope.PLDBList.find(function (item) {
            return String(item.PldbId) === String(pldbId);
        });

        if (selectedPLDB) {
            $scope.SelectedPLDBName = selectedPLDB.PLDBName;
        }

        $scope.ShowViewButton = true;
    };

    $scope.Search = function () {

        if ($scope.FinYear == "0") {
            alert("Please select Financial Year.");
            return;
        }

        if (!$scope.Month) {
            alert("Please select Month.");
            return;
        }

        if (!$scope.KPIFor) {
            alert("Please select KPI Report Type.");
            return;
        }

        $scope.GetKPIReport();
    };

    $scope.IsPACSIndicator = function (item, indicatorId) {
        return item.KPIIndicatorsId == indicatorId;
    };

    $scope.GetKPIReport = function (officeId, financialYearId, month, kpiFor, DistrictId, divisionId, UnitResionId, ActId, DCCBId, CCBBranchId) {
        var formData = { OfficeId: officeId, FY: financialYearId, Month: month, KPIFor: kpiFor, DistrictId: DistrictId, DivisionId: divisionId, UnitResionId: UnitResionId, ActId: ActId, DCCBId: DCCBId, DCCBBranchId: CCBBranchId };
        $http({ method: "POST", url: '/MIS/GetKPIReport', data: JSON.stringify(formData) }).then(function (response) {
            $scope.ReportData = response.data;
            if (kpiFor == 'DCCB' && $scope.ReportData.length > 0) {
                var first = $scope.ReportData[0];
                var financialYearStart = parseInt(first.FY, 10);
                $scope.ReportCalendarYear = parseInt($scope.Month, 10) >= 4 ? financialYearStart : financialYearStart + 1;
                $scope.DCCBDistrictName = first.DISTRICT_ENG;
                $scope.DCCBOfficerNameEn = first.OfficerNameEn;
                $scope.PrepareDCCBReport($scope.ReportData);
            }
            else {
                $scope.DCCBReportGroups = [];
            }

            if (kpiFor == 'DCCBBranch' && $scope.ReportData.length > 0) {
                var first = $scope.ReportData[0];
                console.log('first', first);
                var financialYearStart = parseInt(first.FY, 10);
                $scope.ReportCalendarYear = parseInt($scope.Month, 10) >= 4 ? financialYearStart : financialYearStart + 1;
                $scope.DCCBMDName = first.CCBNameShort;
                $scope.DCCBBranchName = first.BranchNameEn;
                $scope.DCCBBranchOfficerNameEn = first.OfficerNameEn;
                $scope.PrepareDCCBBranchReport($scope.ReportData);
            }
            else {
                $scope.DCCBBranchReportGroups = [];
            }

            if ($scope.ReportData.length > 0) {
                var first = $scope.ReportData[0];
                $scope.OfficeName = first.OfficeNameEn;
                $scope.MonthName = first.MonthName;
                $scope.FY = first.FY;
                $scope.DISTRICT_ENG = first.DISTRICT_ENG;

                switch (first.KPIFor) {

                    case "RAO":
                        $scope.ReportHeading = $scope.OfficeName + " क्षेत्रीय अंकेक्षण अधिकारी का " + $scope.MonthName + " (" + $scope.FY + ") प्रगति रिपोर्ट कार्ड";
                        break;

                    case "SA":
                        $scope.ReportHeading = $scope.OfficeName + " विशेष लेखा परीक्षक का " + $scope.MonthName + " (" + $scope.FY + ") प्रगति रिपोर्ट कार्ड";
                        break;

                    case "UpbhoktaBhandars":
                        $scope.ReportHeading = $scope.DISTRICT_ENG + " " + $scope.OfficeName + " होलसेल भण्डार की " + $scope.MonthName + " (" + $scope.FY + ") तक प्रगति रिपोर्ट";
                        break;

                    case "UnitOffice":
                        if (first.KPIFor == "UnitOffice") {
                            $scope.UnitOfficeReportHeading = {
                                Department: "Government of Rajasthan",
                                SubDepartment: "Cooperative Department",
                                ReportTitle: "MONTHLY PROGRESS REPORT CARD",
                                ReportSubTitle: "Based on Work Performance (KPI)",
                                District: first.DISTRICT_ENG,
                                MonthYear: first.MonthName + ", " + (parseInt($scope.Month) >= 4 ? $scope.FY.split('-')[0] : $scope.FY.split('-')[1])
                            };
                        }
                        break;

                    case "PACS":
                        $scope.ReportHeading = "KPI For " + $scope.OfficeName + " PACS " + $scope.MonthName + " (" + $scope.FY + ") तक प्रगति रिपोर्ट";
                        break;

                    default:
                        $scope.ReportHeading = "";
                        break;
                }
            }
        });
    };



       $scope.LoadMaster = function () {
        return $http.get(SiteUrl + "/pldb/LoadMaster")
            .then(function (response) {
                $scope.PLDBList = JSON.parse(response.data.DataList).PLDB || [];
                var districtid = $('#hdnDistrictId').val();
                var LoginPldbId = $('#hdnPldbId').val();
                if (LoginPldbId && LoginPldbId !== '0') {
                    $scope.$evalAsync(function () {
                        $scope.PLDB = $scope.PLDB || {};
                        $scope.PLDB.PldbId = LoginPldbId.toString();
                        $scope.CheckPLDBAdminLock();
                    });
                }
            }, function () {
                $scope.PLDBList = [];
            });
    };

    $scope.LoadMaster();

    $scope.getPLDBKPINumber = function (kpiAreaId, index) {
        var number = 0;
        var previousAreaId = null;
        for (var i = 0; i <= index; i++) {
            var currentAreaId = $scope.PLDBReportData[i].KPIAreaId;
            if (String(currentAreaId) !== String(previousAreaId)) {
                number++;
                previousAreaId = currentAreaId;
            }
        }
        return number;
    };

    $scope.getPLDBKPIAreaRowSpan = function (kpiAreaId, index) {
        var count = 0;
        for (var i = index; i < $scope.PLDBReportData.length; i++) {
            if (String($scope.PLDBReportData[i].KPIAreaId) === String(kpiAreaId)) {
                count++;
            }
            else {
                break;
            }
        }

        return count;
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

    $scope.BackToSummary = function () {

        $scope.ShowSummary = true;
        $scope.ShowDetails = false;

        $timeout(function () {
            window.scrollTo(0, 0);
            var scrollingElement = document.scrollingElement || document.documentElement;
            scrollingElement.scrollTop = 0
            var element = document.getElementById("KPIReportExport");

            while (element && element !== document.body) {
                if (element.scrollHeight > element.clientHeight) {
                    element.scrollTop = 0;
                }
                element = element.parentElement;
            }

            document.body.scrollTop = 0;
        }, 300);
    };

    $scope.getKPIAreaRowSpan = function (kpiAreaId, index) {
        if (!$scope.ReportData || !$scope.ReportData.length) {
            return 1;
        }

        var count = 1;
        for (var i = index + 1; i < $scope.ReportData.length; i++) {
            if ($scope.ReportData[i].KPIAreaId == kpiAreaId) {
                count++;
            } else {
                break;
            }
        }

        return count;
    };

    $scope.getKPINumber = function (kpiAreaId, index) {
        var number = 0;
        var previousKPIAreaId = null;

        for (var i = 0; i <= index; i++) {

            if ($scope.ReportData[i].KPIAreaId != previousKPIAreaId) {
                number++;
                previousKPIAreaId = $scope.ReportData[i].KPIAreaId;
            }
        }

        return number;
    };

    $scope.GetKPIOverallRating = function (officeId, districtid, divisionId, resionId, unitresionid, actid, dccbid, dccbbranchid) {
        $http.get(SiteUrl + "/MIS/GetKPIOverallRating", {
            params: { KPIFor: $scope.KPIFor, OfficeId: officeId, FY: $scope.FinYear || "", Month: $scope.Month || 0, DistrictId: districtid || 0, DivisionId: divisionId || 0, ResionId: resionId || 0, UnitResionId: unitresionid || "", ActId: actid || "", DCCBId: dccbid || 0, DCCBBranchId: dccbbranchid || 0 }
        }).then(function (response) {
            $scope.OverallRating = response.data[0];
        }, function (error) {
            $scope.OverallRating = null;
        });
    };

    $scope.GetKPI_PerformanceCriteria = function (criteriaForKPI) {
        $http.get(SiteUrl + "/MIS/GetKPI_PerformanceCriteria", {
            params: { criteriaForKPI: criteriaForKPI }
        }).then(function (response) {
            $scope.PerformanceCriteria = response.data;
        }, function (error) {
            $scope.PerformanceCriteria = [];
        });
    };

    $scope.GetAchievementText = function (id) {
        switch (parseInt(id)) {

            case 1:
                return "Less than 5 Hours";

            case 2:
                return "5 Hrs to Less than 6 Hrs";

            case 3:
                return "6 Hrs to Less than 7 Hrs";

            case 4:
                return "7 Hrs to Less than 8 Hrs";

            case 5:
                return "8 Hrs to Less than 9 Hrs";

            case 6:
                return "9 Hrs and Greater than 9 Hrs";

            default:
                return "";
        }
    };


    $scope.ViewReport = function (item) {
        debugger;
        $scope.ShowSummary = false;
        $scope.ShowDetails = true;
        $scope.GetKPIReport(item.OfficeId, $scope.FinYear, $scope.Month, $scope.KPIFor, item.districtId, item.DivisionId, item.UnitResionId, item.ActId, item.CCBId, item.CCBBranchId);
        $scope.GetKPIOverallRating(item.OfficeId, item.districtId, item.DivisionId, item.ResionId, item.UnitResionId, item.ActId, item.CCBId, item.CCBBranchId);
        $scope.GetKPI_PerformanceCriteria($scope.KPIFor);
    };

    $scope.GetPLDBKPIOverallRating = function (pldbId) {
        $http.get(SiteUrl + "/MIS/GetKPIPLDBOverallRating", {
            params: { KPIfor: "PLDB", Month: $scope.Month || 0, FY: $scope.FinYear || "", PldbId: pldbId }
        }).then(function (response) {
            var data = response.data;
            if (data && data.length > 0) {
                $scope.PLDBOverallRating = data[0];
            }
            else {
                $scope.PLDBOverallRating = null;
            }
        }, function (error) {
            console.log("PLDB Overall Rating Error:", error);
            $scope.PLDBOverallRating = null;
        });
    };

    $scope.ViewPLDB = function (item) {
        var pldbId = item.PldbId;

        if (!pldbId || pldbId == "0") {
            alert("Please select PLDB.");
            return;
        }

        $scope.SelectedPLDBName = item.PLDBName;

        $http.get(SiteUrl + "/KPI/GetPLDBKPIResult", {
            params: { pldbId: pldbId, month: $scope.Month, kpiFor: "PLDB" }
        }).then(function (response) {

            $scope.PLDBReportData = response.data;

            $scope.PLDBTotalWeightedMarks = 0;
            $scope.PLDBTotalMarksObtained = 0;

            angular.forEach($scope.PLDBReportData, function (item) {
                $scope.PLDBTotalWeightedMarks += parseFloat(item.WeightedMarks || 0);
                $scope.PLDBTotalMarksObtained += parseFloat(item.MarksObtained || 0);
            });

            $scope.PLDBTotalWeightedMarks = $scope.PLDBTotalWeightedMarks.toFixed(2);
            $scope.PLDBTotalMarksObtained = $scope.PLDBTotalMarksObtained.toFixed(2);

            $scope.GetPLDBKPIOverallRating(pldbId);

            $scope.GetKPI_PerformanceCriteria($scope.KPIFor);

            $scope.ShowSummary = false;
            $scope.ShowPLDBDetails = true;
            //$scope.ShowViewButton = false;
        });
    };

    $scope.BackFromPLDB = function () {
        $scope.ShowPLDBDetails = false;
        $scope.ShowSummary = true;
        $scope.ShowViewButton = true;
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

        $scope.UserRegistration = {};
        $scope.UserRegistration = {
            OfficeId: 0
        };

        $scope.PLDB = {
            PldbId: 0
        };

        $scope.SetPreviousMonth();
        $scope.ShowViewButton = false;
        $scope.SelectedPLDBName = "";
        $scope.ShowPLDBDetails = false;
        $scope.SelectedPLDBName = "";
        $scope.PLDBReportData = [];
        $scope.GopalCreditCardModel = {};
        $scope.Divisions = [{}];
        $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=division&MasterCode=-1").
            success(function (data, status) {
                $scope.Divisions = data;
            }).
            error(function (data, status) {
                $scope.Divisions = [];
            });
    };

    $scope.DCCBReportGroups = [];

    $scope.PrepareDCCBReport = function (data) {
        $scope.DCCBReportGroups = [];

        $scope.DCCBTotalWeightedMarks = 0;
        $scope.DCCBTotalMarksObtained = 0;

        if (!data || !data.length) {
            return;
        }

        angular.forEach(data, function (item) {

            var heading = $scope.DCCBReportGroups.find(function (x) {
                return x.DCCBHeading === item.DCCBHeading;
            });

            if (!heading) {
                heading = { DCCBHeading: item.DCCBHeading, Areas: [], TotalWeightedMarks: 0, TotalMarksObtained: 0 };
                $scope.DCCBReportGroups.push(heading);
            }

            var area = heading.Areas.find(function (x) {
                return String(x.KPIAreaId) === String(item.KPIAreaId);
            });

            if (!area) {
                area = {
                    KPIAreaId: item.KPIAreaId,
                    KPIArea: item.KPIArea,
                    Indicators: [],
                    TotalWeightedMarks: 0,
                    TotalMarksObtained: 0
                };

                heading.Areas.push(area);
            }

            area.Indicators.push(item);
            var weightedMarks = parseFloat(item.WeightedMarks) || 0;
            var marksObtained = parseFloat(item.MarksObtained) || 0;
            area.TotalWeightedMarks += weightedMarks;
            area.TotalMarksObtained += marksObtained;
            heading.TotalWeightedMarks += weightedMarks;
            heading.TotalMarksObtained += marksObtained;
            $scope.DCCBTotalWeightedMarks += weightedMarks;
            $scope.DCCBTotalMarksObtained += marksObtained;
        });
    };

    $scope.getDCCBHeadingNumber = function (index) {
        return String.fromCharCode(65 + index);
    };

    $scope.getDCCBAreaNumber = function (headingIndex, areaIndex) {
        return areaIndex + 1;
    };

    $scope.isBlankIndicator = function (id) {
        var blankIds = [1226, 1227, 1240, 1251, 1255, 1256, 1257, 1264, 1265, 1273];
        return blankIds.indexOf(parseInt(id)) !== -1;
    };

    $scope.DCCBBranchReportGroups = [];

    $scope.PrepareDCCBBranchReport = function (data) {
        $scope.DCCBBranchReportGroups = [];

        $scope.DCCBBranchTotalWeightedMarks = 0;
        $scope.DCCBBranchTotalMarksObtained = 0;

        if (!data || !data.length) {
            return;
        }

        angular.forEach(data, function (item) {

            var heading = $scope.DCCBBranchReportGroups.find(function (x) {
                return x.DCCBHeading === item.DCCBHeading;
            });

            if (!heading) {
                heading = { DCCBHeading: item.DCCBHeading, Areas: [], TotalWeightedMarks: 0, TotalMarksObtained: 0 };
                $scope.DCCBBranchReportGroups.push(heading);
            }

            var area = heading.Areas.find(function (x) {
                return String(x.KPIAreaId) === String(item.KPIAreaId);
            });

            if (!area) {
                area = {
                    KPIAreaId: item.KPIAreaId,
                    KPIArea: item.KPIArea,
                    Indicators: [],
                    TotalWeightedMarks: 0,
                    TotalMarksObtained: 0
                };

                heading.Areas.push(area);
            }

            area.Indicators.push(item);
            var weightedMarks = parseFloat(item.WeightedMarks) || 0;
            var marksObtained = parseFloat(item.MarksObtained) || 0;
            area.TotalWeightedMarks += weightedMarks;
            area.TotalMarksObtained += marksObtained;
            heading.TotalWeightedMarks += weightedMarks;
            heading.TotalMarksObtained += marksObtained;
            $scope.DCCBBranchTotalWeightedMarks  += weightedMarks;
            $scope.DCCBBranchTotalMarksObtained += marksObtained;
        });
    };

    $scope.getDCCBBranchHeadingNumber = function (index) {
        return String.fromCharCode(65 + index);
    };

    $scope.getDCCBBranchAreaNumber = function (headingIndex, areaIndex) {
        return areaIndex + 1;
    };

    $scope.isBlankDCCBBranchIndicator = function (id) {
        var blankIds = [1307, 1322, 1328, 1333];
        return blankIds.indexOf(parseInt(id)) !== -1;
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
