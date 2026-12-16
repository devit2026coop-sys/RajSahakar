var MasterMod = angular.module('auditorBalanceSheetMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorBalanceSheetCtrl", function ($scope, $http) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.Department = [];
    $scope.divClass = false;

    // SCOPE THIS PAGE
    $scope.TabList = [];
    $scope.HeaderList = [];

    //$scope.KVSSSocietyID = '128090';
    //$scope.FinancialYear = '2025-26';
    $scope.KVSSSocietyID = 0;
    $scope.FinancialYear = "";
    //$scope.SelectedTabId = 18;

    // Change selected tab
    $scope.SelectAccountTab = function (tabId) {
        $scope.SelectedTabId = tabId;
        $scope.GetAuditAccountHeaderMaster(tabId);
    };

    $scope.GoToPreviousTab = function () {
        $scope.SelectedTabId = 18;
        $scope.GetAuditAccountHeaderMaster(1);
    };

    // Load tabs and parent/child headings from database
    $scope.GetAuditAccountHeaderMaster = function (tabId) {
        $http.get(SiteUrl + "/Auditor/GetAuditorBSHeaderMaster", {
            params: {
                tabId: tabId,
                kvssId: $scope.KVSSSocietyID,
                financialYear: $scope.FinancialYear
            }
        })
            .success(function (data) {

                $scope.TabList = data.TabList || [];
                $scope.HeaderList = data.HeaderList || [];

                // Set selected tab
                if ($scope.TabList.length > 0) {
                    $scope.SelectedTabId = tabId;
                }

            })
            .error(function (error) {
                alert("Error while loading account headings.");
            });
    };

    // Get parent headings for selected tab
    $scope.GetParentHeadersByTab = function (tabId) {

        return $scope.HeaderList.filter(function (item) {

            return item.TabId == tabId &&
                (item.ParentHeaderId == null ||
                    item.ParentHeaderId == undefined);
        });
    };

    $scope.GetParentHeaderTotal = function (parentHeaderId) {

        var total = 0;
       
        // 1. Include custom entries directly under parent
        var parentRows = $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

        angular.forEach(parentRows, function (row) {
            total += parseFloat(row.OpeningBalance) || 0;
        });

        // 2. Get all children, grandchildren and further-level headings
        var descendants = $scope.GetAllDescendants(parentHeaderId) || [];

        angular.forEach(descendants, function (node) {

            // Include this heading's opening balance
            total += parseFloat(node.OpeningBalance) || 0;

            // 3. Include custom entries under this heading
            var customRows = $scope.GetAdditionalRowsByHeader(node.HeaderId) || [];

            angular.forEach(customRows, function (row) {
                total += parseFloat(row.OpeningBalance) || 0;
            });

        });

        return total;
    };

    $scope.GetParentHeaderCYBTotal = function (parentHeaderId) {

        var total = 0;

        // 1. Include custom entries directly under parent
        var parentRows = $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

        angular.forEach(parentRows, function (row) {
            total += parseFloat(row.CurrentYearBalance) || 0;
        });

        // 2. Get all children, grandchildren and further-level headings
        var descendants = $scope.GetAllDescendants(parentHeaderId) || [];

        angular.forEach(descendants, function (node) {

            // Include this heading's opening balance
            total += parseFloat(node.CurrentYearBalance) || 0;

            // 3. Include custom entries under this heading
            var customRows = $scope.GetAdditionalRowsByHeader(node.HeaderId) || [];

            angular.forEach(customRows, function (row) {
                total += parseFloat(row.CurrentYearBalance) || 0;
            });

        });

        return total;
    };

    $scope.GetAdditionalRowsByHeader = function (headerId) {

        return $scope.AdditionalRows[headerId] || [];

    };

    $scope.GetAllDescendants = function (parentHeaderId) {

        var result = [];

        function GetChildren(parentId, level) {

            var children = $scope.GetChildHeaders(parentId) || [];

            angular.forEach(children, function (child) {

                child.Level = level;

                result.push(child);

                GetChildren(child.HeaderId, level + 1);
            });
        }

        GetChildren(parentHeaderId, 1);

        return result;
    };

    // Get child headings for selected parent
    $scope.GetChildHeaders = function (parentHeaderId) {

        return $scope.HeaderList.filter(function (item) {

            return item.ParentHeaderId == parentHeaderId;
        });
    };

    $scope.UpdateParentTotal = function (parentHeaderId) {
        var total = 0;

        var children = $scope.GetChildHeaders(parentHeaderId) || [];

        angular.forEach(children, function (child) {
            total += parseFloat(child.OpeningBalance) || 0;
        });

        var additionalRows = $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

        angular.forEach(additionalRows, function (row) {
            total += parseFloat(row.OpeningBalance) || 0;
        });

        var parent = $scope.HeaderList.find(function (item) {
            return item.HeaderId == parentHeaderId;
        });

        if (parent) {
            parent.TotalOpeningBalance = total;
        }
    };

    $scope.AdditionalRows = {};

    $scope.AddMainHeaderRow = function (parent) {

        if (!parent || !parent.HeaderId) {
            alert("Parent heading not found.");
            return;
        }

        if (!$scope.AdditionalRows) {
            $scope.AdditionalRows = {};
        }

        if (!$scope.AdditionalRows[parent.HeaderId]) {
            $scope.AdditionalRows[parent.HeaderId] = [];
        }

        $scope.AdditionalRows[parent.HeaderId].push({
            HeaderId: 0,
            ParentHeaderId: parent.HeaderId,
            HeaderName: '',
            OpeningBalance: 0,
            CurrentYearBalance: 0,
            KVSSSocietyId: parent.KVSSSocietyId || 0,
            FinalSubmit: 0,
            IsDeleted: 0
        });
    };

    // Prepare rows for saving
    $scope.GetOpeningBalanceSaveDetails = function () {

        var details = [];
        var parents = $scope.GetParentHeadersByTab($scope.SelectedTabId) || [];

        angular.forEach(parents, function (parent) {

            var children = $scope.GetChildHeaders(parent.HeaderId) || [];

            angular.forEach(children, function (child) {

                details.push({
                    HeaderId: child.HeaderId,
                    OpeningBalance: parseFloat(child.OpeningBalance) || 0,
                    CurrentYearBalance: parseFloat(child.CurrentYearBalance) || 0
                });

            });

        });

        return details;
    };

    // Common save function
    $scope.SaveOpeningBalanceRows = function (details, moveNext) {

        if (!details || details.length === 0) {
            alert("No entries found to save.");
            return;
        }

        var request = {
            KVSSId: $scope.KVSSSocietyID,
            TabId: $scope.SelectedTabId,
            FinancialYear: $scope.FinancialYear,
            Details: details
        };

        $(".se-pre-con").fadeIn("slow");

        $http.post(
            SiteUrl + "Auditor/SaveAuditBalanceSheet",
            request
        ).success(function (response) {

            $(".se-pre-con").fadeOut("slow");

            if (response.Status === 1) {

                alert(response.Message);

                if (moveNext) {
                    // $scope.NextStep();

                    // Find the next tab
                    var currentIndex = $scope.TabList.findIndex(function (tab) {
                        return tab.TabId == $scope.SelectedTabId;
                    });

                    if (currentIndex !== -1 &&
                        currentIndex < $scope.TabList.length - 1) {

                        var nextTab = $scope.TabList[currentIndex + 1];

                        $scope.SelectAccountTab(nextTab.TabId);
                    }
                    //else {
                    //    window.location.href = "/Auditor/NEXTPAGE";
                    //}
                }

            }
            else {
                alert(response.Message);
            }

        }).error(function () {

            $(".se-pre-con").fadeOut("slow");
            alert("Error while saving balance sheet.");

        });
    };

    // Save & Next button
    $scope.SaveAndNext = function () {

        if (!$scope.KVSSSocietyID || $scope.KVSSSocietyID == 0) {
            alert("Please select society.");
            return;
        }
        var details = $scope.GetOpeningBalanceSaveDetails();

        $scope.SaveOpeningBalanceRows(details, true);

    };

    //$scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
    //    CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    //};


    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {

        $scope.SelectedTabId = tabId;
        if (tabId == 18 || tabId == 19) {
            $scope.GetAuditAccountHeaderMaster(tabId);
        }
        else {

            CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
        }

    };
    // on page load
    $scope.OnPageLoad = function () {

        var society = document.getElementById("hdnKVSSId");
        var fy = document.getElementById("hdnFinancialYear");
        $scope.KVSSSocietyID = society ? Number(society.value) : 0;
        $scope.FinancialYear = fy ? fy.value : "";

        $scope._language = 'en-us';
        //$(".se-pre-con").fadeIn("slow");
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

        }
        $scope.GetAuditAccountHeaderMaster($scope.SelectedTabId || 18);
    };

    $scope.BackTo = function () {
        window.location.href = '/Auditor/AuditorAppropriation';
    };

    $scope.OnPageLoad();

});






