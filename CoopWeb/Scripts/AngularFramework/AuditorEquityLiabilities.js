var MasterMod = angular.module('auditorEquityLiabilitiesMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorEquityLiabilitiesCtrl", function ($scope, $http) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.Department = [];
    $scope.divClass = false;
    $scope.AuditorMasterData = [];
    $scope.ShareCapitalOtherRows = [];
    $scope.ReservesFundsOtherRows = [];
    $scope.grantsSubsidiesOtherRows = [];
    $scope.memberDepositOtherRows = [];
    $scope.otherDepositRows = [];
    $scope.borrowingsRows = [];
    $scope.amt = { memberDepsoitAmt: "0" }
    $scope.TabList = [];
    $scope.HeaderList = [];

    //$scope.KVSSSocietyID = '128090';
    var query = new URLSearchParams(window.location.search);
    var requestedTab = Number(query.get("TabNo") || query.get("TabId"));
    $scope.SelectedTabId = requestedTab === 2 ? 2 : 1;

    function rememberTab(id) {
        var url = new URL(window.location.href);
        url.searchParams.delete("TabId");
        url.searchParams.set("TabNo", id);
        window.history.replaceState(window.history.state, "", url.href);
    }

    function targetUrl(path, id) {
        if (id !== 3 && id !== 4) return path;
        var parts = (path || "/KVSSAuditAccount/KVSSAuditAccount").trim().split("#");
        var base = parts.shift().split("?");
        var params = new URLSearchParams(base.slice(1).join("?"));
        params.delete("TabId");
        params.set("TabNo", id);
        return base[0] + "?" + params.toString() + (parts.length ? "#" + parts.join("#") : "");
    }
    $scope.SocietyList = [];
    $scope.FinancialYearList = [];
    $scope.IsBalanceEqual = null;

    // on page load
    $scope.OnPageLoad = function () {

        $scope._language = 'en-us';
        $(".se-pre-con").fadeIn("slow");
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

            $scope.ClearAuditorForm = function () {
                $scope.AuditorMaster = null;
                $(".se-pre-con").fadeOut("slow");

            };



        }


        // $scope.KVSSSocietyID = 0;



        //$scope.GetAuditAccountHeaderMaster(1);
        //$scope.GetSocietyBySSO();
        //$scope.GetSelectedSocietyName();
        //$scope.SetFinancialYears();


        $scope.SetFinancialYears();
        $scope.GetSocietyBySSO();

        $scope.Department = [];
        $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=Department&MasterCode=-1").

            success(function (data, status) {

                $scope.Department = data;
            }).
            error(function (data, status) {
                $scope.Department = [];
            });

    };


    $scope.ValidateDecimal = function (row) {
        alert("hello");
        if (!row) return;

        var value = row.OpeningBalance;

        if (value == null || value === '') return;

        value = value.toString();

        // Allow only numbers and decimal point
        value = value.replace(/[^0-9.]/g, '');

        // Allow only one decimal point
        var parts = value.split('.');
        if (parts.length > 2) {
            value = parts[0] + '.' + parts.slice(1).join('');
        }

        parts = value.split('.');

        // Maximum 2 decimal places
        if (parts.length == 2) {
            value = parts[0] + '.' + parts[1].substring(0, 2);
        }

        row.OpeningBalance = value;
    };

    //$scope.ValidateDecimal = function (row) {
    //    if (!row) return;

    //    var value = row.OpeningBalance;

    //    if (value == null || value === '') return;

    //    value = value.toString().replace(/[^0-9.]/g, '');

    //    var parts = value.split('.');

    //    if (parts.length > 2) {
    //        value = parts[0] + '.' + parts[1];
    //    }

    //    parts = value.split('.');

    //    if (parts.length === 2) {
    //        value = parts[0] + '.' + parts[1].substring(0, 2);
    //    }

    //    row.OpeningBalance = value;
    //};



    $scope.OnSocietyChange = function () {

        if (!$scope.KVSSSocietyID || $scope.KVSSSocietyID == 0) {
            $scope.HeaderList = [];
            $scope.TabList = [];
            return;
        }

        // Call GetAuditAccountHeaderMaster on dropdown change
        $scope.GetAuditAccountHeaderMaster($scope.SelectedTabId || 1);
    };

    // Load tabs and parent/child headings from database
    var headerRequest = 0;
    function asList(value) {
        if (typeof value === "string") {
            try { value = JSON.parse(value); } catch (e) { return []; }
        }
        return Array.isArray(value) ? value : [];
    }

    $scope.GetAuditAccountHeaderMaster = function (tabId) {
        $scope.AdditionalRows = {};
        var id = ++headerRequest, society = $scope.KVSSSocietyID, year = $scope.FinancialYear;
        function current() {
            return id === headerRequest && Number(tabId) === Number($scope.SelectedTabId)
                && society == $scope.KVSSSocietyID && year === $scope.FinancialYear;
        }
        $scope.HeaderLoading = true;
        $scope.HeaderMessage = "";
        $scope.HeaderList = [];
        $http.get(SiteUrl.replace(/\/$/, "") + "/Auditor/GetAuditAccountHeaderMaster", {
            params: { tabId: tabId, kvssId: society, financialYear: year }
        }).success(function (data) {
            if (!current()) return;
            $scope.HeaderLoading = false;
            data = data || {};
            if (data.SocietyMismatch) {
                $scope.HeaderMessage = "Selected KVSS differs from your active session. Open the correct society from the assigned list.";
                return;
            }
            var tabs = asList(data.TabList), rows = asList(data.HeaderList);
            function isHeader(x) { return x && Number(x.HeaderId) > 0; }
            if (!rows.some(isHeader)) rows = tabs.filter(isHeader);
            if (!rows.length) rows = asList(data).filter(isHeader);
            var seen = Object.create(null);
            $scope.TabList = tabs.filter(function (t) {
                if (!t || isHeader(t) || !Number(t.TabId) || seen[t.TabId]) return false;
                return seen[t.TabId] = true;
            });
            var ids = Object.create(null), duplicate = false;
            $scope.HeaderList = rows.filter(function (r) {
                if (!isHeader(r) || Number(r.TabId) !== Number(tabId)) return false;
                if (ids[r.HeaderId]) { duplicate = true; return false; }
                return ids[r.HeaderId] = true;
            });
            if (duplicate || !$scope.GetParentHeadersByTab(tabId).length) {
                $scope.HeaderList = [];
                $scope.HeaderMessage = duplicate ? "Duplicate HeaderId returned. Check active transactions and balances."
                    : "No parent headers returned for tab " + tabId + ". Check HeaderList and TabId.";
                return;
            }
            // Format database OpeningBalance values to 2 decimal places
            angular.forEach($scope.HeaderList, function (item) {

                if (item.OpeningBalance !== null &&
                    item.OpeningBalance !== undefined &&
                    item.OpeningBalance !== '') {

                    item.OpeningBalance = parseFloat(item.OpeningBalance).toFixed(2);
                }
                else {
                    item.OpeningBalance = "0.00";
                }
            });

            // Set selected tab
            if ($scope.TabList.length > 0) {
                $scope.SelectedTabId = tabId;
            }

        })
            .error(function (error) {
                if (!current()) return;
                $scope.HeaderLoading = false;
                $scope.HeaderMessage = "Error while loading account headings.";
            });
    };

    // Get parent headings for selected tab
    $scope.GetParentHeadersByTab = function (tabId) {

        return $scope.HeaderList.filter(function (item) {

            return Number(item.TabId) === Number(tabId) &&
                (
                    item.ParentHeaderId == null ||
                    Number(item.ParentHeaderId) === 0
                );

        });
    };


    // Get child headings for selected parent
    $scope.GetChildHeaders = function (parentHeaderId) {

        return $scope.HeaderList.filter(function (item) {

            return Number(item.ParentHeaderId) ===
                Number(parentHeaderId);

        }).sort(function (a, b) {

            // Custom headers first
            var customA = Number(a.CustomHead) || 0;
            var customB = Number(b.CustomHead) || 0;

            if (customA !== customB) {
                return customB - customA;
            }

            // Latest custom header first
            if (customA === 1 && customB === 1) {
                return Number(b.HeaderId) - Number(a.HeaderId);
            }

            // Default master display order
            return Number(a.DisplayOrder) -
                Number(b.DisplayOrder);

        });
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


    // Change selected tab
    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {

        tabId = Number(tabId);
        if ($scope.accountBusy) return;
        if (Number($scope.SelectedTabId) === 2 && tabId > 2) {
            alert("Use Save & Next on Assets to verify both totals before continuing.");
            return;
        }

        if (tabId === 1 || tabId === 2) {

            $scope.SelectedTabId = tabId;

            rememberTab(tabId);

            $scope.GetAuditAccountHeaderMaster(tabId);
        }
        else {

            CommonData.AuditorActiveTab(
                tabId,
                pageKey,
                targetUrl(actionUrl, tabId),
                $scope
            );

        }
    };

    //$scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
    //    debugger;
    //    AccountTabsCommonData.SelectAccountTab(tabId, pageKey, actionUrl, $scope);
    //};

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
            KVSSSocietyId: parent.KVSSSocietyId || 0,
            FinalSubmit: 0,
            IsDeleted: 0
        });
    };

    $scope.GetAdditionalRowsByHeader = function (headerId) {

        return $scope.AdditionalRows[headerId] || [];

    };


    $scope.RemoveAdditionalRowExist = function (parentHeaderId, child) {

        if (!child || !child.HeaderId) {
            alert("Invalid heading.");
            return;
        }

        if ($scope.accountBusy || Number(child.CustomHead) !== 1 || child.KVSSSocietyId <= 0 || child.FinalSubmit != 0) {
            alert("This heading cannot be deleted.");
            return;
        }

        if (!confirm("Remove this heading and its balances for ALL financial years of this society?")) {
            return;
        }

        var version = headerRequest;
        $scope.accountBusy = true;
        $http.post(SiteUrl.replace(/\/$/, "") + '/Auditor/DeleteAuditAccountCustomHeader', {
            HeaderId: child.HeaderId,
            KVSSSocietyId: child.KVSSSocietyId
        }).then(function (response) {

            if (response.data.Status == 1) {

                if (version !== headerRequest) return;
                var i = $scope.HeaderList.indexOf(child);
                if (i >= 0) $scope.HeaderList.splice(i, 1);
                alert(response.data.Message);
            }
            else {
                alert(response.data.Message);
            }

        }, function (error) {
            alert("Unable to delete heading.");
        }).finally(function () { $scope.accountBusy = false; });
    };




    $scope.RemoveAdditionalRow = function (headerId, index) {

        if ($scope.AdditionalRows[headerId]) {

            $scope.AdditionalRows[headerId].splice(index, 1);

        }

    };



    // Prepare rows for saving
    $scope.GetOpeningBalanceSaveDetails = function () {

        var details = [];
        var parents = $scope.GetParentHeadersByTab($scope.SelectedTabId) || [];

        angular.forEach(parents, function (parent) {

            var children = $scope.GetAllDescendants(parent.HeaderId);

            angular.forEach(children, function (child) {

                if (Number(child.FinalSubmit) || Number(child.SubHead) ||
                    $scope.GetChildHeaders(child.HeaderId).length) return;
                details.push({
                    HeaderId: child.HeaderId,
                    OpeningBalance: parseFloat(child.OpeningBalance) || 0
                });

            });

        });

        return details;
    };



    // Common save function
    $scope.SaveOpeningBalanceRows = function (details, moveNext, customHeaderDetails) {
        details = details || [];
        customHeaderDetails = customHeaderDetails || [];
        if (details.length === 0 && customHeaderDetails.length === 0) {
            alert("No entries found to save.");
            return;
        }

        var version = headerRequest;
        $scope.accountBusy = true;
        var request = {
            KVSSId: $scope.KVSSSocietyID,
            TabId: $scope.SelectedTabId,
            FinancialYear: $scope.FinancialYear,
            // Existing normal opening balances
            Details: details,

            // Newly added custom headings
            CustomHeaderDetails: customHeaderDetails
        };

        $(".se-pre-con").fadeIn("slow");
        $http.post(SiteUrl.replace(/\/$/, "") + "/Auditor/SaveAuditAccountOpeningBalance", request).success(function (response) {
            $(".se-pre-con").fadeOut("slow");
            if (version !== headerRequest || request.KVSSId != $scope.KVSSSocietyID ||
                request.FinancialYear !== $scope.FinancialYear || request.TabId != $scope.SelectedTabId) return;
            var status = Number(response.Status);
            if (status === 2) {
                // Committed. Reload generated IDs to avoid duplicate custom rows on retry.
                $scope.AdditionalRows = {};
                $scope.GetAuditAccountHeaderMaster(2);
                alert(response.Message);
                return;
            }
            if (status === 1) {
                $scope.AdditionalRows = {};
                alert(response.Message);
                if (moveNext) {
                    if (Number(request.TabId) === 1) {
                        $scope.SelectedTabId = 2;
                        rememberTab(2);
                        $scope.GetAuditAccountHeaderMaster(2);
                    } else {
                        var i = $scope.TabList.findIndex(function (t) { return t.TabId == request.TabId; });
                        var next = i >= 0 ? $scope.TabList[i + 1] : null;
                        if (next) {
                            CommonData.AuditorActiveTab(next.TabId, next.PageKey, targetUrl(next.ActionUrl, next.TabId), $scope);
                        } else {
                            window.location.href = "/KVSSAuditAccount/KVSSAuditAccount";
                        }
                    }
                }
            } else {
                alert(response.Message);
            }

        }).error(function () {

            $(".se-pre-con").fadeOut("slow");
            alert("Error while saving opening balance.");
        }).finally(function () { $scope.accountBusy = false; });
    };


    // Save & Next button
    $scope.SaveAndNext = function () {

        if ($scope.accountBusy || $scope.HeaderLoading || $scope.HeaderMessage) {
            return;
        }

        if (!$scope.KVSSSocietyID || $scope.KVSSSocietyID == 0) {
            alert("Please select society.");
            return;
        }

        if (!$scope.FinancialYear) {
            alert("Please select financial year.");
            return;
        }

        if ($scope.HeaderList.some(function (h) { return h.editing; })) {
            alert("Save or cancel the heading rename first."); return;
        }
        // Existing opening balances
        var details = $scope.GetOpeningBalanceSaveDetails();

        // Newly added custom headings
        var customHeaderDetails = $scope.GetCustomHeaderSaveDetails();

        if (customHeaderDetails === null) {
            return;
        }

        var tab = Number($scope.SelectedTabId);

        // Tab 1 - Equity & Liabilities
        // Direct save without balance validation
        if (tab === 1) {

            return $scope.SaveOpeningBalanceRows(
                details,
                true,
                customHeaderDetails
            );
        }

        // Compare submitted balances within the SQL transaction.
        if (tab === 2) return $scope.SaveOpeningBalanceRows(details, true, customHeaderDetails);
    };

    $scope.GetCustomHeaderSaveDetails = function () {

        var customHeaderDetails = [];
        var isValid = true;

        angular.forEach($scope.AdditionalRows, function (rows, parentHeaderId) {

            angular.forEach(rows, function (row) {

                var headerName = (row.HeaderName || "").trim();
                var openingBalance = parseFloat(row.OpeningBalance) || 0;

                // Skip completely empty rows
                if (headerName === "" && openingBalance === 0) {
                    return;
                }

                if (headerName === "") {
                    alert("Please enter custom heading name.");
                    isValid = false;
                    return;
                }

                customHeaderDetails.push({
                    HeaderId: row.HeaderId || 0,
                    ParentHeaderId: parseInt(parentHeaderId, 10),
                    SocietyTypeId: $scope.SocietyTypeId || 0,
                    HeaderNameEnglish: headerName,
                    HeaderNameHindi: "",
                    OpeningBalance: openingBalance
                });

            });

        });

        if (!isValid) {
            return null;
        }

        return customHeaderDetails;
    };




    //$scope.GetParentHeaderTotal = function (parentHeaderId) {

    //    var total = 0;

    //    // 1. Include custom entries directly under parent
    //    var parentRows = $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

    //    angular.forEach(parentRows, function (row) {
    //        total += parseFloat(row.OpeningBalance) || 0;
    //    });

    //    // 2. Get all children, grandchildren and further-level headings
    //    var descendants = $scope.GetAllDescendants(parentHeaderId) || [];

    //    angular.forEach(descendants, function (node) {

    //        // Include this heading's opening balance
    //        total += parseFloat(node.OpeningBalance) || 0;

    //        // 3. Include custom entries under this heading
    //        var customRows = $scope.GetAdditionalRowsByHeader(node.HeaderId) || [];

    //        angular.forEach(customRows, function (row) {
    //            total += parseFloat(row.OpeningBalance) || 0;
    //        });

    //    });

    //    return total;
    //};


    //$scope.UpdateParentTotal = function (parentHeaderId) {
    //    var total = 0;

    //    var children = $scope.GetChildHeaders(parentHeaderId) || [];

    //    angular.forEach(children, function (child) {
    //        total += parseFloat(child.OpeningBalance) || 0;
    //    });

    //    var additionalRows = $scope.GetAdditionalRowsByHeader(parentHeaderId) || [];

    //    angular.forEach(additionalRows, function (row) {
    //        total += parseFloat(row.OpeningBalance) || 0;
    //    });

    //    var parent = $scope.HeaderList.find(function (item) {
    //        return item.HeaderId == parentHeaderId;
    //    });

    //    if (parent) {
    //        parent.TotalOpeningBalance = total;
    //    }
    //};

    // Calculate total recursively for any header
    $scope.GetHeaderTotal = function (headerId) {

        var total = 0;

        var header = $scope.HeaderList.find(function (x) {
            return x.HeaderId == headerId;
        });

        if (header) {
            total += parseFloat(header.OpeningBalance) || 0;
        }

        // Add custom rows under this heading
        angular.forEach($scope.GetAdditionalRowsByHeader(headerId), function (row) {
            total += parseFloat(row.OpeningBalance) || 0;
        });

        // Add all child heading totals
        var children = $scope.GetChildHeaders(headerId) || [];

        angular.forEach(children, function (child) {
            total += $scope.GetHeaderTotal(child.HeaderId);
        });

        return total;
    };

    $scope.GetParentHeaderTotal = function (parentHeaderId) {
        return $scope.GetHeaderTotal(parentHeaderId);
    };

    $scope.UpdateParentTotal = function (headerId) {
        var header = $scope.HeaderList.find(function (x) {
            return x.HeaderId == headerId;
        });

        if (header) {
            header.TotalOpeningBalance = $scope.GetHeaderTotal(headerId);
        }
    };



    $scope.BeginRename = function (node) {
        node.editing = true;
        node.editName = node.RawName || node.HeaderNameEnglish;
    };
    $scope.SaveAdditionalRow = function (parentId, row) {
        if ($scope.accountBusy || $scope.HeaderLoading) return;
        var edit = !!row.editing, version = headerRequest;
        var name = ((edit ? row.editName : row.HeaderName) || "").trim();
        if (!name || name.length > 250) { alert("Enter a heading up to 250 characters."); return; }
        var hi = edit && row.HeaderNameHindi !== (row.RawName || row.HeaderNameEnglish)
            ? (row.HeaderNameHindi || "") : name;
        var req = {
            HeaderId: edit ? row.HeaderId : 0, ParentHeaderId: parentId,
            TabId: $scope.SelectedTabId, SocietyTypeId: edit ? row.SocietyTypeId : ($scope.SocietyTypeId || 0),
            HeaderNameEnglish: name, HeaderNameHindi: hi, KVSSId: $scope.KVSSSocietyID,
            FinancialYear: $scope.FinancialYear, OpeningBalance: parseFloat(row.OpeningBalance) || 0
        };
        $scope.accountBusy = true;
        return $http.post(SiteUrl.replace(/\/$/, "") + "/Auditor/SaveAuditAccountCustomHeader", req)
            .then(function (res) {
                if (version !== headerRequest) return;
                var data = res.data || {};
                if (Number(data.Status) !== 1 || !(Number(data.HeaderId) > 0)) {
                    alert(data.Message || "Unable to confirm save."); return;
                }
                if (!edit) {
                    var drafts = $scope.GetAdditionalRowsByHeader(parentId), i = drafts.indexOf(row);
                    if (i >= 0) drafts.splice(i, 1);
                    row = {
                        HeaderId: Number(data.HeaderId), ParentHeaderId: parentId, CustomHead: 1,
                        TabId: req.TabId, KVSSSocietyId: req.KVSSId, SocietyTypeId: req.SocietyTypeId,
                        SubHead: 0, FinalSubmit: 0, OpeningBalance: req.OpeningBalance.toFixed(2)
                    };
                    $scope.HeaderList.push(row);
                }
                row.editing = false;
                row.RawName = name;
                row.HeaderNameEnglish = hi && hi !== name ? hi + " (" + name + ")" : name;
                row.HeaderNameHindi = hi;
            }, function () { alert("Unable to save custom heading."); })
            .finally(function () { $scope.accountBusy = false; });
    };

    $scope.GetGrandTotal = function () {

        var grandTotal = 0;

        var parents = $scope.GetParentHeadersByTab($scope.SelectedTabId) || [];

        angular.forEach(parents, function (parent) {
            grandTotal += $scope.GetParentHeaderTotal(parent.HeaderId);
        });

        return grandTotal;
    };

    $scope.GetSocietyBySSO = function (ActId, SocietyTypeId, ClassId) {

        $(".se-pre-con").fadeIn("slow");

        $http.post(SiteUrl + "/Society/KVSSGSSbySSOD", {})
            .then(function (response) {

                $scope.SocietyList = response.data || [];

                // Convert SocietyID to number
                angular.forEach($scope.SocietyList, function (item) {
                    item.SocietyID = parseInt(item.SocietyID, 10);
                });

                // Read the session value already assigned through Razor ng-init
                var sessionSocietyId = parseInt($scope.KVSSSocietyID, 10);

                if (!isNaN(sessionSocietyId) && sessionSocietyId > 0) {

                    // Check whether the session society exists in the dropdown list
                    var societyExists = $scope.SocietyList.some(function (item) {
                        return item.SocietyID === sessionSocietyId;
                    });

                    if (societyExists) {
                        $scope.KVSSSocietyID = sessionSocietyId;
                    }
                    else {
                        console.log("Session Society ID not found in SocietyList:", sessionSocietyId);
                    }
                }
                else {
                    $scope.KVSSSocietyID = null;
                }

                console.log("Session KVSS ID:", $scope.KVSSSocietyID);
                console.log("Society List:", $scope.SocietyList);

                // Load headers after society list and selected ID are ready
                if ($scope.KVSSSocietyID) {
                    $scope.GetAuditAccountHeaderMaster($scope.SelectedTabId);
                }

                $(".se-pre-con").fadeOut("slow");

            })
            .catch(function (error) {

                console.log("GetSocietyBySSO Error:", error);

                $scope.SocietyList = [];
                $(".se-pre-con").fadeOut("slow");

            });
    };



    $scope.GetSelectedSocietyName = function () {
        var selectedSociety = $scope.SocietyList.find(function (item) {
            return item.SocietyID == $scope.KVSSSocietyID;
        });

        return selectedSociety ? selectedSociety.SocietyName : '';
    };


    $scope.SetFinancialYears = function () {

        var today = new Date();

        var currentFYStartYear = today.getMonth() >= 3
            ? today.getFullYear()
            : today.getFullYear() - 1;

        // Previous financial year
        var previousFYStartYear = currentFYStartYear - 1;

        $scope.FinancialYear = previousFYStartYear + "-" +
            (previousFYStartYear + 1).toString().substring(2);

        // Generate last 10 financial years
        $scope.FinancialYearList = [];

        for (var i = 0; i < 10; i++) {

            var startYear = previousFYStartYear - i;

            var financialYear = startYear + "-" +
                (startYear + 1).toString().substring(2);

            $scope.FinancialYearList.push(financialYear);
        }
    };



    $scope.OnFinancialYearChange = function () {

        if (!$scope.FinancialYear) {
            return;
        }

        // Reload account headers for selected Financial Year
        $scope.GetAuditAccountHeaderMaster(
            $scope.SelectedTabId || 1
        );
    };



    $scope.GoToPreviousTab = function () {

        $scope.SelectAccountTab(1);
    };

    // end new js

    $scope.SetStatus = function (UnitId, ActionId) {
        if (ActionId == 2)
            if (!confirm($scope.translation.DeleteConfirm))
                return false;

        $http.post(SiteUrl + "/Master/ChangeStatusunit", { Id: UnitId, Action: ActionId }).
            success(function (data, status) {

                $scope.GetAllSubUnitList();

            }).
            error(function (data, status) {
            });
    };
    $scope.GetAllAuditorList = function () {
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl.replace(/\/$/, "") + "/Auditor/AuditorList").
            success(function (data, status) {
                $scope.AuditData = data;
                $scope.colsort = "";
                $scope.reverseSort = false;
                $scope.sortData = function (column) {
                    $scope.reverseSort = ($scope.colsort == column) ? !$scope.reverseSort : false;
                    $scope.colsort = column;
                };
                $scope.getSortClass = function (column) {
                    if ($scope.colsort == column) {
                        return $scope.reverseSort ? 'arrow-down' : 'arrow-up'
                    }
                    return '';
                };
            }).
            error(function (data1, status) {
            });
        $(".se-pre-con").fadeOut("slow");
    }


    $scope.GetAuditAccountBalanceTotal = function () {

        if (!$scope.KVSSSocietyID || !$scope.FinancialYear) {

            $scope.IsBalanceEqual = null;
            return Promise.resolve(null);
        }

        $scope.BalanceCheckLoading = true;

        return $http.get(
            SiteUrl.replace(/\/$/, "") + "/Auditor/GetAuditAccountBalanceTotal",
            {
                params: {
                    kvssId: $scope.KVSSSocietyID,
                    financialYear: $scope.FinancialYear
                }
            }
        )
            .then(function (response) {

                console.log("Balance API Response:", response.data);

                var data = response.data || {};
                var flag = data.IsBalanceEqual;
                var result = null;

                if (data.Status === 1 ||
                    data.Status === "1" ||
                    data.Status === true) {

                    if (flag === true ||
                        flag === 1 ||
                        flag === "1" ||
                        flag === "true") {

                        result = 1;
                    }
                    else if (flag === false ||
                        flag === 0 ||
                        flag === "0" ||
                        flag === "false") {

                        result = 0;
                    }
                }

                $scope.IsBalanceEqual = result;

                return result;

            })
            .catch(function (error) {

                console.log("Balance API Error:", error);
                console.log("Response:", error.data);

                $scope.IsBalanceEqual = null;

                return null;

            })
            .finally(function () {

                $scope.BalanceCheckLoading = false;

            });
    };

    $scope.update = function (item) {
        $scope.AuditorMaster.DepartmentId = item.departmentId;
        $scope.AuditorMaster.UnitNameEn = item.UnitNameEn;
        $scope.AuditorMaster.UnitNameHi = item.UnitNameHi;
        $scope.AuditorMaster.IsActive = item.IsActive == 1 ? true : false;
        $scope.AuditorMaster.UnitId = item.UnitId;
    };

    $scope.NextStep = function () {
        window.location.href = '/Auditor/AuditorSaleLiabilities';

    };


    //Added new dyanamic rows as per new
    $scope.shareCapitalAddRow = function () {
        $scope.ShareCapitalOtherRows.push({
            OtherName: '',
            TotalAmt: ''
        });
    };

    $scope.shareCapitalRemoveRow = function (index) {
        $scope.ShareCapitalOtherRows.splice(index, 1);
    };

    $scope.reservesFundsAddRow = function () {
        $scope.ReservesFundsOtherRows.push({
            OtherName: '',
            TotalAmt: ''
        });
    };

    $scope.reservesFundsRemoveRow = function (index) {
        $scope.ReservesFundsOtherRows.splice(index, 1);
    };

    $scope.grantsSubsidiesAddRow = function () {
        $scope.grantsSubsidiesOtherRows.push({
            OtherName: '',
            TotalAmt: ''
        });
    };

    $scope.grantsSubsidiesRemoveRow = function (index) {
        $scope.grantsSubsidiesOtherRows.splice(index, 1);
    };

    $scope.memberDepositAddRow = function () {
        $scope.memberDepositOtherRows.push({
            OtherName: '',
            TotalAmt: ''
        });
    };

    $scope.memberDepositRemoveRow = function (index) {
        $scope.memberDepositOtherRows.splice(index, 1);
        $scope.calculateMemberDepositAmount();
    };

    $scope.calculateMemberDepositAmount = function () {
        let subTotal = 0;
        $scope.memberDepositOtherRows.forEach(function (row) {
            subTotal += parseFloat(row.TotalAmt ?? 0);
        });
        $scope.amt.memberDepsoitAmt = subTotal.toFixed(2);
    };
    $scope.otherDepositAddRow = function () {
        $scope.otherDepositRows.push({
            OtherName: '',
            TotalAmt: ''
        });
    };
    $scope.otherDepositRemoveRow = function (index) {
        $scope.otherDepositRows.splice(index, 1);
    };



    $scope.borrowingsAddRow = function () {
        $scope.borrowingsRows.push({
            OtherName: '',
            TotalAmt: ''
        });
    };
    $scope.borrowingsRemoveRow = function (index) {
        $scope.borrowingsRows.splice(index, 1);
    };

    $scope.OnPageLoad();
    $scope.GetAllAuditorList();

});


