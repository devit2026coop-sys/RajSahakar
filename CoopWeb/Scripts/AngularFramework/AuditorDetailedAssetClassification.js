
var app = angular.module('assetClassificationMod', []);

app.controller('assetClassificationCtrl', ['$scope', '$http', '$timeout', function ($scope, $http, $timeout) {

    // =========================================================
    // INITIALIZATION
    // =========================================================

    $scope.KVSSSocietyID = $scope.KVSSSocietyID || 0;
    $scope.FinancialYear = $scope.FinancialYear || '';
    $scope.FinancialYearEnd = '';
    $scope.SelectedTabId = 1;
    $scope.SelectedViewTab = 1;

    $scope.HeaderList = [];
    $scope.TabList = [];
    $scope.SummaryList = [];

    $scope.translation = $scope.translation || {};
    $scope.SelectedTabId = 10;

    // Set financial year ending year
    $scope.SetFinancialYearEnd = function () {

        if (!$scope.FinancialYear) {
            $scope.FinancialYearEnd = '';
            return;
        }

        var parts = $scope.FinancialYear.split('-');

        if (parts.length === 2) {
            $scope.FinancialYearEnd = parts[1];
        }
        else {
            $scope.FinancialYearEnd = $scope.FinancialYear;
        }
    };

    $scope.SetFinancialYearEnd();


    // =========================================================
    // INITIAL PAGE LOAD
    // =========================================================

    $timeout(function () {

        console.log('Detailed Asset Classification - Initial Load');
        console.log('KVSSSocietyID:', $scope.KVSSSocietyID);
        console.log('FinancialYear:', $scope.FinancialYear);
        //$scope.KVSSSocietyID = 1;
        $scope.FinancialYear = '2025-26';

        if ($scope.KVSSSocietyID && $scope.FinancialYear) {

            $scope.GetAuditAssetClassificationDetails();
        }

    }, 0);


    // =========================================================
    // GET DATA
    // =========================================================


    $scope.GetAuditAssetClassificationDetails = function () {

        if (!$scope.KVSSSocietyID || !$scope.FinancialYear) {
            console.log('KVSS or FinancialYear missing.');
            return;
        }

        $('.se-pre-con').show();

        $http({
            method: 'GET',
            url: SiteUrl + 'Auditor/GetAuditAssetClassificationDetails',
            params: {
                kvssId: $scope.KVSSSocietyID,
                financialYear: $scope.FinancialYear,
                tabId: $scope.SelectedTabId
            }
        }).then(function (response) {

            console.log('API Response:', response.data);

            var data = response.data;

            if (!data) {
                $scope.HeaderList = [];
                $scope.TabList = [];
                return;
            }

            $scope.TabList = data.TabList || [];
            $scope.HeaderList = data.HeaderList || [];

            console.log('TabList:', $scope.TabList);
            console.log('HeaderList:', $scope.HeaderList);

            // Map database fields into AssetDetail
            angular.forEach($scope.HeaderList, function (header) {

                header.AssetDetail = {

                    HeaderId: header.HeaderId,

                    NatureOfFacility: header.NatureOfFacility || '',

                    DateOfAdvance: $scope.ConvertToDate(header.DateOfAdvance),

                    Principal: $scope.ToNumber(header.Principal),
                    Interest: $scope.ToNumber(header.Interest),

                    TotalOverdue: $scope.ToNumber(header.TotalOverdue),
                    PeriodOfOutstanding: $scope.ToNumber(header.PeriodOfOutstanding),

                    StandardAmount: $scope.ToNumber(header.StandardAmount),
                    SubStandardAmount: $scope.ToNumber(header.SubStandardAmount),
                    DoubtfulIAmount: $scope.ToNumber(header.DoubtfulIAmount),
                    DoubtfulIIAmount: $scope.ToNumber(header.DoubtfulIIAmount),
                    DoubtfulIIIAmount: $scope.ToNumber(header.DoubtfulIIIAmount),
                    LossAssetAmount: $scope.ToNumber(header.LossAssetAmount)

                };

            });

            // Set default tab
            if (!$scope.SelectedTabId && $scope.TabList.length > 0) {
                $scope.SelectedTabId = $scope.TabList[0].TabId;
            }

            console.log('SelectedTabId:', $scope.SelectedTabId);

            // $scope.CalculateSummary();

        }, function (error) {

            console.error('API Error:', error);

            alert('Unable to load asset classification data.');

        }).finally(function () {

            $('.se-pre-con').hide();

        });

    };


    // =========================================================
    // INITIALIZE DETAIL OBJECT
    // =========================================================

    $scope.InitializeAssetDetail = function (header) {

        if (!header.AssetDetail) {
            header.AssetDetail = {};
        }

        var detail = header.AssetDetail;

        detail.HeaderId = header.HeaderId;
        detail.NatureOfFacility = detail.NatureOfFacility || '';
        detail.DateOfAdvance = $scope.ConvertToDate(detail.DateOfAdvance);

        detail.Principal = $scope.ToNumber(detail.Principal);
        detail.Interest = $scope.ToNumber(detail.Interest);
        detail.TotalOverdue = $scope.ToNumber(detail.TotalOverdue);
        detail.PeriodOfOutstanding = $scope.ToNumber(detail.PeriodOfOutstanding);

        detail.StandardAmount = $scope.ToNumber(detail.StandardAmount);
        detail.SubStandardAmount = $scope.ToNumber(detail.SubStandardAmount);
        detail.DoubtfulIAmount = $scope.ToNumber(detail.DoubtfulIAmount);
        detail.DoubtfulIIAmount = $scope.ToNumber(detail.DoubtfulIIAmount);
        detail.DoubtfulIIIAmount = $scope.ToNumber(detail.DoubtfulIIIAmount);
        detail.LossAssetAmount = $scope.ToNumber(detail.LossAssetAmount);

    };


    // =========================================================
    // HELPER FUNCTIONS
    // =========================================================

    $scope.ToNumber = function (value) {

        if (value === null || value === undefined || value === '') {
            return 0;
        }

        var result = parseFloat(value);

        return isNaN(result) ? 0 : result;
    };


    $scope.ConvertToDate = function (value) {

        if (!value) {
            return null;
        }

        // Already a Date object
        if (value instanceof Date) {
            return value;
        }

        // SQL JSON date format: /Date(123456789)/
        if (typeof value === 'string' && value.indexOf('/Date(') === 0) {

            var milliseconds = parseInt(value.replace('/Date(', '').replace(')/', ''), 10);

            if (!isNaN(milliseconds)) {
                return new Date(milliseconds);
            }
        }

        var date = new Date(value);

        return isNaN(date.getTime()) ? null : date;
    };


    // =========================================================
    // TAB FUNCTIONS
    // =========================================================

    $scope.SelectViewTab = function (viewTab) {

        $scope.SelectedViewTab = viewTab;

        if (viewTab === 2) {
            $scope.CalculateSummary();
        }

    };


    // =========================================================
    // PARENT HEADER FUNCTIONS
    // =========================================================

    $scope.GetParentHeadersByTab = function (tabId) {

        console.log('GetParentHeadersByTab called with:', tabId);

        var parents = $scope.HeaderList.filter(function (header) {

            var isParent =
                header.ParentHeaderId === null ||
                header.ParentHeaderId === undefined ||
                Number(header.ParentHeaderId) === 0;

            var matchesTab = Number(header.TabId) === Number(tabId);

            console.log(
                header.HeaderId,
                header.HeaderNameEnglish,
                'TabId:', header.TabId,
                'IsParent:', isParent,
                'MatchesTab:', matchesTab
            );

            return isParent && matchesTab;

        });

        console.log('Filtered Parent Headers:', parents);

        return parents;
    };


    // =========================================================
    // LEAF HEADER FUNCTIONS
    // =========================================================

    $scope.GetLeafHeadersByParent = function (parentHeaderId) {

        return $scope.HeaderList.filter(function (header) {
            return Number(header.ParentHeaderId) === Number(parentHeaderId);
        });

    };

    // Get all descendant headers recursively
    $scope.GetAllDescendants = function (parentHeaderId, level) {

        level = level || 0;

        var result = [];

        var children = $scope.GetLeafHeadersByParent(parentHeaderId);

        angular.forEach(children, function (child) {

            child.HierarchyLevel = level + 1;

            result.push(child);

            var descendants = $scope.GetAllDescendants(
                child.HeaderId,
                level + 1
            );

            result = result.concat(descendants);
        });

        return result;
    };


    // =========================================================
    // ASSET TYPE
    // =========================================================

    $scope.GetAssetType = function (parent) {

        if (!parent) {
            return '';
        }

        return parent.HeaderNameEnglish || '';
    };


    // =========================================================
    // ROW CALCULATION
    // =========================================================

    $scope.CalculateRow = function (row) {

        if (!row.AssetDetail) {
            row.AssetDetail = {};
        }

        row.AssetDetail.Principal = $scope.ToNumber(row.AssetDetail.Principal);
        row.AssetDetail.Interest = $scope.ToNumber(row.AssetDetail.Interest);

        $scope.CalculateSummary();

    };


    // =========================================================
    // GRAND TOTAL
    // =========================================================

    $scope.GetGrandTotal = function (field) {

        var total = 0;

        angular.forEach($scope.HeaderList, function (header) {

            if (header.ParentHeaderId !== null &&
                header.ParentHeaderId !== undefined &&
                header.ParentHeaderId !== 0) {

                var detail = header.AssetDetail || {};

                total += $scope.ToNumber(detail[field]);

            }

        });

        return total;

    };


    // =========================================================
    // SUMMARY CALCULATION
    // =========================================================

    $scope.CalculateSummary = function () {

        $scope.GetAuditAssetClassificationSummary();

    };

    // =========================================================
    // SUMMARY TOTAL
    // =========================================================

    $scope.GetSummaryTotal = function (field) {

        var total = 0;

        angular.forEach($scope.SummaryList, function (item) {

            total += $scope.ToNumber(item[field]);

        });

        return total;
    };


    $scope.GetAuditAssetClassificationSummary = function () {

        if (!$scope.KVSSSocietyID || !$scope.FinancialYear) {
            return;
        }

        $scope.SummaryList = [];

        var url = SiteUrl +
            "Auditor/GetAuditAssetClassificationSummary";

        $.ajax({
            url: url,
            type: "GET",
            data: {
                kvssId: $scope.KVSSSocietyID,
                financialYear: $scope.FinancialYear,
                tabId: $scope.SelectedTabId
            },
            success: function (data) {

                if (data && data.Status == 1) {

                    $scope.$applyAsync(function () {

                        $scope.SummaryList = data.SummaryList || [];

                        $scope.TotalOverdue = data.TotalOverdue || 0;
                        $scope.ODRate = data.ODRate || 100;
                        $scope.ODProvisionRequired =
                            data.ODProvisionRequired || 0;

                    });

                }
                else {
                    console.log(data.Message);
                }
            },
            error: function (xhr) {
                console.log("Error fetching asset classification summary", xhr);
            }
        });
    };



    // =========================================================
    // SAVE BASED ON SELECTED TAB
    // =========================================================

    $scope.SaveData = function (isDraft) {

        if (!$scope.KVSSSocietyID || !$scope.FinancialYear) {
            alert('Please select KVSS and Financial Year.');
            return;
        }

        // TAB 1: DETAILED CLASSIFICATION
        if ($scope.SelectedViewTab == 1) {
            $scope.SaveDetailedClassification(isDraft);
        }

        // TAB 2: CLASSIFICATION SUMMARY
        else if ($scope.SelectedViewTab == 2) {
            $scope.SaveClassificationSummary(isDraft);
        }
    };


    // =========================================================
    // SAVE DETAILED CLASSIFICATION
    // =========================================================

    $scope.SaveDetailedClassification = function (isDraft) {

        var saveData = $scope.GetSaveData();

        if (!saveData.Details || saveData.Details.length === 0) {
            alert('No asset classification details found to save.');
            return;
        }

        $('.se-pre-con').show();

        $http.post(
            SiteUrl + 'Auditor/SaveAuditAssetClassificationDetails',
            saveData
        ).then(function (response) {

            var data = response.data;

            if (data && Number(data.Status) === 1) {

                alert(isDraft
                    ? 'Detailed Classification Draft saved successfully.'
                    : 'Detailed Classification saved successfully.');

                if (!isDraft) {
                    $scope.NavigateToNext();
                }

            } else {
                alert(data && data.Message
                    ? data.Message
                    : 'Unable to save Detailed Classification.');
            }

        }, function (error) {

            console.error(error);
            alert('Error while saving Detailed Classification.');

        }).finally(function () {
            $('.se-pre-con').hide();
        });
    };



    // =========================================================
    // PREPARE SAVE DATA
    // =========================================================

    $scope.GetSaveData = function () {

        var details = [];

        angular.forEach($scope.HeaderList, function (header) {

            // Only save leaf headers.
            if (header.ParentHeaderId !== null &&
                header.ParentHeaderId !== undefined &&
                Number(header.ParentHeaderId) !== 0) {

                var detail = header.AssetDetail || {};

                details.push({

                    HeaderId: header.HeaderId,

                    NatureOfFacility:
                        detail.NatureOfFacility || '',

                    DateOfAdvance: detail.DateOfAdvance
                        ? detail.DateOfAdvance
                        : null,

                    Principal: $scope.ToNumber(
                        detail.Principal
                    ),

                    Interest: $scope.ToNumber(
                        detail.Interest
                    ),

                    TotalOverdue: $scope.ToNumber(
                        detail.TotalOverdue
                    ),

                    PeriodOfOutstanding: $scope.ToNumber(
                        detail.PeriodOfOutstanding
                    ),

                    StandardAmount: $scope.ToNumber(
                        detail.StandardAmount
                    ),

                    SubStandardAmount: $scope.ToNumber(
                        detail.SubStandardAmount
                    ),

                    DoubtfulIAmount: $scope.ToNumber(
                        detail.DoubtfulIAmount
                    ),

                    DoubtfulIIAmount: $scope.ToNumber(
                        detail.DoubtfulIIAmount
                    ),

                    DoubtfulIIIAmount: $scope.ToNumber(
                        detail.DoubtfulIIIAmount
                    ),

                    LossAssetAmount: $scope.ToNumber(
                        detail.LossAssetAmount
                    )

                });

            }

        });

        return {

            KVSSId: $scope.KVSSSocietyID,

            FinancialYear: $scope.FinancialYear,

            TabId: $scope.SelectedTabId,

            Details: details

        };

    };


    // =========================================================
    // PREPARE SUMMARY SAVE DATA
    // =========================================================

    $scope.GetSummarySaveData = function () {

        return {
            KVSSId: Number($scope.KVSSSocietyID),
            FinancialYear: $scope.FinancialYear,
            TabId: Number($scope.SelectedTabId),
            IsDraft: true,

            Details: ($scope.SummaryList || []).map(function (item, index) {

                return {
                    SortOrder: Number(item.SortOrder || index + 1),
                    Category: item.Category || '',
                    AccountCount: parseInt(item.AccountCount, 10) || 0,
                    Outstanding: Number(item.Outstanding || 0),
                    Rate: Number(item.Rate || 0),
                    ProvisionRequired: Number(item.ProvisionRequired || 0),
                    OldProvision: Number(item.OldProvision || 0),
                    RequiredProvision: Number(item.RequiredProvision || 0)
                };

            }),

            TotalOverdue: Number($scope.TotalOverdue || 0),
            ODRate: Number($scope.ODRate || 0),
            ODProvisionRequired: Number($scope.ODProvisionRequired || 0)
        };
    };


    // =========================================================
    // SAVE CLASSIFICATION SUMMARY
    // =========================================================

    $scope.SaveClassificationSummary = function (isDraft) {

        if (!$scope.SummaryList || $scope.SummaryList.length === 0) {
            alert('No Classification Summary data found.');
            return;
        }

        var saveData = $scope.GetSummarySaveData();

        $('.se-pre-con').show();

        $http.post(
            SiteUrl + 'Auditor/SaveAuditAssetClassificationSummary',
            saveData
        ).then(function (response) {

            var data = response.data;

            if (data && Number(data.Status) === 1) {

                alert(isDraft
                    ? 'Classification Summary Draft saved successfully.'
                    : 'Classification Summary saved successfully.');

                if (!isDraft) {
                    $scope.NavigateToNext();
                }

            } else {

                alert(data && data.Message
                    ? data.Message
                    : 'Unable to save Classification Summary.');

            }

        }, function (error) {

            console.error('Summary Save Error:', error);
            alert('Error while saving Classification Summary.');

        }).finally(function () {
            $('.se-pre-con').hide();
        });
    };

    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };

    // =========================================================
    // SAVE AS DRAFT
    // =========================================================

    $scope.SaveAsDraft = function () {

        $scope.SaveData(true);

    };


    // =========================================================
    // SAVE & NEXT
    // =========================================================

    $scope.SaveAndNext = function () {

        $scope.SaveData(false);

    };


    // =========================================================
    // NAVIGATION
    // =========================================================


    $scope.NavigateToNext = function () {

        if ($scope.SelectedViewTab == 1) {

            // Activate Tab 2
            $scope.SelectedViewTab = 2;

            // Keep selected classification tab
            $scope.CalculateSummary();

        }
        else if ($scope.SelectedViewTab == 2) {
            window.location.href =
                SiteUrl + 'Auditor/Auditorotherprovision';   
          //  alert('This is the last tab.');

        }

    };
    

    $scope.BackTo = function () {

        // If Tab 2 is active, go back to Tab 1
        if ($scope.SelectedViewTab == 2) {

            $scope.SelectedViewTab = 1;

        }
        // If Tab 1 is active, show message
        else if ($scope.SelectedViewTab == 1) {

            window.location.href = '/KVSSAuditAccount/KVSSDepreciationSchedule';

        }

    };


    $scope.formatAmount = function (value) {
        var amount = parseFloat(value);

        return isNaN(amount) ? '0.00' : amount.toFixed(2);
    };


}]);

app.directive('decimalFormat', function ($filter) {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, ngModel) {

            ngModel.$formatters.push(function (value) {
                if (value === null || value === undefined || value === '') {
                    return '0.00';
                }
                return parseFloat(value).toFixed(2);
            });

            ngModel.$parsers.push(function (value) {
                if (!value) return 0;

                var amount = parseFloat(value);
                return isNaN(amount) ? 0 : amount;
            });

            element.on('blur', function () {
                scope.$apply(function () {
                    var value = parseFloat(ngModel.$modelValue);
                    element.val(isNaN(value) ? '0.00' : value.toFixed(2));
                });
            });
        }
    };
});