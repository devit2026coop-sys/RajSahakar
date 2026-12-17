var MasterMod = angular.module('auditorliabilityAndIncomeMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorliabilityAndIncomeCtrl", function ($scope, $http) {

    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 50;
    $scope.SocietyList = [];
    $scope.FinancialYearList = [];
    $scope.AuditorliabilityData = [];
    $scope.TotalOpeningBalance = "0.00";
    $scope.TotalDebit = "0.00";
    $scope.TotalCredit = "0.00";
    $scope.TotalClosingBalance = "0.00";
    $scope.KVSSName = "";
    $scope.FinYearName = "";
    $scope.KVSSId = 0;
    $scope.RedirectPage = "";
    // $scope.SelectedTabId = 6;
    // on page load
    $scope.OnPageLoad = function () {
        $scope._language = 'en-us';

        if (_language == 'en-us') {
            $http.get(SiteUrl + "/Translations/Translation_EN.json").success(function (data, status) {
                $scope.translation = data;
            }).error(function (data, status) {
                alert("Error while translation");
            });
        }
        else {
            $http.get(SiteUrl + "/Translations/Translation_HI.json").success(function (data, status) {
                $scope.translation = data;
            }).error(function (data, status) {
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

        //$scope.GetMasterHeadingData();
        $scope.GetAuditorliabilityIncomeData();
    };

    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };
    $scope.CalculteCreditAmt = function () {
        let totalMasterCredit = 0;
        $scope.AuditorliabilityData.forEach(function (parentItem) {
            if (parentItem.ChildOrder == 1) {
                let totalCredit = 0;
                $scope.AuditorliabilityData.forEach(function (childItem) {
                    if (childItem.ParentId == parentItem.ParentId) {
                        totalCredit += parseFloat(childItem.Credit) || 0;
                    }
                });

                parentItem.MasterCredit = totalCredit.toFixed(2);
                totalMasterCredit += totalCredit;
            }
        });

        $scope.TotalCredit = totalMasterCredit.toFixed(2);

        // Calculate Closing Balance
        $scope.CalculteClosingAmt();
    };
    $scope.CalculteDebitAmt = function () {
        let totalMasterDebit = 0;
        $scope.AuditorliabilityData.forEach(function (parentItem) {
            if (parentItem.ChildOrder == 1) {
                let totalDebit = 0;
                $scope.AuditorliabilityData.forEach(function (childItem) {
                    if (childItem.ParentId == parentItem.ParentId) {
                        totalDebit += parseFloat(childItem.Debit) || 0;
                    }
                });

                parentItem.MasterDebit = totalDebit.toFixed(2);
                totalMasterDebit += totalDebit;
            }
        });

        $scope.TotalDebit = totalMasterDebit.toFixed(2);

        // Calculate Closing Balance
        $scope.CalculteClosingAmt();
    };
    $scope.CalculteOpeningAmt = function () {
        let totalMasterOpening = 0;
        $scope.AuditorliabilityData.forEach(function (item) {
            totalMasterOpening += parseFloat(item.MasterOpeningBalance) || 0;
        });
        $scope.TotalOpeningBalance = totalMasterOpening.toFixed(2);
    };
    $scope.CalculteClosingAmt = function () {
        let totalMasterClosing = 0;
        $scope.AuditorliabilityData.forEach(function (parentItem) {
            if (parentItem.ChildOrder == 1) {
                let totalClosing = 0;
                $scope.AuditorliabilityData.forEach(function (childItem) {
                    if (childItem.ParentId == parentItem.ParentId) {
                        let opening = parseFloat(childItem.OpeningBalance) || 0;
                        let debit = parseFloat(childItem.Debit) || 0;
                        let credit = parseFloat(childItem.Credit) || 0;
                        let closing = opening + credit - debit;
                        childItem.ClosingBalance = closing.toFixed(2);
                        totalClosing += closing;
                    }
                });

                parentItem.MasterClosingBalance = totalClosing.toFixed(2);
                totalMasterClosing += totalClosing;
            }
        });
        $scope.TotalClosingBalance = totalMasterClosing.toFixed(2);
    };
    $scope.GetAuditorliabilityIncomeData = function () {
        $scope.AuditorliabilityData = [];
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Auditor/GetAuditorliabilityIncomeData").success(function (data) {
            if (data.Result.Data && data.Result.Data.auditorData) {
                $scope.AuditorliabilityData = JSON.parse(data.Result.Data.auditorData);
                if (data.Result.Data.societyDetail) {
                    $scope.KVSSName = data.Result.Data.societyDetail.AuditKVSSName;
                    $scope.FinYearName = data.Result.Data.societyDetail.FinancialYearName;
                    $scope.KVSSId = data.Result.Data.societyDetail.KVSSId;
                }
                $scope.CalculteCreditAmt();
                $scope.CalculteDebitAmt();
                $scope.CalculteOpeningAmt();
                $scope.CalculteClosingAmt();
            }

            console.log($scope.AuditorliabilityData);
            $(".se-pre-con").fadeOut("slow");
        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
        });

    };
    $scope.SaveAuditorliabilityAndIncomeOldWorking = function (IsPermanent) {
        $scope.saveData = [];

        console.log('array data', $scope.AuditorliabilityData);
        return;
        $scope.AuditorliabilityData.forEach(function (item) {
            if (item.ChildOrder == 1) {
                $scope.saveData.push({
                    AuditorliabilityAndIncomeId: item.ParentRecordId || 0,
                    MasterId: item.ParentId,
                    OpeningBalance: parseFloat(item.MasterOpeningBalance) || 0,
                    Debit: (item.ParentName_Eng == "Share Capital" || item.ParentName_Eng == "Trade Account - Sales & Direct Income") ? 0 : parseFloat(item.MasterDebit) || 0,
                    Credit: (item.ParentName_Eng == "Share Capital" || item.ParentName_Eng == "Trade Account - Sales & Direct Income") ? 0 : parseFloat(item.MasterCredit) || 0,
                    ClosingBalance: parseFloat(item.MasterClosingBalance) || 0,
                    IsPermanent: IsPermanent,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName
                });
            }

            $scope.saveData.push({
                AuditorliabilityAndIncomeId: item.ChildRecordId || 0,
                MasterId: item.MasterMappingId,
                OpeningBalance: parseFloat(item.OpeningBalance) || 0,
                Debit: parseFloat(item.Debit) || 0,
                Credit: parseFloat(item.Credit) || 0,
                ClosingBalance: parseFloat(item.ClosingBalance) || 0,
                IsPermanent: IsPermanent,
                KVSSId: $scope.KVSSId,
                FinYearId: $scope.FinYearName
            });

        });

        $(".se-pre-con").fadeIn("slow");
        $http.post('/Auditor/SaveAuditorliabilityAndIncome', $scope.saveData).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            console.log(response);
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0) {
                    if (res[0].Status == "1") {
                        ShowOkMessage("Success", res[0].Message, function () {
                            window.location.href = '/Auditor/AuditorAssestAndExpences';
                        });
                    } else {
                        ShowOkMessage("Warning", "Record not saved", function () {
                        });
                    }
                }
            }
        }, function () {
            $(".se-pre-con").fadeOut("slow");
            alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
            location.reload();
        });
    };

    $scope.SaveAuditorliabilityAndIncome = function (IsPermanent) {
        debugger;
        $scope.saveData = [];
        console.log('Original Data:', $scope.AuditorliabilityData);

        $scope.saveData = ($scope.AuditorliabilityData || []).map(function (item) {
            return {
                ParentHeaderID: item.ParentHeaderID,
                ChildHeaderID: item.ChildHeaderID,
                OpeningBalance: item.OpeningBalance || 0,
                Debit: item.Debit || 0,
                Credit: item.Credit || 0,
                ClosingBalance: item.ClosingBalance || 0,
                TabId: item.TabId || 0
            };
        });

        console.log('Save Data:', $scope.saveData);
        var requestData = {
            JsonData: angular.toJson($scope.saveData || []),
            IsPermanent: IsPermanent,
            KVSSId: $scope.KVSSId,
            FinYearId: $scope.FinYearName
        };
        //return;
        //$scope.AuditorliabilityData.forEach(function (item) {
        //    if (item.ChildOrder == 1) {
        //        $scope.saveData.push({
        //            AuditorliabilityAndIncomeId: item.ParentRecordId || 0,
        //            MasterId: item.ParentId,
        //            OpeningBalance: parseFloat(item.MasterOpeningBalance) || 0,
        //            Debit: (item.ParentName_Eng == "Share Capital" || item.ParentName_Eng == "Trade Account - Sales & Direct Income") ? 0 : parseFloat(item.MasterDebit) || 0,
        //            Credit: (item.ParentName_Eng == "Share Capital" || item.ParentName_Eng == "Trade Account - Sales & Direct Income") ? 0 : parseFloat(item.MasterCredit) || 0,
        //            ClosingBalance: parseFloat(item.MasterClosingBalance) || 0,
        //            IsPermanent: IsPermanent,
        //            KVSSId: $scope.KVSSId,
        //            FinYearId: $scope.FinYearName
        //        });
        //    }

        //    $scope.saveData.push({
        //        AuditorliabilityAndIncomeId: item.ChildRecordId || 0,
        //        MasterId: item.MasterMappingId,
        //        OpeningBalance: parseFloat(item.OpeningBalance) || 0,
        //        Debit: parseFloat(item.Debit) || 0,
        //        Credit: parseFloat(item.Credit) || 0,
        //        ClosingBalance: parseFloat(item.ClosingBalance) || 0,
        //        IsPermanent: IsPermanent,
        //        KVSSId: $scope.KVSSId,
        //        FinYearId: $scope.FinYearName
        //    });

        //});

        $(".se-pre-con").fadeIn("slow");
        $http.post('/Auditor/SaveAuditorliabilityAndIncome', requestData).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            console.log(response);
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0) {
                    if (res[0].Status == "1") {
                        ShowOkMessage("Success", res[0].Message, function () {
                            window.location.href = '/Auditor/AuditorAssestAndExpences';
                        });
                    } else {
                        ShowOkMessage("Warning", "Record not saved", function () {
                        });
                    }
                }
            }
        }, function () {
            $(".se-pre-con").fadeOut("slow");
            alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
            location.reload();
        });
    };


    //$scope.GetMasterHeadingData = function () {
    //    $scope.AuditorliabilityData = [];
    //    $(".se-pre-con").fadeIn("slow");
    //    $http.get(SiteUrl + "/Auditor/GetAuditorliabilityHeading?actionName=GetAuditorliabilityIncome").success(function (data) {
    //        if (data.Result.Data && data.Result.Data.headingData) {
    //            $scope.AuditorliabilityData = JSON.parse(data.Result.Data.headingData);
    //        }
    //        $(".se-pre-con").fadeOut("slow");
    //    }).error(function () {
    //        $(".se-pre-con").fadeOut("slow");
    //    });


    //};
    $scope.BackTo = function () {
        window.location.href = '/Auditor/AuditorPurchaseSale';
    };
    $scope.NextStep = function () {
        window.location.href = '/Auditor/AuditorAssestAndExpences';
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






