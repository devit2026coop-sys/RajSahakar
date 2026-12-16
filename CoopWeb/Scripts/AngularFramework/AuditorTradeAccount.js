
var MasterMod = angular.module('auditorTradeAccountMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorTradeAccountCtrl", function ($scope, $http) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.Department = [];
    $scope.divClass = false;

    // MPR Auditor TradeAccount Form
    $scope.TradeAccountList = [];
    $scope.DrList = [];
    $scope.CrList = [];
    //$scope.SelectedTabId = 15;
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
        $scope.LoadTradeAccountForm();
    };

    $scope.LoadTradeAccountForm = function () {

        var kvssId = 128090;
        var finYear = '2025-26';
        //var kvssId = 0;
        //var finYear = '';

        $http.get(SiteUrl + "Auditor/GetTradeAccountDetails", {
            params: { KVSSId: kvssId, financialYear: finYear }
        }).success(function (response) {

            //var data = response || {};
            $scope.TradeAccountList = response;
            console.log('TradeAccountList', $scope.TradeAccountList);
            $scope.BindTradeAccountDetails(response);

            $(".se-pre-con").fadeOut("slow");
        }, function (error) {

            console.error("GetTradeAccountDetails Error:", error);
            alert("Unable to load Trade Account details.");
            $(".se-pre-con").fadeOut("slow");
        });

    }

    $scope.BindTradeAccountDetails = function (data) {

        $scope.TradeAccountList = data || [];

        // Debit Records
        $scope.DrList = $scope.TradeAccountList.filter(function (x) {
            return x.EntrySide == 'Dr';
        });

        // Credit Records
        $scope.CrList = $scope.TradeAccountList.filter(function (x) {
            return x.EntrySide == 'Cr';
        });
    };


    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };
    $scope.BackTo = function () {
        window.location.href = '/Auditor/AuditorotherAnx';
    };

    $scope.NextStep = function () {
        window.location.href = '/Auditor/AuditorProfitAndLossAc';
    };

    $scope.OnPageLoad();

});
