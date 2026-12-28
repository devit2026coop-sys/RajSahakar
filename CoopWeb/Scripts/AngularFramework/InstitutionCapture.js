var InstitutionCaptureRole = angular.module("InstitutionCaptureRole", []);

InstitutionCaptureRole.controller("InstitutionCapture", function ($scope, $http, $window) {


    var root = document.getElementById("icForm");
    var url = SiteUrl + "/InstitutionCapture/";

    var requestId = 0;
    var currentId = "", activeType = "";
    var dirty = false;

    var districtId = root.querySelector("#hdnDistrictId").value;

    $scope.ViewOnly = root.querySelector("#hdnViewOnly").value === "1";
    $scope.DirectId = root.querySelector("#hdnSocietyId").value;

    if ($scope.DirectId === "0") {
        $scope.DirectId = "";
    }

    $scope._language = $window._language || "en-us";

    $scope.InstitutionType = "";

    $scope.InstitutionTypes = [];
    $scope.TypeWarning = "";
    $scope.GetInstitutionTypes = function () {
        $http.get(url + "GetInstitutionTypes").then(function (response) {
            var rows = angular.isString(response.data) ? JSON.parse(response.data) : response.data;
            if (!angular.isArray(rows)) throw new Error("Invalid response");
            $scope.InstitutionTypes = rows;
            $scope.TypeWarning = rows.length ? "" : "No institution types available.";
        }).catch(function () {
            $scope.TypeWarning = "Unable to load institution types.";
        });
    };
    $scope.GetInstitutionTypes();

    $scope.PacsList = [];

    $scope.DistrictList = [];

    $scope.FinancialYears = [];

    $scope.Selection = {
        PacsId: "0"
    };
    $scope.district_MemberAdd = "";

    $scope.Saving = false;

    $scope.Loaded = false;

    $scope.Locked = false;

    $scope.institution = {};

    $scope.TblDetails = [];

    $scope.Documents = {};

    $scope.Status = "";

    $scope.ErrorMessage = "";

    $scope.Notice = "";


    // ==========================================
    // 2. Financial Year List
    // ==========================================

    var today = new Date();

    var fy = today.getFullYear() -
        (today.getMonth() < 3 ? 1 : 0);

    for (var year = fy - 1; year >= fy - 15; year--) {

        $scope.FinancialYears.push(
            year + "-" + String(year + 1).slice(-2)
        );
    }


    // ==========================================
    // 3. Reset Form
    // ==========================================

    function collectActivities(finalSubmit, result) {
        for (var i = 0; i < $scope.ActivityList.length; i++) {
            var a = $scope.ActivityList[i], selected = !!a.IsSelected;
            var since = null, other = null;
            if (selected && a.SinceRequired) {
                var field = root.querySelector("#SinceDate_" + a.ActivityId);
                if ((field && field.validity.badInput) || (finalSubmit && !a.SinceDate))
                    return invalid(field, "Enter the Since date for " + a.ActivityName);
                if (a.SinceDate) {
                    var d = a.SinceDate;
                    since = ("0000" + d.getFullYear()).slice(-4) + "-" + ("0" + (d.getMonth() + 1)).slice(-2) + "-" + ("0" + d.getDate()).slice(-2);
                }
            }
            if (selected && a.SpecifyLabel) {
                other = textValue(a.OtherDetails) || null;
                if (finalSubmit && !other)
                    return invalid(root.querySelector("#OtherDetails_" + a.ActivityId), a.SpecifyLabel);
            }
            result.push({ ActivityId: a.ActivityId, IsSelected: selected, SinceDate: since, OtherDetails: other });
        }
        return true;
    }

    function bindActivities(type, rows) {
        if (!angular.isArray(rows)) return false;
        var groups = Object.create(null), seen = Object.create(null);
        $scope.ActivityGroups = [];
        $scope.ActivityList = [];
        $scope.GodownActivity = null;
        angular.forEach(rows, function (a) {
            var key = Number(a.ActivityId);
            if (a.InstitutionType !== type || !(key > 0) || key % 1 || seen[key]) return;
            seen[key] = true;
            if (!groups[a.GroupCode]) {
                groups[a.GroupCode] = {
                    Code: a.GroupCode, Title: a.GroupTitle, Prompt: a.Prompt, Items: []
                };
                $scope.ActivityGroups.push(groups[a.GroupCode]);
            }
            a.SinceRequired = flag(a.SinceRequired) === "Yes";
            a.IsSelected = flag(a.IsSelected) === "Yes";
            a.SinceDate = a.SinceDate ? localDate(a.SinceDate) : null;
            a.OtherDetails = textValue(a.OtherDetails);
            if (flag(a.OpensGodown) === "Yes") $scope.GodownActivity = a;
            $scope.ActivityList.push(a);
            groups[a.GroupCode].Items.push(a);
        });
        return Object.keys(seen).length === rows.length;
    }

    function reset() {
        $scope.ActivityGroups = [];
        $scope.ActivityList = [];
        $scope.GodownActivity = null;

        requestId++;

        currentId = "";

        dirty = false;

        $scope.Loaded = false;

        $scope.Locked = false;

        $scope.institution = {};
        resetCcb();

        $scope.TblDetails = [];

        $scope.Documents = {};

        $scope.Status = "";

        $scope.ErrorMessage = "";

        $scope.Notice = "";
    }

    reset();


    // ==========================================
    // 4. Check Unsaved Changes
    // ==========================================

    function changed(e) {

        if (e.target.closest("#icFields")) {
            dirty = true;
        }
    }

    root.addEventListener("input", changed);

    root.addEventListener("change", changed);

    $scope.$on("$destroy", function () {

        root.removeEventListener("input", changed);

        root.removeEventListener("change", changed);

    });


    function discard() {

        return !dirty ||
            $window.confirm("Discard unsaved changes?");
    }


    // ==========================================
    // 5. Add More Row
    // ==========================================

    $scope.SetGodownCapacity = function (item) {
        item.cap = item.capacityChoice && item.capacityChoice !== "other"
            ? Number(item.capacityChoice) : null;
    };

    $scope.AddMoreRow = function () {
        if ($scope.ViewOnly) return;

        if ($scope.TblDetails.length >= 100) {

            alert("Maximum 100 entries allowed.");

            return;
        }

        $scope.TblDetails.push($scope.InstitutionType === "KVSS" ? { ftype: "Godown" } : {});

        dirty = true;
    };


    // ==========================================
    // 6. Remove Row
    // ==========================================

    $scope.RemoveRow = function (index) {
        if ($scope.ViewOnly) return;

        $scope.TblDetails.splice(index, 1);

        dirty = true;
    };


    // ==========================================
    // 7. Institution Type Change
    // ==========================================

    $scope.ChangeInstitution = function () {

        if (!discard()) {

            $scope.InstitutionType = activeType;

            return;
        }

        activeType = $scope.InstitutionType;
        reset();

        $scope.Selection.PacsId = "0";

        $scope.PacsList = [];

        $scope.DistrictList = [];

        $scope.district_MemberAdd = "";

        if ($scope.DirectId && activeType) {
            $scope.GetInstitutionCapture($scope.DirectId);
        } else if (activeType === "PACS") {
            $scope.GetDistrictList();
        } else if (activeType) {
            $scope.GetPacsList();
        }
    };


    // ==========================================
    // 8. Get District List
    // Login User Wise District Auto Selection
    // ==========================================

    $scope.GetDistrictList = function () {

        districtId = root.querySelector("#hdnDistrictId").value;

        if (!districtId || Number(districtId) <= 0) {

            $scope.Notice = "No district is mapped to this login.";
            $scope.GetPacsList();

            return;
        }

        var type = $scope.InstitutionType;

        $scope.Notice = "Loading district...";

        $http.get(
            SiteUrl +
            "/Master/GetMasterData/?MasterType=DISTRICT&MasterCode=0"
        ).then(function (response) {

            if ($scope.InstitutionType !== type) {
                return;
            }

            var data = response.data;

            if (angular.isString(data)) {

                try {
                    data = angular.fromJson(data);
                }
                catch (e) {
                    data = [];
                }
            }

            $scope.DistrictList = [];

            angular.forEach(
                angular.isArray(data) ? data : [],
                function (item) {

                    if (Number(item.DISTRICT_ID) ==
                        Number(districtId)) {

                        $scope.DistrictList.push(item);
                    }
                }
            );

            if ($scope.DistrictList.length > 0) {

                $scope.district_MemberAdd =
                    String($scope.DistrictList[0].DISTRICT_ID);

                $scope.Notice = "";

                $scope.GetPacsList();

            }
            else {

                $scope.Notice =
                    "Login district not found in district master.";
            }

        }, function () {

            if ($scope.InstitutionType === type) {

                $scope.DistrictList = [];

                $scope.Notice =
                    "Unable to load district list.";
            }
        });
    };


    // ==========================================
    // 9. Get PACS List
    // ==========================================

    function bindSavedPacs(header) {
        if (!$scope.DirectId || $scope.InstitutionType !== "PACS" ||
            String($scope.DirectId) !== String(currentId)) return false;
        var name = textValue(header.SocietyName || header.PacsName).trim();
        if (!name) return false;
        $scope.PacsList = [{ SocietyId: String(currentId), PacsName: name }];
        $scope.Selection.PacsId = String(currentId);
        return true;
    }

    $scope.GetPacsList = function () {
        // The locked edit dropdown already has the authorized record.
        if ($scope.DirectId && $scope.InstitutionType === "PACS" &&
            $scope.PacsList.length === 1 &&
            String($scope.PacsList[0].SocietyId) === String($scope.DirectId) &&
            $scope.PacsList[0].PacsName) return;

        var type = $scope.InstitutionType;
        $http.get(SiteUrl + "/InstitutionCapture/GetPacsList", { params: { institutionType: type } })
            .then(function (response) {

                var data = response.data;

                if (angular.isString(data)) {
                    data = JSON.parse(data);
                }

                if ($scope.InstitutionType !== type) return;
                $scope.PacsList = angular.isArray(data) ? data : [];
                if (type === "PACS") {
                    angular.forEach($scope.PacsList, function (row) {
                        row.PacsName = row.PacsName || row.SocietyName;
                        if (row.SocietyId == null) row.SocietyId = row.SocietyID;
                    });
                }
                $scope.Selection.PacsId = $scope.DirectId || currentId || "0";

            }, function () {

                $scope.PacsList = [];

                alert("Unable to load society list.");
            });
    };


    // ==========================================
    // 10. PACS Dropdown Change
    // ==========================================

    var branchVersion = 0;
    function resetCcb() {
        branchVersion++;
        $scope.CCBdataset = [];
        $scope.BranchList = [];
        $scope.CcbLoading = false;
        $scope.CcbError = $scope.BranchError = "";
    }
    function masterRows(response) {
        var rows = response.data;
        if (angular.isString(rows)) {
            try { rows = angular.fromJson(rows); } catch (e) { return null; }
        }
        return angular.isArray(rows) ? rows : null;
    }
    $scope.GetCcbList = function () {
        var obj = $scope.institution;
        if ($scope.InstitutionType !== "PACS" || !currentId || $scope.CcbLoading) return;
        $scope.CcbLoading = true;
        $scope.CcbError = "";
        function failed() {
            if (obj !== $scope.institution) return;
            $scope.CcbLoading = false;
            $scope.CcbError = "CCB list unavailable." + (obj.CCB ? " Saved ID: " + obj.CCB : "");
        }
        return $http.get(SiteUrl + "/Master/GetMasterData/", {
            params: { MasterType: "CCB_LIST", MasterCode: 0 }
        }).then(function (response) {
            if (obj !== $scope.institution) return;
            var rows = masterRows(response);
            if (!rows || !rows.length) return failed();
            $scope.CcbLoading = false;
            $scope.CCBdataset = rows.slice();
            if (obj.CCB && !rows.some(function (r) { return String(r.CCBId) === obj.CCB; })) {
                var label = "Saved CCB #" + obj.CCB + " (not listed)";
                $scope.CCBdataset.push({ CCBId: obj.CCB, CCBNameEn: label, CCBNameHi: label });
            }
        }, failed);
    };
    $scope.GetCcbBranchList = function () {
        dirty = true;
        var obj = $scope.institution, version = ++branchVersion;
        $scope.BranchList = [];
        $scope.BranchError = "";
        if (!obj.CCB) return;
        function done(response) {
            if (version !== branchVersion || obj !== $scope.institution) return;
            var rows = response && masterRows(response);
            $scope.BranchList = rows || [];
            if (!rows) $scope.BranchError = "Could not load CCB branches.";
        }
        return $http.get(SiteUrl + "/Master/GetMasterData/", {
            params: { MasterType: "CCB_BANK_LIST", MasterCode: obj.CCB }
        }).then(done, function () { done(null); });
    };
    resetCcb();

    $scope.ChangePacs = function () {

        var pacsId = $scope.Selection.PacsId || "0";

        if (!discard()) {

            $scope.Selection.PacsId = currentId || "0";

            return;
        }

        reset();

        $scope.Selection.PacsId = String(pacsId);

        if (pacsId && pacsId != "0") {

            $scope.GetInstitutionCapture(pacsId);
        }
    };


    // ==========================================
    // 11. Document Download Link
    // ==========================================

    function documentLink(name) {

        return SiteUrl +
            "/InstitutionCapture/Download?societyId=" +
            encodeURIComponent(currentId) +
            "&field=" +
            encodeURIComponent(name);
    }


    // ==========================================
    // 12. Get Institution Capture Details
    // ==========================================

    var FunctionalStatusById = {
        "1": "c_functional",
        "2": "c_nonfunctional",
        "3": "c_liquidation"
    };

    function initOfficeLocation() {
        var model = $scope.institution, ticket = requestId;
        $scope.GeoBusy = $scope.GeoNew = false;
        $scope.GeoMessage = "";
        $scope.GeoAllowed = !$scope.Locked && !$scope.ViewOnly &&
            !textValue(model.Latitude) && !textValue(model.Longitude);
        $scope.captureOffice = function () {
            if (!$scope.GeoAllowed || $scope.GeoBusy || $scope.Saving ||
                ticket !== requestId || $scope.Locked || !$scope.Loaded) return;
            var gps = $window.navigator.geolocation;
            if ($window.isSecureContext === false || !gps) {
                $scope.GeoMessage = "Open this page over HTTPS in a location-enabled browser.";
                return;
            }
            $scope.GeoBusy = true;
            $scope.GeoMessage = "Getting this device's location…";
            function finish(position, error) {
                $scope.$evalAsync(function () {
                    if (ticket !== requestId || model !== $scope.institution) return;
                    $scope.GeoBusy = false;
                    if ($scope.Locked || !$scope.Loaded) return;
                    var c = position && position.coords;
                    if (!c || typeof c.latitude !== "number" || typeof c.longitude !== "number" ||
                        !isFinite(c.latitude) || !isFinite(c.longitude) ||
                        Math.abs(c.latitude) > 90 || Math.abs(c.longitude) > 180) {
                        $scope.GeoMessage = error && error.code === 1 ?
                            "Allow location in browser settings, then retry." :
                            "Location unavailable. Enable device location and retry.";
                        return;
                    }
                    model.Latitude = c.latitude.toFixed(7);
                    model.Longitude = c.longitude.toFixed(7);
                    $scope.GeoNew = dirty = true;
                    $scope.GeoMessage = "Device location captured. Save only at the registered office." +
                        (typeof c.accuracy === "number" ? " Accuracy ±" + Math.ceil(c.accuracy) + " m." : "");
                });
            }
            try {
                gps.getCurrentPosition(function (p) { finish(p); }, function (e) { finish(null, e); },
                    { enableHighAccuracy: true, timeout: 15000, maximumAge: 0 });
            } catch (e) { finish(null, e); }
        };
        if ($scope.GeoAllowed) $scope.captureOffice();
    }

    function textValue(v) {
        return v == null ? "" : String(v).trim();
    }
    function flag(v) {
        var x = textValue(v).toLowerCase();
        if (/^(1|yes|true|rural)$/.test(x)) return "Yes";
        if (/^(0|no|false|urban)$/.test(x)) return "No";
        return "";
    }
    function localDate(v) {
        var x = textValue(v).split(/[T ]/)[0].split(/[-\/]/);
        if (x.length !== 3) return null;
        if (x[0].length !== 4) x.reverse();
        var dt = new Date(+x[0], +x[1] - 1, +x[2]);
        return dt.getFullYear() === +x[0] && dt.getMonth() + 1 === +x[1] &&
            dt.getDate() === +x[2] ? dt : null;
    }
    function matchName(options, name) {
        var result = "";
        angular.forEach(options, function (x) {
            if (x.toLowerCase() === textValue(name).toLowerCase()) result = x;
        });
        return result;
    }
    function prefill(h) {
        var fy = textValue(h.lastauditfy);
        // A four-digit year represents the financial year ending in that year.
        if (/^[0-9]{4}$/.test(fy)) fy = (Number(fy) - 1) + "-" + fy.slice(-2);
        fy = fy.replace(/^(\d{4})[-/](?:\d{2})?(\d{2})$/, "$1-$2");
        var rural = flag(h.IsRural);
        var obj = {
            SocietyId: currentId, Revision: Number(h.Revision) || 0,
            Declared: flag(h.Declared) === "Yes",
            c_reg_no: h.RegistrationNo, c_soc_name: h.SocietyName,
            c_reg_date: h.RegistrationDate, CCB_regno: h.BankRegistrationNo,
            c_president_name: textValue(h.PresidentName),
            c_president_mobile: textValue(h.PresidentContact),
            c_secretary_name: textValue(h.SecretaryName),
            c_secretary_mobile: textValue(h.SecretaryContact),
            c_addr_ur: rural === "Yes" ? "Rural" : rural === "No" ? "Urban" : "",
            c_addr_house: textValue(h.HouseNo),
            c_addr_street: textValue(h.streetname),
            c_addr_locality: textValue(h.Locality),
            c_addr_state: matchName(Object.keys(addressMaster), h.State),
            c_addr_district: textValue(h.District),
            c_addr_city: textValue(h.City) === "0" ? "" : textValue(h.City),
            c_addr_ward: textValue(h.ward), c_addr_pin: textValue(h.pin),
            c_charge: matchName(["Regular", "Additional", "Acting"], h.SecretaryCharge),
            c_last_agm: localDate(h.datelastagm),
            c_aud_fy: matchName($scope.FinancialYears, fy),
            c_audit: matchName(["Completed", "Pending"], h.auditstatus),
            c_own_bldg: flag(h.Isownbuilding),
            Latitude: textValue(h.Latitude), Longitude: textValue(h.Longitude),
            statusId: textValue(h.functionalstatusid)
        };
        if (!obj.c_addr_district && !obj.Revision) obj.c_addr = h.OfficeAddress;
        var label = textValue(h.FunctionalStatusName || obj.statusId).toLowerCase().replace(/[\s_-]/g, "");
        var status = FunctionalStatusById[obj.statusId] ||
            ({ functional: "c_functional", nonfunctional: "c_nonfunctional", underliquidation: "c_liquidation" })[label];
        if (["c_functional", "c_nonfunctional", "c_liquidation"].indexOf(status) >= 0) obj[status] = "Yes";
        return obj;
    }

    function bindAddress(h) {
        var obj = $scope.institution;
        var districts = addressMaster[obj.c_addr_state] || {};
        var district = obj.c_addr_district;
        var code = /^[1-9]\d*$/.test(district) ? district : "";
        var name = code ? textValue(h.DistrictName || h.OfficeAddress) : district;
        if (code) angular.forEach($scope.DistrictList, function (d) {
            if (String(d.DISTRICT_ID) === code) name = d.DISTRICT_ENG || name;
        });
        obj.c_addr_district = matchName(Object.keys(districts), name) || name;
        var city = obj.c_addr_city;
        var cityId = /^[1-9]\d*$/.test(city) ? city : "";
        if (cityId) obj.c_addr_city = "";
        $scope.AddressChanged();
        if (code && cityId) {
            var originalDistrict = obj.c_addr_district;
            $http.get(SiteUrl + "/Master/GetMasterData/", {
                params: { MasterType: "CITYLISTBY", MasterCode2: code }
            }).then(function (response) {
                if ($scope.institution !== obj || obj.c_addr_district !== originalDistrict) return;
                angular.forEach(response.data, function (c) {
                    if (c.CITY_ENG && $scope.AddressLists.city.indexOf(c.CITY_ENG) < 0)
                        $scope.AddressLists.city.push(c.CITY_ENG);
                    if (!obj.c_addr_city && String(c.CITY_ID) === cityId) obj.c_addr_city = c.CITY_ENG;
                });
            }, function () {
                if ($scope.institution === obj) $scope.Notice = "Select the registered office city.";
            });
        }
    }

    $scope.GetInstitutionCapture = function (id) {

        if (!id || id == "0") {
            return;
        }

        var ticket = ++requestId;

        $scope.Notice = "Loading society details...";

        $(".se-pre-con").fadeIn("slow");

        var request;
        if ($scope.ViewOnly) {
            var token = root.querySelector('input[name="__RequestVerificationToken"]').value;
            request = $http.post(url + "GetInstitutionCaptureViewData",
                "eId=" + encodeURIComponent(id) + "&__RequestVerificationToken=" + encodeURIComponent(token),
                { headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" } });
        } else {
            request = $http.get(url + "GetInstitutionCapture",
                { params: { societyId: id, institutionType: $scope.InstitutionType || "" } });
        }
        request.then(function (response) {
            if (ticket !== requestId) {
                return;
            }

            var data = response.data;
            if ($scope.ViewOnly && data && data.DataList) data = data.DataList;


            if (angular.isString(data)) {

                try {
                    data = angular.fromJson(data);
                }
                catch (e) {

                    $scope.Notice = "Invalid society response.";

                    return;
                }
            }

            if (!data || !data.Header) {

                $scope.Notice = data && data.Message
                    ? data.Message
                    : "Unable to open this society.";

                return;
            }

            var h = data.Header;
            if ($scope.ViewOnly) {
                if (!h.SocietyId || !h.InstitutionType) {
                    $scope.Notice = "Missing institution details.";
                    return;
                }
                id = $scope.DirectId = String(h.SocietyId);
            }
            if (!bindActivities(h.InstitutionType, data.Activities)) {
                $scope.Notice = "Activity master could not be loaded. Reload this form.";
                return;
            }

            if ($scope.InstitutionType && h.InstitutionType !== $scope.InstitutionType) {

                $scope.Notice = "Invalid institution type.";

                return;
            }

            activeType = $scope.InstitutionType = h.InstitutionType;

            currentId = String(id);

            if (h.InstitutionType === "PACS") {

                $scope.Selection.PacsId = currentId;
                bindSavedPacs(h);
            }

            $scope.institution = prefill(h);
            resetCcb();
            if (h.InstitutionType === "PACS") {
                $scope.institution.CCB = Number(h.CCB) > 0 ? String(h.CCB) : "";
                $scope.GetCcbList();
            }
            $scope.TblDetails = [];
            $scope.Documents = {};
            var count = Number(h.CardCount) || 0;
            angular.forEach(data.Answers, function (a) {
                count = Math.max(count, Number(a.RowNo) || 0);
            });
            if (!count && !$scope.institution.Revision) count = 1;
            count = Math.min(100, count);
            if (data.Answers && data.Answers.some(function (a) {
                return ["c_functional", "c_nonfunctional", "c_liquidation"].indexOf(a.FieldKey) >= 0;
            })) {
                $scope.institution.c_functional = $scope.institution.c_nonfunctional =
                    $scope.institution.c_liquidation = "No";
            }
            for (var i = 0; i < count; i++) {

                $scope.TblDetails.push({});
            }


            // Bind Previously Saved Answers

            angular.forEach(data.Answers, function (item) {

                var obj = Number(item.RowNo)
                    ? $scope.TblDetails[item.RowNo - 1]
                    : $scope.institution;

                var fieldKey =
                    (Number(item.RowNo) ? "1:" : "0:") +
                    item.FieldKey;

                var typeFields =
                    FieldTypes[h.InstitutionType] || {};

                var kind = typeFields[fieldKey];

                var value = item.Answer;

                if (kind === "date" && value) {

                    value = localDate(value);
                }
                else if (
                    kind === "num" ||
                    kind === "signed"
                ) {

                    value = Number(value);
                }

                if (obj && kind) {

                    obj[item.FieldKey] = value;
                }
            });


            if (h.InstitutionType === "KVSS") {
                angular.forEach($scope.TblDetails, function (item) {
                    if (!item.ftype) item.ftype = "Godown";
                    item.capacityChoice = item.cap == null ? "" :
                        ([100, 250, 500].indexOf(item.cap) >= 0 ? String(item.cap) : "other");
                });
            }
            bindAddress(h);
            // Bind Previously Uploaded Documents

            angular.forEach(data.Files, function (item) {

                $scope.Documents[item.FieldKey] =
                    documentLink(item.FieldKey);
            });

            $scope.Loaded = true;

            var submitted = flag(h.FinalSubmit) === "Yes";
            $scope.Locked = $scope.ViewOnly || submitted;

            $scope.Status = submitted
                ? "Submitted"
                : (h.Revision ? "Saved draft" : "Draft");

            $scope.Notice = "";

            dirty = false;
            initOfficeLocation();

            if ($scope.DirectId &&
                h.InstitutionType === "PACS") {

                $scope.GetDistrictList();
            }

        }, function () {

            if (ticket === requestId) {

                $scope.Notice =
                    "Unable to load society. Check your access.";
            }

        }).finally(function () {

            $(".se-pre-con").fadeOut("slow");
        });
    };


    // ==========================================
    // 13. Edit Institution
    // ==========================================

    $scope.EditInstitution = function () {
        if ($scope.ViewOnly) return;

        $scope.Locked = false;

        $scope.Status = "Editing";

        $scope.ErrorMessage = "";
    };


    // ==========================================
    // 14. Validation Error
    // ==========================================

    function invalid(field, message) {

        $scope.ErrorMessage = message;

        if (field) {

            field.classList.add("invalid");

            field.scrollIntoView({
                behavior: "smooth",
                block: "center"
            });

            field.focus();
        }

        return false;
    }


    // ==========================================
    // 15. Form Validation
    // ==========================================

    $scope.ValidateForm = function (finalSubmit, answers) {

        var fields = root.querySelectorAll(
            "#icFields [data-key]"
        );

        var cards = Array.prototype.slice.call(
            root.querySelectorAll(".icCard")
        );

        var radios = {};
        var form = $scope.institution;
        if (form.c_addr) answers.push({ RowNo: 0, FieldKey: "c_addr", Answer: form.c_addr });

        angular.forEach(
            root.querySelectorAll(".invalid"),
            function (item) {

                item.classList.remove("invalid");
            }
        );


        for (var i = 0; i < fields.length; i++) {

            var input = fields[i];

            var key = input.dataset.key;

            var row = cards.indexOf(
                input.closest(".icCard")
            ) + 1;

            var obj = row
                ? $scope.TblDetails[row - 1]
                : $scope.institution;


            // Radio Button Validation

            if (input.type === "radio") {

                if (radios[row + ":" + key]) {
                    continue;
                }

                radios[row + ":" + key] = true;
            }


            var value = input.value.trim();


            // Radio Button Value

            if (input.type === "radio") {

                value = obj[key] || "";
            }


            // Checkbox Value

            if (input.type === "checkbox") {

                value = input.checked ? "Yes" : "No";
            }


            // Dropdown Value

            if (input.tagName === "SELECT") {

                value = obj[key] || "";
            }


            if (key === "c_addr_pin" && value && !/^[0-9]{6}$/.test(value))
                return invalid(input, "Enter a six-digit PIN.");
            if (finalSubmit && key === "c_functional" &&
                form.c_functional !== "Yes" && form.c_nonfunctional !== "Yes" && form.c_liquidation !== "Yes")
                return invalid(input, "Select a functional status.");
            if (finalSubmit && key === "BHANDAR_op" &&
                form.BHANDAR_op !== "Yes" && form.BHANDAR_op_no !== "Yes")
                return invalid(input, "Select the Bhandar operational status.");
            // Numeric Validation

            if (input.validity.badInput ||
                input.validity.rangeUnderflow) {

                return invalid(
                    input,
                    "Enter a valid value."
                );
            }


            // Required Field Validation

            if (finalSubmit &&
                input.dataset.required &&
                !value) {

                return invalid(
                    input,
                    "Complete the highlighted field."
                );
            }


            // Mobile Number Validation

            if (input.type === "tel" &&
                value &&
                !/^[6-9]\d{9}$/.test(value)) {

                return invalid(
                    input,
                    "Enter a valid 10-digit mobile number."
                );
            }


            // Prepare Answer Details

            if (value) {

                answers.push({

                    RowNo: row,

                    FieldKey: key,

                    Answer: String(value)
                });
            }
        }


        // AGM Member Validation

        var prefix = $scope.InstitutionType + "_agm_";

        var totalMembers =
            $scope.institution[prefix + "total"];

        var presentMembers =
            $scope.institution[prefix + "present"];

        if (presentMembers > totalMembers) {

            return invalid(

                root.querySelector(
                    '[data-key="' + prefix + 'present"]'
                ),

                "Attendance exceeds total members."
            );
        }


        // Declaration Validation

        if (finalSubmit &&
            !$scope.institution.Declared) {

            return invalid(

                root.querySelector("#declChk"),

                "Please accept the declaration."
            );
        }

        return true;
    };


    // ==========================================
    // 16. Save Draft / Final Submit
    // ==========================================

    $scope.InsertInstitutionCapture = function (finalSubmit) {
        if ($scope.ViewOnly) return;

        if (!$scope.Loaded ||
            $scope.Locked ||
            $scope.Saving ||
            !currentId) {

            return;
        }

        if ($scope.GeoBusy) { alert("Please wait for location capture."); return; }
        if ($scope.InstitutionType == "PACS" &&
            (!$scope.Selection.PacsId ||
                $scope.Selection.PacsId == "0")) {

            alert("Please select PACS.");

            return;
        }

        var answers = [];

        var formData = new FormData();

        $scope.ErrorMessage = "";


        // Form Validation

        var activityDetails = [];
        if (!collectActivities(finalSubmit, activityDetails)) return;
        formData.append("ActivityDetails", angular.toJson(activityDetails));
        if (!$scope.ValidateForm(finalSubmit, answers)) {

            return;
        }


        // Upload Documents

        var files = root.querySelectorAll(
            "input[type=file]"
        );

        for (var i = 0; i < files.length; i++) {

            var file = files[i].files[0];

            if (!file) {
                continue;
            }

            if (file.size > 3145728) {

                return invalid(
                    files[i],
                    "Maximum file size is 3 MB."
                );
            }

            formData.append(files[i].name, file);
        }


        // Final Submit Confirmation

        if (finalSubmit &&
            !$window.confirm(
                "Are you sure you want to submit this form?"
            )) {

            return;
        }


        // Anti Forgery Token

        formData.append(

            "__RequestVerificationToken",

            root.querySelector(
                "input[name=__RequestVerificationToken]"
            ).value
        );


        if ($scope.InstitutionType === "PACS") {
            formData.append("CCB", $scope.institution.CCB || "");
        }
        if ($scope.GeoNew) {
            formData.append("OfficeLat", $scope.institution.Latitude);
            formData.append("OfficeLon", $scope.institution.Longitude);
        }
        // Header Details

        formData.append(
            "SocietyId",
            currentId
        );

        formData.append(
            "InstitutionType",
            $scope.InstitutionType
        );

        formData.append(
            "Revision",
            $scope.institution.Revision
        );

        formData.append(
            "CardCount",
            root.querySelectorAll(".icCard").length
        );

        formData.append(
            "Declared",
            !!$scope.institution.Declared
        );

        formData.append(
            "FinalSubmit",
            finalSubmit
        );


        // Answer Details

        formData.append(
            "Answers",
            angular.toJson(answers)
        );


        // Save API Calling

        $scope.Saving = true;

        $(".se-pre-con").fadeIn("slow");

        $http.post(

            SiteUrl +
            "/InstitutionCapture/SaveInstitutionCapture",

            formData,

            {
                withCredentials: true,

                headers: {
                    "Content-Type": undefined
                },

                transformRequest: angular.identity
            }

        ).then(function (response) {

            var data = response.data;

            if (angular.isString(data)) {

                try {

                    data = angular.fromJson(data);

                }
                catch (e) {

                    $scope.ErrorMessage =
                        "Invalid response received.";

                    return;
                }
            }

            if (!data || !data.Revision) {

                $scope.ErrorMessage =
                    data && data.Message
                        ? data.Message
                        : "Save failed. Check your login.";

                return;
            }

            $scope.institution.Revision = data.Revision;
            if ($scope.GeoNew) {
                $scope.GeoNew = $scope.GeoAllowed = false;
                $scope.GeoMessage = "Location saved.";
            }

            dirty = false;


            // Update Document Links

            angular.forEach(files, function (item) {

                if (item.files.length) {

                    $scope.Documents[item.name] =
                        documentLink(item.name);

                    item.value = "";
                }
            });


            $scope.Locked = finalSubmit;

            $scope.Status = finalSubmit
                ? "Submitted"
                : "Draft saved successfully.";


            $window.alert(finalSubmit
                ? "Data submitted successfully."
                : "Data saved successfully.");

            $window.location.assign(url + "CommonDataCaptureView");

        }, function () {

            $scope.ErrorMessage =
                "Save failed. Check session, upload size and connection.";

        }).finally(function () {

            $scope.Saving = false;

            $(".se-pre-con").fadeOut("slow");
        });
    };


    // ==========================================
    // 17. Common Field Mapping
    // ==========================================

    var FieldTypes = {
        "PACS": {
            "0:c_functional": "yn",
            "0:c_nonfunctional": "yn",
            "0:c_liquidation": "yn",
            "0:c_addr": "area",
            "0:c_addr_ur": "radio",
            "0:c_addr_house": "text",
            "0:c_addr_street": "text",
            "0:c_addr_locality": "text",
            "0:c_addr_state": "text",
            "0:c_addr_district": "text",
            "0:c_addr_city": "text",
            "0:c_addr_ward": "text",
            "0:c_addr_pin": "text",
            "0:c_president_name": "text",
            "0:c_president_mobile": "tel",
            "0:c_secretary_name": "text",
            "0:c_secretary_mobile": "tel",
            "0:c_charge": "radio",
            "0:c_last_agm": "date",
            "0:c_aud_fy": "fy",
            "0:c_audit": "radio",
            "0:c_own_bldg": "yn",
            "0:PACS_agm_date": "date",
            "0:PACS_agm_total": "num",
            "0:PACS_agm_present": "num",
            "1:cap_other": "num",
            "1:cap": "sel"
        },
        "KVSS": {
            "0:c_functional": "yn",
            "0:c_nonfunctional": "yn",
            "0:c_liquidation": "yn",
            "0:c_addr": "area",
            "0:c_addr_ur": "radio",
            "0:c_addr_house": "text",
            "0:c_addr_street": "text",
            "0:c_addr_locality": "text",
            "0:c_addr_state": "text",
            "0:c_addr_district": "text",
            "0:c_addr_city": "text",
            "0:c_addr_ward": "text",
            "0:c_addr_pin": "text",
            "0:c_president_name": "text",
            "0:c_president_mobile": "tel",
            "0:c_secretary_name": "text",
            "0:c_secretary_mobile": "tel",
            "0:c_charge": "radio",
            "0:c_last_agm": "date",
            "0:c_aud_fy": "fy",
            "0:c_audit": "radio",
            "0:c_own_bldg": "yn",
            "0:KVSS_op": "yn",
            "0:KVSS_agm_date": "date",
            "0:KVSS_agm_total": "num",
            "0:KVSS_agm_present": "num",
            "1:ftype": "sel",
            "1:cap": "num"
        },
        "PLDB": {
            "0:c_functional": "yn",
            "0:c_nonfunctional": "yn",
            "0:c_liquidation": "yn",
            "0:c_addr": "area",
            "0:c_addr_ur": "radio",
            "0:c_addr_house": "text",
            "0:c_addr_street": "text",
            "0:c_addr_locality": "text",
            "0:c_addr_state": "text",
            "0:c_addr_district": "text",
            "0:c_addr_city": "text",
            "0:c_addr_ward": "text",
            "0:c_addr_pin": "text",
            "0:c_president_name": "text",
            "0:c_president_mobile": "tel",
            "0:c_secretary_name": "text",
            "0:c_secretary_mobile": "tel",
            "0:c_charge": "radio",
            "0:c_last_agm": "date",
            "0:c_aud_fy": "fy",
            "0:c_audit": "radio",
            "0:c_own_bldg": "yn",
            "0:PLDB_branches": "num",
            "0:PLDB_loans_nfs": "num",
            "0:PLDB_loans_fs": "num",
            "0:PLDB_loans_rh": "num",
            "0:PLDB_outstanding": "num",
            "0:PLDB_overdue": "num",
            "0:PLDB_pl": "signed",
            "0:PLDB_imb": "yn",
            "0:PLDB_imb_amt": "num",
            "1:name": "text",
            "1:loans": "num",
            "1:addr": "area",
            "0:PLDB_agm_date": "date",
            "0:PLDB_agm_total": "num",
            "0:PLDB_agm_present": "num"
        },
        "CCB": {
            "0:c_functional": "yn",
            "0:c_nonfunctional": "yn",
            "0:c_liquidation": "yn",
            "0:c_addr": "area",
            "0:c_addr_ur": "radio",
            "0:c_addr_house": "text",
            "0:c_addr_street": "text",
            "0:c_addr_locality": "text",
            "0:c_addr_state": "text",
            "0:c_addr_district": "text",
            "0:c_addr_city": "text",
            "0:c_addr_ward": "text",
            "0:c_addr_pin": "text",
            "0:c_president_name": "text",
            "0:c_president_mobile": "tel",
            "0:c_secretary_name": "text",
            "0:c_secretary_mobile": "tel",
            "0:c_charge": "radio",
            "0:c_last_agm": "date",
            "0:c_aud_fy": "fy",
            "0:c_audit": "radio",
            "0:c_own_bldg": "yn",
            "0:CCB_op": "yn",
            "0:CCB_rbi": "text",
            "0:CCB_ho": "area",
            "0:CCB_branches": "num",
            "0:CCB_pacs": "num",
            "0:CCB_aud_fy": "fy",
            "0:CCB_audit": "radio",
            "1:name": "text",
            "1:addr": "area",
            "0:CCB_agm_date": "date",
            "0:CCB_agm_total": "num",
            "0:CCB_agm_present": "num"
        },
        "BHANDAR": {
            "0:c_functional": "yn",
            "0:c_nonfunctional": "yn",
            "0:c_liquidation": "yn",
            "0:c_addr": "area",
            "0:c_addr_ur": "radio",
            "0:c_addr_house": "text",
            "0:c_addr_street": "text",
            "0:c_addr_locality": "text",
            "0:c_addr_state": "text",
            "0:c_addr_district": "text",
            "0:c_addr_city": "text",
            "0:c_addr_ward": "text",
            "0:c_addr_pin": "text",
            "0:c_president_name": "text",
            "0:c_president_mobile": "tel",
            "0:c_secretary_name": "text",
            "0:c_secretary_mobile": "tel",
            "0:c_charge": "radio",
            "0:c_last_agm": "date",
            "0:c_aud_fy": "fy",
            "0:c_audit": "radio",
            "0:c_own_bldg": "yn",
            "0:BHANDAR_op": "yn",
            "0:BHANDAR_op_date": "date",
            "0:BHANDAR_op_no": "yn",
            "0:BHANDAR_outlets": "num",
            "0:BHANDAR_agm_date": "date",
            "0:BHANDAR_agm_total": "num",
            "0:BHANDAR_agm_present": "num",
            "1:name": "text",
            "1:ftype_other": "text",
            "1:ftype": "radio",
            "1:addr": "area"
        }
    };
    // Address master from the supplied 21 December form, separate from login district.
    var addressMaster = {
        "Rajasthan": {
            "Ajmer": [
                "Ajmer",
                "Kishangarh",
                "Pushkar"
            ],
            "Alwar": [
                "Alwar",
                "Rajgarh",
                "Ramgarh"
            ],
            "Balotra": [
                "Balotra",
                "Pachpadra"
            ],
            "Banswara": [
                "Banswara",
                "Garhi"
            ],
            "Baran": [
                "Baran",
                "Chhabra",
                "Atru"
            ],
            "Barmer": [
                "Barmer",
                "Chohtan"
            ],
            "Beawar": [
                "Beawar",
                "Masuda"
            ],
            "Bharatpur": [
                "Bharatpur",
                "Bayana",
                "Nadbai"
            ],
            "Bhilwara": [
                "Bhilwara",
                "Gulabpura",
                "Shahpura"
            ],
            "Bikaner": [
                "Bikaner",
                "Nokha",
                "Deshnoke"
            ],
            "Bundi": [
                "Bundi",
                "Keshoraipatan",
                "Hindoli"
            ],
            "Chittorgarh": [
                "Chittorgarh",
                "Nimbahera",
                "Kapasan",
                "Begun",
                "Rawatbhata"
            ],
            "Churu": [
                "Churu",
                "Sardarshahar",
                "Ratangarh",
                "Sujangarh"
            ],
            "Dausa": [
                "Dausa",
                "Lalsot",
                "Bandikui"
            ],
            "Deeg": [
                "Deeg",
                "Kaman",
                "Nagar"
            ],
            "Dholpur": [
                "Dholpur",
                "Bari",
                "Rajakhera"
            ],
            "Didwana-Kuchaman": [
                "Didwana",
                "Kuchaman City",
                "Ladnun"
            ],
            "Dungarpur": [
                "Dungarpur",
                "Sagwara",
                "Aspur"
            ],
            "Hanumangarh": [
                "Hanumangarh",
                "Nohar",
                "Bhadra"
            ],
            "Jaipur": [
                "Jaipur",
                "Chomu",
                "Amer"
            ],
            "Jaisalmer": [
                "Jaisalmer",
                "Pokaran"
            ],
            "Jalore": [
                "Jalore",
                "Bhinmal",
                "Sanchore"
            ],
            "Jhalawar": [
                "Jhalawar",
                "Jhalrapatan",
                "Bhawani Mandi"
            ],
            "Jhunjhunu": [
                "Jhunjhunu",
                "Nawalgarh",
                "Khetri",
                "Chirawa"
            ],
            "Jodhpur": [
                "Jodhpur",
                "Bilara",
                "Bhopalgarh"
            ],
            "Karauli": [
                "Karauli",
                "Hindaun City",
                "Sapotra"
            ],
            "Khairthal-Tijara": [
                "Khairthal",
                "Tijara",
                "Bhiwadi"
            ],
            "Kota": [
                "Kota",
                "Ramganj Mandi",
                "Sangod"
            ],
            "Kotputli-Behror": [
                "Kotputli",
                "Behror"
            ],
            "Nagaur": [
                "Nagaur",
                "Merta City"
            ],
            "Pali": [
                "Pali",
                "Sojat",
                "Sumerpur"
            ],
            "Phalodi": [
                "Phalodi"
            ],
            "Pratapgarh": [
                "Pratapgarh",
                "Dhariyawad",
                "Arnod"
            ],
            "Rajsamand": [
                "Rajsamand",
                "Nathdwara",
                "Kankroli"
            ],
            "Salumbar": [
                "Salumbar",
                "Sarada"
            ],
            "Sawai Madhopur": [
                "Sawai Madhopur",
                "Gangapur City",
                "Bonli"
            ],
            "Sikar": [
                "Sikar",
                "Fatehpur",
                "Neem Ka Thana",
                "Lakshmangarh"
            ],
            "Sirohi": [
                "Sirohi",
                "Abu Road",
                "Mount Abu"
            ],
            "Sri Ganganagar": [
                "Sri Ganganagar",
                "Suratgarh",
                "Anupgarh",
                "Padampur"
            ],
            "Tonk": [
                "Tonk",
                "Deoli",
                "Malpura"
            ],
            "Udaipur": [
                "Udaipur",
                "Kherwara",
                "Vallabhnagar"
            ]
        }
    };
    $scope.AddressLists = { state: Object.keys(addressMaster), district: [], city: [] };
    $scope.AddressChanged = function (level) {
        var obj = $scope.institution;
        if (level === "state") obj.c_addr_district = "";
        if (level === "state" || level === "district") obj.c_addr_city = "";
        var districts = addressMaster[obj.c_addr_state] || {};
        $scope.AddressLists.district = Object.keys(districts);
        $scope.AddressLists.city = (districts[obj.c_addr_district] || []).slice();
        if (obj.c_addr_district && $scope.AddressLists.district.indexOf(obj.c_addr_district) < 0)
            $scope.AddressLists.district.push(obj.c_addr_district);
        if (obj.c_addr_city && $scope.AddressLists.city.indexOf(obj.c_addr_city) < 0)
            $scope.AddressLists.city.push(obj.c_addr_city);
    };

    // 19. Page Load
    // ==========================================

    if ($scope.ViewOnly) {
        $scope.GetInstitutionCapture(root.querySelector("#hdnCaptureToken").value);
    } else if ($scope.DirectId && $scope.DirectId !== "0") {
        $scope.GetInstitutionCapture($scope.DirectId);
    }
});
