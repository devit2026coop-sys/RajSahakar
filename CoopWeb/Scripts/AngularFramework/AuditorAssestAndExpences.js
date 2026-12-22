var MasterMod = angular.module('auditorAssestAndExpencesMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorAssestAndExpencesCtrl", function ($scope, $http) {

    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 50;
    $scope.SocietyList = [];
    $scope.FinancialYearList = [];
    $scope.AuditorAssestExpencesData = [];
    $scope.TotalOpeningBalance = "0.00";
    $scope.TotalDebit = "0.00";
    $scope.TotalCredit = "0.00";
    $scope.TotalClosingBalance = "0.00";
    $scope.KVSSName = "";
    $scope.FinYearName = "";
    $scope.KVSSId = 0;
    $scope.RedirectPage = "";
    $scope.SelectedTabId = 0;
    $scope.IncomeExpensesBalanceData = [];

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

        $scope.SelectedTabId = $(".SelectedTabId").val();
        $scope.RedirectPage = $("#hdnAlert").val();
        if ($scope.RedirectPage != null && $scope.RedirectPage != "") {
            ShowOkMessage("Warning", $scope.RedirectPage, function () {
                setTimeout(function () {
                    window.location.href = SiteUrl + 'Auditor/AuditorEquityLiabilities';
                }, 5000);
            });
        }

        $scope.GetAuditorAssestExpencesData();
    };

    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };

    // This is start Working function on 17-12-2026
    $scope.CalculteCreditAmtOld = function () {
        let totalMasterCredit = 0;
        $scope.AuditorAssestExpencesData.forEach(function (parentItem) {
            if (parentItem.ChildOrder == 1) {
                let totalCredit = 0;
                $scope.AuditorAssestExpencesData.forEach(function (childItem) {
                    if (childItem.ParentId == parentItem.ParentId) {
                        totalCredit += parseFloat(childItem.Credit) || 0;
                    }
                });

                parentItem.MasterCredit = totalCredit.toFixed(2);
                totalMasterCredit += totalCredit;
            }
        });
        $scope.TotalCredit = totalMasterCredit.toFixed(2);

        $scope.CalculteClosingAmt();
    };
    $scope.CalculteDebitAmtOld = function () {
        let totalMasterDebit = 0;
        $scope.AuditorAssestExpencesData.forEach(function (parentItem) {
            if (parentItem.ChildOrder == 1) {
                let totalDebit = 0;
                $scope.AuditorAssestExpencesData.forEach(function (childItem) {
                    if (childItem.ParentId == parentItem.ParentId) {
                        totalDebit += parseFloat(childItem.Debit) || 0;
                    }
                });

                parentItem.MasterDebit = totalDebit.toFixed(2);
                totalMasterDebit += totalDebit;
            }
        });

        $scope.TotalDebit = totalMasterDebit.toFixed(2);
        $scope.CalculteClosingAmt();
    };
    $scope.CalculteOpeningAmtOld = function () {
        let totalMasterOpening = 0;
        $scope.AuditorAssestExpencesData.forEach(function (item) {
            totalMasterOpening += parseFloat(item.MasterOpeningBalance) || 0;
        });
        $scope.TotalOpeningBalance = totalMasterOpening.toFixed(2);
    };
    $scope.CalculteClosingAmtOld = function () {
        let totalMasterClosing = 0;
        $scope.AuditorAssestExpencesData.forEach(function (parentItem) {
            if (parentItem.ChildOrder == 1) {
                let totalClosing = 0;
                $scope.AuditorAssestExpencesData.forEach(function (childItem) {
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
    // This is end Working function on 17-12-2026
    $scope.CalculateDebitCredit = function () {
        let data = $scope.AuditorAssestExpencesData || [];
        let round2 = function (value) {
            return Number((parseFloat(value) || 0).toFixed(2));
        };

        let totalMasterOpening = 0;
        let totalMasterDebit = 0;
        let totalMasterCredit = 0;
        let totalMasterClosing = 0;
        data.forEach(function (item) {
            let opening = parseFloat(item.OpeningBalance) || 0;
            let debit = parseFloat(item.Debit) || 0;
            let credit = parseFloat(item.Credit) || 0;
            item.ClosingBalance = round2(opening + debit - credit);
        });
        let parents = data.filter(function (x) { return Number(x.HierarchyLevel) === 1; });
        parents.forEach(function (parent) {
            let parentDebit = 0;
            let parentCredit = 0;
            let children = data.filter(function (x) {
                return x.ParentHeaderID == parent.ParentHeaderID && x.TabId == parent.TabId && Number(x.HierarchyLevel) > 1;
            });

            if (Number(parent.TabId) === 3 || Number(parent.TabId) === 4) {
                let parentOpening = 0;
                children.forEach(function (child) {
                    parentOpening += parseFloat(child.OpeningBalance) || 0;
                });
                parent.MasterOpeningBalance = round2(parentOpening);
            }

            children.forEach(function (child) {
                parentDebit += parseFloat(child.Debit) || 0;
                parentCredit += parseFloat(child.Credit) || 0;
            });

            parent.MasterDebit = round2(parentDebit);
            parent.MasterCredit = round2(parentCredit);
            let openingBalance = parseFloat(parent.MasterOpeningBalance) || 0;
            parent.MasterClosingBalance = round2(openingBalance + parentDebit - parentCredit);
            totalMasterOpening += openingBalance;
            totalMasterDebit += parentDebit;
            totalMasterCredit += parentCredit;
            totalMasterClosing += parent.MasterClosingBalance;
        });

        $scope.TotalOpening = round2(totalMasterOpening);
        $scope.TotalDebit = round2(totalMasterDebit);
        $scope.TotalCredit = round2(totalMasterCredit);
        $scope.TotalClosing = round2(totalMasterClosing);
        $scope.CalculteOpeningAmt();
        $scope.CalculteClosingAmt();

    };
    $scope.CalculteDebitAmt = function (item) {
        $scope.CalculateDebitCredit();
    };
    $scope.CalculteCreditAmt = function (item) {
        $scope.CalculateDebitCredit();
    };
    $scope.CalculteOpeningAmt = function () {
        let totalMasterOpening = 0;
        $scope.AuditorAssestExpencesData.forEach(function (item) {
            if (item.HierarchyLevel == 1) {
                totalMasterOpening += parseFloat(item.MasterOpeningBalance) || 0;
            }
        });

        $scope.TotalOpeningBalance = totalMasterOpening.toFixed(2);
    };
    $scope.CalculteClosingAmt = function () {
        let totalMasterClosing = 0;
        $scope.AuditorAssestExpencesData.forEach(function (parentItem) {
            if (parentItem.HierarchyLevel == 1) {
                let totalClosing = 0;
                $scope.AuditorAssestExpencesData.forEach(function (childItem) {
                    if (childItem.TabId == parentItem.TabId && childItem.ParentHeaderID == parentItem.ParentHeaderID && childItem.HierarchyLevel > 1) {
                        let opening = parseFloat(childItem.OpeningBalance) || 0;
                        let debit = parseFloat(childItem.Debit) || 0;
                        let credit = parseFloat(childItem.Credit) || 0;
                        totalClosing += opening + debit - credit;
                    }
                });

                parentItem.MasterClosingBalance = totalClosing.toFixed(2);
                totalMasterClosing += totalClosing;
            }
        });
        $scope.TotalClosingBalance = totalMasterClosing.toFixed(2);
    };

    $scope.SaveAuditorAssestAndExpencesOldWorking = function (IsPermanent) {
        $scope.saveData = [];
        $scope.AuditorAssestExpencesData.forEach(function (item) {
            if (item.ChildOrder == 1) {
                $scope.saveData.push({
                    AuditorAssestAndExpencesId: item.ParentRecordId || 0,
                    MasterId: item.ParentId,
                    OpeningBalance: parseFloat(item.MasterOpeningBalance) || 0,
                    Debit: (item.ParentName_Eng !== "Profit & Loss Account") ? 0 : parseFloat(item.MasterDebit) || 0,
                    Credit: (item.ParentName_Eng !== "Profit & Loss Account") ? 0 : parseFloat(item.MasterCredit) || 0,
                    ClosingBalance: parseFloat(item.MasterClosingBalance) || 0,
                    IsPermanent: IsPermanent,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName
                });
            }

            $scope.saveData.push({
                AuditorAssestAndExpencesId: item.ChildRecordId || 0,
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
        $http.post('/Auditor/SaveAuditorAssestAndExpences', $scope.saveData).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0) {
                    if (res[0].Status == "1") {
                        ShowOkMessage("Success", res[0].Message, function () { $scope.NextStep(); });
                    } else {
                        ShowOkMessage("Warning", "Record not saved", function () { location.reload(); });
                    }
                }
            }
        }, function () {
            $(".se-pre-con").fadeOut("slow");
            alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
            location.reload();
        });
    };
    $scope.SaveAuditorAssestAndExpences = function (IsPermanent) {
        $scope.saveData = [];
        $scope.saveData = ($scope.AuditorAssestExpencesData || []).map(function (item) {
            return {
                ParentHeaderID: item.ParentHeaderID,
                ChildHeaderID: item.ChildHeaderID,
                OpeningBalance: (item.ChildHeaderID == 0) ? (item.MasterOpeningBalance || 0) : (item.OpeningBalance || 0),
                Debit: (item.ChildHeaderID == 0) ? (item.MasterDebit || 0) : (item.Debit || 0),
                Credit: (item.ChildHeaderID == 0) ? (item.MasterCredit || 0) : (item.Credit || 0),
                ClosingBalance: (item.ChildHeaderID == 0) ? (item.MasterClosingBalance || 0) : (item.ClosingBalance || 0),
                TabId: item.TabId || 0
            };
        });
        var requestData = {
            JsonData: angular.toJson($scope.saveData || []),
            IsPermanent: IsPermanent,
            KVSSId: $scope.KVSSId,
            FinYearId: $scope.FinYearName
        };
        $http.post('/Auditor/SaveAuditorAssestAndExpences', requestData).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            //if (response.status == 200 && response.statusText == "OK") {
            //    let res = JSON.parse(response.data.Result.Data.resData);
            //    if (res != null && res.length > 0) {
            //        if (res[0].Status == "1") {
            //            $scope.IsCheckIncomeExpensesBalanceAmt().then(function (balanceData) {
            //                if (balanceData != null && balanceData.length > 0) {
            //                    if (balanceData[0].Status == "1") {
            //                        ShowOkMessage("Success", res[0].Message, function () {
            //                            $scope.NextStep();
            //                        });
            //                    }
            //                    else {
            //                        ShowOkMessage("Warning", balanceData[0].Message || "Income & Expenses Balance not matched", function () {
            //                            location.reload();
            //                        });
            //                    }
            //                } else {
            //                    ShowOkMessage("Warning", "Income & Expenses Balance data not found", function () {
            //                        location.reload();
            //                    });
            //                }
            //            });

            //        } else {
            //            ShowOkMessage("Warning", "Record not saved", function () {
            //                location.reload();
            //            });
            //        }
            //    }
            //}
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0) {
                    if (res[0].Status == "1") {
                        ShowOkMessage("Success", res[0].Message, function () { $scope.NextStep(); });
                    } else {
                        ShowOkMessage("Warning", "Record not saved", function () { location.reload(); });
                    }
                }
            }
            else {
                ShowOkMessage("Error", "Something went wrong. Please try again.", function () {
                });
            }
        }, function () {
            $(".se-pre-con").fadeOut("slow");
            alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
            location.reload();
        });
    };
    $scope.GetAuditorAssestExpencesData = function () {
        $scope.AuditorAssestExpencesData = [];
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Auditor/GetAuditorAssestExpencesData").success(function (data) {
            if (data.Result.Data && data.Result.Data.auditorData) {
                $scope.AuditorAssestExpencesData = JSON.parse(data.Result.Data.auditorData);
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

            $(".se-pre-con").fadeOut("slow");
        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
        });

    };

    $scope.IsCheckIncomeExpensesBalanceAmt = function () {
        $scope.IncomeExpensesBalanceData = [];
        $(".se-pre-con").fadeIn("slow");
        return $http.get(SiteUrl + "/Auditor/IsCheckAuditIncomeExpensesBalance?KVSSId=" + $scope.KVSSId + "&FinYear=" + $scope.FinYearName).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            if (response.data.Result.Data && response.data.Result.Data.resData) {
                $scope.IncomeExpensesBalanceData = JSON.parse(response.data.Result.Data.resData);
            } else {
                $scope.IncomeExpensesBalanceData = [];
            }

            return $scope.IncomeExpensesBalanceData;
        }).catch(function (error) {
            $(".se-pre-con").fadeOut("slow");
            $scope.IncomeExpensesBalanceData = [];
            return [];
        });
    };


    //$scope.GetMasterHeadingData = function () {
    //    $scope.AuditorAssestExpencesData = [];
    //    $(".se-pre-con").fadeIn("slow");
    //    $http.get(SiteUrl + "/Auditor/GetAuditorAssestExpencesHeading?actionName=GetAuditorAssestAndExpences").success(function (data) {
    //        if (data.Result.Data && data.Result.Data.headingData) {
    //            $scope.AuditorAssestExpencesData = JSON.parse(data.Result.Data.headingData);
    //            console.log($scope.AuditorAssestExpencesData);
    //        }
    //        $(".se-pre-con").fadeOut("slow");
    //    }).error(function () {
    //        $(".se-pre-con").fadeOut("slow");
    //    });


    //};
    $scope.BackTo = function () {
        window.location.href = '/Auditor/AuditorliabilityAndIncome';
    };
    $scope.NextStep = function () {
        window.location.href = '/Auditor/AuditorBankReconciliotionDetail';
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






