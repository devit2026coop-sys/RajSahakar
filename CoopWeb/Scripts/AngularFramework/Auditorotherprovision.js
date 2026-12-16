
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
    //$scope.SelectedTabId = 12;
    // Initialize form
    $scope.Initialize = function (kvssId, financialYear) {

        $scope.ProvisionData.KVSSId = parseInt(kvssId) || 0;
        $scope.ProvisionData.FinancialYear =
            (financialYear || '').trim();

        if (!$scope.ProvisionData.KVSSId ||
            !$scope.ProvisionData.FinancialYear) {

            alert('KVSS Society or Financial Year is missing.');
            return;
        }

        $scope.GetOtherProvision();
    };


    // GET OTHER PROVISION
    $scope.GetOtherProvision = function () {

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


    // PREPARE SAVE DATA
    $scope.GetSaveData = function (isDraft) {

        var data = $scope.ProvisionData;

        var auditFees =
            parseFloat(data.ProvisionForAuditFees) || 0;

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
    $scope.SaveOtherProvision = function (isDraft) {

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


    // SAVE AS DRAFT
    $scope.SaveDraft = function () {
        $scope.SaveOtherProvision(true);
    };


    // SAVE AND NEXT
    $scope.NextStep = function () {
        $scope.SaveOtherProvision(false);
        window.location.href = '/Auditor/AuditorAppropriation';
    };


    // BACK
    $scope.BackTo = function () {
        window.location.href =
            SiteUrl + 'Auditor/AuditorDetailedAssetClassification';
    };

    $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
        CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
    };
});
