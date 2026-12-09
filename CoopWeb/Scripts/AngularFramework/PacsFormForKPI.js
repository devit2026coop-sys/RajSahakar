var KPIForPacsMod = angular.module("KPIForPacsMod", ['angularUtils.directives.dirPagination']);
KPIForPacsMod.controller("KPIForPacsCtrl", function ($rootScope, $scope, $http) {
    $scope.IsUpdate = false;
    $scope.FY = "";
    $scope.pacsDataList = [];
    $scope.pacsDetail = {
        DistrictId: "0",
        CCBId: "0",
        CCBName: "",
        CCBBranchName: "",
        PacsName: "",
        PacsManagerName: "",
        PacsRegistrationNo: "",
        GCCLoginId: $("#hdnGCCLoginId").val() ?? 0,
        LoginMappingId: $("#hdnLoginMappingId").val() ?? 0,
        SocietyID: "",
        RegistrationNo: ""
    }
    $scope.SocietyList = [];
    $scope.SocietyDataList = [];
    $scope.TableData = [];
    $scope._language = 'en-us';
    $scope.NoGodownList = [1, 2, 3, 4, 5, 6, 7, 8, 9];
    $scope.SaveData = [];
    $scope.OnPageLoad = function () {
        $scope._language = _language;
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
        };

        
        $scope.BranchId = parseInt($('#hdnGCCLoginId').val()) || 0;
        $scope.RoleId = parseInt($('#hdnRoleId').val()) || 0;
        $scope.IsBranchManager = ($scope.RoleId === 10226);
        $scope.IsPacsManager = ($scope.RoleId === 10227);

        //When Branch Manager Login
        if ($scope.IsBranchManager) {
            $scope.IsFormDisabled = true;
            $scope.IsPACSSelected = false;
            $scope.GetDetailsByPacs();
            $scope.GetPacssKPIList();
        }
        else if ($scope.IsPacsManager) {  //When Pacs Manager Login
            $scope.IsFormDisabled = true;
        }
        $scope.IsSocietyDisabled = false;
        $scope.SetCurrentFY();
        $scope.SetPreviousMonth();

        if ($scope.IsPacsManager) {
            if ($scope.pacsDetail.GCCLoginId > 0) {
                $scope.GetDetailsByPacs();
                $scope.IsFormDisabled = false;
            } else {
                toastr.warning("You cannot fill this form.");
            }
        }
        if ($scope.IsBranchManager) {
            $scope.GetPacssKPIList();
            $scope.IsFormDisabled = true;
        }
        $scope.DashboardData();
        $scope.RoleId = parseInt($('#hdnRoleId').val()) || 0;
        $scope.ProfitFinancialYearList = [];
        $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=FINANCIALYEAR&MasterCode=-1")
            .then(function (response) {
                var data = response.data || [];
                var today = new Date();
                var year = today.getFullYear();
                var month = today.getMonth() + 1;
                var currentFYStartYear = month >= 4 ? year : year - 1;
                var fromYear = currentFYStartYear - 3;
                $scope.ProfitFinancialYearList = data.filter(function (x) {
                    var fyStart = Number(x.FIN_YEAR_START);
                    var fyEnd = Number(x.FIN_YEAR_END);
                    return fyStart >= fromYear && fyStart < currentFYStartYear && fyEnd === fyStart + 1 && Number(x.IS_ACTIVE) === 1 && Number(x.IS_DELETED) === 0;
                });
                $scope.ProfitFinancialYearList.sort(function (a, b) {
                    return Number(b.FIN_YEAR_START) - Number(a.FIN_YEAR_START);
                });
            })
            .catch(function (error) {
                console.error(error);
                $scope.ProfitFinancialYearList = [];
            });

        $scope.AGMFinancialYearList = [];

        $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=FINANCIALYEAR&MasterCode=-1")
            .then(function (response) {
                var data = response.data || [];
                var today = new Date();
                var year = today.getFullYear();
                var month = today.getMonth() + 1;
                var currentFYStartYear = month >= 4 ? year : year - 1;
                // Current FY and Previous FY only
                var fromYear = currentFYStartYear - 1;
                $scope.AGMFinancialYearList = data.filter(function (x) {
                    var fyStart = Number(x.FIN_YEAR_START);
                    var fyEnd = Number(x.FIN_YEAR_END);
                    return fyStart >= fromYear && fyStart <= currentFYStartYear && fyEnd === fyStart + 1 && Number(x.IS_ACTIVE) === 1 && Number(x.IS_DELETED) === 0;
                });

                $scope.AGMFinancialYearList.sort(function (a, b) {
                    return Number(b.FIN_YEAR_START) - Number(a.FIN_YEAR_START);
                });
            })
            .catch(function (error) {
                console.error(error);
                $scope.AGMFinancialYearList = [];
            });

    }

    $scope.BranchPACSList = [];

    $scope.GetPacssKPIList = function () {
        $http.get(SiteUrl + "/KPI/GetPacsKPIList", {
            params: {
                branchId: $scope.BranchId
            }
        }).then(function (response) {
            $scope.BranchPACSList = response.data || [];
        }, function (error) {
            console.log("PACS List Error:", error);
            $scope.BranchPACSList = [];
        });
    };

    $scope.Calculate = function (indicator) {
        if (parseInt(indicator.KPIIndicatorsId, 10) === 87) {
            var selected = (indicator.Options || []).find(function (option) {
                return String(option.KPI_KEYId) === String(indicator.SelectedOption);
            });

            if (selected) {
                var inputType = String(selected.InputType || selected.OptionName || "").trim().toLowerCase();
                if (inputType === "yes") {
                    indicator.MarksObtained = "0.00";
                }
                else if (inputType === "no") {
                    indicator.MarksObtained = "2.50";
                }
            }
            return;
        }


        if (parseInt(indicator.KPIIndicatorsId, 10) === 60) {
            var selected = (indicator.Options || []).find(function (option) {
                return String(option.KPI_KEYId) === String(indicator.SelectedOption);
            });

            if (selected) {
                var inputType = String(selected.InputType || selected.OptionName || "").trim().toLowerCase();

                if (inputType === "yes") {
                    indicator.MarksObtained = "0.00";
                }
                else if (inputType === "no") {
                    indicator.MarksObtained = "2.00";
                }
            }
            return;
        }

        if (parseInt(indicator.KPIIndicatorsId, 10) === 67) {
            var selected = (indicator.Options || []).find(function (option) {
                return String(option.KPI_KEYId) === String(indicator.SelectedOption);
            });

            if (selected) {
                var inputType = String(selected.InputType || selected.OptionName || "").trim().toLowerCase();

                if (inputType === "a") {
                    indicator.MarksObtained = "2.00";
                }
                else if (inputType === "b") {
                    indicator.MarksObtained = "1.00";
                } else if (inputType === "c") {
                    indicator.MarksObtained = "0.50";
                } else if (inputType === "d") {
                    indicator.MarksObtained = "0.00";
                } else {
                    indicator.MarksObtained = "0.00";
                }
            }

            return;
        }

        if (parseInt(indicator.KPIIndicatorsId, 10) === 68) {
            return;
        }

        if (parseInt(indicator.KPIIndicatorsId, 10) === 69) {
            return;
        }

        if (indicator.KPIIndicatorsId == 83) {
            indicator.MarksObtained = $scope.isYesOption83(indicator) ? "2.00" : "0.00";
            indicator.MarksObtained2 = $scope.isYesOption83Option2(indicator) ? "2.00" : "0.00";
            indicator.MarksObtained3 = $scope.isYesOption83Option3(indicator) ? "2.00" : "0.00";
            indicator.TotalMarksObtained = (parseFloat(indicator.MarksObtained || 0) + parseFloat(indicator.MarksObtained2 || 0) + parseFloat(indicator.MarksObtained3 || 0)).toFixed(2);
            return;
        }

        var selected = null;

        angular.forEach(indicator.Options, function (item) {
            if (item.KPI_KEYId == indicator.SelectedOption) {
                selected = item;
            }
        });

        if (selected) {
            indicator.MarksObtained = selected.Marks;
        }
        else {
            indicator.MarksObtained = "0.00";
        }
    };

    $scope.isYesOption83 = function (indicator) {

        if (!indicator || !indicator.Options || indicator.Options.length === 0 || !indicator.SelectedOption) {
            return false;
        }

        var selected = indicator.Options.find(function (option) {
            return option.KPI_KEYId == indicator.SelectedOption;
        });

        return selected && selected.InputType == "Yes";
    };

    $scope.isYesOption83Option2 = function (indicator) {

        if (!indicator || !indicator.Options || indicator.Options.length === 0 || !indicator.selectOptionAnyOther1) {
            return false;
        }

        var selected = indicator.Options.find(function (option) {
            return option.KPI_KEYId == indicator.selectOptionAnyOther1;
        });

        return selected && selected.InputType == "Yes";
    };

    $scope.isYesOption83Option3 = function (indicator) {

        if (!indicator || !indicator.Options || indicator.Options.length === 0 || !indicator.selectOptionAnyOther2) {
            return false;
        }

        var selected = indicator.Options.find(function (option) {
            return String(option.KPI_KEYId) === String(indicator.selectOptionAnyOther2);
        });

        return selected && selected.InputType === "Yes";
    };

    $scope.GetSAKPISAODetails = function (financialYear) {
        $(".se-pre-con").fadeIn("slow");

        return $http.get(SiteUrl + "/KPI/GetPacsKPIDetails", {
            params: {
                financialYear: financialYear
            }
        }).success(function (data) {
            $scope.KPIData = data;
            $scope.KPIAreas = [];

            if ($scope.KPIData != null && $scope.KPIData.length > 0) {
                $scope.pacsDetail.PacsRegistrationNo = $scope.KPIData[0].PacsRegistrationNo && $scope.KPIData[0].PacsRegistrationNo.trim() ? $scope.KPIData[0].PacsRegistrationNo.trim() : "";
            }

            angular.forEach($scope.KPIData, function (item) {
                var area = null;

                for (var i = 0; i < $scope.KPIAreas.length; i++) {
                    if ($scope.KPIAreas[i].KPIAreaId == item.KPIAreaId) {
                        area = $scope.KPIAreas[i];
                        break;
                    }
                }

                if (area == null) {
                    area = {
                        KPIAreaId: item.KPIAreaId,
                        KPIArea: String($scope._language || '').toLowerCase() === 'en-us' ? item.KPIArea : item.KPIAreaHi,
                        Indicators: []
                    };

                    $scope.KPIAreas.push(area);
                }

                var indicator = null;

                for (var j = 0; j < area.Indicators.length; j++) {
                    if (area.Indicators[j].KPIIndicatorsId == item.KPIIndicatorsId) {
                        indicator = area.Indicators[j];
                        break;
                    }
                }

                if (indicator == null) {
                    indicator = {
                        KPIIndicatorsId: item.KPIIndicatorsId,
                        KPIIndicators: String($scope._language || '').toLowerCase() === 'en-us' ? item.KPIIndicators : item.KPIIndicatorsHi,
                        WeightedMarks: item.WeightedMarks,
                        Target: item.KPIIndicatorsTarget || "",
                        Achievement: item.KPIIndicatorsAchievement || "",
                        Progress: item.ProgressPercentage || "",
                        MarksObtained: item.MarksObtained || "",
                        KPIAreaId: item.KPIAreaId ?? 0,
                        DynamicDate: null,
                        ProfitFinancialid: null,
                        AGMFinancialId: null,
                        Options: []
                    };

                    area.Indicators.push(indicator);
                }

                indicator.Options.push({
                    KPI_KEYId: item.KPI_MarksId,
                    InputType: item.inputtype,
                    Marks: item.marks
                });
            });

            $scope.GetKPIResult();

            $(".se-pre-con").fadeOut("slow");

        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
            $scope.KPIAreas = [];
        });
    };

    $scope.GetKPIResult = function () {
        $http.get(SiteUrl + "/KPI/GetKPIDetails", {
            params: { officeId: $scope.pacsDetail.GCCLoginId, month: $scope.PreviousMonthId, kpiFor: "PACS", DistrictId: "0" }
        }).success(function (data) {
            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {
                    $scope.CCBId = "0";
                    indicator.Target = "";
                    indicator.Achievement = "";
                    indicator.Progress = "";
                    indicator.MarksObtained = "";
                    indicator.SelectedOption = null;
                    // KPI 83
                    indicator.selectOptionAnyOther1 = null;
                    indicator.selectOptionAnyOther2 = null;
                });
            });

            if (data && data.length > 0) {
                $scope.StatusId = parseInt(data[0].StatusId, 10) || 0;

                // Get saved SocietyID from KPI result
                var savedSociety = data.find(function (x) {
                    return x.SocietyId != null && x.SocietyId != 0;
                });

                if (savedSociety) {
                    $scope.pacsDetail.SocietyID = String(savedSociety.SocietyId);
                    $scope.IsSocietyDisabled = true;
                }

                if (data[0].Packs_CCBId != null && data[0].Packs_CCBId > 0) {
                    $scope.CCBId = data[0].Packs_CCBId.toString();
                }

                $scope.IsUpdate = true;
            } else {
                $scope.IsUpdate = false;
            }

            var godownRows = data.filter(function (x) {
                return x.KPIIndicatorsId == 52 && x.GodownNo != null;
            });

            // KPI 83 - Other Activities rows
            var otherActivityRows = data.filter(function (x) {
                return x.KPIIndicatorsId == 83 && x.OtherActivityId != null;
            });

            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {
                    var dbItem = data.find(function (x) {
                        return x.KPIIndicatorsId == indicator.KPIIndicatorsId;
                    });

                    if (dbItem) {
                        indicator.Target = dbItem.KPIIndicatorsTarget;
                        indicator.Achievement = dbItem.KPIIndicatorsAchievement;
                        indicator.Progress = dbItem.ProgressPercentage;
                        indicator.MarksObtained = dbItem.MarksObtained;
                        indicator.SelectedOption = dbItem.Packs_KPI_MarksId;
                        $scope.pacsDetail.RegistrationNo = dbItem.PacsRegistrationNo;
                        //$scope.pacsDetail.SocietyID = dbItem.SocietyId.toString();
                        $scope.pacsDetail.PacsRegistrationNo = dbItem.PacsRegistrationNo;
                        indicator.DynamicDate = dbItem.DynamicDate ? new Date(dbItem.DynamicDate) : null;
                        indicator.AuditCompleteDate = dbItem.AuditCompleteDate ? new Date(dbItem.AuditCompleteDate) : null;
                        indicator.BODMeetingDate = dbItem.BODMeetingDate ? new Date(dbItem.BODMeetingDate) : null;
                        indicator.AGMConvenedDate = dbItem.AGMConvenedDate ? new Date(dbItem.AGMConvenedDate) : null;
                        indicator.ProfitFinancialid = dbItem.ProfitFinancialid != null ? String(dbItem.ProfitFinancialid) : "";
                        if (dbItem.KPIIndicatorsId == 68) {
                            indicator.AGMFinancialId = dbItem.AGMFinancialId != null ? String(dbItem.AGMFinancialId) : "";
                        }

                        if (dbItem.KPIIndicatorsId == 59) {
                            indicator.DepositAmount = dbItem.DepositAmount != null ? Number(dbItem.DepositAmount) : null;
                        }

                        if (dbItem.KPIIndicatorsId == 63) {
                            indicator.KCCRecoveryAmount = dbItem.KCCRecoveryAmount != null ? Number(dbItem.KCCRecoveryAmount) : null;
                        }

                        if (dbItem.KPIIndicatorsId == 64) {
                            indicator.GCCRecoveryAmount = dbItem.GCCRecoveryAmount != null ? Number(dbItem.GCCRecoveryAmount) : null;
                        }
                        if (dbItem.KPIIndicatorsId == 65) {
                            indicator.LoanRecoveryAmount = dbItem.LoanRecoveryAmount != null ? Number(dbItem.LoanRecoveryAmount) : null;
                        }

                        if (dbItem.KPIIndicatorsId == 83) {
                            var isOption2Yes = dbItem.selectOptionAnyOther1 === true || dbItem.selectOptionAnyOther1 === 1 || dbItem.selectOptionAnyOther1 === "1" || String(dbItem.selectOptionAnyOther1).toLowerCase() === "true";
                            var isOption3Yes = dbItem.selectOptionAnyOther2 === true || dbItem.selectOptionAnyOther2 === 1 || dbItem.selectOptionAnyOther2 === "1" || String(dbItem.selectOptionAnyOther2).toLowerCase() === "true";

                            var yesOption2 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "yes";
                            });

                            var noOption2 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "no";
                            });

                            if (isOption2Yes) {
                                if (yesOption2) {
                                    indicator.selectOptionAnyOther1 = String(yesOption2.KPI_KEYId);
                                }
                                indicator.MarksObtained2 = "2.00";
                            }
                            else {
                                if (noOption2) {
                                    indicator.selectOptionAnyOther1 = String(noOption2.KPI_KEYId);
                                }
                                indicator.MarksObtained2 = 0;
                            }

                            var yesOption3 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "yes";
                            });

                            var noOption3 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "no";
                            });

                            if (isOption3Yes) {
                                if (yesOption3) {
                                    indicator.selectOptionAnyOther2 = String(yesOption3.KPI_KEYId);
                                }
                                indicator.MarksObtained3 = "2.00";
                            }
                            else {
                                if (noOption3) {
                                    indicator.selectOptionAnyOther2 = String(noOption3.KPI_KEYId);
                                }
                                indicator.MarksObtained3 = 0;
                            }

                            var currentActivityRows = otherActivityRows.filter(function (x) {
                                return x.KPIResultId == dbItem.KPIResultId;
                            });

                            indicator.OtherActivitiesList = currentActivityRows.map(function (x) {
                                return {
                                    OtherActivityId: x.OtherActivityId,
                                    ActivityNo: Number(x.ActivityNo),
                                    ActivityName: x.ActivityName || "",
                                    Turnover: x.Turnover != null ? Number(x.Turnover) : null,
                                    MarksObtained: x.MarksObtained != null ? Number(x.MarksObtained).toFixed(2) : "0.00"
                                };
                            });
                        }

                        if (dbItem.KPIIndicatorsId == 113) {
                            indicator.KCCLoanDisbursedAmt = Number(dbItem.KCCLoanDisbursedAmt);
                        }

                        if (dbItem.KPIIndicatorsId == 55) {

                            indicator.MembershipPrevious = Number(dbItem.MembershipPreviousInd);
                            indicator.MembershipCurrent = Number(dbItem.MembershipCurrentInd);
                            $scope.isMembershipCalculate(indicator);
                        }

                        if (dbItem.KPIIndicatorsId == 58) {

                            indicator.ShareCapitalPrevious = Number(dbItem.ShareCapitalPrevious);
                            indicator.ShareCapitalCurrent = Number(dbItem.ShareCapitalCurrent);
                            indicator.ShareCapitalDifference = dbItem.ShareCapitalDifference;
                        }

                        if (dbItem.KPIIndicatorsId == 56) {

                            indicator.TotalLoaneeMember = dbItem.TotalLoaneeMember != null ? Number(dbItem.TotalLoaneeMember) : "";
                            indicator.IncrementPercentage = dbItem.IncrementPercentage != null ? Number(dbItem.IncrementPercentage).toFixed(2) : "";
                        }

                        if (dbItem.KPIIndicatorsId == 57) {
                            indicator.ProfitLastYearAmount = Number(dbItem.ProfitLastYearAmount);
                            indicator.ProfitLossType = dbItem.ProfitLossType;
                        }

                        if (dbItem.KPIIndicatorsId == 62) {
                            indicator.OtherThanKccLoanDisAmount = Number(dbItem.OtherThanKccLoanDisAmount);
                        }

                        if (dbItem.KPIIndicatorsId == 204) {
                            indicator.NoGodown = dbItem.NoGodown != null ? Number(dbItem.NoGodown) : "";
                        }

                        if (dbItem.KPIIndicatorsId == 52) {
                            var currentGodownRows = godownRows.filter(function (x) {
                                return x.KPIResultId == dbItem.KPIResultId;
                            });

                            indicator.GodownCapacityList = currentGodownRows.map(function (x) {
                                return { GodownNo: Number(x.GodownNo), Capacity: Number(x.Capacity) };
                            });

                            indicator.TotalGodownCapacity = indicator.GodownCapacityList.reduce(function (total, godown) { return total + (godown.Capacity || 0); }, 0);
                        }

                        if (dbItem.KPIIndicatorsId == 55) {
                            indicator.MembershipPrevious = Number(dbItem.MembershipPreviousInd);
                            indicator.MembershipCurrent = Number(dbItem.MembershipCurrentInd);
                        }

                        if (dbItem.KPIIndicatorsId == 58) {
                            indicator.ShareCapitalPrevious = Number(dbItem.ShareCurrentInd);
                            indicator.ShareCapitalCurrent = Number(dbItem.SharePreviousInd);
                        }

                        if (dbItem.KPIIndicatorsId == 71 || dbItem.KPIIndicatorsId == 72 || dbItem.KPIIndicatorsId == 73 || dbItem.KPIIndicatorsId == 74) {
                            indicator.AgricultureTrunOver = Number(dbItem.AgricultureTrunOver);
                        }
                        if (dbItem.KPIIndicatorsId == 75 || dbItem.KPIIndicatorsId == 76 || dbItem.KPIIndicatorsId == 77 || dbItem.KPIIndicatorsId == 78 || dbItem.KPIIndicatorsId == 79 || dbItem.KPIIndicatorsId == 80 || dbItem.KPIIndicatorsId == 81 || dbItem.KPIIndicatorsId == 82 || dbItem.KPIIndicatorsId == 83) {
                            indicator.OtherActivitiesTurnOver = Number(dbItem.OtherActivitiesTurnOver);
                        }
                    }
                });
            });

            var otherActivityIndicator = null;

            angular.forEach($scope.KPIAreas || [], function (area) {

                if (area.KPIAreaId == 35) {

                    angular.forEach(area.Indicators || [], function (item) {

                        if (item.KPIIndicatorsId == 83) {
                            otherActivityIndicator = item;
                        }

                    });
                }

            });

            if (otherActivityIndicator) {
                $scope.SetOtherActivityMarks(otherActivityIndicator);
            }

            $scope.CalculateTotalLoaneeNumber();
            $scope.$applyAsync();

        }).error(function (err) {
            console.log(err);
        });
    };

    $scope.StatusId = 0;

    $scope.BranchGetKPIResult = function () {
        $http.get(SiteUrl + "/KPI/GetKPIDetails", {
            params: { officeId: $scope.pacsDetail.PACS_ID, month: $scope.PreviousMonthId, kpiFor: "PACS", DistrictId: "0" }
        }).success(function (data) {
            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {
                    $scope.CCBId = "0";
                    indicator.Target = "";
                    indicator.Achievement = "";
                    indicator.Progress = "";
                    indicator.MarksObtained = "";
                    indicator.SelectedOption = null;
                    // KPI 83
                    indicator.selectOptionAnyOther1 = null;
                    indicator.selectOptionAnyOther2 = null;
                });
            });

            if (data && data.length > 0) {
                $scope.StatusId = parseInt(data[0].StatusId, 10) || 0;

                if (data[0].Packs_CCBId != null && data[0].Packs_CCBId > 0) {
                    $scope.CCBId = data[0].Packs_CCBId.toString();
                }

                $scope.IsUpdate = true;
            } else {
                $scope.IsUpdate = false;
            }

            var godownRows = data.filter(function (x) {
                return x.KPIIndicatorsId == 52 && x.GodownNo != null;
            });

            var otherActivityRows = data.filter(function (x) {
                return x.KPIIndicatorsId == 83 && x.OtherActivityId != null;
            });

            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {
                    var dbItem = data.find(function (x) {
                        return x.KPIIndicatorsId == indicator.KPIIndicatorsId;
                    });

                    if (dbItem) {
                        indicator.Target = dbItem.KPIIndicatorsTarget;
                        indicator.Achievement = dbItem.KPIIndicatorsAchievement;
                        indicator.Progress = dbItem.ProgressPercentage;
                        indicator.MarksObtained = dbItem.MarksObtained;
                        indicator.SelectedOption = dbItem.Packs_KPI_MarksId;
                        $scope.pacsDetail.RegistrationNo = dbItem.PacsRegistrationNo;
                        $scope.pacsDetail.SocietyID = dbItem.SocietyId.toString();
                        $scope.IsSocietyDisabled = true;
                        $scope.pacsDetail.PacsRegistrationNo = dbItem.PacsRegistrationNo;
                        indicator.DynamicDate = dbItem.DynamicDate ? new Date(dbItem.DynamicDate) : null;
                        indicator.AuditCompleteDate = dbItem.AuditCompleteDate ? new Date(dbItem.AuditCompleteDate) : null;
                        indicator.BODMeetingDate = dbItem.BODMeetingDate ? new Date(dbItem.BODMeetingDate) : null;
                        indicator.AGMConvenedDate = dbItem.AGMConvenedDate ? new Date(dbItem.AGMConvenedDate) : null;
                        indicator.ProfitFinancialid = dbItem.ProfitFinancialid != null ? String(dbItem.ProfitFinancialid) : "";
                        if (dbItem.KPIIndicatorsId == 68) {
                            indicator.AGMFinancialId = dbItem.AGMFinancialId != null ? String(dbItem.AGMFinancialId) : "";
                        }

                        if (dbItem.KPIIndicatorsId == 59) {
                            indicator.DepositAmount = dbItem.DepositAmount != null ? Number(dbItem.DepositAmount) : null;
                        }

                        if (dbItem.KPIIndicatorsId == 63) {
                            indicator.KCCRecoveryAmount = dbItem.KCCRecoveryAmount != null ? Number(dbItem.KCCRecoveryAmount) : null;
                        }

                        if (dbItem.KPIIndicatorsId == 64) {
                            indicator.GCCRecoveryAmount = dbItem.GCCRecoveryAmount != null ? Number(dbItem.GCCRecoveryAmount) : null;
                        }
                        if (dbItem.KPIIndicatorsId == 65) {
                            indicator.LoanRecoveryAmount = dbItem.LoanRecoveryAmount != null ? Number(dbItem.LoanRecoveryAmount) : null;
                        }

                        if (dbItem.KPIIndicatorsId == 83) {
                            var isOption2Yes = dbItem.selectOptionAnyOther1 === true || dbItem.selectOptionAnyOther1 === 1 || dbItem.selectOptionAnyOther1 === "1" || String(dbItem.selectOptionAnyOther1).toLowerCase() === "true";
                            var isOption3Yes = dbItem.selectOptionAnyOther2 === true || dbItem.selectOptionAnyOther2 === 1 || dbItem.selectOptionAnyOther2 === "1" || String(dbItem.selectOptionAnyOther2).toLowerCase() === "true";

                            var yesOption2 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "yes";
                            });

                            var noOption2 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "no";
                            });

                            if (isOption2Yes) {
                                if (yesOption2) {
                                    indicator.selectOptionAnyOther1 = String(yesOption2.KPI_KEYId);
                                }
                                indicator.MarksObtained2 = "2.00";
                            }
                            else {
                                if (noOption2) {
                                    indicator.selectOptionAnyOther1 = String(noOption2.KPI_KEYId);
                                }
                                indicator.MarksObtained2 = 0;
                            }

                            var yesOption3 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "yes";
                            });

                            var noOption3 = indicator.Options.find(function (x) {
                                return String(x.InputType).trim().toLowerCase() === "no";
                            });


                            if (isOption3Yes) {
                                if (yesOption3) {
                                    indicator.selectOptionAnyOther2 = String(yesOption3.KPI_KEYId);
                                }
                                indicator.MarksObtained3 = "2.00";
                            }
                            else {
                                if (noOption3) {
                                    indicator.selectOptionAnyOther2 = String(noOption3.KPI_KEYId);
                                }
                                indicator.MarksObtained3 = 0;
                            }

                            var currentActivityRows = otherActivityRows.filter(function (x) {
                                return x.KPIResultId == dbItem.KPIResultId;
                            });

                            indicator.OtherActivitiesList = currentActivityRows.map(function (x) {
                                return {
                                    OtherActivityId: x.OtherActivityId,
                                    ActivityNo: Number(x.ActivityNo),
                                    ActivityName: x.ActivityName || "",
                                    Turnover: x.Turnover != null ? Number(x.Turnover) : null,
                                    MarksObtained: x.MarksObtained != null ? Number(x.MarksObtained).toFixed(2) : "0.00"
                                };
                            });
                        }

                        if (dbItem.KPIIndicatorsId == 113) {
                            indicator.KCCLoanDisbursedAmt = Number(dbItem.KCCLoanDisbursedAmt);
                        }

                        if (dbItem.KPIIndicatorsId == 55) {

                            indicator.MembershipPrevious = Number(dbItem.MembershipPreviousInd);
                            indicator.MembershipCurrent = Number(dbItem.MembershipCurrentInd);

                            $scope.isMembershipCalculate(indicator);
                        }

                        if (dbItem.KPIIndicatorsId == 58) {

                            indicator.ShareCapitalPrevious = Number(dbItem.ShareCapitalPrevious);
                            indicator.ShareCapitalCurrent = Number(dbItem.ShareCapitalCurrent);
                            indicator.ShareCapitalDifference = dbItem.ShareCapitalDifference;
                        }

                        if (dbItem.KPIIndicatorsId == 56) {

                            indicator.TotalLoaneeMember = dbItem.TotalLoaneeMember != null ? Number(dbItem.TotalLoaneeMember) : "";
                            indicator.IncrementPercentage = dbItem.IncrementPercentage != null ? Number(dbItem.IncrementPercentage).toFixed(2) : "";
                        }

                        if (dbItem.KPIIndicatorsId == 57) {
                            indicator.ProfitLastYearAmount = Number(dbItem.ProfitLastYearAmount);
                            indicator.ProfitLossType = dbItem.ProfitLossType;
                        }

                        if (dbItem.KPIIndicatorsId == 62) {
                            indicator.OtherThanKccLoanDisAmount = Number(dbItem.OtherThanKccLoanDisAmount);
                        }

                        if (dbItem.KPIIndicatorsId == 204) {
                            indicator.NoGodown = dbItem.NoGodown != null ? Number(dbItem.NoGodown) : "";
                        }

                        if (dbItem.KPIIndicatorsId == 52) {
                            var currentGodownRows = godownRows.filter(function (x) {
                                return x.KPIResultId == dbItem.KPIResultId;
                            });

                            indicator.GodownCapacityList = currentGodownRows.map(function (x) {
                                return { GodownNo: Number(x.GodownNo), Capacity: Number(x.Capacity) };
                            });

                            indicator.TotalGodownCapacity = indicator.GodownCapacityList.reduce(function (total, godown) { return total + (godown.Capacity || 0); }, 0);
                        }

                        if (dbItem.KPIIndicatorsId == 55) {
                            indicator.MembershipPrevious = Number(dbItem.MembershipPreviousInd);
                            indicator.MembershipCurrent = Number(dbItem.MembershipCurrentInd);
                        }

                        if (dbItem.KPIIndicatorsId == 58) {
                            indicator.ShareCapitalPrevious = Number(dbItem.ShareCurrentInd);
                            indicator.ShareCapitalCurrent = Number(dbItem.SharePreviousInd);
                        }

                        if (dbItem.KPIIndicatorsId == 71 || dbItem.KPIIndicatorsId == 72 || dbItem.KPIIndicatorsId == 73 || dbItem.KPIIndicatorsId == 74) {
                            indicator.AgricultureTrunOver = Number(dbItem.AgricultureTrunOver);
                        }
                        if (dbItem.KPIIndicatorsId == 75 || dbItem.KPIIndicatorsId == 76 || dbItem.KPIIndicatorsId == 77 || dbItem.KPIIndicatorsId == 78 || dbItem.KPIIndicatorsId == 79 || dbItem.KPIIndicatorsId == 80 || dbItem.KPIIndicatorsId == 81 || dbItem.KPIIndicatorsId == 82 || dbItem.KPIIndicatorsId == 83) {
                            indicator.OtherActivitiesTurnOver = Number(dbItem.OtherActivitiesTurnOver);
                        }
                    }
                });
            });

            var otherActivityIndicator = null;

            angular.forEach($scope.KPIAreas || [], function (area) {
                if (area.KPIAreaId == 35) {
                    angular.forEach(area.Indicators || [], function (item) {
                        if (item.KPIIndicatorsId == 83) {
                            otherActivityIndicator = item;
                        }
                    });
                }
            });

            if (otherActivityIndicator) {
                $scope.SetOtherActivityMarks(otherActivityIndicator);
            }

            $scope.CalculateTotalLoaneeNumber();
            $scope.$applyAsync();

        }).error(function (err) {
            console.log(err);
        });

    };
    $scope.GetKPIResultold = function () {
        $http.get(SiteUrl + "/KPI/GetKPIDetails", {
            params: { officeId: $scope.pacsDetail.GCCLoginId, month: $scope.PreviousMonthId, kpiFor: "PACS", DistrictId: "0" }
        }).success(function (data) {

            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {
                    $scope.CCBId = "0";
                    indicator.Target = "";
                    indicator.Achievement = "";
                    indicator.Progress = "";
                    indicator.MarksObtained = "";
                    indicator.SelectedOption = null;
                });
            });

            if (data && data.length > 0) {
                if (data[0].Packs_CCBId != null && data[0].Packs_CCBId > 0) { $scope.CCBId = data[0].Packs_CCBId.toString(); }
                $scope.IsUpdate = true;
            } else {
                $scope.IsUpdate = false;
            }

            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {

                    var dbItem = data.find(function (x) {
                        return x.KPIIndicatorsId == indicator.KPIIndicatorsId;
                    });

                    if (dbItem) {
                        indicator.Target = dbItem.KPIIndicatorsTarget;
                        indicator.Achievement = dbItem.KPIIndicatorsAchievement;
                        indicator.Progress = dbItem.ProgressPercentage;
                        indicator.MarksObtained = dbItem.MarksObtained;
                        indicator.SelectedOption = dbItem.Packs_KPI_MarksId;
                        $scope.pacsDetail.PacsRegistrationNo = dbItem.PacsRegistrationNo;
                        if (dbItem.KPIIndicatorsId == 113) {
                            indicator.KCCLoanDisbursedAmt = Number(dbItem.KCCLoanDisbursedAmt);
                        }
                        if (dbItem.KPIIndicatorsId == 55) {
                            indicator.MembershipPrevious = Number(dbItem.MembershipPreviousInd);
                            indicator.MembershipCurrent = Number(dbItem.MembershipCurrentInd);
                        }
                        if (dbItem.KPIIndicatorsId == 58) {
                            indicator.ShareCapitalPrevious = Number(dbItem.ShareCurrentInd);
                            indicator.ShareCapitalCurrent = Number(dbItem.SharePreviousInd);
                        }
                        if (dbItem.KPIIndicatorsId == 71 || dbItem.KPIIndicatorsId == 72 || dbItem.KPIIndicatorsId == 73 || dbItem.KPIIndicatorsId == 74) {
                            indicator.AgricultureTrunOver = Number(dbItem.AgricultureTrunOver);
                        }
                    }
                });

            });
            $scope.setAgricultureDependent();
            $scope.$applyAsync();

        }).error(function (err) {
            console.log(err);
        });

    };

    $scope.isTextInput = function (indicator) {
        if (!indicator || !indicator.Options || indicator.Options.length === 0) {
            return false;
        }

        return indicator.Options[0].InputType === "Text";
    };

    $scope.isLoanInput = function (indicator) {
        if (!indicator || !indicator.Options || indicator.Options.length === 0) {
            return false;
        }

        return indicator.Options[0].InputType === "Loan";
    };

    $scope.isNoGodownInput = function (indicator) {
        if (!indicator || !indicator.Options || indicator.Options.length === 0) {
            return false;
        }

        return indicator.Options[0].InputType === "NoGodown";
    };

    $scope.isLandAvailableYes = function () {

        var land = null;

        angular.forEach($scope.KPIAreas || [], function (area) {
            angular.forEach(area.Indicators || [], function (item) {
                if (parseInt(item.KPIIndicatorsId, 10) === 51) {
                    land = item;
                }
            });
        });

        if (!land || !land.SelectedOption) {
            return false;
        }

        var selected = (land.Options || []).find(function (option) {
            return String(option.KPI_KEYId) === String(land.SelectedOption);
        });

        return selected && String(selected.InputType).trim().toLowerCase() === "yes";
    };

    $scope.SetPreviousMonth = function () {

        var months = [
            { Id: 1, Name: "January" },
            { Id: 2, Name: "February" },
            { Id: 3, Name: "March" },
            { Id: 4, Name: "April" },
            { Id: 5, Name: "May" },
            { Id: 6, Name: "June" },
            { Id: 7, Name: "July" },
            { Id: 8, Name: "August" },
            { Id: 9, Name: "September" },
            { Id: 10, Name: "October" },
            { Id: 11, Name: "November" },
            { Id: 12, Name: "December" }
        ];

        var currentMonth = new Date().getMonth();

        if (currentMonth == 0) {
            $scope.PreviousMonthId = 12;
            $scope.PreviousMonth = "December";
        }
        else {
            $scope.PreviousMonthId = months[currentMonth - 1].Id;
            $scope.PreviousMonth = months[currentMonth - 1].Name;
        }
    };

    $scope.DateFormat = function (date) {
        if (!date) {
            return null;
        }

        var d = new Date(date);

        if (isNaN(d.getTime())) {
            return null;
        }

        var year = d.getFullYear();
        var month = String(d.getMonth() + 1).padStart(2, '0');
        var day = String(d.getDate()).padStart(2, '0');

        return year + '-' + month + '-' + day;
    };

    $scope.isDynamicDayEnd = function (indicator) {

        if (!indicator) {
            return false;
        }

        return parseInt(indicator.KPIIndicatorsId, 10) === 86;
    };

    $scope.CalculateDynamicDayEndMarks = function (indicator) {

        if (!indicator || !indicator.DynamicDate) {
            if (indicator) {
                indicator.MarksObtained = "0.00";
                indicator.SelectedOption = "";
            }
            return;
        }

        var selectedDate = new Date(indicator.DynamicDate);

        selectedDate.setHours(0, 0, 0, 0);
        var year = selectedDate.getFullYear();
        var month = selectedDate.getMonth();
        var lastDate = new Date(year, month + 1, 0);
        lastDate.setHours(0, 0, 0, 0);
        var t7StartDate = new Date(lastDate);
        t7StartDate.setDate(lastDate.getDate() - 6);
        var selectedOption = "";

        if (selectedDate.getTime() === lastDate.getTime()) {
            selectedOption = "T-1";
            indicator.MarksObtained = "5.00";
        }
        else if (selectedDate >= t7StartDate && selectedDate < lastDate) {
            selectedOption = "T-7";
            indicator.MarksObtained = "2.50";
        }
        else {
            selectedOption = "N/A";
            indicator.MarksObtained = "0.00";
        }

        var matchedOption = (indicator.Options || []).find(function (option) {
            return option.InputType && option.InputType.trim().toLowerCase() === selectedOption.toLowerCase();
        });

        indicator.SelectedOption = matchedOption ? String(matchedOption.KPI_KEYId) : "";
    };

    $scope.calculateGodownCapacity = function (item) {

        if (!item) return;

        var total = 0;

        angular.forEach(item.GodownCapacityList || [], function (godown) {

            var capacity = parseFloat(godown.Capacity);

            if (!isNaN(capacity) && capacity > 0) {
                total += capacity;
            }

        });

        item.TotalGodownCapacity = total;

        if (total <= 0) {
            item.MarksObtained = "0.00";
        }
        else if (total > 500) {
            item.MarksObtained = "8.00";
        } else if (total == 500) {
            item.MarksObtained = "8.00";
        }
        else {
            item.MarksObtained = "5.00";
        }

        return item.MarksObtained;
    };

    $scope.LimitTurnoverDecimals = function (item, property) {

        if (!item || item[property] === null || item[property] === undefined || item[property] === "") {
            return;
        }

        var value = parseFloat(item[property]);

        if (isNaN(value)) {
            return;
        }

        item[property] = Math.trunc(value * 100) / 100;
    };

    $scope.InitializeOtherActivities = function (indicator) {

        if (!indicator) return;

        if ($scope.isYesOption83(indicator)) {

            if (!indicator.OtherActivitiesList) {
                indicator.OtherActivitiesList = [];
            }

            if (indicator.OtherActivitiesList.length === 0) {
                indicator.OtherActivitiesList.push({
                    ActivityName: "",
                    Turnover: null,
                    MarksObtained: "2.00"
                });
            }

            $scope.SetOtherActivityMarks(indicator);

        } else {
            indicator.OtherActivitiesList = [];
        }
    };

    $scope.GetOtherActivitiesBaseMarks = function () {

        var baseMarks = 0;

        angular.forEach($scope.KPIAreas || [], function (area) {
            angular.forEach(area.Indicators || [], function (item) {
                var kpiId = parseInt(item.KPIIndicatorsId, 10);
                if (kpiId >= 75 && kpiId <= 82) {
                    baseMarks += parseFloat(item.MarksObtained) || 0;
                }
            });
        });

        return baseMarks;
    };


    $scope.SetOtherActivityMarks = function (indicator) {

        if (!indicator || !indicator.OtherActivitiesList) return;

        var totalMarks = $scope.GetOtherActivitiesBaseMarks();

        angular.forEach(indicator.OtherActivitiesList, function (activity) {

            if (totalMarks + 2 <= 21) {
                activity.MarksObtained = "2.00";
                totalMarks += 2;
            }
            else {
                activity.MarksObtained = "0.00";
            }

        });
    };

    $scope.RefreshKPI83ActivityMarks = function () {

        angular.forEach($scope.KPIAreas || [], function (area) {

            angular.forEach(area.Indicators || [], function (item) {

                if (parseInt(item.KPIIndicatorsId, 10) === 83) {
                    $scope.SetOtherActivityMarks(item);
                }

            });

        });
    };


    $scope.AddOtherActivity = function (indicator) {

        if (!indicator.OtherActivitiesList) {
            indicator.OtherActivitiesList = [];
        }

        // Validate previous row
        if (indicator.OtherActivitiesList.length > 0) {

            var lastActivity = indicator.OtherActivitiesList[
                indicator.OtherActivitiesList.length - 1
            ];

            if (!lastActivity.ActivityName ||
                lastActivity.ActivityName.trim() === "") {

                alert("Please enter Activity Name first.");
                return;
            }

            if (lastActivity.Turnover === null ||
                lastActivity.Turnover === undefined ||
                lastActivity.Turnover === "") {

                alert("Please enter Turnover first.");
                return;
            }
        }

        // Add new activity without any marks limit restriction
        indicator.OtherActivitiesList.push({
            ActivityName: "",
            Turnover: "",
            MarksObtained: "0.00"
        });

        // Automatically calculate marks based on remaining marks
        $scope.SetOtherActivityMarks(indicator);
    };

    $scope.RemoveOtherActivity = function (indicator, index) {
        if (!indicator || !indicator.OtherActivitiesList) return;
        indicator.OtherActivitiesList.splice(index, 1);

        $scope.SetOtherActivityMarks(indicator);
    };

    $scope.updateGodownCapacityFields = function (item) {
        if (!item) return;
        var count = parseInt(item.NoGodown) || 0;
        var capacityIndicator = null;
        angular.forEach($scope.KPIAreas, function (area) {
            if (area.KPIAreaId == 29) {
                angular.forEach(area.Indicators, function (indicator) {
                    if (indicator.KPIIndicatorsId == 52) {
                        capacityIndicator = indicator;
                    }
                });
            }
        });

        if (!capacityIndicator) {
            console.log("KPI 52 not found");
            return;
        }

        capacityIndicator.GodownCapacityList = capacityIndicator.GodownCapacityList || [];

        while (capacityIndicator.GodownCapacityList.length < count) {
            capacityIndicator.GodownCapacityList.push({
                Capacity: null
            });
        }

        capacityIndicator.GodownCapacityList = capacityIndicator.GodownCapacityList.slice(0, count);
        $scope.calculateGodownCapacity(capacityIndicator);
    };

    $scope.isGodownIndicatorOpen = function (item) {
        return item && item.KPIIndicatorsId == 52;
    };

    $scope.onKPIOptionChange = function (indicator) {

        var kpiId = parseInt(indicator.KPIIndicatorsId, 10);

        // Calculate selected KPI marks first
        $scope.Calculate(indicator);

        if (kpiId === 87 || kpiId === 60 || kpiId === 67) {
            return;
        }

        // Initialize activity list ONLY for KPI 83
        if (kpiId === 83) {
            $scope.InitializeOtherActivities(indicator);
        }

        // Recalculate KPI 83 activity marks when KPI 75-82 or 83 changes
        if (kpiId >= 75 && kpiId <= 83) {
            $scope.RefreshKPI83ActivityMarks();
        }

        $scope.onAGMOptionChange(indicator);
        $scope.onBODOptionChange(indicator);
    };

    $scope.PacsSaveKPIResult = function () {

        var SaveData = [];
        var isValid = true;

        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (item) {

                var kpiId = parseInt(item.KPIIndicatorsId);

                if (kpiId === 55) {

                    if (!item.MembershipCurrent) {
                        toastr.error("Please enter Membership Current and Membership Previous");
                        isValid = false;
                        return;
                    }

                }
                else if (kpiId === 58) {

                    if (!item.ShareCapitalCurrent) {
                        toastr.error("Please enter Share Capital Current and Share Capital Previous");
                        isValid = false;
                        return;
                    }

                }
                else if (kpiId === 113) {

                    if (!item.KCCLoanDisbursedAmt) {
                        toastr.error("Please enter KCC Loan Disbursed Amount");
                        isValid = false;
                        return;
                    }

                }
                else {
                    if (!item.SelectedOption && kpiId != 59 && kpiId != 63 && kpiId != 64 && kpiId != 65 && kpiId != 204 && kpiId != 62 && kpiId != 71 &&
                        kpiId != 72 && kpiId != 73 && kpiId != 74 && kpiId != 57 && kpiId != 52) {
                        toastr.error("Please select option");
                        isValid = false;
                        return;
                    }
                }

                $scope.SaveData.push({
                    //FY: $scope.FY,
                    Month: $scope.PreviousMonthId,
                    KPIFor: "PACS",
                    //OfficeId: $scope.GccId ?? 0,
                    OfficeId: $scope.pacsDetail.OfficeId,
                    //CCBId: $scope.CCBId,
                    CCBId: $scope.pacsDetail.CCBId,
                    PacsBranchId: $scope.pacsDetail.BranchId,
                    PacsId: $scope.pacsDetail.PACS_ID,
                    KPIIndicatorsId: item.KPIIndicatorsId,
                    KPI_MarksId: item.SelectedOption,
                    KPIIndicatorsTarget: item.Target ?? 0,
                    KPIIndicatorsAchievement: item.Achievement ?? 0,
                    ProgressPercentage: item.Progress ?? 0,
                    WeightedMarks: item.WeightedMarks ?? 0,
                    MarksObtained: item.MarksObtained ?? 0,
                    CCBDistrictId: $scope.pacsDetail.DistrictId,
                    PacsRegistrationNo: !$scope.pacsDetail.RegistrationNo ? "" : $scope.pacsDetail.RegistrationNo,
                    KCCLoanDisbursedAmt: !item.KCCLoanDisbursedAmt ? "0.00" : item.KCCLoanDisbursedAmt,
                    AgricultureTrunOver: !item.AgricultureTrunOver ? "0.00" : item.AgricultureTrunOver,
                    MembershipPrevious: !item.MembershipPrevious ? "0.00" : item.MembershipPrevious,
                    MembershipCurrent: !item.MembershipCurrent ? "0.00" : item.MembershipCurrent,
                    ShareCapitalPrevious: !item.ShareCapitalPrevious ? "0.00" : item.ShareCapitalPrevious,
                    ShareCapitalCurrent: !item.ShareCapitalCurrent ? "0.00" : item.ShareCapitalCurrent,
                    selectOptionAnyOther1: $scope.isYesOption83Option2(item),
                    selectOptionAnyOther2: $scope.isYesOption83Option3(item),
                    DynamicDate: parseInt(item.KPIIndicatorsId, 10) === 86 ? $scope.DateFormat(item.DynamicDate) : null,
                    ProfitFinancialid: parseInt(item.KPIIndicatorsId, 10) === 57 && item.ProfitFinancialid ? parseInt(item.ProfitFinancialid, 10) : null,
                    AGMFinancialId: parseInt(item.KPIIndicatorsId, 10) === 68 && item.AGMFinancialId ? parseInt(item.AGMFinancialId, 10) : null,
                    DepositAmount: parseInt(item.KPIIndicatorsId) === 59 ? item.DepositAmount : null,
                    KCCRecoveryAmount: parseInt(item.KPIIndicatorsId) === 63 ? item.KCCRecoveryAmount : null,
                    GCCRecoveryAmount: parseInt(item.KPIIndicatorsId) === 64 ? item.GCCRecoveryAmount : null,
                    LoanRecoveryAmount: parseInt(item.KPIIndicatorsId) === 65 ? item.LoanRecoveryAmount : null,
                    NoGodown: parseInt(item.KPIIndicatorsId) === 204 ? item.NoGodown : null,
                    ProfitLastYearAmount: parseInt(item.KPIIndicatorsId) === 57 ? item.ProfitLastYearAmount : null,
                    OtherThanKccLoanDisAmount: parseInt(item.KPIIndicatorsId) === 62 ? item.OtherThanKccLoanDisAmount : null,
                    ProfitLossType: item.ProfitLossType ?? "",
                    AuditCompleteDate: parseInt(item.KPIIndicatorsId, 10) === 66 ? $scope.DateFormat(item.AuditCompleteDate) : null,
                    BODMeetingDate: parseInt(item.KPIIndicatorsId, 10) === 69 ? $scope.DateFormat(item.BODMeetingDate) : null,
                    OtherActivitiesTurnOver: !item.OtherActivitiesTurnOver ? "0.00" : item.OtherActivitiesTurnOver,
                    MembershipDifference: !item.MembershipDifference ? "0.00" : item.MembershipDifference,
                    ShareCapitalDifference: !item.ShareCapitalDifference ? "0.00" : item.ShareCapitalDifference,
                    TotalLoaneeMember: parseInt(item.KPIIndicatorsId) === 56 ? item.TotalLoaneeMember : 0,
                    IncrementPercentage: item.IncrementPercentage || "0.00",
                    GodownCapacityJson: item.KPIIndicatorsId == 52 ? JSON.stringify(item.GodownCapacityList || []) : null,
                    TotalGodownCapacity: item.KPIIndicatorsId == 52 ? item.TotalGodownCapacity || 0 : null,
                    OtherActivitiesJson: parseInt(item.KPIIndicatorsId) === 83 ? JSON.stringify(item.OtherActivitiesList || []) : null,
                    AGMConvenedDate: parseInt(item.KPIIndicatorsId, 10) === 68 ? $scope.DateFormat(item.AGMConvenedDate) : null,
                    StatusId: 1, //Partial Save
                    SocietyID: $scope.pacsDetail.SocietyID ?? 0


                });
            });

            return;

            if (!isValid)
                return false;
        });

        if (!isValid)
            return;

        $(".se-pre-con").fadeIn("slow");
        $http.post(SiteUrl + "/KPI/SaveKPIResult", $scope.SaveData)
            .success(function (data) {
                $(".se-pre-con").fadeOut("slow");
                if (data > 0) {
                    alert("Record Saved Successfully.");
                    //toastr.success("Record Saved Successfully.");
                    window.location.reload();
                }
                else {
                    alert("Unable to save.");
                    window.location.reload();
                }
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
                alert("Error while saving.");

            });
    };

    $scope.PacsUpdateKPIResult = function () {

        $scope.SaveData = [];
        var isValid = true;
        var rowNo = 0;
        var errorMessage = "";

        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (item) {
                $scope.SaveData.push({
                    Month: $scope.PreviousMonthId,
                    KPIFor: "PACS",
                    //OfficeId: $scope.GccId ?? 0,
                    OfficeId: $scope.pacsDetail.OfficeId,
                    PacsId: $scope.pacsDetail.PACS_ID,
                    //CCBId: $scope.CCBId,
                    KPIIndicatorsId: item.KPIIndicatorsId,
                    KPI_MarksId: item.SelectedOption,
                    KPIIndicatorsTarget: item.Target,
                    KPIIndicatorsAchievement: item.Achievement,
                    ProgressPercentage: item.Progress,
                    WeightedMarks: item.WeightedMarks ?? 0,
                    MarksObtained: item.MarksObtained ?? 0,
                    CCBId: $scope.pacsDetail.CCBId,
                    CCBDistrictId: $scope.pacsDetail.DistrictId,
                    CCBName: $scope.pacsDetail.CCBName,
                    CCBDistrictName: $scope.pacsDetail.DistrictName,
                    CCBBranchName: $scope.pacsDetail.CCBBranchName,
                    PacsManagerName: $scope.pacsDetail.PacsManagerName,
                    PacsName: $scope.pacsDetail.PacsName,
                    PacsRegistrationNo: !$scope.pacsDetail.PacsRegistrationNo ? "" : $scope.pacsDetail.PacsRegistrationNo,
                    KCCLoanDisbursedAmt: !item.KCCLoanDisbursedAmt ? "0.00" : item.KCCLoanDisbursedAmt,
                    AgricultureTrunOver: !item.AgricultureTrunOver ? "0.00" : item.AgricultureTrunOver,
                    MembershipPrevious: !item.MembershipPrevious ? "0.00" : item.MembershipPrevious,
                    MembershipCurrent: !item.MembershipCurrent ? "0.00" : item.MembershipCurrent,
                    ShareCapitalPrevious: !item.ShareCapitalPrevious ? "0.00" : item.ShareCapitalPrevious,
                    ShareCapitalCurrent: !item.ShareCapitalCurrent ? "0.00" : item.ShareCapitalCurrent,
                    selectOptionAnyOther1: !item.selectOptionAnyOther1 ? "0" : item.selectOptionAnyOther1,
                    selectOptionAnyOther2: !item.selectOptionAnyOther2 ? "0 " : item.selectOptionAnyOther2,
                    DynamicDate: parseInt(item.KPIIndicatorsId, 10) === 86 ? $scope.DateFormat(item.DynamicDate) : null,
                    ProfitFinancialid: parseInt(item.KPIIndicatorsId, 10) === 57 && item.ProfitFinancialid ? parseInt(item.ProfitFinancialid, 10) : null,
                    AGMFinancialId: parseInt(item.KPIIndicatorsId, 10) === 68 && item.AGMFinancialId ? parseInt(item.AGMFinancialId, 10) : null,
                    DepositAmount: parseInt(item.KPIIndicatorsId) === 59 ? item.DepositAmount : null,
                    KCCRecoveryAmount: parseInt(item.KPIIndicatorsId) === 63 ? item.KCCRecoveryAmount : null,
                    GCCRecoveryAmount: parseInt(item.KPIIndicatorsId) === 64 ? item.GCCRecoveryAmount : null,
                    LoanRecoveryAmount: parseInt(item.KPIIndicatorsId) === 65 ? item.LoanRecoveryAmount : null,
                    NoGodown: parseInt(item.KPIIndicatorsId) === 204 ? item.NoGodown : null,
                    ProfitLastYearAmount: parseInt(item.KPIIndicatorsId) === 57 ? item.ProfitLastYearAmount : null,
                    OtherThanKccLoanDisAmount: parseInt(item.KPIIndicatorsId) === 62 ? item.OtherThanKccLoanDisAmount : null,
                    ProfitLossType: item.ProfitLossType ?? "",
                    AuditCompleteDate: parseInt(item.KPIIndicatorsId, 10) === 66 ? $scope.DateFormat(item.AuditCompleteDate) : null,
                    BODMeetingDate: parseInt(item.KPIIndicatorsId, 10) === 69 ? $scope.DateFormat(item.BODMeetingDate) : null,
                    OtherActivitiesTurnOver: !item.OtherActivitiesTurnOver ? "0.00" : item.OtherActivitiesTurnOver,
                    MembershipDifference: !item.MembershipDifference ? "0.00" : item.MembershipDifference,
                    ShareCapitalDifference: !item.ShareCapitalDifference ? "0.00" : item.ShareCapitalDifference,
                    TotalLoaneeMember: parseInt(item.KPIIndicatorsId) === 56 ? item.TotalLoaneeMember : 0,
                    IncrementPercentage: item.IncrementPercentage || "0.00",
                    GodownCapacityJson: parseInt(item.KPIIndicatorsId) === 52 ? JSON.stringify(item.GodownCapacityList || []) : null,
                    TotalGodownCapacity: parseInt(item.KPIIndicatorsId) === 52 ? item.TotalGodownCapacity || 0 : null,
                    OtherActivitiesJson: parseInt(item.KPIIndicatorsId) === 83 ? JSON.stringify(item.OtherActivitiesList || []) : null,
                    AGMConvenedDate: parseInt(item.KPIIndicatorsId, 10) === 68 ? $scope.DateFormat(item.AGMConvenedDate) : null,
                    StatusId: 1, //Partial Save
                    SocietyID: $scope.pacsDetail.SocietyID ?? 0
                });
            });
        });

        $(".se-pre-con").fadeIn("slow");
        $http.post(SiteUrl + "/KPI/SaveKPIResult", $scope.SaveData)
            .success(function (data) {
                $(".se-pre-con").fadeOut("slow");
                if (data > 0) {
                    // alert("Record Update Successfully.");
                    ShowOkMessage("", "Record Update Successfully.", function () {
                        window.location.reload();
                    });
                    //window.location.reload();
                }
                else {
                    ShowOkMessage("", "Unable to Update.", function () {
                    });
                }
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
                ShowOkMessage("", "Error while Update not updateing data.", function () {
                });
            });
    };

    $scope.CalculateDepositWeight = function (item) {
        if (item.DepositAmount !== null && item.DepositAmount !== undefined && item.DepositAmount !== "") {
            var value = item.DepositAmount.toString();
            if (value.includes('.')) {
                var parts = value.split('.');

                if (parts[1].length > 2) {
                    item.DepositAmount = parseFloat(parseFloat(value).toFixed(2));
                }
            }
        }

        var amount = parseFloat(item.DepositAmount);

        if (item.DepositAmount === "" || item.DepositAmount === null || item.DepositAmount === undefined || isNaN(amount) || amount == 0) {
            item.MarksObtained = "0.00";
        }
        else if (amount <= 100) {
            item.MarksObtained = "1.00";
        }
        else if (amount <= 300) {
            item.MarksObtained = "2.00";
        }
        else {
            item.MarksObtained = "3.00";
        }
    };

    $scope.CalculateKCCRecoveryMarks = function (item) {
        var percentage = parseFloat(item.KCCRecoveryAmount);
        if (item.KCCRecoveryAmount === "" || item.KCCRecoveryAmount === null || item.KCCRecoveryAmount === undefined || isNaN(percentage) || percentage < 0 || percentage > 100 || item.KCCRecoveryAmount == 0) {
            item.MarksObtained = "0.00";
            return;
        }

        if (percentage <= 90) {
            item.MarksObtained = "0.00";
        }
        else if (percentage <= 95) {
            item.MarksObtained = "2.00";
        }
        else if (percentage < 100) {
            item.MarksObtained = "3.00";
        }
        else {
            item.MarksObtained = "4.00";
        }
    };

    $scope.CalculateGCCRecoveryMarks = function (item) {
        var percentage = parseFloat(item.GCCRecoveryAmount);

        if (item.GCCRecoveryAmount === "" || item.GCCRecoveryAmount === null || item.GCCRecoveryAmount === undefined || isNaN(percentage) || percentage < 0 || percentage > 100 || item.GCCRecoveryAmount == 0) {
            item.MarksObtained = "0.00";
        }
        else if (percentage <= 90) {
            item.MarksObtained = "0.00";
        }
        else if (percentage <= 95) {
            item.MarksObtained = "1.00";
        }
        else if (percentage < 100) {
            item.MarksObtained = "2.00";
        }
        else {
            item.MarksObtained = "3.00";
        }
    };

    $scope.CalculateLoanRecoveryMarks = function (item) {
        var percentage = parseFloat(item.LoanRecoveryAmount);

        if (item.LoanRecoveryAmount === "" || item.LoanRecoveryAmount === null || item.LoanRecoveryAmount === undefined || isNaN(percentage) || percentage < 0 || percentage > 100 || item.LoanRecoveryAmount == 0) {
            item.MarksObtained = "0.00";
        }
        else if (percentage <= 90) {
            item.MarksObtained = "0.00";
        }
        else if (percentage <= 95) {
            item.MarksObtained = "1.00";
        }
        else if (percentage < 100) {
            item.MarksObtained = "2.00";
        }
        else {
            item.MarksObtained = "3.00";
        }
    };

    $scope.SetCurrentFY = function () {
        $http.get(SiteUrl + "/Society/GetCurrentFinancialYear")
            .success(function (data) {
                $scope.FY = data[0].CurrentFY;
                $scope.GetSAKPISAODetails($scope.FY);
            })
            .error(function () {
                alert("Unable to load Current Financial Year.");
            });
    };

    $scope.GetUserDetailsBySSO = function () {
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/Society/GetUserDetailsBySSO")
            .success(function (data) {
                $scope.UserDetails = data[0];
                $scope.OfficeId = data[0].OfficeId;
                $scope.GccId = data[0].GccId;
                $scope.PACSName = data[0].PACSNameEn;

                if (!$scope.GccId || parseInt($scope.GccId) === 0) {
                    $scope.IsFormDisabled = true;
                    alert("You cannot fill this form.");
                }
                else {
                    $scope.IsFormDisabled = false;
                }

                $(".se-pre-con").fadeOut("slow");
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
            });
    };

    $scope.GetDistricts = function () {
        $(".se-pre-con").fadeIn("slow");
        $scope.Districts = [];
        return $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=DISTRICT&MasterCode=0").
            success(function (data, status) {
                $(".se-pre-con").fadeOut("slow");
                $scope.Districts = data;
            }).
            error(function (data, status) {
                $(".se-pre-con").fadeOut("slow");
                $scope.Districts = [];
            });
    };

    $scope.GetDetailsByPacs = function () {
        $(".se-pre-con").fadeIn("slow");
        return $http.post(SiteUrl + "/KPI/PacsManagerDetails?ActionType=" + "GetDetail").then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            if (response.data != null && response.data.Result != null && response.data.Result.Data != null && response.data.Result.Data.pacsDetails != null) {
                $scope.pacsDataList = JSON.parse(response.data.Result.Data.pacsDetails);
                if ($scope.pacsDataList != null && $scope.pacsDataList.length > 0) {
                    $scope.pacsDetail = $scope.pacsDataList[0];
                    console.log('$scope.pacsDetail', $scope.pacsDetail)
                    $scope.pacsDetail.GCCLoginId = $("#hdnGCCLoginId").val() ?? 0;
                    $scope.pacsDetail.LoginMappingId = $("#hdnLoginMappingId").val() ?? 0;
                    $scope.GetDistricts();

                    if ($scope.pacsDetail.GCCLoginId != null && $scope.pacsDetail.GCCLoginId != "" && $scope.pacsDetail.GCCLoginId != 0) {
                        $scope.GetSAKPISAODetails();
                    }
                }
                else {
                    $scope.pacsDataList = [];
                }
            }
        }).finally(function () {
            $(".se-pre-con").fadeOut("slow");
        });
    };

    $scope.commonCalculate = function (indicator) {
        $scope.Calculate(indicator);
    };

    $scope.isEPACSDependent = function (indicator) {

        var indicatorId = parseInt(indicator.KPIIndicatorsId);
        if (indicatorId !== 85 && indicatorId !== 86 && indicatorId !== 87) {
            return false;
        }

        let selectedInputType = "";
        let epacs = null;
        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (item) {

                if (parseInt(item.KPIIndicatorsId) === 84) {
                    epacs = item;
                }

            });
        });

        if (!epacs) {
            return false;
        }

        angular.forEach(epacs.Options || [], function (option) {
            if (String(option.KPI_KEYId) === String(epacs.SelectedOption)) {
                selectedInputType = option.InputType;
            }
        });

        if (selectedInputType && selectedInputType === "No") {
            return true;
        }
        return false;
    };

    $scope.setEPACSDependent = function () {
        let epacs = null;
        let selectedInputType = "";
        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (item) {
                if (parseInt(item.KPIIndicatorsId) === 84) {
                    epacs = item;
                }
            });
        });

        if (!epacs) {
            return;
        }
        angular.forEach(epacs.Options || [], function (option) {
            if (String(option.KPI_KEYId) === String(epacs.SelectedOption)) {
                selectedInputType = option.InputType;
            }
        });

        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (indicator) {
                let indicatorId = parseInt(indicator.KPIIndicatorsId);
                if (indicatorId === 85 || indicatorId === 86 || indicatorId === 87) {
                    if (selectedInputType === "No" || selectedInputType == "N/A") {
                        angular.forEach(indicator.Options || [], function (option) {
                            if (option.InputType === "No" || option.InputType === "N/A") {
                                indicator.SelectedOption = option.KPI_KEYId;
                                indicator.MarksObtained = option.Marks;
                            }
                        });
                    }
                }
            });
        });
    };

    $scope.isYesOption = function (indicator) {

        if (!indicator || !indicator.Options || !indicator.SelectedOption) {
            return false;
        }

        var selected = indicator.Options.find(function (option) {
            return String(option.KPI_KEYId) === String(indicator.SelectedOption);
        });

        return selected && String(selected.InputType).trim().toLowerCase() === "yes";
    };

    $scope.isAgricultureColumnVisible = function () {

        if (!$scope.KPIAreas || $scope.KPIAreas.length === 0) {
            return false;
        }

        for (var i = 0; i < $scope.KPIAreas.length; i++) {

            var area = $scope.KPIAreas[i];

            if (area.KPIAreaId == 34 && area.Indicators && area.Indicators.length > 0 && $scope.isYesOption(area.Indicators[0])) {
                return true;
            }
        }

        return false;
    };

    $scope.isOtherActivitiesColumnVisible = function () {

        var area = ($scope.KPIAreas || []).find(function (x) {
            return x.KPIAreaId == 35;
        });

        if (!area || !area.Indicators) {
            return false;
        }

        return area.Indicators.some(function (indicator) {
            return $scope.isYesOption(indicator);
        });
    };

    $scope.isAgricultureInputEnabled = function () {

        var fertilizer = null;

        angular.forEach($scope.KPIAreas || [], function (area) {

            angular.forEach(area.Indicators || [], function (item) {

                if (parseInt(item.KPIIndicatorsId) === 71) {
                    fertilizer = item;
                }

            });

        });

        if (!fertilizer || !fertilizer.SelectedOption) {
            return false;
        }

        var selected = (fertilizer.Options || []).find(function (option) {
            return String(option.KPI_KEYId) === String(fertilizer.SelectedOption);
        });

        return selected && String(selected.InputType).trim().toLowerCase() === "yes";
    };

    $scope.setAgricultureDependent = function () {
        var fertilizer = null;

        angular.forEach($scope.KPIAreas || [], function (area) {
            angular.forEach(area.Indicators || [], function (item) {
                if (parseInt(item.KPIIndicatorsId) === 71) {
                    fertilizer = item;
                }
            });
        });

        if (!fertilizer || !fertilizer.SelectedOption) {
            return;
        }

        var selected = (fertilizer.Options || []).find(function (option) {
            return String(option.KPI_KEYId) === String(fertilizer.SelectedOption);
        });

        if (!selected) return;

        var selectedType = String(selected.InputType).trim().toLowerCase();
        if (selectedType === "no") {
            angular.forEach($scope.KPIAreas || [], function (area) {
                angular.forEach(area.Indicators || [], function (item) {
                    var id = parseInt(item.KPIIndicatorsId);
                    if (id === 72 || id === 73 || id === 74 || id === 87) {
                        var noOption = (item.Options || []).find(function (option) {
                            return String(option.InputType).trim().toLowerCase() === "no";
                        });

                        if (noOption) {
                            item.SelectedOption = String(noOption.KPI_KEYId);
                            item.MarksObtained = noOption.Marks;
                        }
                    }
                });
            });
        }
    };

    $scope.isMembershipCalculate = function (item) {

        if (!item) return;

        var previous = parseFloat(item.MembershipPrevious);
        var current = parseFloat(item.MembershipCurrent);

        if (item.MembershipPrevious !== "" && item.MembershipPrevious != null && item.MembershipCurrent !== "" && item.MembershipCurrent != null && !isNaN(previous) && !isNaN(current) && previous > 0) {
            var percentage = ((current - previous) / previous) * 100;
            item.MembershipDifference = percentage.toFixed(2);
        }
        else {
            item.MembershipDifference = "";
        }

        var weightedMarks = parseFloat(item.WeightedMarks) || 0;

        if (isNaN(previous) || previous <= 0 || isNaN(current)) {
            item.MarksObtained = "0.00";
        }
        else {
            var percentage = ((current - previous) / previous) * 100;
            var result = 0;
            if (percentage >= 5) {
                result = weightedMarks;
            }
            else {
                result = Math.max(0, (percentage / 5) * weightedMarks);
            }

            item.MarksObtained = Math.min(result, weightedMarks).toFixed(2);
        }

        $scope.CalculateTotalLoaneeNumber();
        return item.MarksObtained;
    };

    $scope.CalculateTotalLoaneeNumber = function () {

        var membership = null;
        var loanee = null;

        angular.forEach($scope.KPIAreas || [], function (area) {
            angular.forEach(area.Indicators || [], function (item) {
                if (parseInt(item.KPIIndicatorsId) === 55) {
                    membership = item;
                }

                if (parseInt(item.KPIIndicatorsId) === 56) {
                    loanee = item;
                }
            });
        });

        if (!membership || !loanee) return;

        var currentMembers = parseFloat(membership.MembershipCurrent);
        var totalLoanee = parseFloat(loanee.TotalLoaneeMember);

        if (isNaN(currentMembers) || currentMembers <= 0 || loanee.TotalLoaneeMember === "" || loanee.TotalLoaneeMember == null || isNaN(totalLoanee)) {
            loanee.IncrementPercentage = "";
            loanee.MarksObtained = "0.00";
            loanee.SelectedOption = null;
            return;
        }

        var percentage = (totalLoanee / currentMembers) * 100;

        loanee.IncrementPercentage = percentage.toFixed(2);

        var marks = 0;

        if (percentage > 50) {
            marks = 2;
        }
        else if (percentage > 25) {
            marks = 1;
        }

        loanee.MarksObtained = marks.toFixed(2);

        var selectedOption = (loanee.Options || []).find(function (option) {
            return parseFloat(option.Marks) === marks;
        });

        loanee.SelectedOption = selectedOption ? String(selectedOption.KPI_KEYId) : null;
    };

    $scope.isShareCapitalCalculate = function (item) {

        if (!item) return;

        var previous = parseFloat(item.ShareCapitalPrevious);
        var current = parseFloat(item.ShareCapitalCurrent);

        if (item.ShareCapitalPrevious !== "" && item.ShareCapitalPrevious != null && item.ShareCapitalCurrent !== "" && item.ShareCapitalCurrent != null && !isNaN(previous) && !isNaN(current) && previous > 0) {
            var percentage = ((current - previous) / previous) * 100;
            item.ShareCapitalDifference = percentage.toFixed(2);
        }
        else {
            item.ShareCapitalDifference = "";
        }

        var weightedMarks = parseFloat(item.WeightedMarks) || 0;

        if (isNaN(previous) || previous <= 0 || isNaN(current)) {
            item.MarksObtained = "0.00";
            return "0.00";
        }

        var percentage = ((current - previous) / previous) * 100;

        var result = 0;

        if (percentage >= 5) {
            result = weightedMarks;
        }
        else {
            result = (percentage / 5) * weightedMarks;
            if (result < 0) {
                result = 0;
            }
        }

        if (result > weightedMarks) {
            result = weightedMarks;
        }

        item.MarksObtained = result.toFixed(2);

        return item.MarksObtained;
    };

    $scope.isLandAvailableYes = function () {
        var land = null;

        angular.forEach($scope.KPIAreas || [], function (area) {
            angular.forEach(area.Indicators || [], function (item) {
                if (parseInt(item.KPIIndicatorsId, 10) === 51) {
                    land = item;
                }
            });
        });

        if (!land || !land.SelectedOption) {
            return false;
        }

        var selected = (land.Options || []).find(function (option) {
            return String(option.KPI_KEYId) === String(land.SelectedOption);
        });

        return selected && String(selected.InputType).trim().toLowerCase() === "yes";
    };

    $scope.getVisibleIndicatorCount = function (area) {

        if (!area || !area.Indicators) {
            return 0;
        }

        var count = 0;

        angular.forEach(area.Indicators, function (indicator) {
            if (!$scope.isLandAvailableYes() && (parseInt(indicator.KPIIndicatorsId, 10) === 204 || $scope.isGodownIndicator(indicator))) {
                return;
            }

            count++;
        });

        return count;
    };

    $scope.isGodownIndicator = function (indicator) {
        return String(indicator.KPIIndicators || "").trim().toLowerCase() === "Capacity of Godown (in MT)";
    };

    $scope.LandAvailabilityChanged = function () {
        if (!$scope.isLandAvailableYes()) {
            angular.forEach($scope.KPIAreas || [], function (area) {
                angular.forEach(area.Indicators || [], function (indicator) {
                    if (parseInt(indicator.KPIIndicatorsId, 10) === 204) {
                        indicator.NoGodown = null;
                    }

                    if ($scope.isGodownIndicator(indicator)) {
                        indicator.SelectedOption = null;
                        indicator.MarksObtained = "0.00";
                    }
                });
            });
        }
    };

    $scope.isGodownSelected = function () {
        var godown = null;

        angular.forEach($scope.KPIAreas || [], function (area) {
            angular.forEach(area.Indicators || [], function (item) {
                if ($scope.isGodownIndicator(item)) {
                    godown = item;
                }
            });
        });

        return !!(godown && godown.SelectedOption);
    };

    $scope.LimitRecoveryPercentage = function (item, property) {
        var value = item[property];

        if (value === null || value === undefined || value === "") {
            item.MarksObtained = "0.00";
            return;
        }

        var percentage = parseFloat(value);

        if (isNaN(percentage) || percentage < 0) {
            item[property] = 0;
        }
        else if (percentage > 100) {
            item[property] = 100;
        }

        if (item.KPIIndicatorsId == 63) {
            $scope.CalculateKCCRecoveryMarks(item);
        }
        else if (item.KPIIndicatorsId == 64) {
            $scope.CalculateGCCRecoveryMarks(item);
        }
        else if (item.KPIIndicatorsId == 65) {
            $scope.CalculateLoanRecoveryMarks(item);
        }
    };

    $scope.CalculateProfitLastYearMarks = function (indicator) {
        if (!indicator) return;

        var amount = parseFloat(indicator.ProfitLastYearAmount) || 0;

        if (amount <= 0) {
            indicator.MarksObtained = "0.00";
        }
        else if (amount <= 100000) {
            indicator.MarksObtained = "1.00";
        }
        else if (amount <= 250000) {
            indicator.MarksObtained = "2.00";
        }
        else {
            indicator.MarksObtained = "3.00";
        }
    };

    $scope.CalculateOtherThanKccLoanMarks = function (indicator) {
        var amount = Number(indicator.OtherThanKccLoanDisAmount) || 0;

        if (amount <= 0) {
            indicator.MarksObtained = "0.00";
        }
        else if (amount <= 10) {
            indicator.MarksObtained = "1.00";
        }
        else {
            indicator.MarksObtained = "2.00";
        }
    };

    $scope.LimitNoOfGodown = function (indicator) {
        var value = Number(indicator.NoGodown);

        if (value > 9) {
            indicator.NoGodown = 9;
        }
        else if (value < 0) {
            indicator.NoGodown = 0;
        }
    };

    $scope.CalculateAGMMarks = function (indicator) {

        if (!indicator.AGMConvenedDate) {
            indicator.MarksObtained = 0;
            return;
        }

        var agmDate = new Date(indicator.AGMConvenedDate);
        var deadline = new Date(agmDate.getFullYear(), 8, 30);

        agmDate.setHours(0, 0, 0, 0);

        if (agmDate <= deadline) {
            indicator.MarksObtained = "2.00";
        } else {
            indicator.MarksObtained = "0.00";
        }
    };

    $scope.isAuditCompletedYes = function (indicator) {

        if (!indicator || !indicator.SelectedOption) {
            return false;
        }

        var selectedOption = (indicator.Options || []).find(function (option) {
            return String(option.KPI_KEYId) === String(indicator.SelectedOption);
        });

        return selectedOption && String(selectedOption.InputType).trim().toLowerCase() === "yes";
    };

    $scope.isBODMeetingDate = function (indicator) {

        if (!indicator || !indicator.SelectedOption) {
            return false;
        }

        var selectedOption = (indicator.Options || []).find(function (option) {
            return String(option.KPI_KEYId) === String(indicator.SelectedOption);
        });

        return selectedOption && String(selectedOption.InputType).trim().toLowerCase() === "yes";
    };

    $scope.onAGMOptionChange = function (indicator) {

        if (!$scope.isYesOption(indicator)) {
            indicator.AGMFinancialId = "";
            indicator.AGMConvenedDate = null;
        }

    };

    $scope.SetBODDateRange = function (indicator) {

        var today = new Date();

        today.setHours(0, 0, 0, 0);

        var currentMonth = today.getMonth(); // 0-based
        var currentYear = today.getFullYear();

        var currentQuarterStart;
        var previousQuarterStart;

        // Q1: April - June
        if (currentMonth >= 3 && currentMonth <= 5) {
            currentQuarterStart = new Date(currentYear, 3, 1);
            previousQuarterStart = new Date(currentYear - 1, 0, 1);
        }

        // Q2: July - September
        else if (currentMonth >= 6 && currentMonth <= 8) {
            currentQuarterStart = new Date(currentYear, 6, 1);
            previousQuarterStart = new Date(currentYear, 3, 1);
        }

        // Q3: October - December
        else if (currentMonth >= 9 && currentMonth <= 11) {
            currentQuarterStart = new Date(currentYear, 9, 1);
            previousQuarterStart = new Date(currentYear, 6, 1);
        }

        // Q4: January - March
        else {
            currentQuarterStart = new Date(currentYear, 0, 1);
            previousQuarterStart = new Date(currentYear - 1, 9, 1);
        }

        // Previous quarter start date
        indicator.MinBODDate = formatDate(previousQuarterStart);

        // Today's date (no future date allowed)
        indicator.MaxBODDate = formatDate(today);

        function formatDate(date) {
            var year = date.getFullYear();
            var month = ('0' + (date.getMonth() + 1)).slice(-2);
            var day = ('0' + date.getDate()).slice(-2);
            return year + '-' + month + '-' + day;
        }
    };

    $scope.disabledBODDate = function (date, mode, indicator) {

        if (mode !== 'day')
            return false;

        var selectedDate = new Date(date.getFullYear(), date.getMonth(), date.getDate());

        var today = new Date();
        today.setHours(0, 0, 0, 0);
        return selectedDate > today;
    };

    $scope.onBODOptionChange = function (indicator) {
        if ($scope.isYesOption(indicator)) {
            $scope.SetBODDateRange(indicator);
        } else {

            indicator.BODMeetingDate = null;
            indicator.MarksObtained = "0.00";
        }
    };

    $scope.CalculateBODMarks = function (indicator) {

        if (!indicator.BODMeetingDate) {
            indicator.MarksObtained = 0;
            return;
        }

        var today = new Date();
        today.setHours(0, 0, 0, 0);

        var selectedDate = new Date(indicator.BODMeetingDate);
        selectedDate.setHours(0, 0, 0, 0);

        var month = today.getMonth();
        var year = today.getFullYear();

        var previousQuarterStart;

        // Q1: April - June
        if (month >= 3 && month <= 5) {
            previousQuarterStart = new Date(year, 0, 1);
        }

        // Q2: July - September
        else if (month >= 6 && month <= 8) {
            previousQuarterStart = new Date(year, 3, 1);
        }

        // Q3: October - December
        else if (month >= 9 && month <= 11) {
            previousQuarterStart = new Date(year, 6, 1);
        }

        // Q4: January - March
        else {
            previousQuarterStart = new Date(year - 1, 9, 1);
        }

        var maxDate = new Date(today.getFullYear(), today.getMonth(), 0);

        if (selectedDate >= previousQuarterStart && selectedDate <= maxDate) {
            indicator.MarksObtained = "1.00";
        } else {
            indicator.MarksObtained = "0.00";
        }
    };

    $scope.ViewPACS = function (pacs) {
        if (!pacs || !pacs.PACS_ID) {
            alert("Invalid PACS selected.");
            return;
        }

        $scope.IsPACSSelected = true;
        $scope.pacsDetail.PACS_ID = pacs.PACS_ID;
        $scope.pacsDetail.PacsName = pacs.PACSNameEn;
        $scope.pacsDetail.OfficeId = pacs.OfficeId;
        $scope.BranchGetKPIResult();
    };

    $scope.ApproveKPI = function () {
        if (!confirm("Are you sure you want to approve this PACS KPI?")) {
            return;
        }

        var params = { pacsId: $scope.pacsDetail.PACS_ID, branchId: $scope.BranchId, month: $scope.PreviousMonthId };
        $http.get(SiteUrl + "/KPI/ApproveKPI", { params: params }).then(function (response) {
            var result = response.data;
            if (typeof result === "string") {
                result = JSON.parse(result);
            }
            if (result && result.length > 0) {
                $scope.StatusId = 2;
                $scope.IsFormDisabled = true;
                alert("PACS KPI Approved Successfully.");

            } else {
                alert("Unable to approve KPI.");
            }

        }, function (error) {
            console.log(error);
            alert("Something went wrong while approving KPI.");
        });
    };


    $scope.ShowRevertRemark = false;
    $scope.RevertRemark = "";

    $scope.RevertKPI = function (RevertRemark) {

        if (!RevertRemark || !RevertRemark.trim()) {
            alert("Please enter revert remark.");
            return;
        }

        var params = { pacsId: $scope.pacsDetail.PACS_ID, branchId: $scope.BranchId, month: $scope.PreviousMonthId, revertRemark: RevertRemark };
        $http.get(SiteUrl + "/KPI/RevertKPI", { params: params }).then(function (response) {
            var result = response.data;
            if (typeof result === "string") {
                result = JSON.parse(result);
            }
            if (result && result.length > 0) {
                $scope.StatusId = 3;
                $scope.IsFormDisabled = true;
                $scope.ShowRevertRemark = false;
                alert("PACS KPI Reverted Successfully.");
            } else {
                alert("Unable to revert KPI.");
            }
        }, function (error) {
            console.log(error);
            alert("Something went wrong while reverting KPI.");
        });
    };

    $scope.OpenRevertRemark = function () {
        $scope.ShowRevertRemark = true;
        $scope.RevertRemark = "";
    };

    $scope.CloseRevertRemark = function () {
        $scope.ShowRevertRemark = false;
        $scope.RevertRemark = "";
    };

    $scope.SetKPIDateLabels = function () {
        var today = new Date();
        var currentFYStartYear = today.getMonth() >= 3 ? today.getFullYear() : today.getFullYear() - 1;
        var previousFYStartYear = currentFYStartYear - 1;
        $scope.PreviousYearLabel = previousFYStartYear + "-" + String(previousFYStartYear + 1).slice(-2);
        var monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
        $scope.CurrentMonthLabel = monthNames[today.getMonth()] + " " + today.getFullYear();
    };

    $scope.SetKPIDateLabels();


    //$scope.DashboardData = function (ActId, SocietyTypeId, ClassId) {
    //    $(".se-pre-con").fadeIn("slow");
    //    $http.post(SiteUrl + "/KPI/CitizenDashboardDataWithDepartmentUser", {
    //        "ActId": ActId == undefined ? 0 : parseInt(ActId),
    //        "SocietyTypeId": SocietyTypeId == undefined ? 0 : parseInt(SocietyTypeId),
    //        "ClassId": ClassId == undefined ? 0 : parseInt(ClassId)
    //    }).success(function (data, status) {
    //        $scope.TableData = data.filter(x => x.IsObjection == false);
    //        $scope.SocietyDataList = $scope.TableData;
    //        $scope.SocietyList = $scope.SocietyDataList;
    //        console.log('$scope.SocietyList', $scope.SocietyList);
    //        $(".se-pre-con").fadeOut("slow");
    //        if ($scope.SocietyDataList.length == 1) {
    //            $scope.pacsDetail.SocietyID = $scope.SocietyDataList[0].SocietyID.toString();
    //            $scope.OnSocietyChange();
    //            $scope.IsSocietyDisabled = true;
    //        } else {
    //            //$scope.pacsDetail.SocietyID = "";
    //            //$scope.pacsDetail.RegistrationNo = "";
    //            //$scope.IsSocietyDisabled = false;
    //            ////$scope.godown.ApplicantName = "";
    //            //$scope.district_MemberAdd = "";
    //            //$scope.ddlblocki_MemberAdd = "";
    //            //$scope.ddlGP_MemberAdd = "";
    //            //$scope.ddlVillage_MemberAdd = "";

    //            if (!$scope.pacsDetail.SocietyID) {

    //                $scope.pacsDetail.SocietyID = "";
    //                $scope.pacsDetail.RegistrationNo = "";
    //                $scope.IsSocietyDisabled = false;

    //                $scope.district_MemberAdd = "";
    //                $scope.ddlblocki_MemberAdd = "";
    //                $scope.ddlGP_MemberAdd = "";
    //            }
    //        }
    //    }).error(function (data, status) {
    //        $(".se-pre-con").fadeOut("slow");
    //        $scope.TableData = [];
    //        $scope.SocietyList = [];
    //    });
    //};



    $scope.DashboardData = function (ActId, SocietyTypeId, ClassId) {
        $(".se-pre-con").fadeIn("slow");

        $http.post(SiteUrl + "/KPI/CitizenDashboardDataWithDepartmentUser", {
            "ActId": ActId == undefined ? 0 : parseInt(ActId),
            "SocietyTypeId": SocietyTypeId == undefined ? 0 : parseInt(SocietyTypeId),
            "ClassId": ClassId == undefined ? 0 : parseInt(ClassId)
        }).success(function (data, status) {

            $scope.TableData = data.filter(x => x.IsObjection == false);
            $scope.SocietyDataList = $scope.TableData;
            $scope.SocietyList = $scope.SocietyDataList;
           /* $scope.SocietyList = $scope.SocietyList.filter(x => x.SocietyId !== 10118);*/

            console.log('$scope.SocietyList', $scope.SocietyList);

            $(".se-pre-con").fadeOut("slow");

            // CASE 1: Only one society available
            if ($scope.SocietyDataList.length == 1) {

                $scope.pacsDetail.SocietyID =
                    String($scope.SocietyDataList[0].SocietyID);

                $scope.OnSocietyChange();
                $scope.IsSocietyDisabled = true;

            }
            // CASE 2: Multiple societies available
            else {

                // Saved Society already exists
                if ($scope.pacsDetail.SocietyID &&
                    $scope.pacsDetail.SocietyID != "0") {

                    var savedSociety = $scope.SocietyDataList.find(function (x) {
                        return String(x.SocietyID) ==
                            String($scope.pacsDetail.SocietyID);
                    });

                    if (savedSociety) {
                        $scope.pacsDetail.SocietyID =
                            String(savedSociety.SocietyID);

                        $scope.OnSocietyChange();
                        $scope.IsSocietyDisabled = true;
                    }
                    else {
                        $scope.IsSocietyDisabled = false;
                    }

                }
                // No saved Society: allow selection
                else {

                    $scope.pacsDetail.SocietyID = "";
                    $scope.pacsDetail.RegistrationNo = "";
                    $scope.IsSocietyDisabled = false;

                    $scope.district_MemberAdd = "";
                    $scope.ddlblocki_MemberAdd = "";
                    $scope.ddlGP_MemberAdd = "";
                    $scope.ddlVillage_MemberAdd = "";
                }
            }

        }).error(function (data, status) {

            $(".se-pre-con").fadeOut("slow");
            $scope.TableData = [];
            $scope.SocietyList = [];

        });
    };



    $scope.OnSocietyChange = function () {
        debugger;
        $scope.district_MemberAdd = "";
        $scope.ddlblocki_MemberAdd = "";
        $scope.ddlGP_MemberAdd = "";
        $scope.ddlVillage_MemberAdd = "";


        if (!$scope.SocietyDataList || $scope.SocietyDataList.length == 0) {
            console.warn("SocietyDataList is empty");
            return;
        }
        

        var row = $scope.SocietyDataList.find(function (x) {
            return x.SocietyID.toString() === $scope.pacsDetail.SocietyID.toString();
        });

        console.log('row', row);

        if (!row) {
            console.warn("No matching society found for ID:", $scope.pacsDetail.SocietyID);
            return;
        }

        var missingFields = [];

        if (!row.DISTRICT_ID)
            missingFields.push("District");

        if (!row.BLOCK_ID)
            missingFields.push("Block");

        if (!row.GP_ID)
            missingFields.push("Gram Panchayat");

        if (!row.VILLAGE_ID)
            missingFields.push("Village");

        if (!row.PresidentName || row.PresidentName.trim() === "")
            missingFields.push("President Name");

        //if (missingFields.length > 0) {

        //    alert(
        //        _language == 'en-us' ? "Before filling the form, please update Society Profile.\n\nMissing: " + missingFields.join(", ") : "फॉर्म भरने से पहले कृपया सोसायटी प्रोफाइल अपडेट करें।\n\nअनुपलब्ध विवरण: " + missingFields.join(", ")
        //    );

        //    $scope.pacsDetail.SocietyID = "";

        //    return;
        //}

        $scope.pacsDetail.SocietyID = row.SocietyID.toString();
        //$scope.godown.ApplicantName = row.PresidentName;
        $scope.UralUrban = "2";
       // $scope.district_MemberAdd = row.DISTRICT_ID.toString();
        $scope.pacsDetail.RegistrationNo = row.RegistrationNo;

        $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=PANCHAYATSAMITY&MasterCode=" + row.DISTRICT_ID)
            .success(function (blockData) {
                $scope.BlockDataList = blockData;
                $scope.ddlblocki_MemberAdd = row.BLOCK_ID + '';
                if ($scope.district_MemberAdd != "" && $scope.district_MemberAdd != 0) {
                    $scope.getAssemblyByDistrict($scope.district_MemberAdd);
                }
                $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=GRAMPANCHAYAT&MasterCode=" + row.BLOCK_ID).success(function (gpData) {
                    $scope.GramPancyatList = gpData;
                    $scope.ddlGP_MemberAdd = row.GP_ID.toString();
                    $http.get(SiteUrl + "/Master/GetMasterData/?MasterType=Village&MasterCode=" + row.GP_ID).success(function (villageData) {
                        $scope.VillageList = villageData;
                        $scope.ddlVillage_MemberAdd = row.VILLAGE_ID.toString();
                    }).error(function () {
                        $scope.VillageList = [];
                    });
                }).error(function () {
                    $scope.GramPancyatList = [];
                });
            }).error(function () {
                $scope.BlockDataList = [];
            });
    };

    $scope.OnPageLoad();

});
KPIForPacsMod.directive('maxValue', function () {
    return {
        restrict: 'A', require: 'ngModel', link: function (scope, element, attrs, ngModelCtrl) {
            var maxNo = parseFloat(attrs.maxValue);
            element.on('input', function () {
                var disbursedAmt = element.val();
                if (disbursedAmt === '') {
                    return;
                }

                var loanAmt = parseFloat(disbursedAmt);
                if (loanAmt > maxNo) {
                    element.val(maxNo);
                    scope.$apply(function () {
                        ngModelCtrl.$setViewValue(maxNo);
                    });
                }
            });

            scope.$on('$destroy', function () {
                element.off('input');
            });
        }
    };
});

KPIForPacsMod.directive('numberOnly', function () {
    return {
        restrict: 'A',
        require: 'ngModel',
        link: function (scope, element, attrs, ngModelCtrl) {

            element.on('input', function () {
                var value = element.val();

                var hasDecimal = value.indexOf('.') !== -1;

                if (hasDecimal) {
                    value = value.split('.')[0];
                    element.val(value);
                    ngModelCtrl.$setViewValue(value);
                    ngModelCtrl.$render();
                }

                scope.$applyAsync(function () {
                    scope.decimalError = hasDecimal;
                });
            });

            scope.$on('$destroy', function () {
                element.off('input');
            });
        }
    };
});

