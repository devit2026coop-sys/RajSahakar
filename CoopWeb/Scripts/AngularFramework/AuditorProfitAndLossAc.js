
var MasterMod = angular.module('auditorProfitAndLossAcMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorProfitAndLossAcCtrl", function ($scope, $http) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.Department = [];
    $scope.divClass = false;

    // MPR Auditor ProfitAndLoss Ac Form
    $scope.ProfitAndLossList = [];
    $scope.DrList = [];
    $scope.CrList = [];
    $scope.SelectedTabId = 16;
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
        $scope.LoadProfitAndLossForm();
    };

    $scope.LoadProfitAndLossForm = function () {

        var kvssId = 128090;
        var finYear = '2025-26';
        //var kvssId = 0;
        //var finYear = '';

        $http.get(SiteUrl + "Auditor/GetProfitAndLossDetails", {
            params: { KVSSId: kvssId, financialYear: finYear }
        }).success(function (response) {

            //var data = response || {};
            $scope.ProfitAndLossList = response;
            console.log('ProfitAndLossList', $scope.ProfitAndLossList);
            $scope.BindProfitAndLossDetails(response);

            $(".se-pre-con").fadeOut("slow");
        }, function (error) {

            console.error("GetProfitAndLossDetails Error:", error);
            alert("Unable to load Profit And Losst details.");
            $(".se-pre-con").fadeOut("slow");
        });

    }

    $scope.BindProfitAndLossDetails = function (data) {

        $scope.ProfitAndLossList = data || [];

        // Debit Records
        $scope.DrList = $scope.ProfitAndLossList.filter(function (x) {
            return x.EntrySide == 'Dr';
        });

        // Credit Records
        $scope.CrList = $scope.ProfitAndLossList.filter(function (x) {
            return x.EntrySide == 'Cr';
        });
    };
    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };
    $scope.BackTo = function () {
        window.location.href = '/Auditor/AuditorTradeAccount';
    };

    $scope.NextStep = function () {
        window.location.href = '/Auditor/AuditorAppropriation';
    };

    $scope.OnPageLoad();

});

