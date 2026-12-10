
var MasterMod = angular.module('KVSSDepreciationScheduleMod',['angularUtils.directives.dirPagination']
);

MasterMod.controller("KVSSDepreciationScheduleCtrl",
    function ($scope, $http) {


        $scope._language = 'en-us';

        $scope.rows = [];
        $scope.totals = {};

        $scope.status = "Draft";
        $scope.error = "";

        $scope.loading = false;
        $scope.busy = false;

        $scope.societyId = 0;

        $scope.financialYear = "";

        
        var fields = [
            "OpeningWDV",
            "AdditionsFull",
            "AdditionsHalf",
            "Sales",
            "TotalValue",
            "Depreciation",
            "ClosingWDV"
        ];

        var inputs = [
            "OpeningWDV",
            "AdditionsFull",
            "AdditionsHalf",
            "Sales"
        ];

        
        function round(value) {
            return Math.round(
                (value + Number.EPSILON) * 100
            ) / 100;
        }

        function num(value) {
            return Number(value) || 0;
        }

        
        $scope.OnPageLoad = function () {

            var society = document.getElementById("depSociety");
            var fy = document.getElementById("depFY");
            $scope.societyId = society ? Number(society.value) : 0;
            $scope.financialYear = fy ? fy.value : "";

            $scope._language =
                typeof _language !== "undefined"
                    ? _language
                    : "en-us";

            var translationFile =
                $scope._language === "en-us"
                    ? "Translation_EN.json"
                    : "Translation_HI.json";

            $http.get(
                SiteUrl + "/Translations/" + translationFile
            ).then(function (response) {

                $scope.translation = response.data;

            }, function (error) {

                console.log("Error while loading translation.");

            });

            if (!$scope.societyId ||
                !$scope.financialYear) {

                $scope.error =
                    "SocietyId or FinancialYear missing.";

                return;
            }

            $scope.GetDepreciationSchedule();
        };

        $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
            AccountTabsCommonData.SelectAccountTab(tabId, pageKey, actionUrl, $scope);
        };

        $scope.GetDepreciationSchedule = function () {

            $scope.loading = true;
            $scope.error = "";

            var searchParameters = {
                societyId: $scope.societyId,
                financialYear: $scope.financialYear
            };

            $http.post(
                SiteUrl +
                "/KVSSAuditAccount/GetDepreciationSchedule",
                searchParameters

            ).then(function (response) {

                var data = response.data; 
                if (data.Success) { 
                    $scope.rows = angular.isString(data.DataList)
                        ? JSON.parse(data.DataList)
                        : (data.DataList || []);

                    // Convert amount fields into numeric values
                    angular.forEach($scope.rows, function (item) {

                        angular.forEach(fields, function (field) {

                            item[field] = num(item[field]);

                        });

                        if (item.Rate != null) {

                            item.Rate = Number(item.Rate);
                        }
                    });

                    $scope.status =
                        $scope.rows.length > 0
                            ? ($scope.rows[0].EntryStatus || "Draft")
                            : "Draft";

                    // Calculate all amounts and totals
                    $scope.calculate();

                    console.log(
                        "Depreciation Schedule:",
                        $scope.rows
                    );

                }
                else {

                    $scope.rows = [];
                    $scope.calculate();

                    $scope.error =
                        data.Message ||
                        "Unable to load depreciation schedule.";
                }

            }).catch(function (error) {

                $scope.rows = [];
                $scope.calculate();

                $scope.error =
                    (error.data || {}).Message ||
                    "Error while loading depreciation schedule.";

                console.log(error);

            }).finally(function () {

                $scope.loading = false;

            });
        };

        // Existing load binding compatibility
        $scope.load = function () {

            $scope.GetDepreciationSchedule();
        };

        

        $scope.calculate = function () {

            // Reset footer totals
            angular.forEach(fields, function (field) {

                $scope.totals[field] = 0;

            });

            angular.forEach($scope.rows, function (item) {

                var openingWDV =
                    num(item.OpeningWDV);

                var additionsFull =
                    num(item.AdditionsFull);

                var additionsHalf =
                    num(item.AdditionsHalf);

                var sales =
                    num(item.Sales);

                var rate =
                    num(item.Rate);

                item.TotalValue = round(
                    openingWDV +
                    additionsFull +
                    additionsHalf -
                    sales
                );

               
                var fullAmount =
                    openingWDV + additionsFull;

                var fullBase = Math.max(
                    0,
                    fullAmount - sales
                );

                var halfBase = Math.max(
                    0,
                    additionsHalf -
                    Math.max(0, sales - fullAmount)
                );

                
                var fullDepreciation =
                    (fullBase * rate) / 100;

                var halfDepreciation =
                    (halfBase * rate) / 200;

                item.Depreciation = round(
                    fullDepreciation +
                    halfDepreciation
                );

               
                item.ClosingWDV = round(
                    item.TotalValue -
                    item.Depreciation
                );

                
                angular.forEach(fields, function (field) {

                    $scope.totals[field] = round(
                        $scope.totals[field] +
                        num(item[field])
                    );

                });
            });
        };

        

        $scope.ValidateData = function () {

            if (!$scope.rows ||
                $scope.rows.length === 0) {

                $scope.error =
                    "No depreciation schedule data found.";

                return false;
            }

            for (var i = 0; i < $scope.rows.length; i++) {

                var item = $scope.rows[i];

                var assetName =
                    item.AssetNameEnglish ||
                    item.AssetNameHindi ||
                    "Row " + (i + 1);

                // Validate editable amount fields
                for (var j = 0; j < inputs.length; j++) {

                    var field = inputs[j];
                    var value = item[field];

                    if (typeof value !== "number" ||
                        !isFinite(value) ||
                        value < 0) {

                        $scope.error =
                            "Please enter valid amount for " +
                            assetName + ".";

                        return false;
                    }
                }

                // Sales cannot exceed total asset value
                var totalAssets =
                    num(item.OpeningWDV) +
                    num(item.AdditionsFull) +
                    num(item.AdditionsHalf);

                if (num(item.Sales) > totalAssets) {

                    $scope.error =
                        "Sales / Deletions cannot exceed " +
                        "total asset value for " +
                        assetName + ".";

                    return false;
                }

                // Validate depreciation rate
                if (assetName == 'Other Fixed Assets') {
                    item.Rate = 0;
                }
               
                if (item.Rate == null &&
                    item.TotalValue > 0) {

                    $scope.error =
                        "Depreciation rate is required for " +
                        assetName + ".";

                    return false;
                }

                if (item.Rate != null &&
                    (!isFinite(item.Rate) ||
                        item.Rate < 0 ||
                        item.Rate > 100)) {

                    $scope.error =
                        "Invalid depreciation rate for " +
                        assetName + ".";

                    return false;
                }
            }

            return true;
        };

        $scope.SaveDepreciationSchedule = function () {

            if ($scope.busy ||
                $scope.loading ||
                $scope.status === "Final") {

                return;
            }

            $scope.error = "";

            // Recalculate before save
            $scope.calculate();

            // Validate all rows
            if (!$scope.ValidateData()) {

                return;
            }


            var details = [];

            angular.forEach($scope.rows, function (item) {

                details.push({

                    AssetId: item.AssetId,

                    OpeningWDV:
                        num(item.OpeningWDV),

                    AdditionsFull:
                        num(item.AdditionsFull),

                    AdditionsHalf:
                        num(item.AdditionsHalf),

                    Sales:
                        num(item.Sales)

                });
            });

            
            var model = {

                SocietyId: $scope.societyId,

                FinancialYear: $scope.financialYear,

                SaveMode: "Next",

                Rows: details

            };

           

            var token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            );

            if (!token) {

                $scope.error =
                    "Security token missing. Refresh page.";

                return;
            }

            $scope.busy = true;


            $http.post(
                SiteUrl +
                "/KVSSAuditAccount/SaveDepreciationSchedule",
                model,
                {
                    headers: {
                        RequestVerificationToken: token.value
                    }
                }

            ).then(function (response) {

                var data = response.data;

                if (data.Success) {

                    $scope.status =
                        data.EntryStatus || "Draft";

                    var message =
                        data.Message ||
                        "Data saved successfully.";

                    if (typeof toastr !== "undefined") {

                        toastr.success(message);

                    }
                    else {

                        alert(message);
                    }
                     
                    window.location.href = "/Auditor/AuditorDetailedAssetClassification";

                }
                else {

                    $scope.error =
                        data.Message ||
                        "Unable to save depreciation schedule.";
                }

            }).catch(function (error) {

                $scope.error =
                    (error.data || {}).Message ||
                    "Error while saving depreciation schedule.";

                console.log(error);

            }).finally(function () {

                $scope.busy = false;

            });
        };

        
        $scope.NextStep = function () {
            $scope.SaveDepreciationSchedule();
        };


        $scope.BackTo = function () {

            window.location.href = "/Auditor/AuditorBankReconciliotion";
        };

       
        $scope.OnPageLoad();

    });
