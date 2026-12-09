var MasterMod = angular.module('auditorBankReconciliotionMod', ['angularUtils.directives.dirPagination']);
MasterMod.controller("auditorBankReconciliotionCtrl", function ($scope, $http, $q) {
    // SCOPE
    $scope._language = 'en-us';
    $scope.currentPage = 1;
    $scope.pageSize = 12;
    $scope.TabsList = [];
    $scope.ActiveTab = 1;
    $scope.MaxAllowedTab = 1;
    $scope.IsSaving = false;
    $scope.IssuedCheques = [];
    $scope.UnclearedCheques = [];
    $scope.BankInterest = [];
    $scope.DirectDeposits = [];
    $scope.BankCharges = [];
    $scope.DishonouredCheques = [];
    $scope.BankSummaryDetails = [];
    $scope.IssuedCheckTotalAmt = "0.00";
    $scope.UnclearedChequeTotalAmt = "0.00";
    $scope.BankInterestTotalAmt = "0.00";
    $scope.DirectDepositTotalAmt = "0.00";
    $scope.BankChargeTotalAmt = "0.00";
    $scope.DishonouredChequeTotalAmt = "0.00";
    $scope.KVSSName = "";
    $scope.FinYearName = "";
    $scope.KVSSId = 0;
    $scope.RedirectPage = "";
    $scope.MasterId = 0;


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
        //$scope.getTabsData();

        let urlParams = new URLSearchParams(window.location.search);
        $scope.MasterId = urlParams.get('HeaderId');
        if ($scope.MasterId != null && $scope.MasterId > 0) {
            $scope.GetAuditorKVSSData();
            $scope.GetAuditorBankReconciliationTabWiseData(); //$scope.ActiveTab
        } else {
            $scope.issuesChequeAddRow();
            $scope.unclearedChequeAddRow();
            $scope.bankInterestAddRow();
            $scope.directDepositeAddRow();
            $scope.bankChargesAddRow();
            $scope.dishonouredChequeAddRow();
        }
        $scope.RedirectPage = $("#hdnAlert").val();
        if ($scope.RedirectPage != null && $scope.RedirectPage != "") {
            ShowOkMessage("Warning", $scope.RedirectPage, function () {
                setTimeout(function () {
                    window.location.href = SiteUrl + 'Auditor/AuditorEquityLiabilities';
                }, 5000);
            });
        }
    };

    $scope.getTabsData = function () {
        $scope.TabsList = [
            { Id: 1, Name: "Issued Cheques", IsSaved: false },
            { Id: 2, Name: "Uncleared Cheques", IsSaved: false },
            { Id: 3, Name: "Bank Interest", IsSaved: false },
            { Id: 4, Name: "Direct Deposits", IsSaved: false },
            { Id: 5, Name: "Bank Charges", IsSaved: false },
            { Id: 6, Name: "Dishonoured Cheques", IsSaved: false },
            { Id: 7, Name: "Summary", IsSaved: false }

        ];
    };

    $scope.OpenTab = function (tabId) {
        //debugger;
        //if ($scope.IsSaving) return;

        //if (tabId > $scope.MaxAllowedTab) {
        //    ShowOkMessage("Warning", "Please save the previous tab first.", function () { return; });
        //    return;
        //}

        $scope.ActiveTab = tabId;
        //$scope.GetAuditorBankReconciliationTabWiseData($scope.ActiveTab);
    };
    $scope.PreviousTab = function () {
        if ($scope.IsSaving) return;

        if ($scope.ActiveTab > 1) {
            $scope.ActiveTab = $scope.ActiveTab - 1;
        }
    };

    $scope.NextStep = function (isFinal) {
        if ($scope.IsSaving) return;

        $scope.IsSaving = true;
        $(".se-pre-con").fadeIn("slow");

        $scope.SaveAllBankReconciliationData(isFinal).then(function (response) {
            console.log(response)
            $(".se-pre-con").fadeOut("slow");
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0 && res[0].Status == "1") {
                    ShowOkMessage("Success", res[0].Message, function () {
                        window.location.reload();
                        //window.location.href = '/auditor/AuditorBankReconciliotionDetail';
                    });
                } else {
                    ShowOkMessage("Success", res != null && res.length > 0 ? res[0].Message : "Data not saved.", function () {

                    });
                }
            }
            else { ShowOkMessage("Warning", response.data.message, function () { }); }

        }).catch(function (error) {
            ShowOkMessage("Error", "Unable to save data.", function () { });
        }).finally(function () {
            $scope.IsSaving = false;
            $(".se-pre-con").fadeOut("slow");
        });
    };

    $scope.SaveCurrentTab = function (tabId, isFinal) {
        switch (tabId) {
            case 1:
                let issuesCheckValidatedField = ["ChequeDate", "ChequeNo", "PartyName", "BankName", "Amount"];
                if (!$scope.isValidData($scope.IssuedCheques, issuesCheckValidatedField)) {
                    return $q.when({ status: 200, data: { status: 200, message: "No data available to save please enter valid data." } });
                }

                $scope.IssuedCheques = $scope.IssuedCheques.map(x => {
                    if (x.ChequeDate) { x.ChequeDate = $scope.FormatDateForPost(x.ChequeDate); } return x;
                });

                var requestData = {
                    JsonData: angular.toJson($scope.IssuedCheques || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId, //tabId
                    BankId: $scope.MasterId
                };

                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);

            case 2:
                let unclearedCheckValidatedField = ["DepositDate", "ChequeNo", "PartyName", "BankName", "Amount"];
                if (!$scope.isValidData($scope.UnclearedCheques, unclearedCheckValidatedField)) {
                    return $q.when({ status: 200, data: { status: 200, message: "No data available to save please enter valid data." } });
                }

                var requestData = {
                    JsonData: angular.toJson($scope.UnclearedCheques || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId, //tabId
                    BankId: $scope.MasterId
                };

                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);

            case 3:
                var requestData = {
                    JsonData: angular.toJson($scope.BankInterest || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId, //tabId
                    BankId: $scope.MasterId
                };
                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);

            case 4:
                var requestData = {
                    JsonData: angular.toJson($scope.DirectDeposits || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId,//tabId
                    BankId: $scope.MasterId
                };
                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);

            case 5:
                var requestData = {
                    JsonData: angular.toJson($scope.BankCharges || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId, //tabId
                    BankId: $scope.MasterId
                };
                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);

            case 6:
                var requestData = {
                    JsonData: angular.toJson($scope.DishonouredCheques || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId,//tabId
                    BankId: $scope.MasterId
                };
                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);
            case 7:
                var requestData = {
                    JsonData: angular.toJson($scope.BankSummaryDetails || []),
                    IsPermanent: isFinal,
                    KVSSId: $scope.KVSSId,
                    FinYearId: $scope.FinYearName,
                    TabNo: tabId, //tabId
                    BankId: $scope.MasterId
                };
                return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);

            default:
                return $q.reject("Invalid tab");
        }
    };

    $scope.SaveAllBankReconciliationData = function (isFinal) {

        // Issued Cheques is mandatory
        let issuesCheckValidatedField = ["ChequeDate", "ChequeNo", "PartyName", "BankName", "Amount"];

        if (!$scope.isValidData($scope.IssuedCheques, issuesCheckValidatedField)) {
            return $q.reject("Issued Cheques data is mandatory.");
        }

        // Convert dates before posting
        let issuedCheques = angular.copy($scope.IssuedCheques || []);
        let unclearedCheques = angular.copy($scope.UnclearedCheques || []);
        let bankInterest = angular.copy($scope.BankInterest || []);
        let directDeposits = angular.copy($scope.DirectDeposits || []);
        let bankCharges = angular.copy($scope.BankCharges || []);
        let dishonouredCheques = angular.copy($scope.DishonouredCheques || []);

        issuedCheques.forEach(function (x) {
            if (x.ChequeDate)
                x.ChequeDate = $scope.FormatDateForPost(x.ChequeDate);
        });

        unclearedCheques.forEach(function (x) {
            if (x.DepositDate)
                x.DepositDate = $scope.FormatDateForPost(x.DepositDate);
        });

        bankInterest.forEach(function (x) {
            if (x.BankDate)
                x.BankDate = $scope.FormatDateForPost(x.BankDate);
        });

        directDeposits.forEach(function (x) {
            if (x.DirectDepositDate)
                x.DirectDepositDate = $scope.FormatDateForPost(x.DirectDepositDate);
        });

        bankCharges.forEach(function (x) {
            if (x.BankChargeDate)
                x.BankChargeDate = $scope.FormatDateForPost(x.BankChargeDate);
        });

        dishonouredCheques.forEach(function (x) {
            if (x.ReturnDate)
                x.ReturnDate = $scope.FormatDateForPost(x.ReturnDate);
        });

        // All sections in one JSON object
        let allData = {
            IssuedCheques: issuedCheques,
            UnclearedCheques: unclearedCheques,
            BankInterest: bankInterest,
            DirectDeposits: directDeposits,
            BankCharges: bankCharges,
            DishonouredCheques: dishonouredCheques,
            BankReconciliationSummary: $scope.BankSummaryDetails ?? []
        };

        let requestData = {
            JsonData: angular.toJson(allData),
            IsPermanent: isFinal,
            KVSSId: $scope.KVSSId,
            FinYearId: $scope.FinYearName,
            BankId: $scope.MasterId
        };

        return $http.post(SiteUrl + "/Auditor/SaveAuditorBankReconciliation", requestData);
    };


    //Tab -1 
    $scope.issuesChequeAddRow = function () {
        //if ($scope.IssuedCheques.length > 0) {
        //    var lastRow = $scope.IssuedCheques[$scope.IssuedCheques.length - 1];
        //    if (!lastRow.ChequeDate || !String(lastRow.ChequeNo || '').trim() || !String(lastRow.PartyName || '').trim() || !String(lastRow.BankName || '').trim() || lastRow.Amount === null || lastRow.Amount === undefined || String(lastRow.Amount).trim() === '') {
        //        alert("Please fill all fields in the current row before adding a new row.");
        //        return;
        //    }
        //}

        $scope.IssuedCheques.push({
            IssuedChequeId: 0,
            ChequeDate: null,
            ChequeNo: '',
            PartyName: '',
            BankName: '',
            Amount: null
        });
    };

    $scope.issuesChequeRemoveRow = function (index) {
        if ($scope.IssuedCheques.length > 1) {
            $scope.IssuedCheques.splice(index, 1);
            $scope.IssuedCheckCalculate();
        }
    };
    $scope.IssuedCheckCalculate = function () {
        let total = 0;
        $scope.IssuedCheques.forEach(function (item) { total += parseFloat(item.Amount) || 0; });
        $scope.IssuedCheckTotalAmt = parseFloat(total.toFixed(2));
    };


    //Tab -2
    $scope.unclearedChequeAddRow = function () {
        $scope.UnclearedCheques.push({
            UnclearedChequeId: 0,
            DepositDate: null,
            ChequeNo: '',
            PartyName: '',
            BankName: '',
            Amount: null
        });
    };
    $scope.UnclearedChequeRemoveRow = function (index) {
        if ($scope.UnclearedCheques.length > 1) {
            $scope.UnclearedCheques.splice(index, 1);
            $scope.UnclearedChequeCalculate();
        }
    };
    $scope.UnclearedChequeCalculate = function () {
        let total = 0;
        $scope.UnclearedCheques.forEach(function (item) { total += parseFloat(item.Amount) || 0; });
        $scope.UnclearedChequeTotalAmt = parseFloat(total.toFixed(2));
    };

    //Tab -3
    $scope.bankInterestAddRow = function () {
        $scope.BankInterest.push({
            BankDate: null,
            Remarks: '',
            Amount: null
        });
    };
    $scope.bankInterestRemoveRow = function (index) {
        if ($scope.BankInterest.length > 1) {
            $scope.BankInterest.splice(index, 1);
            $scope.BankInterestCalculate();
        }
    };
    $scope.BankInterestCalculate = function () {
        let total = 0;
        $scope.BankInterest.forEach(function (item) { total += parseFloat(item.Amount) || 0; });
        $scope.BankInterestTotalAmt = parseFloat(total.toFixed(2));
    };

    //Tab -4
    $scope.directDepositeAddRow = function () {
        $scope.DirectDeposits.push({
            DirectDepositDate: null,
            PaymentMode: '',
            DepositorName: '',
            Amount: null
        });
    };
    $scope.directDepositeRemoveRow = function (index) {
        if ($scope.DirectDeposits.length > 1) {
            $scope.DirectDeposits.splice(index, 1);
            $scope.DirectDepositCalculate();
        }
    };
    $scope.DirectDepositCalculate = function () {
        let total = 0;
        $scope.DirectDeposits.forEach(function (item) { total += parseFloat(item.Amount) || 0; });
        $scope.DirectDepositTotalAmt = parseFloat(total.toFixed(2));
    };

    //Tab -5  Bank Charges
    $scope.bankChargesAddRow = function () {
        $scope.BankCharges.push({
            BankChargeDate: null,
            NatureCharge: '',
            Amount: null
        });
    };
    $scope.bankChargesRemoveRow = function (index) {
        if ($scope.BankCharges.length > 1) {
            $scope.BankCharges.splice(index, 1);
            $scope.BankChargeCalculate();
        }
    };
    $scope.BankChargeCalculate = function () {
        let total = 0;
        $scope.BankCharges.forEach(function (item) { total += parseFloat(item.Amount) || 0; });
        $scope.BankChargeTotalAmt = parseFloat(total.toFixed(2));
    };

    //Tab -6   Dishonoured Cheques
    $scope.dishonouredChequeAddRow = function () {
        $scope.DishonouredCheques.push({
            ReturnDate: null,
            ChequeNo: '',
            PartyName: '',
            ReturnReason: '',
            Amount: null
        });
    };
    $scope.dishonouredChequeRemoveRow = function (index) {
        if ($scope.DishonouredCheques.length > 1) {
            $scope.DishonouredCheques.splice(index, 1);
            $scope.DishonouredChequeCalculate();
        }
    };
    $scope.DishonouredChequeCalculate = function () {
        let total = 0;
        $scope.DishonouredCheques.forEach(function (item) { total += parseFloat(item.Amount) || 0; });
        $scope.DishonouredChequeTotalAmt = parseFloat(total.toFixed(2));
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


    $scope.GetAuditorBankSummaryData = function () {
        $scope.AuditorliabilityData = [];
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Auditor/GetAuditorBankSummaryDetails?headerId=" + $scope.MasterId).success(function (data) {
            if (data.Result.Data && data.Result.Data.bankAccountData) {
                $scope.BankSummaryDetails = JSON.parse(data.Result.Data.bankAccountData);
                if (data.Result.Data.societyDetail) {
                    $scope.KVSSName = data.Result.Data.societyDetail.AuditKVSSName;
                    $scope.FinYearName = data.Result.Data.societyDetail.FinancialYearName;
                    $scope.KVSSId = data.Result.Data.societyDetail.KVSSId;
                }
                console.table($scope.BankSummaryDetails);
            }
            $(".se-pre-con").fadeOut("slow");
        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
        });

    };

    $scope.GetAuditorKVSSData = function () {
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Auditor/GetAuditorSocietyDetails").success(function (data) {
            if (data.Result.Data && data.Result.Data.societyDetail) {
                if (data.Result.Data.societyDetail) {
                    $scope.KVSSName = data.Result.Data.societyDetail.AuditKVSSName;
                    $scope.FinYearName = data.Result.Data.societyDetail.FinancialYearName;
                    $scope.KVSSId = data.Result.Data.societyDetail.KVSSId;
                }
            }
            $(".se-pre-con").fadeOut("slow");
        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
        });

    };

    $scope.GetAuditorBankReconciliationTabWiseData = function () {
        $scope.IssuedCheques = [];
        $scope.UnclearedCheques = [];
        $scope.BankInterest = [];
        $scope.DirectDeposits = [];
        $scope.BankCharges = [];
        $scope.DishonouredCheques = [];
        $scope.BankSummaryDetails = [];
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Auditor/GetAuditorBankReconciliationTabWise?headerId=" + $scope.MasterId).success(function (data) {
            $(".se-pre-con").fadeOut("slow");
            if (data.Result.Data && data.Result.Data.TabWiseData) {
                let responseData = data.Result.Data.TabWiseData;
                $scope.IssuedCheques = responseData.IssuedCheques ? JSON.parse(responseData.IssuedCheques) : [];
                $scope.UnclearedCheques = responseData.UnclearedCheques ? JSON.parse(responseData.UnclearedCheques) : [];
                $scope.BankInterest = responseData.BankInterest ? JSON.parse(responseData.BankInterest) : [];
                $scope.DirectDeposits = responseData.DirectDeposits ? JSON.parse(responseData.DirectDeposits) : [];
                $scope.BankCharges = responseData.BankCharges ? JSON.parse(responseData.BankCharges) : [];
                $scope.DishonouredCheques = responseData.DishonouredCheques ? JSON.parse(responseData.DishonouredCheques) : [];

                if ($scope.IssuedCheques != null && $scope.IssuedCheques.length > 0) {
                    $scope.IssuedCheques = $scope.IssuedCheques.map(x => {
                        if (x.ChequeDate) { x.ChequeDate = $scope.ChequeDateConvert(x.ChequeDate); }
                        return x;
                    });
                    $scope.IssuedCheckCalculate();
                } else { $scope.issuesChequeAddRow(); }

                if ($scope.UnclearedCheques != null && $scope.UnclearedCheques.length > 0) {
                    $scope.UnclearedCheques = $scope.UnclearedCheques.map(x => {
                        if (x.DepositDate) { x.DepositDate = $scope.ChequeDateConvert(x.DepositDate); } return x;
                    });
                    $scope.UnclearedChequeCalculate();
                } else { $scope.unclearedChequeAddRow(); }

                if ($scope.BankInterest != null && $scope.BankInterest.length > 0) {
                    $scope.BankInterest = $scope.BankInterest.map(x => {
                        if (x.BankDate) { x.BankDate = $scope.ChequeDateConvert(x.BankDate); } return x;
                    });
                    $scope.BankInterestCalculate();
                }
                else { $scope.bankInterestAddRow(); }

                if ($scope.DirectDeposits != null && $scope.DirectDeposits.length > 0) {
                    $scope.DirectDeposits = $scope.DirectDeposits.map(x => {
                        if (x.DirectDepositDate) { x.DirectDepositDate = $scope.ChequeDateConvert(x.DirectDepositDate); } return x;
                    });
                    $scope.DirectDepositCalculate();
                } else { $scope.directDepositeAddRow(); }

                if ($scope.BankCharges != null && $scope.BankCharges.length > 0) {
                    $scope.BankCharges = $scope.BankCharges.map(x => {
                        if (x.BankChargeDate) { x.BankChargeDate = $scope.ChequeDateConvert(x.BankChargeDate); } return x;
                    });
                    $scope.BankChargeCalculate();
                } else { $scope.bankChargesAddRow(); }

                if ($scope.DishonouredCheques != null && $scope.DishonouredCheques.length > 0) {
                    $scope.DishonouredCheques = $scope.DishonouredCheques.map(x => {
                        if (x.ReturnDate) { x.ReturnDate = $scope.ChequeDateConvert(x.ReturnDate); } return x;
                    });
                    $scope.DishonouredChequeCalculate();
                } else { $scope.dishonouredChequeAddRow(); }
                let hasData = ($scope.IssuedCheques || []).length > 0 &&
                    ($scope.UnclearedCheques || []).length > 0 &&
                    ($scope.BankInterest || []).length > 0 &&
                    ($scope.DirectDeposits || []).length > 0 &&
                    ($scope.BankCharges || []).length > 0 &&
                    ($scope.DishonouredCheques || []).length > 0;

                if (hasData) {
                    $scope.GetAuditorBankSummaryData();
                } else {
                    $scope.BankSummaryDetails = [];
                }

            }
            else {
                $(".se-pre-con").fadeOut("slow");
                $scope.IssuedCheques = [];
                $scope.UnclearedCheques = [];
                $scope.BankInterest = [];
                $scope.DirectDeposits = [];
                $scope.BankCharges = [];
                $scope.DishonouredCheques = [];
            }
        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
        });
    };

    $scope.ChequeDateConvert = function (dateValue) {
        if (!dateValue) return null;

        var parts = dateValue.split(' ')[0].split('/');
        var month = parseInt(parts[0], 10);
        var day = parseInt(parts[1], 10);
        var year = parseInt(parts[2], 10);

        return new Date(year, month - 1, day);
    };

    $scope.FormatDateForPost = function (dateValue) {
        if (!dateValue) return null;

        var d = new Date(dateValue);
        return d.getFullYear() + "-" + String(d.getMonth() + 1).padStart(2, "0") + "-" + String(d.getDate()).padStart(2, "0");
    };

    $scope.BackTo = function () {
        window.location.href = '/Auditor/AuditorBankReconciliotiondetail';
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
MasterMod.directive('chequeNumber', function () {
    return {
        require: 'ngModel', link: function (scope, element, attrs, ngModel) {
            element.on('input', function () {
                var value = element.val();
                var cleanValue = value.replace(/[^0-9]/g, '').substring(0, 6);

                if (value !== cleanValue) {
                    element.val(cleanValue);
                    ngModel.$setViewValue(cleanValue);
                    ngModel.$render();
                }
            });

            ngModel.$validators.chequeNumber = function (modelValue, viewValue) {
                if (ngModel.$isEmpty(viewValue))
                    return true;

                return /^[0-9]{6}$/.test(viewValue);
            };

            scope.$on('$destroy', function () {
                element.off('input');
            });
        }
    };
});
MasterMod.directive('partyName', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, ngModel) {

            element.on('input', function () {
                var value = element.val();
                var cleanValue = value.replace(/[^a-zA-Z\s]/g, '');
                if (cleanValue.length > 0) {
                    cleanValue = cleanValue.charAt(0).toUpperCase() + cleanValue.slice(1);
                }

                if (value !== cleanValue) {
                    element.val(cleanValue);
                    ngModel.$setViewValue(cleanValue);
                    ngModel.$render();
                }
            });

            ngModel.$validators.partyName = function (modelValue, viewValue) {
                if (ngModel.$isEmpty(viewValue))
                    return true;

                return /^[a-zA-Z\s]+$/.test(viewValue);
            };
            scope.$on('$destroy', function () {
                element.off('input');
            });
        }
    };
});




