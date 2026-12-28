
var app = angular.module('auditorotherprovisionMod', []);

app.controller('auditorotherprovisionCtrl', function ($scope, $http) {

    // Initial form data
    $scope.ProvisionData = {
        OtherProvisionId: 0,
        KVSSId: 0,
        FinancialYear: '',
        HeaderId: 0,

        Provision: 0,
        ProvisionForAuditFees: 0,
        ProvisionForTaxes: 0,
        ProvisionForGratuity: 0,
        PLLeaveEncashmentProvision: 0,
        ProvisionForBadDebts: 0,
        ProvisionForOverdueInterest: 0,

        IsDraft: false
    };
    $scope.ProvisionList = [];

    $scope.KVSSName = "";
    $scope.FinYearName = "";
    $scope.KVSSId = 0;
    $scope.RedirectPage = "";
    $scope.SelectedTabId = 0;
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
        $scope.SelectedTabId = $(".SelectedTabId").val();
        $scope.RedirectPage = $("#hdnAlert").val();
        if ($scope.RedirectPage != null && $scope.RedirectPage != "") {
            ShowOkMessage("Warning", $scope.RedirectPage, function () {
                setTimeout(function () {
                    window.location.href = SiteUrl + 'Auditor/AuditorEquityLiabilities';
                }, 5000);
            });
        }

        //$scope.GetMasterHeadingData();
        $scope.GetOtherProvision();
    };

    // Initialize form
    //$scope.Initialize = function (kvssId, financialYear) {
    //    $scope.ProvisionData.KVSSId = parseInt(kvssId) || 0;
    //    $scope.ProvisionData.FinancialYear = (financialYear || '').trim();

    //    if (!$scope.ProvisionData.KVSSId || !$scope.ProvisionData.FinancialYear) {
    //        alert('KVSS Society or Financial Year is missing.');
    //        return;
    //    }
    //    $scope.SelectedTabId = $(".SelectedTabId").val();
    //    $scope.GetOtherProvision();
    //};


    // GET OTHER PROVISION
    $scope.GetOtherProvisionByMonojSir = function () {

        $('.se-pre-con').show();

        $http({
            method: 'POST',
            url: SiteUrl + 'Auditor/GetAuditOtherProvision',
            data: {
                kvssId: $scope.ProvisionData.KVSSId,
                financialYear: $scope.ProvisionData.FinancialYear
            }
        }).then(function (response) {

            $('.se-pre-con').hide();

            if (response.data && response.data.Status === 1) {

                var result = response.data.Data || [];

                // Find parent record
                var header = result.find(function (x) {
                    return x.ParentHeaderId == 0;
                });

                if (header) {

                    $scope.ProvisionData.HeaderId = header.HeaderId;
                    $scope.ProvisionData.OtherProvisionId =
                        header.OtherProvisionId || 0;

                    $scope.ProvisionData.Provision =
                        header.Provision || 0;

                    $scope.ProvisionData.ProvisionForAuditFees =
                        header.ProvisionForAuditFees || 0;

                    $scope.ProvisionData.ProvisionForTaxes =
                        header.ProvisionForTaxes || 0;

                    $scope.ProvisionData.ProvisionForGratuity =
                        header.ProvisionForGratuity || 0;

                    $scope.ProvisionData.PLLeaveEncashmentProvision =
                        header.PLLeaveEncashmentProvision || 0;

                    $scope.ProvisionData.ProvisionForBadDebts =
                        header.ProvisionForBadDebts || 0;

                    $scope.ProvisionData.ProvisionForOverdueInterest =
                        header.ProvisionForOverdueInterest || 0;

                    $scope.ProvisionData.IsDraft =
                        header.IsDraft || false;
                }

                // Map child header codes to database amount fields
                var amountFieldMap = {
                    'PROV_AUDIT_FEES': 'ProvisionForAuditFees',
                    'PROV_TAXES': 'ProvisionForTaxes',
                    'PROV_GRATUITY': 'ProvisionForGratuity',
                    'PROV_LEAVE': 'PLLeaveEncashmentProvision',
                    'PROV_BAD_DEBTS': 'ProvisionForBadDebts',
                    'PROV_OVERDUE_INTEREST': 'ProvisionForOverdueInterest'
                };

                // Display all six child provisions
                $scope.ProvisionList = result
                    .filter(function (x) {
                        return x.ParentHeaderId != 0;
                    })
                    .map(function (x) {

                        return {
                            HeaderId: x.HeaderId,
                            ParentHeaderId: x.ParentHeaderId,
                            HeaderCode: x.HeaderCode,
                            HeaderNameHindi: x.HeaderNameHindi,
                            HeaderNameEnglish: x.HeaderNameEnglish,
                            AmountField: amountFieldMap[x.HeaderCode]
                        };
                    })
                    .filter(function (x) {
                        return !!x.AmountField;
                    });

            } else {

                $scope.ProvisionList = [];

                alert(response.data.Message ||
                    'Unable to fetch Other Provision records.');
            }

        }, function (error) {

            $('.se-pre-con').hide();

            console.log(error);

            alert('Error while loading Other Provision records.');
        });
    };
    $scope.GetOtherProvision = function () {
        $('.se-pre-con').show();
        $http.post(SiteUrl + "Auditor/GetAuditOtherProvision?HeaderId=" + 23).then(function (res) {
            $('.se-pre-con').hide();
            if (res.data.Result.Data && res.data.Result.Data.auditorData) {
                $scope.ProvisionList = JSON.parse(res.data.Result.Data.auditorData);
                if (res.data.Result.Data.societyDetail) {
                    $scope.KVSSName = res.data.Result.Data.societyDetail.AuditKVSSName;
                    $scope.FinYearName = res.data.Result.Data.societyDetail.FinancialYearName;
                    $scope.KVSSId = res.data.Result.Data.societyDetail.KVSSId;
                }
            }
            else {
                $scope.ProvisionList = [];
                alert(response.data.Message || 'Unable to fetch Other Provision records.');
            }
        }, function (error) {
            $('.se-pre-con').hide();
            console.log(error);
            alert('Error while loading Other Provision records.');
        });
    };
    $scope.GetSaveDataNOTUSE = function (isDraft) {
        var data = $scope.ProvisionData;
        var auditFees = parseFloat(data.ProvisionForAuditFees) || 0;

        var taxes =
            parseFloat(data.ProvisionForTaxes) || 0;

        var gratuity =
            parseFloat(data.ProvisionForGratuity) || 0;

        var leave =
            parseFloat(data.PLLeaveEncashmentProvision) || 0;

        var badDebts =
            parseFloat(data.ProvisionForBadDebts) || 0;

        var overdueInterest =
            parseFloat(data.ProvisionForOverdueInterest) || 0;

        var total = auditFees + taxes + gratuity +
            leave + badDebts + overdueInterest;

        return {
            OtherProvisionId: data.OtherProvisionId || 0,
            KVSSId: data.KVSSId,
            FinancialYear: data.FinancialYear,
            HeaderId: data.HeaderId,

            Provision: total,
            ProvisionForAuditFees: auditFees,
            ProvisionForTaxes: taxes,
            ProvisionForGratuity: gratuity,
            PLLeaveEncashmentProvision: leave,
            ProvisionForBadDebts: badDebts,
            ProvisionForOverdueInterest: overdueInterest,

            IsDraft: isDraft
        };
    };

    // SAVE OTHER PROVISION
    $scope.SaveOtherProvisionByManojSir = function (isDraft) {
        if (!$scope.ProvisionData.KVSSId ||
            !$scope.ProvisionData.FinancialYear ||
            !$scope.ProvisionData.HeaderId) {

            alert('Required audit information is missing.');
            return;
        }

        var saveData = $scope.GetSaveData(isDraft);

        $('.se-pre-con').show();

        $http({
            method: 'POST',
            url: SiteUrl + 'Auditor/SaveAuditOtherProvision',
            data: saveData
        }).then(function (response) {

            $('.se-pre-con').hide();

            if (response.data && response.data.Status === 1) {

                $scope.ProvisionData.OtherProvisionId =
                    response.data.OtherProvisionId ||
                    $scope.ProvisionData.OtherProvisionId;

                $scope.ProvisionData.Provision =
                    saveData.Provision;

                $scope.ProvisionData.IsDraft = isDraft;

                alert(response.data.Message ||
                    'Other Provision saved successfully.');

            } else {

                alert(response.data.Message ||
                    'Unable to save Other Provision.');
            }

        }, function (error) {

            $('.se-pre-con').hide();

            console.log(error);

            alert('Error while saving Other Provision.');
        });
    };

    $scope.SaveOtherProvision = function (IsPermanent) {
        $scope.saveData = [];
        //$scope.saveData = ($scope.ProvisionList || []).map(function (item) {
        //    return {
        //        HeaderId: item.ChildHeaderId ?? 0,
        //        ChildHeaderId: item.HeaderId ?? 0,
        //        ProvisionAmt: item.ProvisionAmt ?? 0,
        //        TabId: $scope.SelectedTabId ?? 0
        //    };
        //});

        $scope.saveData = $scope.ProvisionList.map(item);
        var requestData = {
            JsonData: angular.toJson($scope.saveData || []),
            IsPermanent: IsPermanent,
            KVSSId: $scope.KVSSId,
            FinYearId: $scope.FinYearName,
            TabNo: $scope.SelectedTabId
        };
        $http.post('/Auditor/SaveAuditOtherProvision', requestData).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            if (response.status == 200 && response.statusText == "OK") {
                let res = JSON.parse(response.data.Result.Data.resData);
                if (res != null && res.length > 0) {
                    if (res[0].Status == "1") {
                        ShowOkMessage("Success", res[0].Message, function () {
                            //$scope.NextStep();
                        });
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



    $scope.SaveOtherProvision1111 = function (IsPermanent) {

        $scope.saveData = [];

        console.log('ProvisionList:', $scope.ProvisionList);

        $scope.saveData = ($scope.ProvisionList || []).filter(function (item) {
            return Number(item.ParentHeaderId) !== 0;
        })
            .map(function (item) {

                return {
                    HeaderId: Number(item.ParentHeaderId),
                    ChildHeaderId: Number(item.HeaderId),
                    KVSSId: Number($scope.ProvisionData.KVSSId),
                    FinYear: $scope.ProvisionData.FinancialYear,
                    ProvisionAmt: Number(item.ProvisionAmt) || 0,
                    TabNo: Number($scope.SelectedTabId) || 1,
                    IsActive: true
                };
            });

        console.log('Save Data:', $scope.saveData);

        var requestData = {
            JsonData: angular.toJson($scope.saveData),
            IsPermanent: IsPermanent,
            KVSSId: $scope.ProvisionData.KVSSId,
            FinYearId: $scope.ProvisionData.FinancialYear
        };

        $http.post(
            '/Auditor/SaveAuditOtherProvision',
            requestData
        ).then(function (response) {

            $(".se-pre-con").fadeOut("slow");

            if (response.status == 200 && response.statusText == "OK") {

                let res = JSON.parse(response.data.Result.Data.resData);

                if (res != null && res.length > 0) {

                    if (res[0].Status == "1") {

                        ShowOkMessage("Success", res[0].Message, function () {
                            $scope.NextStep();
                        });

                    } else {

                        ShowOkMessage("Warning", "Record not saved", function () {
                            location.reload();
                        });
                    }
                }
            }
            else {

                ShowOkMessage("Error", "Something went wrong. Please try again.", function () { });
            }

        }, function () {

            $(".se-pre-con").fadeOut("slow");

            alert(_language == 'en-us'
                ? 'Some Error is Occured \n'
                : 'कुछ त्रुटि हुई है \n');

            location.reload();
        });
    };



    // SAVE AS DRAFT
    $scope.SaveDraft = function () {
        $scope.SaveOtherProvision(true);
    };


    // SAVE AND NEXT
    $scope.NextStep = function (isDrfat) {
        $scope.SaveOtherProvision(isDrfat);
        //window.location.href = '/Auditor/AuditorAppropriation';
    };


    // BACK
    $scope.BackTo = function () {
        window.location.href =
            SiteUrl + 'Auditor/AuditorDetailedAssetClassification';
    };

    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };

    $scope.OnPageLoad();
});
app.directive('decimalOnly', function () {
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