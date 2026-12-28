var MasterMod = angular.module('auditorBalanceSheetMod',
    ['angularUtils.directives.dirPagination']);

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

    // Get selected tab from URL
    var query = new URLSearchParams(window.location.search);

    var requestedTab = Number(
        query.get("TabNo") || query.get("TabId")
    );

    // 18 = Balance Equity
    // 19 = Balance Assets
    $scope.SelectedTabId = requestedTab === 19 ? 19 : 18;

    var loadVersion = 0;

    // Change selected tab
    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {

        tabId = Number(tabId);

        // Redirect to other account screens
        if (tabId !== 18 && tabId !== 19) {

            CommonData.AuditorActiveTab(
                tabId,
                pageKey,
                actionUrl,
                $scope
            );

            return;
        }

        // Update URL without reloading page
        var url = new URL(window.location.href);

        url.searchParams.delete("TabId");
        url.searchParams.set("TabNo", tabId);

        window.history.replaceState(
            window.history.state,
            "",
            url.href
        );

        // Load selected tab data
        $scope.GetAuditAccountHeaderMaster(tabId);
    };

    // Previous tab
    $scope.GoToPreviousTab = function () {

        $scope.SelectAccountTab(18);

    };

    // Load tabs and parent/child headings from database
    $scope.GetAuditAccountHeaderMaster = function (tabId) {

        var version = ++loadVersion;

        $scope.SelectedTabId = Number(tabId);
        $scope.HeaderList = [];

        $http.get(SiteUrl + "/Auditor/GetAuditorBSHeaderMaster", {

            params: {
                tabId: tabId,
                kvssId: $scope.KVSSSocietyID,
                financialYear: $scope.FinancialYear
            }

        })
            .success(function (data) {

                // Ignore response from previously selected tab
                if (version !== loadVersion) return;

                $scope.TabList = data.TabList || [];
                $scope.HeaderList = data.HeaderList || [];

            })
            .error(function (error) {

                if (version !== loadVersion) return;

                alert("Error while loading account headings.");

            });
    };

    // Get parent headings for selected tab
    $scope.GetParentHeadersByTab = function (tabId) {

        return $scope.HeaderList.filter(function (item) {

            return item.TabId == tabId &&
                (item.ParentHeaderId == null || item.ParentHeaderId == 0 ||
                    item.ParentHeaderId == undefined);

        });
    };

    // Get parent opening balance total
    $scope.GetParentHeaderTotal = function (parentHeaderId) {

        var total = 0;

        // Include custom entries directly under parent
        var parentRows =
            $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

        angular.forEach(parentRows, function (row) {

            total += parseFloat(row.OpeningBalance) || 0;

        });

        // Get all children, grandchildren and further-level headings
        var descendants =
            $scope.GetAllDescendants(parentHeaderId) || [];

        angular.forEach(descendants, function (node) {

            // Include heading opening balance
            total += parseFloat(node.OpeningBalance) || 0;

            // Include custom entries under this heading
            var customRows =
                $scope.GetAdditionalRowsByHeader(node.HeaderId) || [];

            angular.forEach(customRows, function (row) {

                total += parseFloat(row.OpeningBalance) || 0;

            });

        });

        return total;
    };

    // Get parent current year balance total
    $scope.GetParentHeaderCYBTotal = function (parentHeaderId) {

        var total = 0;

        // Include custom entries directly under parent
        var parentRows =
            $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

        angular.forEach(parentRows, function (row) {

            total += parseFloat(row.CurrentYearBalance) || 0;

        });

        // Get all children, grandchildren and further-level headings
        var descendants =
            $scope.GetAllDescendants(parentHeaderId) || [];

        angular.forEach(descendants, function (node) {

            // Include heading current year balance
            total += parseFloat(node.CurrentYearBalance) || 0;

            // Include custom entries under this heading
            var customRows =
                $scope.GetAdditionalRowsByHeader(node.HeaderId) || [];

            angular.forEach(customRows, function (row) {

                total += parseFloat(row.CurrentYearBalance) || 0;

            });

        });

        return total;
    };

    // Get additional rows
    $scope.GetAdditionalRowsByHeader = function (headerId) {

        return $scope.AdditionalRows[headerId] || [];

    };

    // Get all descendants
    $scope.GetAllDescendants = function (parentHeaderId) {

        var result = [];

        function GetChildren(parentId, level) {

            var children =
                $scope.GetChildHeaders(parentId) || [];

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

    // Update parent total
    $scope.UpdateParentTotal = function (parentHeaderId) {

        var total = 0;

        var children =
            $scope.GetChildHeaders(parentHeaderId) || [];

        angular.forEach(children, function (child) {

            total += parseFloat(child.OpeningBalance) || 0;

        });

        var additionalRows =
            $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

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

    // Additional rows
    $scope.AdditionalRows = {};

    // Add main header row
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

        var parents =
            $scope.GetParentHeadersByTab(
                $scope.SelectedTabId
            ) || [];

        angular.forEach(parents, function (parent) {

            var children =
                $scope.GetChildHeaders(parent.HeaderId) || [];

            angular.forEach(children, function (child) {

                details.push({

                    HeaderId: child.HeaderId,

                    OpeningBalance:
                        parseFloat(child.OpeningBalance) || 0,

                    CurrentYearBalance:
                        parseFloat(child.CurrentYearBalance) || 0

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

                if (moveNext &&
                    request.TabId == $scope.SelectedTabId) {

                    // Find current tab index
                    var currentIndex =
                        $scope.TabList.findIndex(function (tab) {

                            return tab.TabId == $scope.SelectedTabId;

                        });

                    // Open next tab
                    if (currentIndex !== -1 &&
                        currentIndex < $scope.TabList.length - 1) {

                        var nextTab =
                            $scope.TabList[currentIndex + 1];

                        $scope.SelectAccountTab(

                            nextTab.TabId,
                            nextTab.PageKey,
                            nextTab.ActionUrl

                        );
                    }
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

        if (!$scope.KVSSSocietyID ||
            $scope.KVSSSocietyID == 0) {

            alert("Please select society.");

            return;
        }

        var details =
            $scope.GetOpeningBalanceSaveDetails();

        $scope.SaveOpeningBalanceRows(details, true);

    };

    // On page load
    $scope.OnPageLoad = function () {

        var society =
            document.getElementById("hdnKVSSId");

        var fy =
            document.getElementById("hdnFinancialYear");

        $scope.KVSSSocietyID =
            society ? Number(society.value) : 0;

        $scope.FinancialYear =
            fy ? fy.value : "";

        $scope._language = 'en-us';

        //$(".se-pre-con").fadeIn("slow");

        if (_language == 'en-us') {

            $http.get(
                SiteUrl + "/Translations/Translation_EN.json"
            )
                .success(function (data, status) {

                    $scope.translation = data;

                })
                .error(function (data, status) {

                    alert("Error while translation");

                });
        }
        else {

            $http.get(
                SiteUrl + "/Translations/Translation_HI.json"
            )
                .success(function (data, status) {

                    $scope.translation = data;

                })
                .error(function (data, status) {

                    alert("Error while translation");

                });
        }

        // Load selected tab according to URL
        $scope.GetAuditAccountHeaderMaster(
            $scope.SelectedTabId
        );

    };

    // Back button
    $scope.BackTo = function () {

        window.location.href =
            '/Auditor/AuditorAppropriation';

    };

    // Initialize page
    $scope.OnPageLoad();

});