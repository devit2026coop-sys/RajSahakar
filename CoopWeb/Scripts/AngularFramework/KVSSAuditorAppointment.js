(function () {
    "use strict";

    angular.module("KVSSAuditorAppointmentMod", [])
        .controller("KVSSAuditorAppointmentCtrl", [
            "$scope", "$http", "$element", function ($scope, $http, $element) {
                $scope.SelectedTabId = 14;
                $scope.IsNextAuditByEmpanelled = true;
                $scope.AuditorAssign = $scope.AuditorAssign || {};

                var assignment = $scope.AuditorAssign;
                if (assignment.IsEmpanelledCA != null) {
                    assignment.IsEmpanelledCA = String(assignment.IsEmpanelledCA);
                }
                var requestId = 0;
                $scope.DistrictList = [];
                $scope.AuditorList = [];
                assignment.FinancialYear = assignment.FinancialYear ||
                    $element.attr("data-financial-year") || undefined;

                function rows(data, key) {
                    for (var i = 0; i < 6; i++) {
                        if (angular.isArray(data)) {
                            return data;
                        }
                        if (typeof data === "string") {
                            data = angular.fromJson(data);
                        } else if (data) {
                            data = data[key] || data.DataList || data.Data || data.data ||
                                data.Table || data.Table1 || data.d;
                        } else {
                            break;
                        }
                    }
                    throw new Error("Invalid list response");
                }

                $scope.GetDistrictList = function () {
                    if ($scope.districtsLoading || $scope.DistrictList.length) {
                        return;
                    }
                    $scope.districtMessage = "";
                    $scope.districtsLoading = true;
                    $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=DISTRICT&MasterCode=-1")
                        .then(function (response) {
                            $scope.DistrictList = rows(response.data, "DistrictList");
                            if (!$scope.DistrictList.length) {
                                $scope.districtMessage = "No districts returned.";
                            }
                        }).then(null, function () {
                            $scope.districtMessage = "Unable to load districts.";
                        }).finally(function () {
                            $scope.districtsLoading = false;
                        });
                };

                assignment.DistrictId = String(assignment.DistrictId || "0");
                assignment.AuditorId = String(assignment.AuditorId || "0");

                function clearAuditors() {
                    requestId++;
                    $scope.auditorMessage = "";
                    $scope.auditorsLoading = false;
                    $scope.AuditorList = [];
                    assignment.AuditorId = "0";
                }

                $scope.SetAuditType = function () {
                    clearAuditors();
                    assignment.IsFirm = undefined;
                    assignment.DistrictId = "0";
                    $scope.CurrentYearAuditorAppointedByDepart = assignment.IsEmpanelledCA === "false";
                    $scope.divBtn = true;
                    if (assignment.IsEmpanelledCA === "true") {
                        $scope.GetDistrictList();
                    }

                    $http.post(SiteUrl + "/Society/ValidateSocietybyId/", {
                        SocietyId: assignment.SocietyIdENC
                    }).then(function (response) {
                        $scope.divLastFinancialYear = parseInt(response.data, 10) !== 1;
                        $scope.SetValidation = $scope.divLastFinancialYear ? 1 : 0;
                    }, function () {
                        alert("Unable to validate the society.");
                    });
                };

                $scope.GetAuditorData = function () {
                    clearAuditors();
                    if (assignment.IsEmpanelledCA !== "true" || assignment.IsFirm == null) {
                        return;
                    }

                    var current = requestId;
                    $scope.auditorsLoading = true;
                    $http.post(SiteUrl + "/Society/GetAuditData/", {
                        IsAuditFirm: String(assignment.IsFirm) === "1",
                        DistrictId: assignment.DistrictId,
                        FinancialYear: assignment.FinancialYear
                    }).then(function (response) {
                        if (current === requestId) {
                            $scope.AuditorList = rows(response.data, "AuditorList");
                            if (!$scope.AuditorList.length) {
                                $scope.auditorMessage = "No auditors found for this selection.";
                            }
                        }
                    }).then(null, function () {
                        if (current === requestId) {
                            $scope.auditorMessage = "Unable to load auditors.";
                        }
                    }).finally(function () {
                        if (current === requestId) {
                            $scope.auditorsLoading = false;
                        }
                    });
                };

                if (assignment.IsEmpanelledCA === "true") {
                    $scope.GetDistrictList();
                    $scope.GetAuditorData();
                }
                $scope.IsSaving = false;
                $scope.IsSaved = false;

                $scope.SaveAuditorAppointment = function () {

                    if ($scope.IsSaving || $scope.IsSaved) {
                        return;
                    }

                    var model = $scope.AuditorAssign;

                    if (model.IsEmpanelledCA == null ||
                        model.IsEmpanelledCA === "") {
                        alert("Please select Audit By.");
                        return;
                    }

                    var isEmpanelled = String(model.IsEmpanelledCA) === "true";

                    if (isEmpanelled) {

                        if (model.IsFirm == null || model.IsFirm === "") {
                            alert("Please select Audit Type.");
                            return;
                        }

                        if (!model.AuditorId || model.AuditorId == "0") {
                            alert("Please select Auditor.");
                            return;
                        }
                    }

                    if (!confirm("Are you sure you want to save?")) {
                        return;
                    }

                    var saveData = {

                        IsEmpanelledCA: isEmpanelled,

                        IsFirm: isEmpanelled
                            ? Number(model.IsFirm)
                            : null,

                        DistrictId: isEmpanelled && model.DistrictId > 0
                            ? model.DistrictId
                            : null,

                        AuditorId: isEmpanelled
                            ? model.AuditorId
                            : null,

                        pageKVSSId: $element.attr("data-kvss-id"),

                        pageYear: $element.attr("data-financial-year"),

                        __RequestVerificationToken:
                            $("#appointmentSave input[name='__RequestVerificationToken']").val()
                    };

                    $scope.IsSaving = true;

                    $(".blockUI").fadeIn("slow");

                    $http({
                        method: "POST",
                        url: $element.attr("data-save-url"),
                        data: $.param(saveData),
                        headers: {
                            "Content-Type":
                                "application/x-www-form-urlencoded; charset=UTF-8"
                        }

                    }).then(function (response) {

                        var data = response.data;

                        if (data && data.Status == 1) {

                            $scope.IsSaved = true;

                            alert(data.Message);

                        } else {

                            alert(data.Message || "Unable to save request.");
                        }

                    }, function () {

                        alert("Error while saving auditor appointment.");

                    }).finally(function () {

                        $scope.IsSaving = false;

                        $(".blockUI").fadeOut("slow");

                    });
                };
                $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
                    CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
                };
            }
        ]);
}());