// Directive - outside controller
MasterMod.directive('decimalInput', function () {

    return {
        restrict: 'A',
        require: 'ngModel',

        link: function (scope, element, attrs, ngModelCtrl) {

            function validate(value) {

                value = value || '';

                // Allow only numbers and decimal point
                value = value.replace(/[^0-9.]/g, '');

                var parts = value.split('.');

                // Allow only one decimal point
                if (parts.length > 2) {
                    value = parts[0] + '.' + parts.slice(1).join('');
                }

                parts = value.split('.');

                // Maximum 2 decimal places
                if (parts.length === 2) {
                    value = parts[0] + '.' + parts[1].substring(0, 2);
                }

                return value;
            }

            // While typing
            element.on('input', function () {

                var value = validate(element.val());

                element.val(value);

                scope.$applyAsync(function () {
                    ngModelCtrl.$setViewValue(value);
                });
            });

            // When user leaves input
            element.on('blur', function () {

                var value = element.val();

                if (value !== '') {

                    var number = parseFloat(value);

                    if (!isNaN(number)) {
                        value = number.toFixed(2);

                        element.val(value);

                        scope.$applyAsync(function () {
                            ngModelCtrl.$setViewValue(value);
                            ngModelCtrl.$render();
                        });
                    }
                }
            });

            scope.$on('$destroy', function () {
                element.off('input');
                element.off('blur');
            });
        }
    };
});






