
var MasterMod = angular.module('auditorBudgetMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorBudgetCtrl", function ($scope, $http) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.Department = [];
    $scope.divClass = false;

    // MPR Auditor Budget Form
    $scope.BudgetList = [];
    $scope.MasterList = [];
    //$scope.SelectedTabId = 13;
    // on page load
    $scope.OnPageLoad = function () {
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
        $scope.LoadBudgetForm();
    };

    $scope.LoadBudgetForm = function () {

        var kvssId = 128090;
        var finYear = '2025-26';
        //var kvssId = 0;
        //var finYear = '';

        $http.get(SiteUrl + "Auditor/GetBudgetDetails", {
            params: { KVSSId: kvssId, financialYear: finYear }
        }).success(function (response) {

            $scope.BudgetList = response.DetailList || [];
            $scope.MasterList = response.MasterList || [];

            //var data = response || {};
            //$scope.BudgetList = response;
            console.log('BudgetList', $scope.MasterList);

            $scope.IsApprovedBudget = $scope.MasterList[0].IsApprovedBudget;
            //$scope.AGMDate = $scope.MasterList[0].AGMDate ? new Date($scope.MasterList[0].AGMDate) : null;
            $scope.AGMDate = $scope.ConvertJsonDate($scope.MasterList[0].AGMDate);// ? new Date($scope.MasterList[0].AGMDate) : null;
            $scope.ProposalNumber = $scope.MasterList[0].ProposalNumber + '';


            $(".se-pre-con").fadeOut("slow");
        }, function (error) {
            $scope.BudgetList = [];
            console.error("GetBudgetDetails Error:", error);
            alert("Unable to load Budget details.");
            $(".se-pre-con").fadeOut("slow");
        });

    }

    $scope.ConvertJsonDate = function (jsonDate) {
        if (!jsonDate) return null;

        var timestamp = parseInt(jsonDate.match(/\d+/)[0]);
        return new Date(timestamp);
    }

    function formatDate(dateValue) {
        if (!dateValue) return "";

        var date = new Date(dateValue);

        return date.getFullYear() + "-" +
            String(date.getMonth() + 1).padStart(2, '0') + "-" +
            String(date.getDate()).padStart(2, '0');
    }

    $scope.SaveBudgetDetails = function () {

        var saveList = [];

        // Add Dr. Records
        angular.forEach($scope.BudgetList, function (item) {

            saveList.push({
                ParticularId: item.ParticularId,
                ApprovedBudgetAmount: parseFloat(item.ApprovedBudgetAmount) || 0
            });

        });

        var kvssId = 128090;
        var finYear = '2025-26';
        //var kvssId = 0;
        //var finYear = '';

        var request = {
            FinancialYear: finYear,
            KVSSId: kvssId,
            IsApprovedBudget: $scope.IsApprovedBudget,
            AGMDate: formatDate($scope.AGMDate),
            ProposalNumber: $scope.ProposalNumber,
            BudgetList: saveList
        };

        console.log("Save Request:", request);

        console.log("AGM Date:", formatDate($scope.AGMDate));

        // Call Save API here

        if (saveList.length === 0) {
            alert("No records found.");
            return;
        }

        $(".se-pre-con").fadeIn("slow");

        $http.post(SiteUrl + "/Auditor/SaveBudgetDetails", request)
            .success(function (data) {
                $(".se-pre-con").fadeOut("slow");
                if (data > 0) {
                    alert("Record Saved Successfully.");
                    //window.location.href = "/Auditor/AuditorBalanceSheet";
                }
                else {
                    alert("Unable to save.");
                }
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
                alert("Error while saving.");
            });
    };
    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };
    $scope.BackTo = function () {
        window.location.href = '/Auditor/Auditorotherprovision';
    };

    $scope.NextStep = function () {
        window.location.href = '/Auditor/AuditorotherAnx';
    };

    $scope.OnPageLoad();

});
MasterMod.directive('decimalOnly', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, ngModel) {
            element.on('input', function () {
                var value = this.value;
                value = value.replace(/[^0-9.]/g, '');
                var parts = value.split('.');
                if (parts.length > 2) {
                    value = parts[0] + '.' + parts.slice(1).join('');
                }

                if (parts.length > 1) {
                    value = parts[0] + '.' + parts[1].substring(0, 2);
                }

                if (value !== this.value) {
                    this.value = value;
                    ngModel.$setViewValue(value);
                    ngModel.$render();
                }
            });
        }
    };
});