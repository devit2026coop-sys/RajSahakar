var MasterMod = angular.module('auditorBankReconciliotionMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorBankReconciliotionCtrl", function ($scope, $http, $q) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.BankAccountDetails = [];
    $scope.KVSSName = "";
    $scope.FinYearName = "";
    $scope.KVSSId = 0;
    $scope.RedirectPage = "";
    //$scope.SelectedTabId = 8;

    // on page load
    $scope.OnPageLoad = function () {
        $scope._language = 'en-us';
        if (_language == 'en-us') {
            $http.get(SiteUrl + "/Translations/Translation_EN.json").success(function (data, status) { $scope.translation = data; }).error(function (data, status) {
                alert("Error while translation");
            });
        }
        else {
            $http.get(SiteUrl + "/Translations/Translation_HI.json").success(function (data, status) { $scope.translation = data; }).error(function (data, status) {
                alert("Error while translation");
            });
        }

        $scope.RedirectPage = $("#hdnAlert").val();
        if ($scope.RedirectPage != null && $scope.RedirectPage != "") {
            ShowOkMessage("Warning", $scope.RedirectPage, function () {
                setTimeout(function () {
                    window.location.href = SiteUrl + 'Auditor/AuditorEquityLiabilities';
                }, 5000);
            });
        }
        $scope.GetAuditorBankDetailData();
    };

    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };

    $scope.NextStep = function (isFinal) {
        $(".se-pre-con").fadeIn("slow");
        $scope.SaveData(isFinal).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0 && res[0].Status == "1") {
                    ShowOkMessage("Success", res[0].Message, function () {
                        //window.location.reload();
                        window.location.href = '/KVSSAuditAccount/KVSSDepreciationSchedule';
                    });
                } else {
                    ShowOkMessage("Success", res != null && res.length > 0 ? res[0].Message : "Data not saved.", function () {

                    });
                }
            }
            else { ShowOkMessage("Warning", response.data.message, function () { }); }

        }).catch(function (error) {
            console.log(error);
            ShowOkMessage("Error", "Unable to save data.", function () { });
        }).finally(function () {
            $(".se-pre-con").fadeOut("slow");
        });
    };

    $scope.SaveData = function (isFinal) {
        var requestData = {
            JsonData: angular.toJson($scope.BankAccountDetails || []),
            IsPermanent: isFinal,
            KVSSId: $scope.KVSSId,
            FinYearId: $scope.FinYearName
        };
        return $http.post(SiteUrl + "/Auditor/SaveBankAccountDetails", requestData);

    };


    $scope.isValidData = function (data, fields) {
        if (!data || !Array.isArray(data) || data.length === 0)
            return false;

        return data.some(function (item) {
            return fields.some(function (field) {
                var value = item[field];
                return value !== null && value !== undefined && value !== "" && (typeof value !== "string" || value.trim() !== "") && value !== 0;
            });
        });
    };

    $scope.GetAuditorBankDetailData = function () {
        $scope.AuditorliabilityData = [];
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Auditor/GetAuditorBankReconciliotionDetail?ParentHeaderId=" + 43).success(function (data) {
            if (data.Result.Data && data.Result.Data.bankAccountData) {
                $scope.BankAccountDetails = JSON.parse(data.Result.Data.bankAccountData);
                if (data.Result.Data.societyDetail) {
                    $scope.KVSSName = data.Result.Data.societyDetail.AuditKVSSName;
                    $scope.FinYearName = data.Result.Data.societyDetail.FinancialYearName;
                    $scope.KVSSId = data.Result.Data.societyDetail.KVSSId;
                }
                $scope.CalculateNetDifferenceAmt();
                console.log($scope.BankAccountDetails);
            }
            $(".se-pre-con").fadeOut("slow");
        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
        });

    };

    $scope.CalculateDiffrentAmt = function () {
        $scope.BankAccountDetails.forEach(function (item) {
            let balanceSheet = parseFloat(item.BalanceAsPerBalanceSheet) || 0;
            let bankStatement = parseFloat(item.BalanceAsPerBankStatement) || 0;
            item.Difference = (balanceSheet - bankStatement).toFixed(2);
            $scope.CalculateNetDifferenceAmt();
        });

    };
    $scope.CalculateNetDifferenceAmt = function () {
        $scope.BankAccountDetails.forEach(function (item) {
            let difference = parseFloat(item.Difference) || 0;
            let reconciliationAmount = parseFloat(item.BankReconciliationAmount) || 0;
            item.NetDifference = (difference - reconciliationAmount).toFixed(2);
        });
    };

    $scope.AddBankDetail = function (headerId) {
        if (headerId != null && headerId > 0) {
            window.location.href = '/Auditor/AuditorBankReconciliotion?HeaderId=' + headerId;
        }
    };
    $scope.ViewBankDetail = function (headerId) {
        if (headerId != null && headerId > 0) {
            window.location.href = '/Auditor/AuditorBankReconciliotion?HeaderId=' + headerId;
        }
    };

    //$scope.BackTo = function () {
    //    window.location.href = '/Auditor/AuditorAssestAndExpences';
    //};

    //$scope.NextStep = function () {
    //    window.location.href = '/Auditor/AuditorDepreciationSchedule';
    //};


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
MasterMod.directive('accountNumber', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, ngModel) {
            element.on('input', function () {
                var value = element.val();
                var cleanValue = value.replace(/[^0-9]/g, '').substring(0, 18);

                if (value !== cleanValue) {
                    element.val(cleanValue);
                    ngModel.$setViewValue(cleanValue);
                    ngModel.$render();
                }
            });

            ngModel.$validators.accountNumber = function (modelValue, viewValue) {
                if (ngModel.$isEmpty(viewValue)) return true;
                return /^[0-9]{9,18}$/.test(viewValue);
            };

            scope.$on('$destroy', function () {
                element.off('input');
            });
        }
    };
});





