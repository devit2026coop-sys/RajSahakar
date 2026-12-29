var CooperativeSocietyFormModule = angular.module("ApplicationDCCBKPIModule", ['angularUtils.directives.dirPagination']);
CooperativeSocietyFormModule.controller("CooperativeDCCBKPIFormCont", function ($rootScope, $scope, $http) {
    $scope.requestData = {};
    $scope.IsKPIExpired = false;
    $scope.IsExpiryAlertShown = false;
    $scope.ShowKPIForm = false;

    $scope.DCCBkpiModel = $scope.DCCBkpiModel || {};
    $scope.DCCBkpiModel.LoanBankID = "";
    $scope.OnPageLoad = function () {
        $scope._language = _language;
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

        };

        var officeId = $('#hdnOfficeId').val();
        var ccbid = $('#hdnGccId').val();
        $scope.DCCBkpiModel.LoanBankID = ccbid;
        $scope.SetCurrentFY();
        $scope.SetPreviousMonth();

    }


    //$scope.GetKPIValidationDate = function () {

    //    $http.get(SiteUrl + "/KPI/GetKPIValidationDate", {
    //        params: { kpiFor: "UpbhoktaBhandars" }
    //    }).success(function (data) {

    //        if (data && data.length > 0) {

    //            $scope.ValidateEntryDate = parseInt(data[0].ValidateEntryDate);

    //            var currentDay = new Date().getDate();

    //            if (currentDay <= $scope.ValidateEntryDate) {
    //                $scope.IsEntryAllowed = true;
    //            } else {
    //                $scope.IsEntryAllowed = false;
    //            }

    //        } else {
    //            $scope.IsEntryAllowed = false;
    //        }

    //    }).error(function (err) {
    //        console.log(err);
    //    });
    // };


    $scope.BranchList = [];

    $scope.DCCBBranchList = function () {
        var ccbIds = $scope.DCCBkpiModel.LoanBankID;
        $scope.DCCBkpiModel.BranchID = null;
        $scope.BranchList = [];
        if (!ccbIds) {
            return;
        }

        $http.get(SiteUrl + "/KPI/GetBranchListByMD", {
            params: { CCBId: ccbIds }
        }).then(function (response) {
            $scope.BranchList = response.data || [];
        }, function (error) {
            console.log("Error fetching branch list:", error);
        });
    };


    $scope.LoanBankList = function () {
        $http.post(SiteUrl + "/GopalCreditCard/Get_CCBList/?id=0").
            success(function (data, status) {
                $scope.BankMasterList = data;
                var districtid = $('#hdnDistrictId').val();
                var levelid = $('#hdnLevelIdId').val();
                var ccbObj = $scope.BankMasterList.filter(function (x) { return x.DistrictId == districtid; })[0];
                var CCBId = ccbObj ? ccbObj.CCBId : null;
                // Bank login
                if (levelid == "7" && districtid) {
                    $scope.IsBankFreezed = true;
                    $scope.DCCBkpiModel.LoanBankID = CCBId.toString();
                }
                else {
                    $scope.IsBankFreezed = false;
                }
            }).
            error(function (data, status) {
                $scope.BankMasterList = [];
            });
    };

    $scope.Calculate = function (indicator) {

        if (indicator.SelectedOption) {
            indicator.MarksObtained = indicator.SelectedOption.marks;
        }
        //else {
        //    indicator.MarksObtained = 0;
        //}

        //if (indicator.Target > 0 && indicator.Achievement > 0) {
        //    indicator.Progress = ((indicator.Achievement / indicator.Target) * 100).toFixed(2);
        //}
        //else {
        //    indicator.Progress = 0;
        //}
    };

    $scope.GetSAKPISAODetails = function () {
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/KPI/GetDCCBBranchKPIDetails")
            .success(function (data) {
                $scope.KPIData = data;
                $scope.KPIAreas = [];

                angular.forEach($scope.KPIData, function (item) {
                    var area = null;

                    for (var i = 0; i < $scope.KPIAreas.length; i++) {
                        if ($scope.KPIAreas[i].KPIAreaId == item.KPIAreaId) {
                            area = $scope.KPIAreas[i];
                            break;
                        }
                    }

                    if (area == null) {
                        area = { KPIAreaId: item.KPIAreaId, KPIArea: item.KPIArea, Indicators: [] };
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
                            KPIIndicators: item.KPIIndicators,
                            WeightedMarks: item.WeightedMarks,
                            Target: item.KPIIndicatorsTarget,
                            Achievement: item.KPIIndicatorsAchievement,
                            Progress: item.ProgressPercentage || "",
                            MarksObtained: item.MarksObtained || "",
                            IsApplicable: "true",
                            Options: []
                        };

                        area.Indicators.push(indicator);
                    }

                    indicator.Options.push({
                        KPI_KEYId: Number(item.KPI_MarksId),
                        InputType: item.inputtype,
                        Marks: item.marks
                    });
                });

                $scope.GetKPIResult();

                $(".se-pre-con").fadeOut("slow");
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
                $scope.KPIAreas = [];
            });
    };

    $scope.IsUpdate = false;


    $scope.GetKPIResult = function () {

        $http.get(SiteUrl + "/KPI/GetKPIDetails", {
            params: { FY: $scope.FY, officeId: 0, month: $scope.PreviousMonthId, kpiFor: "DCCBBranch", DistrictId: 0, LoanBankId: $scope.DCCBkpiModel.LoanBankID, CCBBranchId: $scope.DCCBkpiModel.BranchID }
        }).success(function (data) {
            var resultData = [];

            if (Array.isArray(data)) {
                resultData = data;
            }
            else if (data && Array.isArray(data.Data)) {
                resultData = data.Data;
            }
            else if (data && Array.isArray(data.data)) {
                resultData = data.data;
            }

            if ($scope.RoleId == 10224) { // this roleid of MD
                // Always show Save for RoleId 10224
                $scope.IsUpdate = false;
            }
            else if ($scope.RoleId == 10226) { // this roleid of MD Branch

                var hasAchievement = resultData.some(function (x) {
                    return x.KPIIndicatorsAchivement != null && x.KPIIndicatorsAchivement !== "";
                });

                $scope.IsUpdate = hasAchievement;

            }
            else {
                $scope.IsUpdate = false;
            }

            angular.forEach($scope.KPIAreas, function (area) {
                angular.forEach(area.Indicators, function (indicator) {
                    var dbItem = null;

                    indicator.SelectedOption = "";

                    angular.forEach(resultData, function (x) {
                        if (Number(x.KPIIndicatorsId) === Number(indicator.KPIIndicatorsId)) {
                            dbItem = x;
                        }
                    });

                    if (dbItem) {
                        indicator.Target = parseFloat(dbItem.KPIIndicatorsTarget);
                        indicator.Achievement = parseFloat(dbItem.KPIIndicatorsAchivement);
                        indicator.Progress = dbItem.ProgressPercentage;
                        indicator.MarksObtained = dbItem.MarksObtained;
                        if (dbItem.Packs_KPI_MarksId != null && dbItem.Packs_KPI_MarksId !== "") {
                            indicator.SelectedOption = Number(dbItem.Packs_KPI_MarksId);
                        }
                        if (dbItem.IsApplicable !== null && dbItem.IsApplicable !== undefined && dbItem.IsApplicable !== "") {

                            var applicableValue = String(dbItem.IsApplicable).toLowerCase();
                            indicator.IsApplicable = (applicableValue === "true" || applicableValue === "1" || applicableValue === "yes") ? "true" : "false";

                        }
                        else {
                            indicator.IsApplicable = "true";
                        }
                    }

                    if (!dbItem) {
                        indicator.IsApplicable = "true";
                    }

                    $scope.SetDefaultTarget(indicator);
                });
            });

            $scope.$applyAsync();

        }).error(function (err) {
            console.log("GetKPIDetails Error:", err);
        });

    };

    $scope.Calculate = function (indicator) {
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
            indicator.MarksObtained = 0;
        }
    };

    $scope.YesNoKPIIds = [1307, 1322, 1328, 1333];

    $scope.IsDropdownKPI = function (id) {
        return $scope.YesNoKPIIds.indexOf(Number(id)) !== -1;
    };

    //$scope.IsProfitLossKPI = function (kpiIndicatorId) {
    //    return parseInt(kpiIndicatorId) === 1322;
    //};

    $scope.Calculates = function (item) {

        var target = parseFloat(item.Target) || 0;
        var achievement = parseFloat(item.Achievement) || 0;
        var weightedMarks = parseFloat(item.WeightedMarks) || 0;
        var allowedIds = [1307, 1322, 1328, 1333];

        var isAllowed = allowedIds.includes(Number(item.KPIIndicatorsId));

        if (target === 0 && achievement === 0) {
            item.Progress = "0.00";
            item.MarksObtained = "0.00";
            return;
        }

        if (target === 0 && !isAllowed) {
            item.Progress = "0.00";
            item.MarksObtained = "0.00";
            return;
        }

        if (target === 0 && isAllowed) {
            item.Progress = "0.00";
            item.MarksObtained = weightedMarks.toFixed(2);
            return;
        }

        // Progress maximum 100%
        var progress = (achievement / target) * 100;
        progress = Math.min(Math.max(progress, 0), 100);
        item.Progress = progress.toFixed(2);
        var calculatedMarks = (progress * weightedMarks) / 100;
        calculatedMarks = Math.min(calculatedMarks, weightedMarks);
        calculatedMarks = Math.max(calculatedMarks, 0);
        item.MarksObtained = calculatedMarks.toFixed(2);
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

    $scope.SaveKPIResult = function () {
        $scope.SaveData = [];
        var isValid = true;
        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (item) {

                var optionBasedKPIIds = [1307, 1322, 1328, 1333]; //(this kpi id of dropdown)

                if (optionBasedKPIIds.includes(Number(item.KPIIndicatorsId))) {
                    if (item.IsApplicable === undefined || item.IsApplicable === null || String(item.IsApplicable).trim() === "") {
                        toastr.error("Please select option for: " + item.KPIIndicators);
                        isValid = false;
                        return;
                    }
                }
                else if (item.KPIIndicatorsId) {
                    if (item.Target === undefined || item.Target === null || String(item.Target).trim() === "") {
                        toastr.error("Please enter a valid Achievement for: " + item.KPIIndicators);
                        isValid = false;
                        return;
                    }
                }
                else {
                    if (item.IsApplicable === undefined || item.IsApplicable === null || String(item.IsApplicable).trim() === "") {
                        toastr.error("Please select option for: " + item.KPIIndicators);
                        isValid = false;
                        return;
                    }
                }

                $scope.SaveData.push({
                    FY: $scope.FY,
                    Month: $scope.PreviousMonthId,
                    KPIFor: "DCCBBranch",
                    OfficeId: 0,
                    CCBBranchId: $scope.DCCBkpiModel.BranchID || 0,
                    KPIIndicatorsId: item.KPIIndicatorsId,
                    KPI_MarksId: item.SelectedOption || 0,
                    KPIIndicatorsTarget: item.Target,
                    KPIIndicatorsAchievement: item.Achievement,
                    ProgressPercentage: item.Progress || 0,
                    WeightedMarks: item.WeightedMarks || 0,
                    MarksObtained: item.MarksObtained || 0,
                    IsApplicable: item.IsApplicable
                });
            });
        });

        if (!isValid) {
            return;
        }

        $(".se-pre-con").fadeIn("slow");
        $http.post(SiteUrl + "/KPI/SaveKPIResult", $scope.SaveData).success(function (data) {
            $(".se-pre-con").fadeOut("slow");
            if (data > 0) {
                alert("Record Save Successfully.");
                window.location.reload();
            }
            else {
                toastr.error("Unable to save.");
            }

        }).error(function () {
            $(".se-pre-con").fadeOut("slow");
            toastr.error("Error while saving.");
        });
    };


    $scope.UpdateKPIResult = function () {

        var SaveData = [];
        var isValid = true;

        angular.forEach($scope.KPIAreas, function (area) {
            angular.forEach(area.Indicators, function (item) {

                var optionBasedKPIIds = [1307, 1322, 1328, 1333]; //(this kpi id of dropdown)

                if (optionBasedKPIIds.includes(Number(item.KPIIndicatorsId))) {
                    if (item.SelectedOption === undefined || item.SelectedOption === null || String(item.SelectedOption).trim() === "") {
                        toastr.error("Please select option for: " + item.KPIIndicators);
                        isValid = false;
                        return;
                    }
                }
                else if (item.KPIIndicatorsId) {
                    if (item.Achievement === undefined || item.Achievement === null || String(item.Achievement).trim() === "" || !isFinite(Number(item.Achievement))) {
                        toastr.error("Please enter a valid Achievement for: " + item.KPIIndicators);
                        isValid = false;
                        return;
                    }
                }
                else {
                    if (item.SelectedOption === undefined || item.SelectedOption === null || String(item.SelectedOption).trim() === "") {
                        toastr.error("Please select option for: " + item.KPIIndicators);
                        isValid = false;
                        return;
                    }
                }

                SaveData.push({
                    FY: $scope.FY,
                    Month: $scope.PreviousMonthId,
                    KPIFor: "DCCBBranch",
                    OfficeId: 0,
                    CCBBranchId: $scope.CCBBranchId || 0,
                    KPIIndicatorsId: item.KPIIndicatorsId,
                    KPI_MarksId: item.SelectedOption,
                    KPIIndicatorsTarget: item.Target || 0,
                    KPIIndicatorsAchievement: item.Achievement || 0,
                    ProgressPercentage: item.Progress || 0,
                    WeightedMarks: item.WeightedMarks || 0,
                    MarksObtained: item.MarksObtained || 0,
                    IsApplicable: item.IsApplicable
                });
            });

            if (!isValid)
                return false;
        });

        if (!isValid)
            return;

        $(".se-pre-con").fadeIn("slow");

        $http.post(SiteUrl + "/KPI/SaveKPIResult", SaveData)
            .success(function (data) {
                $(".se-pre-con").fadeOut("slow");
                if (data > 0) {
                    alert("Record Update Successfully.");
                    window.location.reload();
                }
                else {
                    alert("Unable to Update.");
                    window.location.reload();
                }
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
                alert("Error while Update.");
            });
    };

    $scope.FY = "";

    $scope.SetCurrentFY = function () {
        $http.get(SiteUrl + "/Society/GetCurrentFinancialYear")
            .success(function (data) {
                $scope.FY = data[0].CurrentFY;
                $scope.GetUserDetailsBySSO();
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
                $scope.OfficeNameEn = data[0].BranchName;
                $scope.DistrictId = data[0].DistrictId;
                $scope.DistrictName = data[0].DISTRICT_ENG;
                $scope.CCBBranchId = data[0].Branch_ID;
                $scope.CCBId = data[0].CCB_ID;
                console.log('$scope.UserDetails', $scope.UserDetails);
                $scope.RoleId = Number(data[0].RoleId);
                $scope.IsApexBank = $scope.RoleId === 10226;
                $scope.IsCCBMD = $scope.RoleId === 10224;
                $scope.DCCBBranchList($scope.CCBId);
                $scope.GetSAKPISAODetails();
                $(".se-pre-con").fadeOut("slow");
            })
            .error(function () {
                $(".se-pre-con").fadeOut("slow");
            });
    };

    //$scope.KpiExpiredDetails = function () {
    //    $scope.requestData = {
    //        SiteUrl: SiteUrl,
    //        RequireFor: "DCCB"
    //    };
    //    KPIValidateData.GetKPIFormExpiryDetails($http, $scope.requestData, function (data) {
    //        let validData = JSON.parse(data.validData);
    //        if (validData && validData.length > 0) {
    //            $scope.$applyAsync(function () {
    //                $scope.KPIExpiryConfig = validData[0];
    //                $scope.CheckKPIExpiry();
    //            });
    //        }
    //    });
    //};
    //$scope.CheckKPIExpiry = function () {
    //    // District 3: expiry not applicable
    //    //if (Number($scope.PldbDistrictID) === 3) {
    //    //    $scope.IsKPIExpired = false;
    //    //    return;
    //    //}

    //    let config = $scope.KPIExpiryConfig;
    //    if (!config || config.Status !== "Active") {
    //        $scope.IsKPIExpired = false;
    //        return;
    //    }

    //    let validateDate = parseInt(config.ValidateEntryDate, 10);
    //    let validateTime = parseInt(config.ValidateEntryTime, 10);
    //    let now = new Date();
    //    //Configured cutoff: current month, configured day and hour
    //    let cutoffDate = new Date(now.getFullYear(), now.getMonth(), validateDate, validateTime, 0, 0);
    //    $scope.IsKPIExpired = now >= cutoffDate;
    //    if ($scope.IsKPIExpired && !$scope.IsExpiryAlertShown) {
    //        $scope.IsExpiryAlertShown = true;
    //        alert("Time is over. You cannot save or update KPI.");
    //    }
    //};

    $scope.OnLoanBankChange = function () {

        if (!$scope.DCCBkpiModel.BranchID) {
            $scope.ShowKPIForm = false;
            $scope.KPIAreas = [];
            return;
        }

        $scope.ShowKPIForm = true;
        $scope.GetSAKPISAODetails();
    };


    $scope.IsEmptyValue = function (value) {
        return value === undefined ||
            value === null ||
            String(value).trim() === "";
    };

    $scope.ValidateKPI = function (isUpdate) {

        var isValid = true;

        angular.forEach($scope.KPIAreas, function (area) {

            angular.forEach(area.Indicators, function (item) {

                // Skip indicators marked Not Applicable
                if (String(item.IsApplicable).toLowerCase() === "false") {
                    return;
                }

                if (isUpdate) {

                    // UPDATE: Achievement is mandatory
                    if ($scope.IsEmptyValue(item.Achievement)) {

                        toastr.error(
                            "Please enter Achievement for: " +
                            item.KPIIndicators
                        );

                        isValid = false;
                    }

                } else {

                    // SAVE: Target is mandatory
                    if ($scope.IsEmptyValue(item.Target)) {

                        toastr.error(
                            "Please enter Target for: " +
                            item.KPIIndicators
                        );

                        isValid = false;
                    }
                }
            });
        });

        return isValid;
    };


    $scope.SetDefaultTarget = function (item) {

        // Default target for KPI 1258
        if (Number(item.KPIIndicatorsId) === 1258) {

            if (item.Target === null || item.Target === undefined || item.Target === "" || isNaN(parseFloat(item.Target)) || Number(item.Target) === 0) {
                item.Target = 18;
            }
        }

        // IMPORTANT: Dropdown KPIs should not use normal calculation
        if ($scope.IsDropdownKPI(item.KPIIndicatorsId)) {
            if (item.SelectedOption !== null && item.SelectedOption !== undefined && item.SelectedOption !== "") {

                var selected = null;

                angular.forEach(item.Options, function (option) {
                    if (Number(option.KPI_KEYId) === Number(item.SelectedOption)) {
                        selected = option;
                    }
                });

                if (selected) {
                    item.MarksObtained = selected.Marks;
                }
            }

            return;
        }
        $scope.Calculates(item);
    };

    $scope.LimitDecimal = function (item, field) {
        if (item[field] === null || item[field] === undefined) return;

        var value = item[field].toString();

        // Allow only numbers and one decimal point
        value = value.replace(/[^0-9.]/g, '');

        var parts = value.split('.');

        // Remove additional decimal points
        if (parts.length > 2) {
            value = parts[0] + '.' + parts.slice(1).join('');
            parts = value.split('.');
        }

        // Restrict to two decimal places
        if (parts.length === 2) {
            value = parts[0] + '.' + parts[1].substring(0, 2);
        }

        item[field] = value === '' ? null : value;
    };

    $scope.OnPageLoad();

});