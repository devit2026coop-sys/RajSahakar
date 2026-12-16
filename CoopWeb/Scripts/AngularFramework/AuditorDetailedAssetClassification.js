var app = angular.module('assetClassificationMod', []);

app.controller('assetClassificationCtrl', [
    '$scope',
    '$http',
    '$timeout',
    function ($scope, $http, $timeout) {

        // =========================================================
        // INITIALIZATION
        // =========================================================

        $scope.KVSSSocietyID = Number($scope.KVSSSocietyID) || 0;

        $scope.FinancialYear =
            $scope.SessionFinancialYear ||
            $scope.FinancialYear ||
            '';

        $scope.FinancialYearEnd = '';

        // 10 = Detailed Classification
        // 11 = Classification Summary
        //$scope.SelectedTabId = 10;

        $scope.HeaderList = [];
        $scope.TabList = [];
        $scope.SummaryList = [];

        $scope.TotalOverdue = 0;
        $scope.ODRate = 100;
        $scope.ODProvisionRequired = 0;

        $scope.translation = $scope.translation || {};


        // =========================================================
        // FINANCIAL YEAR
        // =========================================================

        $scope.SetFinancialYearEnd = function () {

            if (!$scope.FinancialYear) {
                $scope.FinancialYearEnd = '';
                return;
            }

            var parts = $scope.FinancialYear.split('-');

            $scope.FinancialYearEnd =
                parts.length === 2
                    ? parts[1]
                    : $scope.FinancialYear;
        };

        $scope.SetFinancialYearEnd();


        // =========================================================
        // INITIAL PAGE LOAD
        // =========================================================

        $timeout(function () {

            //console.log('Detailed Asset Classification - Initial Load');
           // alert('hello');
            console.log('KVSSSocietyID:', $scope.KVSSSocietyID);
            console.log('FinancialYear:', $scope.FinancialYear);
          //  console.log('SelectedTabId:', $scope.SelectedTabId);
           // $scope.FinancialYear = '2025-26';
            if ($scope.KVSSSocietyID && $scope.FinancialYear) {
               // alert('hello1');
                $scope.GetAuditAssetClassificationDetails();

            } else {

                console.log('KVSS or Financial Year is missing.');

            }

        }, 0);


        // =========================================================
        // TAB SELECTION
        // =========================================================

        $scope.SelectTab = function (tabId) {

            tabId = Number(tabId);

            if (tabId !== 10 && tabId !== 11) {
                return;
            }

            if (Number($scope.SelectedTabId) === tabId) {
                return;
            }

            $scope.SelectedTabId = tabId;

            console.log('SelectedTabId changed:', $scope.SelectedTabId);

            if (tabId === 10) {

                $scope.GetAuditAssetClassificationDetails();

            } else if (tabId === 11) {

                $scope.CalculateSummary();

            }
        };


        // =========================================================
        // GET DETAILED ASSET CLASSIFICATION DATA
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

                console.log('Asset Classification API Response:', response.data);

                var data = response.data;

                if (!data || Number(data.Status) === 0) {

                    $scope.HeaderList = [];
                    $scope.TabList = [];

                    console.log(data ? data.Message : 'No response received.');

                    return;
                }

                $scope.TabList = data.TabList || [];
                $scope.HeaderList = data.HeaderList || [];

                console.log('TabList:', $scope.TabList);
                console.log('HeaderList:', $scope.HeaderList);

                // Initialize detail values
                angular.forEach($scope.HeaderList, function (header) {

                    $scope.InitializeAssetDetail(header);

                });

                console.log('SelectedTabId:', $scope.SelectedTabId);

                console.table($scope.HeaderList.map(function (header) {

                    return {
                        HeaderId: header.HeaderId,
                        ParentHeaderId: header.ParentHeaderId,
                        TabId: header.TabId,
                        HeaderName: header.HeaderNameEnglish
                    };

                }));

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

            detail.NatureOfFacility =
                header.NatureOfFacility || detail.NatureOfFacility || '';

            detail.DateOfAdvance =
                $scope.ConvertToDate(
                    header.DateOfAdvance || detail.DateOfAdvance
                );

            detail.Principal = $scope.ToNumber(
                header.Principal !== undefined
                    ? header.Principal
                    : detail.Principal
            );

            detail.Interest = $scope.ToNumber(
                header.Interest !== undefined
                    ? header.Interest
                    : detail.Interest
            );

            detail.TotalOverdue = $scope.ToNumber(
                header.TotalOverdue !== undefined
                    ? header.TotalOverdue
                    : detail.TotalOverdue
            );

            detail.PeriodOfOutstanding = $scope.ToNumber(
                header.PeriodOfOutstanding !== undefined
                    ? header.PeriodOfOutstanding
                    : detail.PeriodOfOutstanding
            );

            detail.StandardAmount = $scope.ToNumber(
                header.StandardAmount !== undefined
                    ? header.StandardAmount
                    : detail.StandardAmount
            );

            detail.SubStandardAmount = $scope.ToNumber(
                header.SubStandardAmount !== undefined
                    ? header.SubStandardAmount
                    : detail.SubStandardAmount
            );

            detail.DoubtfulIAmount = $scope.ToNumber(
                header.DoubtfulIAmount !== undefined
                    ? header.DoubtfulIAmount
                    : detail.DoubtfulIAmount
            );

            detail.DoubtfulIIAmount = $scope.ToNumber(
                header.DoubtfulIIAmount !== undefined
                    ? header.DoubtfulIIAmount
                    : detail.DoubtfulIIAmount
            );

            detail.DoubtfulIIIAmount = $scope.ToNumber(
                header.DoubtfulIIIAmount !== undefined
                    ? header.DoubtfulIIIAmount
                    : detail.DoubtfulIIIAmount
            );

            detail.LossAssetAmount = $scope.ToNumber(
                header.LossAssetAmount !== undefined
                    ? header.LossAssetAmount
                    : detail.LossAssetAmount
            );

        };


        // =========================================================
        // HELPER FUNCTIONS
        // =========================================================

        $scope.ToNumber = function (value) {

            if (
                value === null ||
                value === undefined ||
                value === ''
            ) {
                return 0;
            }

            var result = parseFloat(value);

            return isNaN(result) ? 0 : result;
        };


        $scope.ConvertToDate = function (value) {

            if (!value) {
                return null;
            }

            if (value instanceof Date) {
                return value;
            }

            // SQL JSON date format: /Date(123456789)/
            if (
                typeof value === 'string' &&
                value.indexOf('/Date(') === 0
            ) {

                var milliseconds = parseInt(
                    value.replace('/Date(', '').replace(')/', ''),
                    10
                );

                if (!isNaN(milliseconds)) {
                    return new Date(milliseconds);
                }
            }

            var date = new Date(value);

            return isNaN(date.getTime()) ? null : date;
        };


        $scope.FormatAmount = function (value) {

            return $scope.ToNumber(value).toFixed(2);

        };


        // =========================================================
        // PARENT HEADER FUNCTIONS
        // =========================================================

        $scope.GetParentHeadersByTab = function (tabId) {

            tabId = Number(tabId);

            var parents = ($scope.HeaderList || []).filter(function (header) {

                var isParent =
                    header.ParentHeaderId === null ||
                    header.ParentHeaderId === undefined ||
                    Number(header.ParentHeaderId) === 0;

                var matchesTab =
                    Number(header.TabId) === tabId;

                return isParent && matchesTab;

            });

            return parents;
        };


        // =========================================================
        // LEAF HEADER FUNCTIONS
        // =========================================================

        $scope.GetLeafHeadersByParent = function (parentHeaderId) {

            return ($scope.HeaderList || []).filter(function (header) {

                return Number(header.ParentHeaderId) ===
                    Number(parentHeaderId);

            });

        };


        $scope.GetAllDescendantsByParent = function (parentHeaderId) {

            var result = [];

            function addChildren(currentParentId) {

                var children = ($scope.HeaderList || []).filter(function (header) {
                    return Number(header.ParentHeaderId) === Number(currentParentId);
                });

                angular.forEach(children, function (child) {

                    result.push(child);

                    // Recursively retrieve child-of-child records.
                    addChildren(child.HeaderId);

                });
            }

            addChildren(parentHeaderId);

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

            row.AssetDetail.Principal =
                $scope.ToNumber(row.AssetDetail.Principal);

            row.AssetDetail.Interest =
                $scope.ToNumber(row.AssetDetail.Interest);

            // Refresh summary when detail values change.
            $scope.CalculateSummary();

        };


        // =========================================================
        // GRAND TOTAL
        // =========================================================

        $scope.GetGrandTotal = function (field) {

            var total = 0;

            angular.forEach($scope.HeaderList, function (header) {

                // Only include leaf records belonging to TabId 10.
                var isLeaf =
                    header.ParentHeaderId !== null &&
                    header.ParentHeaderId !== undefined &&
                    Number(header.ParentHeaderId) !== 0;

                var matchesTab =
                    Number(header.TabId) === 10;

                if (isLeaf && matchesTab) {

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


        // =========================================================
        // GET ASSET CLASSIFICATION SUMMARY
        // =========================================================

        $scope.GetAuditAssetClassificationSummary = function () {

            if (!$scope.KVSSSocietyID || !$scope.FinancialYear) {
                return;
            }

            $scope.SummaryList = [];

            var url =
                SiteUrl + 'Auditor/GetAuditAssetClassificationSummary';

            $.ajax({

                url: url,

                type: 'GET',

                data: {
                    kvssId: $scope.KVSSSocietyID,
                    financialYear: $scope.FinancialYear,
                    tabId: $scope.SelectedTabId
                },

                success: function (data) {

                    if (data && Number(data.Status) === 1) {

                        $scope.$applyAsync(function () {

                            $scope.SummaryList =
                                data.SummaryList || [];

                            $scope.TotalOverdue =
                                $scope.ToNumber(data.TotalOverdue);

                            $scope.ODRate =
                                data.ODRate !== undefined
                                    ? $scope.ToNumber(data.ODRate)
                                    : 100;

                            $scope.ODProvisionRequired =
                                $scope.ToNumber(data.ODProvisionRequired);

                        });

                    } else {

                        console.log(
                            data ? data.Message : 'Unable to fetch summary.'
                        );

                    }

                },

                error: function (xhr) {

                    console.log(
                        'Error fetching asset classification summary',
                        xhr
                    );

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

            if (Number($scope.SelectedTabId) === 10) {

                $scope.SaveDetailedClassification(isDraft);

            } else if (Number($scope.SelectedTabId) === 11) {

                $scope.SaveClassificationSummary(isDraft);

            }

        };


        // =========================================================
        // PREPARE DETAILED SAVE DATA
        // =========================================================

        $scope.GetSaveData = function () {

            var details = [];

            angular.forEach($scope.HeaderList, function (header) {

                var isLeaf =
                    header.ParentHeaderId !== null &&
                    header.ParentHeaderId !== undefined &&
                    Number(header.ParentHeaderId) !== 0;

                var matchesTab =
                    Number(header.TabId) === 10;

                if (isLeaf && matchesTab) {

                    var detail = header.AssetDetail || {};

                    details.push({

                        HeaderId: header.HeaderId,

                        NatureOfFacility:
                            detail.NatureOfFacility || '',

                        DateOfAdvance:
                            detail.DateOfAdvance || null,

                        Principal:
                            $scope.ToNumber(detail.Principal),

                        Interest:
                            $scope.ToNumber(detail.Interest),

                        TotalOverdue:
                            $scope.ToNumber(detail.TotalOverdue),

                        PeriodOfOutstanding:
                            $scope.ToNumber(detail.PeriodOfOutstanding),

                        StandardAmount:
                            $scope.ToNumber(detail.StandardAmount),

                        SubStandardAmount:
                            $scope.ToNumber(detail.SubStandardAmount),

                        DoubtfulIAmount:
                            $scope.ToNumber(detail.DoubtfulIAmount),

                        DoubtfulIIAmount:
                            $scope.ToNumber(detail.DoubtfulIIAmount),

                        DoubtfulIIIAmount:
                            $scope.ToNumber(detail.DoubtfulIIIAmount),

                        LossAssetAmount:
                            $scope.ToNumber(detail.LossAssetAmount)

                    });

                }

            });

            return {

                KVSSId: Number($scope.KVSSSocietyID),

                FinancialYear: $scope.FinancialYear,

                TabId: 10,

                Details: details

            };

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

                    alert(
                        isDraft
                            ? 'Detailed Classification Draft saved successfully.'
                            : 'Detailed Classification saved successfully.'
                    );

                    if (!isDraft) {
                        $scope.NavigateToNext();
                    }

                } else {

                    alert(
                        data && data.Message
                            ? data.Message
                            : 'Unable to save Detailed Classification.'
                    );

                }

            }, function (error) {

                console.error('Detailed Save Error:', error);

                alert('Error while saving Detailed Classification.');

            }).finally(function () {

                $('.se-pre-con').hide();

            });

        };


        // =========================================================
        // PREPARE SUMMARY SAVE DATA
        // =========================================================

        $scope.GetSummarySaveData = function () {

            return {

                KVSSId: Number($scope.KVSSSocietyID),

                FinancialYear: $scope.FinancialYear,

                TabId: 11,

                IsDraft: true,

                Details: ($scope.SummaryList || []).map(function (item, index) {

                    return {

                        SortOrder:
                            Number(item.SortOrder || index + 1),

                        Category:
                            item.Category || '',

                        AccountCount:
                            parseInt(item.AccountCount, 10) || 0,

                        Outstanding:
                            $scope.ToNumber(item.Outstanding),

                        Rate:
                            $scope.ToNumber(item.Rate),

                        ProvisionRequired:
                            $scope.ToNumber(item.ProvisionRequired),

                        OldProvision:
                            $scope.ToNumber(item.OldProvision),

                        RequiredProvision:
                            $scope.ToNumber(item.RequiredProvision)

                    };

                }),

                TotalOverdue:
                    $scope.ToNumber($scope.TotalOverdue),

                ODRate:
                    $scope.ToNumber($scope.ODRate),

                ODProvisionRequired:
                    $scope.ToNumber($scope.ODProvisionRequired)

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

            saveData.IsDraft = !!isDraft;

            $('.se-pre-con').show();

            $http.post(
                SiteUrl + 'Auditor/SaveAuditAssetClassificationSummary',
                saveData
            ).then(function (response) {

                var data = response.data;

                if (data && Number(data.Status) === 1) {

                    alert(
                        isDraft
                            ? 'Classification Summary Draft saved successfully.'
                            : 'Classification Summary saved successfully.'
                    );

                    if (!isDraft) {
                        $scope.NavigateToNext();
                    }

                } else {

                    alert(
                        data && data.Message
                            ? data.Message
                            : 'Unable to save Classification Summary.'
                    );

                }

            }, function (error) {

                console.error('Summary Save Error:', error);

                alert('Error while saving Classification Summary.');

            }).finally(function () {

                $('.se-pre-con').hide();

            });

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
        // NAVIGATE TO NEXT
        // =========================================================

        $scope.NavigateToNext = function () {

            if (Number($scope.SelectedTabId) === 10) {

                // Move from Detailed Classification to Summary.
                $scope.SelectedTabId = 11;

                $scope.CalculateSummary();

            } else if (Number($scope.SelectedTabId) === 11) {

                // Move to Other Provision page.
                window.location.href =
                    SiteUrl + 'Auditor/Auditorotherprovision';

            }

        };



        // Change selected tab
        $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {

            $scope.SelectedTabId = tabId;
            if (tabId == 10 || tabId == 11) {
                if (tabId === 10) {

                    $scope.GetAuditAssetClassificationDetails();

                } else if (tabId === 11) {

                    $scope.CalculateSummary();

                }
            }
            else {

                CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
            }

        };


        // =========================================================
        // BACK
        // =========================================================

        $scope.BackTo = function () {

            if (Number($scope.SelectedTabId) === 11) {

                // Return to Detailed Classification.
                $scope.SelectedTabId = 10;

                $scope.GetAuditAssetClassificationDetails();

            } else if (Number($scope.SelectedTabId) === 10) {

                window.location.href =
                    SiteUrl + 'KVSSAuditAccount/KVSSDepreciationSchedule';

            }

        };

    }
]);


// =============================================================
// DECIMAL INPUT DIRECTIVE
// Allows only numbers and up to two decimal places.
// =============================================================

app.directive('decimalInput', function () {

    return {

        restrict: 'A',

        require: 'ngModel',

        link: function (scope, element, attrs, ngModel) {

            function cleanValue(value) {

                if (value === null || value === undefined) {
                    return '';
                }

                value = String(value).replace(/[^0-9.]/g, '');

                var parts = value.split('.');

                if (parts.length > 2) {

                    value =
                        parts[0] + '.' + parts.slice(1).join('');

                    parts = value.split('.');

                }

                if (parts.length === 2) {

                    parts[1] = parts[1].substring(0, 2);

                    value = parts[0] + '.' + parts[1];

                }

                return value;
            }


            ngModel.$parsers.push(function (value) {

                return cleanValue(value);

            });


            ngModel.$formatters.push(function (value) {

                if (
                    value === null ||
                    value === undefined ||
                    value === ''
                ) {
                    return '';
                }

                return Number(value).toFixed(2);

            });


            element.on('input', function () {

                var currentValue = element.val();

                var cleanedValue = cleanValue(currentValue);

                if (currentValue !== cleanedValue) {

                    element.val(cleanedValue);

                    ngModel.$setViewValue(cleanedValue);

                    ngModel.$render();

                }

            });


            element.on('blur', function () {

                scope.$applyAsync(function () {

                    var value = ngModel.$viewValue;

                    if (
                        value !== null &&
                        value !== undefined &&
                        value !== ''
                    ) {

                        var numberValue = parseFloat(value);

                        if (!isNaN(numberValue)) {

                            var formattedValue =
                                numberValue.toFixed(2);

                            element.val(formattedValue);

                            ngModel.$setViewValue(formattedValue);

                        }

                    }

                });

            });


            scope.$on('$destroy', function () {

                element.off('input');
                element.off('blur');

            });

        }

    };

});