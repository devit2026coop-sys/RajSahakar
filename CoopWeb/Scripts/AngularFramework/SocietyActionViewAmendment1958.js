var CitizenModule = angular.module("SocietyActionViewMod", ['angularUtils.directives.dirPagination']);
var ImageDataList = [];
function FileDataWithRow() {
    this.File = '';
    this.RowNo = '';
    this.Flag = '';
}


var SportImageDataList = [];
CitizenModule.controller("SocietyActionViewCnt", function ($scope, $http) {
    // Global Setting

    $scope.currentPage = 1;
    $scope.pageSize = 15;
    $scope.SocietyIDEnc = '';
    $scope.BackUrl = '';
    $scope.EMitraTransactionId = '';
    $scope.Department = [];
    $scope.divClass = false;
    $scope.UnitmasterData = [];
    $scope.ShowOTPDiv = false;
    $scope.showSocietyReportFile = false;
    $scope.ObjectionFlagBasic = false;
    $scope.ObjectionFlagAdmin = false;
    $scope.ObjectionFlagOffice = false;
    $scope.RoleId = 0;
    $scope.CurrentStatusId = 0;
    $scope.IsNameChanged = false;
    $scope.IsNameChanged1 = false;
    $scope.IsFirstApp = 0;
    $scope.SocietyRegistration = {};
    $scope.dataPayload = {};
    $scope.esignData = {};
    $scope.filterdata = [];
    // START : Code for Language label setting
    $scope.getTranslation = function () {
        $scope._language = _language;
        if (_language == 'en-us') {
            $http.get(SiteUrl + "../Translations/Translation_EN.json").
                success(function (data, status) {
                    $scope.translation = data;
                }).
                error(function (data, status) {
                    alert("Error while translation");
                });
        }
        else {
            $http.get(SiteUrl + "../Translations/Translation_HI.json").
                success(function (data, status) {
                    $scope.translation = data;
                }).
                error(function (data, status) {
                    alert("Error while translation");
                });
        }
    };
    // END : Code for Language label setting

    // START : Call default functions on page load
    $scope.OnPageLoad = function () {
        $(".se-pre-con").fadeIn("slow");
        $scope.divOtherSocietys = true;
        $scope.divBrn = true;

        $scope._language = _language; // Set LAnguiage
        if (_language == 'en-us') {
            $http.get(SiteUrl + "Translations/Translation_EN.json").
                success(function (data, status) {
                    $scope.translation = data;
                    $scope.GetCurrentSocietyIDEnc();
                    if ($scope.IsFirstApp == "1") {
                        $scope.GetCurrentUserId();
                    }
                    else {
                        $scope.BaseUserId = 0;
                    }

                }).
                error(function (data, status) {
                    alert("Error while translation");
                });
        }
        else {
            $http.get(SiteUrl + "Translations/Translation_HI.json").
                success(function (data, status) {
                    $scope.translation = data;
                }).
                error(function (data, status) {
                    alert("Error while translation");
                });
        }
        $(".se-pre-con").fadeOut("slow");
    };
    $scope.filesModal = { 'Id': 0, 'FileType': '', 'File': '', 'Title': '', FileName: "", FileId: "", IsFileUpload: false }
    $scope.FileCollection = [];

    $scope.IsFileUpload = function (id) {
        return $scope.FileCollection.filter(function (x) { return x.FileId === id && x.IsFileUpload === true }).length > 0;
    }
    $scope.GetFileUploaded = function (id) {
        try {
            return $scope.FileCollection.filter(function (x) { return x.FileId === id && x.IsFileUpload === true })[0].FileName;
        } catch (ex) {
            return "";
        }
    }



    // END : Call default functions on page
    // START Show Society Details
    $scope.ShowDetails = function (SID, IsFirst) {
        //debugger;
        $scope.SocietyIdEnc = SID;
        $scope.divTabulation = false;
        $scope.divAddBtn = false;
        $scope.divSocialProfiling = false;
        $scope.divSocietyProfilingShow = true;
        $scope.IsSocietyAmendment = false;
        $http.post(SiteUrl + "/Society/GetSocietyDetailsByAmendmentId", { "SocietyId": SID, "EMitraTransactionId": $scope.EMitraTransactionId == undefined ? 0 : $scope.EMitraTransactionId, "AmendmentId": $scope.AmendmentId }).
            //$http.post(SiteUrl + "/Society/GetSocietyDetailsBySocietyId", { "SocietyId": SID }).
            success(function (data, status) {
                $scope.SocietyDetailsData = [];
                if (data.length > 0) {

                    var BasicDetails = data[0];
                    //console.log('setup - 1', BasicDetails);

                    var AdministrativeDetails = [];
                    var OfficeDeatils = data;
                    $scope.GetUplodedOthersDocuments(BasicDetails.SocietyID, BasicDetails.SocietyDirectory);
                    //$scope.SocietyAmendment.IsAmendment = false;
                    BasicDetails.IsAmendment = 'True'
                    if (BasicDetails.IsAmendment == 'True') {
                        if (BasicDetails.AmendmentType != undefined && BasicDetails.AmendmentType != "") {
                            $scope.SocietyAmendment.ChangeByeLaws = BasicDetails.AmendmentType.indexOf('1') > -1;
                            $scope.SocietyAmendment.ChangeName = BasicDetails.AmendmentType.indexOf('2') > -1;
                            $scope.SocietyAmendment.ChaneAddress = BasicDetails.AmendmentType.indexOf('3') > -1;
                            $scope.SocietyAmendment.ChaneExecutiveMember = BasicDetails.AmendmentType.indexOf('4') > -1;

                            $scope.SocietyAmendment.AmendmentSection = $scope.SocietyAmendment.ChaneExecutiveMember ? 4 : 1;

                            $scope.checkNameChange();
                            //$scope.GetSocietyAmendmentDocuments(BasicDetails.SocietyIdEnc, BasicDetails.AmendmentId);
                            if ($scope.SocietyAmendment.ChaneExecutiveMember) {
                                $scope.GetMemberAmendmentBySocietyId(BasicDetails.SocietyIdEnc)
                            }

                            $scope.IsNameChanged = BasicDetails.AmendmentType1.indexOf('2') > -1;;
                        }

                        if (BasicDetails.AmendmentType1 != undefined && BasicDetails.AmendmentType1 != "") {
                            if (!$scope.IsNameChanged)
                                $scope.IsNameChanged1 = BasicDetails.AmendmentType1.indexOf('2') > -1;;
                        }




                        $scope.IsSocietyAmendment = true;
                        $scope.SocietyAmendment.IsAmendment = true;
                        //$scope.GetSocietyAmendmentDocuments(SID, 0);
                    }
                    //$scope.GetSocietyAmendmentDocuments(BasicDetails.SocietyIdEnc, BasicDetails.AmendmentId);
                    if (BasicDetails.IsNewRegistration == 'False' && BasicDetails.ActId == 3) {
                        $scope.TwoThousandOneProfilling = true;
                    }
                    else {
                        $scope.TwoThousandOneProfilling = false;
                    }
                    angular.forEach(data, function (item) {
                        AdministrativeDetails.push({
                            "Name": item.Name, "ContactNo": item.ContactNo, "Type": item.UserType, "SocietyId": item.SocietyId, "DOB": item.ContactNo, "DOB": item.ContactNo, "Photo": item.Photo, "AADHAARNo": item.AadharNo
                        });
                    });
                    if ($scope.EMitraTransactionId == 'undefined' && BasicDetails.IsPermanentSave == 0) {
                        //IsPermanentSave
                        $scope.ShowPaymentSave = true;

                    }
                    // alert(BasicDetails.MaxAppliFlowStatusID );
                    if (BasicDetails.MaxAppliFlowStatusID == 1 || BasicDetails.MaxAppliFlowStatusID == 5 || BasicDetails.MaxAppliFlowStatusID == 10 || BasicDetails.MaxAppliFlowStatusID == 20 || BasicDetails.MaxAppliFlowStatusID == 27) {
                        $scope.StatusAction = 1;
                    }
                    else if (BasicDetails.MaxAppliFlowStatusID == undefined || BasicDetails.MaxAppliFlowStatusID == 'undefined') {
                        $scope.StatusAction = 1;
                    }
                    else {
                        $scope.StatusAction = 0;
                    }


                    $scope.SocietyDetailsData.BasicDetails = [];
                    $scope.GetSocietyApplicantDetails();
                    // if (BasicDetails.ResponseString != null && BasicDetails.ResponseString.length > 0 && BasicDetails.ResponseString != 'null' && BasicDetails.ResponseString != '') {
                    if (BasicDetails.ResponseString != undefined && BasicDetails.ResponseString != 'null' && BasicDetails.ResponseString != '') {
                        $scope.DivPayment = true;
                        //console.table('BasicDetails.ResponseString', BasicDetails.ResponseString);
                        $scope.GetSocietyPaymentTransectin();
                        //alert('{"' + BasicDetails.ResponseString.replace(/\~/g, '":"').replace(/\^/g , '","')+'"}');
                        $scope.SocietyDetailsData.PaymentDetails = JSON.parse('{"' + BasicDetails.ResponseString.replace(/\~/g, '":"').replace(/\^/g, '","') + '"}');
                        var yyyy = $scope.SocietyDetailsData.PaymentDetails.EMITRATIMESTAMP.substring(0, 4);
                        var MM = $scope.SocietyDetailsData.PaymentDetails.EMITRATIMESTAMP.substring(4, 6);
                        var DD = $scope.SocietyDetailsData.PaymentDetails.EMITRATIMESTAMP.substring(6, 8);
                        var HH = $scope.SocietyDetailsData.PaymentDetails.EMITRATIMESTAMP.substring(8, 10);
                        var Mint = $scope.SocietyDetailsData.PaymentDetails.EMITRATIMESTAMP.substring(10, 12);
                        //alert(DD + '/' + MM + '/' + yyyy + '  ' + HH + ':' + Mint);
                        $scope.TransDataTime = (DD + '/' + MM + '/' + yyyy + '  ' + HH + ':' + Mint);
                    }
                    else {
                        $scope.DivPayment = false;
                        $scope.TransDataTime = '';
                        $scope.SocietyDetailsData.PaymentDetails = [];
                    }
                    // alert($scope.SocietyDetailsData.PaymentDetails.TRANSACTIONSTATUSCODE + '---' + $scope.SocietyDetailsData.PaymentDetails.RECEIPTNO + '--' + $scope.SocietyDetailsData.PaymentDetails.TRANSACTIONID);

                    $scope.SocietyDetailsData.BasicDetails = BasicDetails;
                    //console.table('$scope.SocietyDetailsData.BasicDetails', $scope.SocietyDetailsData.BasicDetails);
                    if ($scope.SocietyDetailsData.BasicDetails.BankPassBookFile != null && $scope.SocietyDetailsData.BasicDetails.BankPassBookFile != 'null' && $scope.SocietyDetailsData.BasicDetails.BankPassBookFile.length > 0 && $scope.SocietyDetailsData.BasicDetails.BankPassBookFile != '') {
                        $scope.showBankstatement = true;
                    }
                    else {
                        $scope.showBankstatement = false;
                    }
                    $scope.SocietyDetailsData.OfficeDeatils = OfficeDeatils;
                    if ($scope.SocietyDetailsData.BasicDetails.ActId != 7) {

                        ELECTEDMEMBERS = data.filter(x => (x.IsSameCEOAddress == 'True') && (x.MEMBERTYPE == 'ELECTEDMEMBERS'));
                        ALLMEMBERS = data.filter(x => (x.IsSameCEOAddress == 'True') && (x.MEMBERTYPE == 'GENERALMEMBERS' || x.MEMBERTYPE == 'ELECTEDMEMBERS'));
                        if ($scope.SocietyDetailsData.BasicDetails.ActId == 3) {
                            NOMINATEDMEMBERS = data.filter(x => (x.IsSameCEOAddress == 'True') && (x.MEMBERTYPE == 'NOMINATEDMEMBERS'));
                        }


                    }
                    else if ($scope.SocietyDetailsData.BasicDetails.ActId == 7) {

                        ELECTEDMEMBERS = data.filter(x => (x.AddressFor == '0') && (x.MEMBERTYPE == 'ELECTEDMEMBERS'));

                        ALLMEMBERS = data.filter(x => (x.IsSameCEOAddress == 'True') && (x.AddressFor == '0') && (x.MEMBERTYPE == 'GENERALMEMBERS' || x.MEMBERTYPE == 'ELECTEDMEMBERS'));
                    }




                    var TableData10 = [];
                    var TableData10All = [];
                    var TableNominatedMembers = [];
                    if ($scope.SocietyDetailsData.BasicDetails.ActId != 7) {
                        if ($scope.SocietyDetailsData.BasicDetails.ActId == 3) {
                            var X = (NOMINATEDMEMBERS.length)
                            if (X > 0) {
                                for (var x = 0; x < X; x++) {
                                    TableNominatedMembers.push(
                                        {
                                            "Id": x,
                                            "Name": NOMINATEDMEMBERS[x].Name,
                                            "FatherName": NOMINATEDMEMBERS[x].FatherName,
                                            "POSTNAME": NOMINATEDMEMBERS[x].POSTNAME,
                                            "Aadh": NOMINATEDMEMBERS[x].AadharNo,
                                            "Gender": NOMINATEDMEMBERS[x].Gender == "F" ? 'FEMALE' : 'MALE',
                                            "DOB": NOMINATEDMEMBERS[x].DOB,
                                            "ContactNo": NOMINATEDMEMBERS[x].ContactNo,
                                            "Photo": NOMINATEDMEMBERS[x].Photo,
                                            "CategoryName": NOMINATEDMEMBERS[x].Category,
                                            "NominatedBy": NOMINATEDMEMBERS[x].NominatedBy == '2' ? 'Nabard' : (NOMINATEDMEMBERS[x].NominatedBy == '1' ? 'Government' : (NOMINATEDMEMBERS[x].NominatedBy == '3' ? 'RBI' : 'Technical Director')),
                                            "MEMBERTYPE": NOMINATEDMEMBERS[x].MEMBERTYPE,
                                            "MembershipNo": NOMINATEDMEMBERS[x].MembershipNo,
                                            "ShareAllotted": NOMINATEDMEMBERS[x].ShareAllotted,
                                            "ShareCapitalAmount": NOMINATEDMEMBERS[x].ShareCapitalAmount,
                                            "loaneeType": ($scope._language == 'en-us' ? ALLMEMBERS[x].loaneeTypeEn : ALLMEMBERS[x].loaneeTypeHi),
                                            "Address": NOMINATEDMEMBERS[x].Address,
                                            "AadhrCopy": NOMINATEDMEMBERS[x].AadhrCopy

                                        });
                                }
                                $scope.TableNominatedMembers = TableNominatedMembers;
                                $scope.DivNominated = true;
                            }
                            else
                                $scope.DivNominated = false;
                        }



                        var X = (ELECTEDMEMBERS.length)
                        for (var x = 0; x < X; x++) {
                            if (TableData10.filter(function (a) { return a.Name == ELECTEDMEMBERS[x].Name && a.FatherName == ELECTEDMEMBERS[x].FatherName && a.Aadh == ELECTEDMEMBERS[x].AadharNo }).length <= 0) {

                                TableData10.push(
                                    {
                                        "Id": x,
                                        "Name": ELECTEDMEMBERS[x].Name,
                                        "FatherName": ELECTEDMEMBERS[x].FatherName,
                                        "POSTNAME": ELECTEDMEMBERS[x].POSTNAME,
                                        "Aadh": ELECTEDMEMBERS[x].AadharNo,
                                        "Gender": ELECTEDMEMBERS[x].Gender == "F" ? 'FEMALE' : 'MALE',
                                        "DOB": ELECTEDMEMBERS[x].DOB,
                                        "ContactNo": ELECTEDMEMBERS[x].ContactNo,
                                        "Photo": ELECTEDMEMBERS[x].Photo,
                                        "CategoryName": ELECTEDMEMBERS[x].Category,
                                        "Occupation": ELECTEDMEMBERS[x].Occupation,
                                        "MEMBERTYPE": ELECTEDMEMBERS[x].MEMBERTYPE,
                                        "MembershipNo": ELECTEDMEMBERS[x].MembershipNo,
                                        "ShareAllotted": ELECTEDMEMBERS[x].ShareAllotted,
                                        "ShareCapitalAmount": ELECTEDMEMBERS[x].ShareCapitalAmount,
                                        "loaneeType": ($scope._language == 'en-us' ? ELECTEDMEMBERS[x].loaneeTypeEn : ELECTEDMEMBERS[x].loaneeTypeHi),
                                        "Address": ELECTEDMEMBERS[x].Address,
                                        "AadhrCopy": NOMINATEDMEMBERS[x].AadhrCopy
                                    });
                            }
                        }

                        $scope.TableData10 = TableData10;

                        var X = (ALLMEMBERS.length)
                        for (var x = 0; x < X; x++) {
                            if (TableData10All.filter(function (a) { return a.Name == ALLMEMBERS[x].Name && a.FatherName == ALLMEMBERS[x].FatherName && a.Aadh == ALLMEMBERS[x].AadharNo }).length <= 0) {

                                TableData10All.push(
                                    {
                                        "Id": x,
                                        "Name": ALLMEMBERS[x].Name,
                                        "FatherName": ALLMEMBERS[x].FatherName,
                                        "POSTNAME": ALLMEMBERS[x].POSTNAME,
                                        "Aadh": ALLMEMBERS[x].AadharNo,
                                        "Gender": ALLMEMBERS[x].Gender == "F" ? 'FEMALE' : 'MALE',
                                        "DOB": ALLMEMBERS[x].DOB,
                                        "ContactNo": ALLMEMBERS[x].ContactNo,
                                        "Photo": ALLMEMBERS[x].Photo,
                                        "CategoryName": ALLMEMBERS[x].Category,
                                        "Occupation": ALLMEMBERS[x].Occupation,
                                        "MEMBERTYPE": 'GENERALMEMBERS',
                                        "MembershipNo": ALLMEMBERS[x].MembershipNo,
                                        "ShareAllotted": ALLMEMBERS[x].ShareAllotted,
                                        "ShareCapitalAmount": ALLMEMBERS[x].ShareCapitalAmount,
                                        "loaneeType": ($scope._language == 'en-us' ? ALLMEMBERS[x].loaneeTypeEn : ALLMEMBERS[x].loaneeTypeHi),
                                        "Address": ALLMEMBERS[x].Address,
                                        "AadhrCopy": NOMINATEDMEMBERS[x].AadhrCopy
                                    });
                            }
                        }
                        $scope.TableData10All = TableData10All;
                    }

                    //SPORTS
                    if ($scope.SocietyDetailsData.BasicDetails.ActId == 7) {
                        var X = (ELECTEDMEMBERS.length);
                        for (var x = 0; x < X; x++) {
                            if (TableData10.filter(function (a) { return a.Name == ELECTEDMEMBERS[x].Name && a.FatherName == ELECTEDMEMBERS[x].FatherName && a.Aadh == ELECTEDMEMBERS[x].AadharNo }).length <= 0) {

                                TableData10.push(
                                    {
                                        "Id": x,
                                        "Name": ELECTEDMEMBERS[x].Name,
                                        "POSTNAME": ELECTEDMEMBERS[x].POSTNAME,
                                        "Aadh": ELECTEDMEMBERS[x].AadharNo,
                                        "Gender": ELECTEDMEMBERS[x].Gender == "F" ? 'FEMALE' : 'MALE',
                                        "DOB": ELECTEDMEMBERS[x].DOB,
                                        "ContactNo": ELECTEDMEMBERS[x].ContactNo,
                                        "Photo": ELECTEDMEMBERS[x].Photo,
                                        "CategoryName": ELECTEDMEMBERS[x].Category,
                                        "Occupation": ELECTEDMEMBERS[x].Occupation,
                                        "MEMBERTYPE": ELECTEDMEMBERS[x].MEMBERTYPE,
                                        "AadhrCopy": NOMINATEDMEMBERS[x].AadhrCopy
                                    });
                            }
                        }
                        $scope.TableData10 = TableData10;

                        var X = (ALLMEMBERS.length)
                        for (var x = 0; x < X; x++) {
                            if (TableData10All.filter(function (a) { return a.Name == ALLMEMBERS[x].Name && a.FatherName == ALLMEMBERS[x].FatherName && a.Aadh == ALLMEMBERS[x].AadharNo }).length <= 0) {

                                TableData10All.push(
                                    {
                                        "Id": x,
                                        "Name": ALLMEMBERS[x].Name,
                                        "POSTNAME": ALLMEMBERS[x].POSTNAME,
                                        "Aadh": ALLMEMBERS[x].AadharNo,
                                        "Gender": ALLMEMBERS[x].Gender == "F" ? 'FEMALE' : 'MALE',
                                        "DOB": ALLMEMBERS[x].DOB,
                                        "ContactNo": ALLMEMBERS[x].ContactNo,
                                        "Photo": ALLMEMBERS[x].Photo,
                                        "CategoryName": ALLMEMBERS[x].Category,
                                        "Occupation": ALLMEMBERS[x].Occupation,
                                        "MEMBERTYPE": 'GENERALMEMBERS',
                                        "AadhrCopy": NOMINATEDMEMBERS[x].AadhrCopy
                                    });
                            }
                        }
                        $scope.TableData10All = TableData10All;
                    }



                    if ($scope.SocietyDetailsData.BasicDetails.ActId == 1) {
                        $scope.Showforactidfirst = false;

                    }
                    else if ($scope.SocietyDetailsData.BasicDetails.ActId == 3) {
                        $scope.Showforactidfirst = true;
                    }

                    $scope.ActId = $scope.SocietyDetailsData.BasicDetails.ActId;
                    var newdab = data.filter(x => x.IsSameCEOAddress == true && x.AddressFor == 0)

                    $scope.SocietyDetailsData.OfficeDeatils.dtab = newdab.length > 0 ? newdab[0] : {};



                    var newdab = data.filter(x => x.AddressFor == 9 && x.IsSameCEOAddress == false)

                    $scope.SocietyDetailsData.OfficeDeatils.dtabnew = newdab.length > 0 ? newdab[0] : {};

                    var sachiv = data.filter(x => x.AddressFor == 11)
                    $scope.SocietyDetailsData.OfficeDeatils.Newscetrat = sachiv.length > 0 ? sachiv[0] : {};

                    var Treasurer = data.filter(x => x.AddressFor == 12)
                    $scope.SocietyDetailsData.OfficeDeatils.newTreasurer = Treasurer.length > 0 ? Treasurer[0] : {};


                    var CEODetails = data.filter(x => x.UserType == 1);//CEO
                    $scope.SocietyDetailsData.CEO = CEODetails.length > 0 ? CEODetails[0] : [];
                    if ($scope.SocietyDetailsData.CEO.Name != 'undefined' || $scope.EMitraTransactionId > 0) {
                        $scope.BtnAdminDetailShowhide = true;
                    }
                    else {
                        $scope.BtnAdminDetailShowhide = false;
                    }

                    var ChairmanDetails = data.filter(x => x.UserType == 2);//Chairman
                    $scope.SocietyDetailsData.Chairman = ChairmanDetails.length > 0 ? ChairmanDetails[0] : [];

                    var AdministratorDetails = data.filter(x => x.UserType == 3);//Appointed Administrator
                    $scope.SocietyDetailsData.Administrator = AdministratorDetails.length > 0 ? AdministratorDetails[0] : [];

                    $scope.SocietyDetailsData.Administrator.IsAdministratorAppointed = AdministratorDetails.length > 0 ? $scope.translation.Yes : $scope.translation.No;
                    $scope.IsAdministratorAppointed = AdministratorDetails.length > 0 ? true : false;

                    var MemberDetails = [];


                    //MemberDetails = data.filter(x => (x.UserType == 4 || x.UserType == 5) && x.IsSameCEOAddress == 'False');//Elected /Nomineted

                    //if (MemberDetails.length == 0) {
                    //    MemberDetails = data.filter(x => (x.UserType == 4 || x.UserType == 5));//Elected /Nomineted
                    //}

                    MemberDetails = data.filter(x => x.MEMBERTYPE == 'GENERALMEMBERS' && x.IsSameCEOAddress == true);
                    $scope.SocietyDetailsData.MemberDetails = MemberDetails;
                    if (MemberDetails.length > 0) {
                        $scope.hidemenber = true;
                    }
                    else {
                        $scope.hidemenber = false;
                    }
                    if (MemberDetails.length == 0) {
                        MemberDetails = data.filter(x => x.MEMBERTYPE == 'GENERALMEMBERS');//Elected /Nomineted
                    }
                    if ($scope.SocietyDetailsData.Administrator.IsAdministratorAppointed == 'हाँ' || $scope.SocietyDetailsData.Administrator.IsAdministratorAppointed == 'Yes') {
                        $scope.IsAppointed = true;
                    }

                    //var MemberDetails = data.filter(x => (x.UserType == 4 || x.UserType == 5) && x.IsSameCEOAddress == 'False');//Elected /Nominete
                    if (MemberDetails.length == 0) {
                        MemberDetails = data.filter(x => (x.UserType == 4 || x.UserType == 5));//Elected /Nomineted
                    }

                    $scope.SocietyDetailsData.EMD = data.filter(x => (x.MEMBERTYPE == 'ELECTEDMEMBERS') && x.IsSameCEOAddress == false);

                    //start sport View
                    //var sportChairmanDetails = data.filter(x => x.UserType == 1 && x.ActId == 7);//CEO
                    //$scope.SocietyDetailsData.ChairmanSport = sportChairmanDetails.length > 0 ? sportChairmanDetails[0] : [];

                    //var SportsectrateDetails = data.filter(x => x.UserType == 2 && x.ActId == 7);//sport sec
                    //$scope.SocietyDetailsData.sectratesport = SportsectrateDetails.length > 0 ? SportsectrateDetails[0] : [];

                    //var SporttrasDetails = data.filter(x => x.UserType == 3 && x.ActId == 7);//sport sec
                    //$scope.SocietyDetailsData.SportTrasurrdtsDetails = SporttrasDetails.length > 0 ? SporttrasDetails[0] : [];

                    //var sportMemberDetails = data.filter(x => x.UserType == 4 && x.ActId == 7 && x.AddressFor == 0);//Elected /Nomineted
                    //$scope.SocietyDetailsData.sportMemberDetails = sportMemberDetails;

                    var sporttrasurerDetails = data.filter(x => x.UserType == 5 && x.ActId == 7 && x.AddressFor == 0);//Elected /Nomineted
                    $scope.SocietyDetailsData.sporttrasurerDetails = sporttrasurerDetails;

                    //End sport view
                    var liqDetails = data.filter(x => x.UserType == 6);//LIQvideter 
                    $scope.SocietyDetailsData.liq = liqDetails.length > 0 ? liqDetails[0] : [];

                    if (liqDetails.length > 0) {
                        $scope.ShowLiquidator = true;
                        $scope.SubOtherDivShow = true;

                    } //LIQvideter 
                    else {
                        $scope.ShowLiquidator = false;
                        $scope.SubOtherDivShow = true;
                    }
                    //Bordmenber Hide
                    if (MemberDetails.length > 0) {
                        $scope.Hidemenbers = true;
                    }
                    else {
                        $scope.Hidemenbers = true;
                    }



                    var liqDetails = data.filter(x => x.UserType == 6);
                    $scope.SocietyDetailsData.liq = liqDetails.length > 0 ? liqDetails[0] : [];
                    if ($scope.SocietyDetailsData.BasicDetails.ISRDural == "Urban" || $scope.SocietyDetailsData.BasicDetails.IsRural == "0") {
                        $scope.divCity = true;
                        $scope.divBlock = false;
                        $scope.divWard = true;
                        $scope.divGP = false;
                        $scope.divVillage = false;
                        $scope.Showviewdat = false;
                        $scope.ShowviewdatU = true;
                    }
                    else if ($scope.SocietyDetailsData.BasicDetails.ISRDural == "Rural" || $scope.SocietyDetailsData.BasicDetails.IsRural == "1") {
                        $scope.divCity = false;
                        $scope.divBlock = true;
                        $scope.divWard = false;
                        $scope.divGP = true;
                        $scope.divVillage = true;
                        $scope.Showviewdat = true;
                        $scope.ShowviewdatU = false;
                    }

                }
                else {
                    $scope.SocietyDetailsData["BasicDetails"] = [];
                    $scope.SocietyDetailsData["AdministrativeDetails"] = [];
                }

                if ($scope.SocietyDetailsData.BasicDetails.ActId != "7") {
                    $scope.DivOther = true;
                    $scope.DivSport = false;
                }
                else {
                    $scope.DivOther = false;
                    $scope.DivSport = true;
                }



                if ($scope.SocietyDetailsData.BasicDetails.IsAffiliatedByDLSC == "Yes") {
                    $scope.IsRelationSportDLSC = true;
                }
                else {
                    $scope.IsRelationSportDLSC = false;
                }
                if ($scope.SocietyDetailsData.BasicDetails.IsAffiliatedBySOC == "Yes") {
                    $scope.IsRelationSportSOC = true;
                }
                else {
                    $scope.IsRelationSportSOC = false;

                }
                if ($scope.SocietyDetailsData.BasicDetails.IsAffiliatedByRSSC == "Yes") {
                    $scope.IsRelationSportRSSC = true;
                }
                else {
                    $scope.IsRelationSportRSSC = false;

                }


                if ($scope.SocietyDetailsData.BasicDetails.IsAffiliationBySLSA == "Yes") {
                    $scope.IsAffiliationBySLSA = true;
                }
                else {
                    $scope.IsAffiliationBySLSA = false;

                }

                if ($scope.SocietyDetailsData.BasicDetails.ISRDSSC == 'State Level') {

                    $scope.IsStatelevelF = false;
                    $scope.Caseofstate = true;
                    $scope.Caseofstatenot = false;

                }
                else {

                    $scope.IsStatelevelF = true;
                    $scope.Caseofstate = false;
                    $scope.Caseofstatenot = true;

                }

                if ($scope.SocietyDetailsData.BasicDetails.IsRural == "Urban" || $scope.SocietyDetailsData.BasicDetails.ISRDSSC == "District Level") {

                    $scope.IsStatelevelRural = true;
                    $scope.IsStatelevelRuralNO = false;
                    $scope.IsStatelevelF = false;
                }
                else if ($scope.SocietyDetailsData.BasicDetails.IsRural == "Rural" || $scope.SocietyDetailsData.BasicDetails.ISRDSSC == "District Level") {
                    $scope.IsStatelevelRuralNO = true;
                    $scope.IsStatelevelRural = false;
                    $scope.IsStatelevelF = false;

                }
                if ($scope.SocietyDetailsData.BasicDetails.IsAffiliatedByDLSC == "Yes" && $scope.SocietyDetailsData.BasicDetails.ISRDSSC == "District Level") {
                    $scope.caseState = true;

                }
                else {

                    $scope.caseState = false;
                }



                var select = 0;
                if (select == 1) {
                    $scope.newhide = true;
                }
                else {
                    $scope.newhide = false;
                }

                if (TableData10.length == 0)
                    $scope.DivOther22 = false;
                else
                    $scope.DivOther22 = true;

                if (TableData10All.length == 0)
                    $scope.DivMemberList = false;
                else
                    $scope.DivMemberList = true;

                $scope.IsPermanentSave = (data[0].IsPermanentSave);

            }).
            error(function (data, status) {
                alert("Error while fetching Society Details.");
            });

    };
    // END Show Society Details


    $scope.GetUplodedOthersDocuments = function (SocietyId, SocietyDirectory) {
        $(".blockUI").fadeIn("slow");
        $scope.SocietyOthersDocuments = [];
        $http.post(SiteUrl + "/Society/GetSocietyOthersDocuments", { "SocietyId": SocietyId }).
            success(function (data, status) {
                $(".blockUI").fadeOut("slow");
                $scope.WorkscopeDetailsData = [];
                data.DataList.forEach(function (item, index) {
                    $scope.SocietyOthersDocuments.push({ Id: index, Name: "/Content/SocietyProfiling/" + SocietyDirectory + "/" + item.DocumentURL, FileId: item.Id, IsFileUpload: true, FileName: item.DocumentName });
                });
            }).
            error(function (data, status) {
                $(".blockUI").fadeOut("slow");
                alert("Error while fetching Society Details.");
            });
    }

    $scope.ExecutiveMemberAmendmentList = [];
    $scope.GeneralMemberAmendmentList = [];
    $scope.GetMemberAmendmentBySocietyId = function (SocietyIdEnc) {
        debugger;
        $scope.ExecutiveMemberAmendmentList = [];
        $scope.GeneralMemberAmendmentList = [];
        $(".se-pre-con").fadeIn("slow");
        //alert(SocietyIdEnc);
        //$http.get("../Citizen/GetAGM_BODMList?SocietyIdEnc=" + SocietyIdEnc).
        return $http.post(SiteUrl + "/Society/GetMemberAmendmentBySocietyId", { "SocietyId": SocietyIdEnc, "AmendmentId": $scope.AmendmentId }).
            success(function (data, status) {
                $(".se-pre-con").fadeOut("slow");
                $scope.ExecutiveMemberAmendmentList = [];
                $scope.GeneralMemberAmendmentList = [];
                // $scope.MemberAmendmentList = data;
                //old
                data.forEach(function (item, index) {
                    //list.forEach(function (item, index) {
                    //console.log('item', item);
                    if ($scope.TableData10All.filter(function (x) { return x.Name.replace(/ /g, '') == item.Name.replace(/ /g, '') }).length <= 0) {
                        $scope.TableData10All.push(item);
                    }
                    if (item.MEMBERTYPE == 'ELECTEDMEMBERS') {
                        if ($scope.ExecutiveMemberAmendmentList.filter(function (x) { return x.Name == item.Name && x.FatherName == item.FatherName && x.Aadh == item.Aadh }).length <= 0) {
                            if (item.RequestType == 1) {
                                item.IsDelete = true;
                            }
                            $scope.ExecutiveMemberAmendmentList.push(item);

                        }
                    } else {
                        if ($scope.GeneralMemberAmendmentList.filter(function (x) { return x.Name == item.Name && x.FatherName == item.FatherName && x.Aadh == item.Aadh }).length <= 0) {
                            if (item.RequestType == 1) {
                                item.IsDelete = true;
                            }
                            $scope.GeneralMemberAmendmentList.push(item);
                        }
                    }
                });
                //

                //
                //$scope.MemberAmendmentList.forEach(function (item, indx) {
                //    if (item.RequestType == 1) {
                //        item.IsDelete = true;
                //    }
                //});
            }).
            error(function (data, status) {
                $(".se-pre-con").fadeOut("slow");
                ALLMEMBERS = [];
                alert('Error while fetching society list data.');
            });

    };


    // START Show Workscope Details
    $scope.ShowDetailsWorkscope = function (SID, ValidationFlag) {
        //debugger;
        $http.post(SiteUrl + "/Society/GetWorkscopeBySocietyId", { "SocietyId": SID, "EMitraTransactionId": $scope.EMitraTransactionId == undefined ? 0 : $scope.EMitraTransactionId }).
            success(function (data, status) {
                $scope.WorkscopeDetailsData = [];
                if (data.length > 0) {
                    //console.table('showDetailWork', data);
                    $scope.lstSocietyWorkScope = data;
                    $scope.singlearray = data[0];

                    if ($scope.singlearray.IsRSSC == "True") {
                        $scope.TrueDivForPrimarybody = false;
                        $scope.hidefilediv = false;
                    }
                    else {
                        $scope.TrueDivForPrimarybody = true;
                        $scope.hidefilediv = true;
                    }
                    if ($scope.singlearray.IsStatLevel != 1 && ($scope.singlearray.IsRuralUrban == "0" || $scope.singlearray.IsRuralUrban == "False")) {

                        $scope.IsStatelevelRural = true;
                        $scope.IsStatelevelRuralNO = false;
                        $scope.IsStatelevelF = false;
                        $scope.IsRuralUworkscope = true;
                        $scope.IsUrbanRworkscope = false;
                    }
                    else if ($scope.singlearray.IsRuralUrban == "1" || $scope.singlearray.IsRuralUrban == "True") {
                        $scope.IsStatelevelRuralNO = false;
                        $scope.IsStatelevelRural = false;
                        $scope.IsStatelevelF = true;
                        $scope.IsRuralUworkscope = false;
                        $scope.IsUrbanRworkscope = true;
                    }
                    $scope.SocietyRegistration.IsStatLevel = '';
                    if ($scope.singlearray.IsStatLevel == '0') {
                        $scope.SocietyRegistration.IsStatLevel = 'No';
                        //$scope.Addmorebtn(ValidationFlag);
                        $scope.deletebtnhide = false;
                        $scope.RuralurbanDiv = true;
                        $scope.grid = false;

                        if ($scope.singlearray.IsRuralUrban == '1') {
                            $scope.SocietyRegistration.Rural = 'true';
                            if ($scope.ActId == 7) {
                                $scope.IsStatelevelF = true;
                                $scope.IsStatelevelRural = false;
                            }
                            else {
                                $scope.IsStatelevelF = false;;
                            }
                        }
                        else {
                            $scope.SocietyRegistration.Rural = 'false';
                        }
                        $scope.grid = true;
                        $scope.InCaseofupdate = true;
                        //$scope.gridtwo = false;
                        // $scope.Addmorebtn();

                    }
                    else if ($scope.singlearray.IsStatLevel == '1' && $scope.SocietyRegistration != undefined) {
                        $scope.SocietyRegistration.IsStatLevel = 'Yes';
                    }



                    if ($scope.lstSocietyWorkScope.length > 0) {
                        $scope.DataYes = true;
                    }
                    else {
                        $scope.DataYes = false;
                    }
                }

                else {
                    $scope.SocietyDetailsData["WorkscopeDetailsData"] = [];

                }

            }).
            error(function (data, status) {
                alert("Error while fetching Society Details.");

            });

    };
    // END Show Workscope Details
    function getParameterFromURLByName(name, url = window.location.href) {
        name = name.replace(/[\[\]]/g, '\\$&');
        var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
            results = regex.exec(url);
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, ' '));
    }

    $scope.GetSocietyAmendmentDocuments = function (SID, AmendmentId) {
        //debugger;
        $http.post(SiteUrl + "/Society/GetSocietyAmendmentDocuments", { SocietyIdEnc: SID, AmendmentId: AmendmentId }).
            success(function (data, status) {
                $scope.FileCollection = [];
                var documents = JSON.parse(data);
                documents.forEach(function (item, index) {
                    $scope.FileCollection.push({ 'Id': item.DocumentType, 'FileType': '', 'File': item.DocumentURL, 'Title': '', FileName: item.DocumentURL, FileId: item.DocumentType, IsFileUpload: true });
                });
            }).
            error(function (data, status) {
                $scope.FileCollection = [];
            });
    }
    $scope.GetCurrentSocietyIDEnc = function () {


        var data = getParameterFromURLByName('SocietyIDEnc')

        //$http.get(SiteUrl + "/Society/GetCurrentSocietyIDEnc").
        //success(function (data, status) {
        var res = data.split("~");
        if (res.length > 2) {
            $scope.SocietyIDEnc = res[0];
            $scope.BackUrl = res[1];
            $scope.EMitraTransactionId = 0;
            $scope.AmendmentId = res[2];
            $scope.IsFirstApp = res[3];
            $scope.ShowDetails($scope.SocietyIDEnc, res[2]);
            $scope.ShowDetailsWorkscope($scope.SocietyIDEnc, res[2]);
            $scope.update(res[0]);
            $scope.GetSocietyAmendmentDocuments($scope.SocietyIDEnc, $scope.AmendmentId);
            $scope.GetAmendmentIssuedDocuments();
        }
        else if (res.length > 1) {
            $scope.SocietyIDEnc = res[0];
            $scope.BackUrl = res[1];
            $scope.ShowDetails($scope.SocietyIDEnc);
            $scope.ShowDetailsWorkscope($scope.SocietyIDEnc);
            $scope.update(res[0]);
        }
        //}).
        //error(function (data, status) {
        //    $scope.SocietyIDEnc = '';
        //   $scope.BackUrl = '';
        //});
    }

    $scope.SocietyPaymentTransectin = [];
    $scope.GetSocietyPaymentTransectin = function () {
        //debugger;
        $http.post(SiteUrl + "/ApplicationFlow/GetSocietyPaymentTransectin", JSON.stringify({ Details: {}, SocietyIdENC: $scope.SocietyIDEnc })).
            success(function (data1, status) {
                //console.table('GetSocietyPaymentTransectin', data1)
                $scope.SocietyPaymentTransectin = [];
                var dataa = JSON.parse(data1.DataList);
                dataa.forEach(function (itm, index) {
                    $scope.SocietyPaymentTransectin.push({
                        StatusMsg: itm.StatusMsg,
                        RequestString: JSON.parse(itm.RequestString == '' || itm.RequestString == undefined ? itm.ResponseString : itm.RequestString),
                        ResponseString: JSON.parse(itm.ResponseString == '' || itm.ResponseString == undefined ? itm.RequestString : itm.ResponseString),
                        CreatedIP: itm.CreatedIP,
                        CreationDate: itm.CreationDate,
                    });
                });

            }).
            error(function (data, status) {

            });
    }

    $scope.ApplicantDetails = [];
    $scope.GetSocietyApplicantDetails = function () {
        $http.post(SiteUrl + "/ApplicationFlow/GetSocietyApplicantDetails?SocietyIdENC=" + $scope.SocietyIDEnc + "&AmendmentId=" + $scope.AmendmentId).
            success(function (data1, status) {
                $scope.ApplicantDetails = [];
                $scope.ApplicantDetails = JSON.parse(data1);
                //console.table('ApplicantDetails', $scope.ApplicantDetails);
            }).
            error(function (data, status) {

            });
    }

    $scope.SaveSocietyApplicationFlowStatus = function () {

        if ($scope.SocietyDetailsData.BasicDetails.RegistrationNo == "1/JAIPUR/1896") {
            ShowOkMessage("Note:", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court. <a href='../Content/SocietyProfiling/1JAIPUR1896/HeighCourtObjection.pdf' target='_blank'>View More..</a>" : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती  <a href='../Content/SocietyProfiling/1JAIPUR1896/HeighCourtObjection.pdf' target='_blank'>View More..</a>", function () { });
            return;
        }


        if ($scope.ApplicationFlowMaster.StatusId != 0 && $scope.ApplicationFlowMaster.Remark != "") {
            if ($scope.ApplicationFlowMaster.StatusId != 17 && $scope.ApplicationFlowMaster.StatusId != 14) {
                if ($scope.ApplicationFlowMaster.StatusId == 5 || $scope.ApplicationFlowMaster.StatusId == 10 || $scope.ApplicationFlowMaster.StatusId == 20) {
                    if ($scope.ObjectionFlagBasic == false && $scope.ObjectionFlagAdmin == false && $scope.ObjectionFlagOffice == false) {
                        alert(_language == 'en-us' ? 'Please Select Objection Belong To.\n' : 'कृप्या आपत्ति संबंधित है चुनें|\n');
                    }
                    else {
                        $(".se-pre-con").fadeIn("slow");
                        $scope.ObjectionFlagBasic = true;
                        $http.post("../ApplicationFlow/SaveSocietyObjectionBelong", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "ObjectionFlagBasic": $scope.ObjectionFlagBasic, "ObjectionFlagAdmin": $scope.ObjectionFlagAdmin, "ObjectionFlagOffice": $scope.ObjectionFlagOffice }).
                            success(function (data, status) {
                                $(".se-pre-con").fadeOut("slow");
                                $scope.saveDataInDB();
                            }).
                            error(function (data, status) {
                                $(".se-pre-con").fadeOut("slow");
                                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                            });
                    }
                }
                else {
                    $scope.saveDataInDB();
                }
            }
            else {
                $http.post(SiteUrl + "/ApplicationFlow/VerifyAadhaarOTPForEsinghAmendment", { "OTP": $scope.ApplicationFlowMaster.OTP, "TXN": $scope.ApplicationFlowMaster.TXN, "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "StatusId": $scope.ApplicationFlowMaster.StatusId, "Remark": $scope.ApplicationFlowMaster.Remark, "IsAmendment": true, "AmendmentId": $scope.AmendmentId }).//$scope.SocietyAmendment.IsAmendment == undefined ? false : $scope.SocietyAmendment.IsAmendment
                    success(function (data, status) {

                        $(".se-pre-con").fadeOut("slow");
                        if (data == "Fail,-2") {
                            ShowOkMessage("", "SECRETARY dose not exist in member list", function () {
                                // location.reload();
                            });
                        } else
                            if (data == "Fail" || data == "0" || data == 0) {
                                ShowOkMessage("Error", "Certificate not Generate. There is some problem.Please try after some time or contact on support.", function () { });
                            } else
                                if (data != "Success") {
                                    alert(data);
                                }
                                else if (data == "Success") {
                                    alert('Application for Society Registration Approved');
                                    location.reload();
                                }
                    }).
                    error(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                        location.reload();
                    });
                //  /*
                AadhaarAuth("", $http, "", true, function (authData) {
                    //$scope.InsertAction(authData.TransId);
                    $scope.ApplicationFlowMaster.TXN = authData.TransId;

                    $(".se-pre-con").fadeIn("slow");

                    if ($scope.ApplicationFlowMaster.StatusId == 14) {
                        $scope.saveDataInDB();
                    } else {
                        $http.post(SiteUrl + "/ApplicationFlow/VerifyAadhaarOTPForEsinghAmendment", { "OTP": $scope.ApplicationFlowMaster.OTP, "TXN": $scope.ApplicationFlowMaster.TXN, "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "StatusId": $scope.ApplicationFlowMaster.StatusId, "Remark": $scope.ApplicationFlowMaster.Remark, "IsAmendment": true, "AmendmentId": $scope.AmendmentId }).//$scope.SocietyAmendment.IsAmendment == undefined ? false : $scope.SocietyAmendment.IsAmendment
                            success(function (data, status) {

                                $(".se-pre-con").fadeOut("slow");
                                if (data == "Fail,-2") {
                                    ShowOkMessage("", "SECRETARY dose not exist in member list", function () {
                                        // location.reload();
                                    });
                                } else
                                    if (data == "Fail" || data == "0" || data == 0) {
                                        ShowOkMessage("Error", "Certificate not Generate. There is some problem.Please try after some time or contact on support.", function () { });
                                    } else
                                        if (data != "Success") {
                                            alert(data);
                                        }
                                        else if (data == "Success") {
                                            alert('Application for Society Registration Approved');
                                            location.reload();
                                        }
                            }).
                            error(function (data, status) {
                                $(".se-pre-con").fadeOut("slow");
                                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                                location.reload();
                            });

                    }
                });

                //  */
                /*
                 AadhaarAuthEsign($http, function (authData) {
                     // debugger;
                     $scope.ApplicationFlowMaster.TXN = authData.TransId;
                     console.log("ApplicationFlowMaster" + $scope.ApplicationFlowMaster.TXN);
                     if (authData.TransId != '' && (authData.TransId).indexOf('NO') < 0) {
                         $(".se-pre-con").fadeIn("slow");
 
                         if ($scope.ApplicationFlowMaster == null || ($scope.ApplicationFlowMaster.StatusId ?? 0) == 0 || ($scope.ApplicationFlowMaster.Remark ?? '') == '') {
                             return;
                         }
 
 
                         if ($scope.ApplicationFlowMaster.StatusId == 14) {
                             $scope.saveDataInDB();
                         } else {
                             $http.post(SiteUrl + "/ApplicationFlow/VerifyAadhaarOTPForEsinghAmendment", { "OTP": $scope.ApplicationFlowMaster.OTP, "TXN": $scope.ApplicationFlowMaster.TXN, "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "StatusId": $scope.ApplicationFlowMaster.StatusId, "Remark": $scope.ApplicationFlowMaster.Remark, "IsAmendment": true, "AmendmentId": $scope.AmendmentId }).//$scope.SocietyAmendment.IsAmendment == undefined ? false : $scope.SocietyAmendment.IsAmendment
                                 success(function (data, status) {
 
                                     $(".se-pre-con").fadeOut("slow");
                                     if (data == "Fail,-2") {
                                         ShowOkMessage("", "SECRETARY dose not exist in member list", function () {
                                             // location.reload();
                                         });
                                     } else
                                         if (data == "Fail" || data == "0" || data == 0) {
                                             ShowOkMessage("Error", "Certificate not Generate. There is some problem.Please try after some time.", function () { });
                                            // ShowOkMessage("Error", "Certificate not Generate. There is some problem.Please try after some time or contact on support.", function () { });
 
                                         } else
                                             if (data != "Success") {
                                                 alert(data);
                                             }
                                             else if (data == "Success") {
                                                 alert('Application for Society Registration Approved');
                                                 location.reload();
                                             }
                                 }).
                                 error(function (data, status) {
                                     $(".se-pre-con").fadeOut("slow");
                                     alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                                     location.reload();
                                 });
 
                         }
                     }
                     else if (authData.TransId == "NO#Cancelled By User") { }
                     else {
                         alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                     }
                     $(".se-pre-con").fadeOut("slow");
                 });
                 */

            }
        }
        else {
            alert(_language == 'en-us' ? 'Please Select Status and Remark\n' : 'कृपया स्थिति और टिप्पणी जोड़ें|\n');
        }
    };

    $scope.ClearAppFlowForm = function () {
        $scope.ApplicationFlowMaster.Remark = '';
        $scope.ApplicationFlowMaster.StatusId = '0';
        $scope.ApplicationFlowMaster.OfficeId = '0';
        $scope.ReportSocietyFile = '';
        $scope.ShowOTPDiv = false;
        window.location = '/ApplicationFlow/ApplicationFlowAmendment';
    }
    $scope.UploadReportFile = function (file) {
        $scope.ReportSocietyFile = file[0];
    }
    $scope.UploadeReportFileInDB = function () {
        var formData = new FormData();
        formData.append("SocietyReportFile", $scope.ReportSocietyFile);
        formData.append("SocietyIDEnc", $scope.ApplicationFlowMaster.SocietyIDEnc);
        $http.post(SiteUrl + "/ApplicationFlow/SaveSocietyVerifyReportFile", formData,
            {
                withCredentials: true,
                headers: { 'Content-Type': undefined },
                transformRequest: angular.identity
            }).
            success(function (data, status) {
            }).
            error(function (data, status) {
            });
    }
    $scope.saveDataInDB = function () {
        $scope.showLoader = true;
        if ($scope.ApplicationFlowMaster.StatusId == 3 || $scope.ApplicationFlowMaster.StatusId == 9 || $scope.ApplicationFlowMaster.StatusId == 12 || $scope.ApplicationFlowMaster.StatusId == 19 || $scope.ApplicationFlowMaster.StatusId == 23 || $scope.ApplicationFlowMaster.StatusId == 35 || $scope.ApplicationFlowMaster.StatusId == 36 || $scope.ApplicationFlowMaster.StatusId == 1058) {
            if ($scope.ApplicationFlowMaster.OfficeId == '0') {
                alert("Please Select Officer.")
                return;
            }
            else {
                $scope.ApplicationFlowMaster.UserId = $scope.ApplicationFlowMaster.OfficeId;
            }
        }
        if ($scope.ReportSocietyFile == undefined && $scope.ApplicationFlowMaster.StatusId == 36) {
            alert('en-us' ? '\n  Please Upload File(PDF)' : '\n  कृपया फ़ाइल अपलोड करें(पीडीएफ) |');
            return;
        }
        else if ($scope.ReportSocietyFile != undefined && $scope.ApplicationFlowMaster.StatusId == 36) {
            $scope.UploadeReportFileInDB();
        }

        if ($scope.ApplicationFlowMaster.StatusId == 13 || $scope.ApplicationFlowMaster.StatusId == 21 || $scope.ApplicationFlowMaster.StatusId == 6) {
            ShowAlertMessage("Warning", 'en-us' ? '\n  Are you sure you want to reject this society application ?' : '\n  क्या आप वाकई इस सोसायटी एप्लिकेशन को अस्वीकार करना चाहते हैं?', function () {
                $(".se-pre-con").fadeIn("slow");
                $http.post(SiteUrl + "/ApplicationFlow/SaveSocietyApplicationFlowAmendment1958Status", { "OTP": $scope.ApplicationFlowMaster.OTP, "TXN": $scope.ApplicationFlowMaster.TXN, "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "Remark": $scope.ApplicationFlowMaster.Remark, "StatusId": $scope.ApplicationFlowMaster.StatusId, "UserId": $scope.ApplicationFlowMaster.UserId, "AmendmendAmount": $scope.ApplicationFlowMaster.AmendmendAmount, "ReceiptNumber": $scope.ApplicationFlowMaster.ReceiptNumber, "AmendmentId": $scope.AmendmentId }).
                    success(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        if (data == 1) {
                            if ($scope.ApplicationFlowMaster.StatusId != 17) {
                                ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                            }
                            else if ($scope.ApplicationFlowMaster.StatusId == 17) {
                                $scope.CertificateGenerate($scope.ApplicationFlowMaster.SocietyIDEnc);
                            }
                            else {
                                ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                            }
                        }
                        else if (data == -2) {
                            ShowOkMessage("", "SECRETARY dose not exist in member list", function () { });
                        }
                        else if (data == -3) {
                            ShowOkMessage("", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court." : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती|", function () { });
                        }


                        else {
                            $(".se-pre-con").fadeOut("slow");
                            if ($scope.ApplicationFlowMaster.StatusId == 14 && data.toString() == "Invalid OTP!") {
                                ShowOkMessage("", data.toString(), function () { });
                            } else {
                                ShowOkMessage("", _language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n', function () { });
                            }
                        }
                    }).
                    error(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        alert("Error while insert");
                    });

            });
        } else {
            $(".se-pre-con").fadeIn("slow");
            $http.post(SiteUrl + "/ApplicationFlow/SaveSocietyApplicationFlowAmendment1958Status", { "OTP": $scope.ApplicationFlowMaster.OTP, "TXN": $scope.ApplicationFlowMaster.TXN, "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "Remark": $scope.ApplicationFlowMaster.Remark, "StatusId": $scope.ApplicationFlowMaster.StatusId, "UserId": $scope.ApplicationFlowMaster.UserId, "AmendmendAmount": $scope.ApplicationFlowMaster.AmendmendAmount, "ReceiptNumber": $scope.ApplicationFlowMaster.ReceiptNumber, "AmendmentId": $scope.AmendmentId }).
                success(function (data, status) {
                    $(".se-pre-con").fadeOut("slow");
                    if (data == 1) {
                        if ($scope.ApplicationFlowMaster.StatusId != 17) {
                            ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                        }
                        else if ($scope.ApplicationFlowMaster.StatusId == 17) {
                            $scope.CertificateGenerate($scope.ApplicationFlowMaster.SocietyIDEnc);
                        }
                        else {
                            ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                        }
                    }
                    else if (data == -2) {
                        ShowOkMessage("", "SECRETARY dose not exist in member list", function () { });
                    }
                    else if (data == -3) {
                        ShowOkMessage("", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court." : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती|", function () { });
                    }
                    else {
                        $(".se-pre-con").fadeOut("slow");
                        if ($scope.ApplicationFlowMaster.StatusId == 14 && data.toString() == "Invalid OTP!") {
                            ShowOkMessage("", data.toString(), function () { });
                        } else {
                            ShowOkMessage("", _language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n', function () { });
                        }
                    }
                }).
                error(function (data, status) {
                    $(".se-pre-con").fadeOut("slow");
                    alert("Error while insert");
                });
        }
        $scope.showLoader = false;
    };

    //$scope.saveDataInDB = function () {
    //    $scope.showLoader = true;
    //    $http.post("../ApplicationFlow/SaveSocietyApplicationFlowStatus", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "Remark": $scope.ApplicationFlowMaster.Remark, "StatusId": $scope.ApplicationFlowMaster.StatusId, "UserId": $scope.ApplicationFlowMaster.UserId }).
    //        success(function (data, status) {
    //            if (data == 1) {

    //                if ($scope.ApplicationFlowMaster.StatusId == 14) {
    //                    $scope.BankOpeningCertificateGenerate($scope.ApplicationFlowMaster.SocietyIDEnc);
    //                }
    //                else if ($scope.ApplicationFlowMaster.StatusId != 17) {
    //                    alert(_language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n');
    //                    location.reload();
    //                    //window.location = '../ApplicationFlow/ApplicationFlow';
    //                }
    //                else if ($scope.ApplicationFlowMaster.StatusId == 17) {
    //                    $scope.CertificateGenerate($scope.ApplicationFlowMaster.SocietyIDEnc);
    //                }
    //                else {
    //                    alert(_language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n');
    //                    location.reload();
    //                    //window.location = '../ApplicationFlow/ApplicationFlow';
    //                }
    //                // else if ($scope.ApplicationFlowMaster.ActId == '3') {
    //                //    $scope.CertificateGenerate($scope.ApplicationFlowMaster.SocietyIDEnc);
    //                //}
    //                //else if ($scope.ApplicationFlowMaster.ActId == '7') {
    //                //    $scope.CertificateGenerate($scope.ApplicationFlowMaster.SocietyIDEnc);
    //                //}
    //                //else {
    //                //    window.location = '/ApplicationFlow/ApplicationFlow';
    //                //}
    //            }
    //            else {
    //                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
    //                location.reload();
    //                    //window.location = '/ApplicationFlow/ApplicationFlow';
    //            }
    //        }).
    //        error(function (data, status) {
    //            alert("Error while insert");
    //        });
    //    $scope.showLoader = false;
    //}

    $scope.CertificateGenerate = function (SocietyIDEnc) {

        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/ApplicationFlow/CertificateGenerate/?SocietyIDEnc=" + SocietyIDEnc).
            success(function (data, status) {
                $(".se-pre-con").fadeOut("slow");
                alert(_language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n');
                location.reload();
            }).
            error(function (data1, status) {
                $(".se-pre-con").fadeOut("slow");
                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                location.reload();
            });
    }
    $scope.BankOpeningCertificateGenerate = function (SocietyIDEnc) {
        $(".se-pre-con").fadeIn("slow");
        $http.get(SiteUrl + "/ApplicationFlow/BankOpeningCertificateGenerate/?SocietyIDEnc=" + SocietyIDEnc).
            success(function (data, status) {
                $(".se-pre-con").fadeOut("slow");
                alert(_language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n');
                location.reload();
            }).
            error(function (data1, status) {
                $(".se-pre-con").fadeOut("slow");
                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                location.reload();
            });
    }
    $scope.VerifyOTP = function () {
        if ($scope.ApplicationFlowMaster.OTP != '') {
            $(".se-pre-con").fadeIn("slow");
            if ($scope.ApplicationFlowMaster.StatusId == 14) {
                $scope.saveDataInDB();
            } else {
                $http.post(SiteUrl + "/ApplicationFlow/VerifyAadhaarOTPForEsinghAmendment", { "OTP": $scope.ApplicationFlowMaster.OTP, "TXN": $scope.ApplicationFlowMaster.TXN, "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "StatusId": $scope.ApplicationFlowMaster.StatusId, "Remark": $scope.ApplicationFlowMaster.Remark, "IsAmendment": false, "AmendmentId": $scope.AmendmentId }).//$scope.SocietyAmendment.IsAmendment == undefined ? false : $scope.SocietyAmendment.IsAmendment
                    success(function (data, status) {

                        $(".se-pre-con").fadeOut("slow");
                        if (data == "Fail,-2") {
                            ShowOkMessage("", "SECRETARY dose not exist in member list", function () {
                                // location.reload();
                            });
                        } else
                            if (data == "Fail" || data == "0" || data == 0) {
                                ShowOkMessage("Error", "Certificate not Generate. There is some problem.Please try after some time or contact on support.", function () { });
                            } else
                                if (data != "Success") {
                                    alert(data);
                                }
                                else if (data == "Success") {
                                    alert('Application for Society Registration Approved');
                                    location.reload();
                                }
                    }).
                    error(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                        location.reload();
                    });
            }
        }
        else {
            alert(_language == 'en-us' ? 'Please enter OTP\n' : 'कृपया OTP चुने|\n');
        }
    };

    // on page load

    $scope.GetCurrentUserId = function () {
        $http.get("../ApplicationFlow/GetCurrentUserId").
            success(function (data, status) {
                $scope.BaseUserId = data;
            }).
            error(function (data, status) {
                $scope.BaseUserId = '';
            });
    }
    $scope.AmendmentIssuedDocuments = [];
    $scope.GetAmendmentIssuedDocuments = function () {
        $scope.AmendmentIssuedDocuments = [];
        //  $http.get("/ApplicationFlow/SocietyProceesStatusList/?WhereClause= and IsActive=1 and SocietyProceesStatusIdParent=" + StatusId + " AND WorkOnActId=" + ActId).
        $http.post("../Society/GetAmendmentIssuedDocuments?Amendmentid=" + $scope.AmendmentId).
            success(function (data, status) {
                $scope.AmendmentIssuedDocuments = data.DataList;
            }).
            error(function (data, status) {
                $scope.AmendmentIssuedDocuments = [];
            });
    };

    $scope.SocietyProceesStatusList = function (StatusId, ActId, SocietyIDEnc) {
        $scope.SocietyProceesStatus = [];
        //  $http.get("/ApplicationFlow/SocietyProceesStatusList/?WhereClause= and IsActive=1 and SocietyProceesStatusIdParent=" + StatusId + " AND WorkOnActId=" + ActId).
        $http.post("../ApplicationFlow/SocietyProceesStatusList", { "StatusId": StatusId, "WorkOnActId": ActId, "SocietyIDEnc": SocietyIDEnc, "IsAmendment": true, "AmendmentId": $scope.AmendmentId }).

            success(function (data, status) {
                $scope.SocietyProceesStatus = data;
            }).
            error(function (data, status) {
                $scope.SocietyProceesStatus = [];
            });
    };
    $scope.OldFiles = [];
    $scope.GetOldFiles = function (RegistrationNO) {
        $http.get("../Citizen/GetOldSiteDirectories?RegistrationNO=" + RegistrationNO).
            success(function (data, status) {
                $scope.OldFiles = data;
            }).
            error(function (data, status) {
                $scope.OldFiles = [];
            });
    }


    $scope.GetAppliFlowList = function () {
        $scope.showLoader = true;
        $http.get("../ApplicationFlow/GetSocietyAppliFlowList").
            success(function (data, status) {
                var radioValue = $("input[name='gender']:checked").val();
                if (radioValue == 'R') {
                    $scope.ApplicationFlowList = data.filter(x => x.StatusId == 6 || x.StatusId == 13 || x.StatusId == 21 || x.StatusId == 16 || x.StatusId == 18 || x.StatusId == 34 || x.StatusId == 29); // Rejected(6,13,21) AutoClose(16,18,34,29)
                }
                else if (radioValue == 'A') {
                    $scope.ApplicationFlowList = data.filter(x => x.StatusId == 17 || x.StatusId == 26); // Approved(17,26)
                }
                else if (radioValue == 'O') {
                    $scope.ApplicationFlowList = data.filter(x => x.StatusId == 5 || x.StatusId == 10 || x.StatusId == 20 || x.StatusId == 27); // Objection(5,10,20,27)
                }
                else if (radioValue == 'PA') {
                    $scope.ApplicationFlowList = data.filter(x => x.StatusId != 5 && x.StatusId != 10 && x.StatusId != 20 && x.StatusId != 27 && x.StatusId != 6 && x.StatusId != 13 && x.StatusId != 21 && x.StatusId != 16 && x.StatusId != 18 && x.StatusId != 34 && x.StatusId != 29 && x.StatusId != 17 && x.StatusId != 26); // Pending
                }
                else {
                    $scope.ApplicationFlowList = data.filter(x => x.UserId == $scope.BaseUserId); // Panding Self
                }
                $scope.colsort = "";
                $scope.reverseSort = false;
                $scope.sortData = function (column) {
                    $scope.reverseSort = ($scope.colsort == column) ? !$scope.reverseSort : false;
                    $scope.colsort = column;
                };
                $scope.getSortClass = function (column) {
                    if ($scope.colsort == column) {
                        return $scope.reverseSort ? 'arrow-down' : 'arrow-up'
                    }
                    return '';
                };
            }).
            error(function (data1, status) {

            });
        $(".se-pre-con").fadeOut("slow");
    }

    $scope.GetApplicationFlowSociety = function (SocietyIDEnc) {
        //debugger;
        $scope.showLoader = true;
        $http.get("../ApplicationFlow/GetApplicationFlowSocietyAmendment1958/?SocietyIDEnc=" + SocietyIDEnc + "&AmendmentId=" + $scope.AmendmentId).
            success(function (data, status) {
                //console.log('data-1', data);
                $scope.ApplicationFlowSociety = data;
                //console.log('$scope.ApplicationFlowSociety', $scope.ApplicationFlowSociety)
                //$scope.BaseUserId = data.filter(x => x.StatusId == 3)[0].UserId;
                $scope.BaseStatusId = data[0].StatusId;
                //  alert(($scope.BaseUserId));
                $scope.colsort = "";
                $scope.reverseSort = false;
                $scope.sortData = function (column) {
                    $scope.reverseSort = ($scope.colsort == column) ? !$scope.reverseSort : false;
                    $scope.colsort = column;
                };
                $scope.getSortClass = function (column) {
                    if ($scope.colsort == column) {
                        return $scope.reverseSort ? 'arrow-down' : 'arrow-up'
                    }
                    return '';
                };
            }).
            error(function (data1, status) {

            });
        $scope.showLoader = true;
    }


    $scope.update = function (SocietyIDEnc) {
        $scope.showLoader = true;
        //$scope.IsSocietyAmendment = item.IsAmendment;
        // $http.post("../AppicationView/GetSocietyDetailBySocietyIDEnc", { "SocietyIDEnc": SocietyIDEnc }).
        $http.post(SiteUrl + "../ApplicationFlow/GetSocietyDetailBySocietyIDEncAmendment", { "AmendmentId": $scope.AmendmentId }).
            success(function (data, status) {
                $scope.GetApplicationFlowSociety(SocietyIDEnc);
                $scope.SocietyProceesStatusList(data[0].StatusId, data[0].ActId, $scope.SocietyIDEnc);
                $scope.CurrentStatusId = data[0].StatusId;
                $scope.ApplicationFlowMaster.SocietyIDEnc = SocietyIDEnc;
                $scope.ApplicationFlowMaster.ActId = data[0].ActId;
                $scope.ApplicationFlowMaster.SocietyName = data[0].SocietyName;
                $scope.ApplicationFlowMaster.RegistrationNo = data[0].RegistrationNo;
                $scope.ApplicationFlowMaster.UserId = data[0].UserId;
                //$scope.ApplicationFlowMaster.IsEsignStage = data[0].IsEsignStage;
                $scope.filterdata = data.filter(x => x.ChangeID === $scope.AmendmentId);
                if ($scope.filterdata.length > 0) {
                    $scope.ApplicationFlowMaster.IsEsignStage = $scope.filterdata[0].IsEsignStage;
                }
            }).error(function (data, status) {
                $scope.SocietyIDEnc = '';
                $scope.BackUrl = '';
            });
        $scope.showLoader = false;

        //
        //if ($scope.IsFirstApp == "1") {
        //    $scope.GetCurrentUserId();
        //}
        //else if ($scope.IsFirstApp == "0") {

        //    $scope.BaseUserId = 0;

        //}
        //
    };

    $scope.GetRoleList = function () {
        $scope.RoleList = [];
        $scope.RoleId = '0';
        $scope.OfficerData = [];
        if ($scope.ApplicationFlowMaster.StatusId == 3 || $scope.ApplicationFlowMaster.StatusId == 9 || $scope.ApplicationFlowMaster.StatusId == 12 || $scope.ApplicationFlowMaster.StatusId == 19 || $scope.ApplicationFlowMaster.StatusId == 23 || $scope.ApplicationFlowMaster.StatusId == 35 || $scope.ApplicationFlowMaster.StatusId == 36 || $scope.ApplicationFlowMaster.StatusId == 1058) {
            $http.post(SiteUrl + "/ApplicationFlow/GetRoleListForApplicationStatus", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "NextStatusId": $scope.ApplicationFlowMaster.StatusId, "CurrentStatusId": $scope.CurrentStatusId }).
                success(function (data, status) {
                    $scope.RoleList = data;
                    if (data.length > 0) {
                        $("#ddlRole").attr("disabled", 'disabled');
                        $scope.RoleId = data[0].RoleID;
                        $scope.GetOfficer();
                    }
                }).
                error(function (data, status) {
                    $scope.RoleList = [];
                });
        }
    };

    $scope.GetOfficer = function () {
        $scope.OfficerData = [];
        if ($scope.ApplicationFlowMaster.StatusId == 3 || $scope.ApplicationFlowMaster.StatusId == 9 || $scope.ApplicationFlowMaster.StatusId == 12 || $scope.ApplicationFlowMaster.StatusId == 19 || $scope.ApplicationFlowMaster.StatusId == 23 || $scope.ApplicationFlowMaster.StatusId == 35 || $scope.ApplicationFlowMaster.StatusId == 36 || $scope.ApplicationFlowMaster.StatusId == 1058) {
            $http.post(SiteUrl + "/ApplicationFlow/GetOfficerBySocietyIDEnc", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "NextStatusId": $scope.ApplicationFlowMaster.StatusId, "CurrentStatusId": $scope.CurrentStatusId, "RoleId": $scope.RoleId }).
                success(function (data, status) {
                    $scope.ApplicationFlowMaster.OfficeId = '0';
                    $scope.OfficerData = data;
                    if (data.length > 0) {
                        $("#ddlOffice").attr("disabled", 'disabled');
                        $scope.ApplicationFlowMaster.OfficeId = data[0].userid;
                    }
                }).
                error(function (data, status) {
                    $scope.OfficerData = [];
                });
        }
    };

    $scope.PaymentProcess = function () {
        $http.get(SiteUrl + "/Emitra/PayServices/?AppRequestID=" + $scope.EMitraTransactionId).
            success(function (data, status) {
                if (data > 0) {
                    alert('Payment Successful Received');
                    window.location = "../Citizen/SocietyProfile";
                }
                else {
                    ShowModelAlert("Society Administrative Details", 'Issue in Payment Receiveing Please Try after Some time');
                }


            }).
            error(function (data, status) {
                $scope.SocietyRegisteredOffice = [];
            });
    }

    $scope.BackToPage = function () {
        var RightBankUrl = $scope.BackUrl.replaceAll("_", "/");
        window.location = RightBankUrl;
    }

    String.prototype.replaceAll = function (searchStr, replaceStr) {
        var str = this;
        // no match exists in string?
        if (str.indexOf(searchStr) === -1) {
            // return string
            return str;
        }
        // replace and remove first match, and do another recursirve search/replace
        return (str.replace(searchStr, replaceStr)).replaceAll(searchStr, replaceStr);
    }



    // eSign process 2.1 on 29-06-2026
    $scope.RedirectToESPportal = function () {
        debugger;
        $scope.GenerateAmendmentCertificateLatter().then(function (data) {
            debugger;
            $scope.dataPayload = data;
            $scope.esignData = {
                SiteUrl: SiteUrl,
                DocType: $scope.dataPayload.DocType,
                ReturnPath: $scope.dataPayload.ReturnPath,
                DocumentPath: $scope.dataPayload.DocPath,
                DocumentName: $scope.dataPayload.DocName,
                docid: $scope.AmendmentId,
                SocietyIDEnc: $scope.ApplicationFlowMaster.SocietyIDEnc,
                Remark: $scope.ApplicationFlowMaster.Remark,
                StatusId: $scope.ApplicationFlowMaster.StatusId,
                IsAmendment: true,
                AmendmendAmount: "",
                ReceiptNumber: "",
                Location: $scope.dataPayload.Location,
                Desination: $scope.dataPayload.Designation
            };

            if (!$scope.esignData.DocumentPath || !$scope.esignData.DocumentName) {
                alert("Not valid document");
                return;
            }
            console.log('esignData', $scope.esignData);
            EsignCommonData.validateEsign($http, $scope.esignData, function () {
                EsignCommonData.startEsign($http, $scope.esignData, function (xml) {
                    console.log('xml', xml);
                    EsignCommonData.redirectToESP(xml);
                });
            });

        }).catch(function (err) {
            console.error(err);
            alert("Error generating eSign certificate");
        });
    };
    $scope.GenerateAmendmentCertificateLatter = function () {
        $(".se-pre-con").fadeIn("slow");
        return $http.post(SiteUrl + "/ApplicationFlow/GenerateAmendmentCertificate", {
            "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "StatusId": $scope.ApplicationFlowMaster.StatusId, "Remark": $scope.ApplicationFlowMaster.Remark, "IsAmendment": true, "AmendmentId": $scope.AmendmentId
        }).then(function (response) {
            $(".se-pre-con").fadeOut("slow");
            return response.data;
        }).catch(function (error) {
            console.error(error);
            alert("Error generating certificate");
            throw error;
        })
    };

    $scope.SaveSocietyApplicationFlowStatusNew = function () {

        if ($scope.SocietyDetailsData.BasicDetails.RegistrationNo == "1/JAIPUR/1896") {
            ShowOkMessage("Note:", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court. <a href='../Content/SocietyProfiling/1JAIPUR1896/HeighCourtObjection.pdf' target='_blank'>View More..</a>" : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती  <a href='../Content/SocietyProfiling/1JAIPUR1896/HeighCourtObjection.pdf' target='_blank'>View More..</a>", function () { });
            return;
        }


        if ($scope.ApplicationFlowMaster.StatusId != 0 && $scope.ApplicationFlowMaster.Remark != "") {
            if ($scope.ApplicationFlowMaster.StatusId != 17 && $scope.ApplicationFlowMaster.StatusId != 14) {
                if ($scope.ApplicationFlowMaster.StatusId == 5 || $scope.ApplicationFlowMaster.StatusId == 10 || $scope.ApplicationFlowMaster.StatusId == 20) {
                    if ($scope.ObjectionFlagBasic == false && $scope.ObjectionFlagAdmin == false && $scope.ObjectionFlagOffice == false) {
                        alert(_language == 'en-us' ? 'Please Select Objection Belong To.\n' : 'कृप्या आपत्ति संबंधित है चुनें|\n');
                    }
                    else {
                        $(".se-pre-con").fadeIn("slow");
                        $scope.ObjectionFlagBasic = true;
                        $http.post("../ApplicationFlow/SaveSocietyObjectionBelong", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "ObjectionFlagBasic": $scope.ObjectionFlagBasic, "ObjectionFlagAdmin": $scope.ObjectionFlagAdmin, "ObjectionFlagOffice": $scope.ObjectionFlagOffice }).
                            success(function (data, status) {
                                $(".se-pre-con").fadeOut("slow");
                                $scope.saveDataInDBNew();
                            }).
                            error(function (data, status) {
                                $(".se-pre-con").fadeOut("slow");
                                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
                            });
                    }
                }
                else {
                    $scope.saveDataInDBNew();
                }
            }
            else {
                // New ESP Response 
                if ($scope.ApplicationFlowMaster.StatusId == 14) {
                    $scope.saveDataInDBNew();
                }
            }
        }
        else {
            alert(_language == 'en-us' ? 'Please Select Status and Remark\n' : 'कृपया स्थिति और टिप्पणी जोड़ें|\n');
        }
    };

    $scope.saveDataInDBNew = function () {
        $scope.showLoader = true;
        if ($scope.ApplicationFlowMaster.StatusId == 3 || $scope.ApplicationFlowMaster.StatusId == 9 || $scope.ApplicationFlowMaster.StatusId == 12 || $scope.ApplicationFlowMaster.StatusId == 19 || $scope.ApplicationFlowMaster.StatusId == 23 || $scope.ApplicationFlowMaster.StatusId == 35 || $scope.ApplicationFlowMaster.StatusId == 36 || $scope.ApplicationFlowMaster.StatusId == 1058) {
            if ($scope.ApplicationFlowMaster.OfficeId == '0') {
                alert("Please Select Officer.")
                return;
            }
            else {
                $scope.ApplicationFlowMaster.UserId = $scope.ApplicationFlowMaster.OfficeId;
            }
        }
        if ($scope.ReportSocietyFile == undefined && $scope.ApplicationFlowMaster.StatusId == 36) {
            alert('en-us' ? '\n  Please Upload File(PDF)' : '\n  कृपया फ़ाइल अपलोड करें(पीडीएफ) |');
            return;
        }
        else if ($scope.ReportSocietyFile != undefined && $scope.ApplicationFlowMaster.StatusId == 36) {
            $scope.UploadeReportFileInDB();
        }

        if ($scope.ApplicationFlowMaster.StatusId == 13 || $scope.ApplicationFlowMaster.StatusId == 21 || $scope.ApplicationFlowMaster.StatusId == 6) {
            ShowAlertMessage("Warning", 'en-us' ? '\n  Are you sure you want to reject this society application ?' : '\n  क्या आप वाकई इस सोसायटी एप्लिकेशन को अस्वीकार करना चाहते हैं?', function () {
                $(".se-pre-con").fadeIn("slow");
                $http.post(SiteUrl + "/ApplicationFlow/SaveSocietyApplicationFlowAmendment1958StatusNew", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "Remark": $scope.ApplicationFlowMaster.Remark, "StatusId": $scope.ApplicationFlowMaster.StatusId, "UserId": $scope.ApplicationFlowMaster.UserId, "AmendmendAmount": $scope.ApplicationFlowMaster.AmendmendAmount, "ReceiptNumber": $scope.ApplicationFlowMaster.ReceiptNumber, "AmendmentId": $scope.AmendmentId }).
                    success(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        if (data == 1) {
                            if ($scope.ApplicationFlowMaster.StatusId != 17) {
                                ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                            }
                            else if ($scope.ApplicationFlowMaster.StatusId == 17) {
                                $scope.RedirectToESPportal();
                            }
                            else {
                                ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                            }
                        }
                        else if (data == -2) {
                            ShowOkMessage("", "SECRETARY dose not exist in member list", function () { });
                        }
                        else if (data == -3) {
                            ShowOkMessage("", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court." : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती|", function () { });
                        }


                        else {
                            $(".se-pre-con").fadeOut("slow");
                            if ($scope.ApplicationFlowMaster.StatusId == 14) {
                                ShowOkMessage("", data.toString(), function () { });
                            } else {
                                ShowOkMessage("", _language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n', function () { });
                            }
                        }
                    }).
                    error(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        alert("Error while insert");
                    });

            });
        } else {
            $(".se-pre-con").fadeIn("slow");
            $http.post(SiteUrl + "/ApplicationFlow/SaveSocietyApplicationFlowAmendment1958StatusNew", { "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "Remark": $scope.ApplicationFlowMaster.Remark, "StatusId": $scope.ApplicationFlowMaster.StatusId, "UserId": $scope.ApplicationFlowMaster.UserId, "AmendmendAmount": $scope.ApplicationFlowMaster.AmendmendAmount, "ReceiptNumber": $scope.ApplicationFlowMaster.ReceiptNumber, "AmendmentId": $scope.AmendmentId }).
                success(function (data, status) {
                    $(".se-pre-con").fadeOut("slow");
                    if (data == 1) {
                        if ($scope.ApplicationFlowMaster.StatusId != 17) {
                            ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                        }
                        else if ($scope.ApplicationFlowMaster.StatusId == 17) {
                            //$scope.RedirectToESPportal();
                        }
                        else {
                            ShowOkMessage("", _language == 'en-us' ? 'Data Save Sucess\n' : 'डेटा सहेजा गया है\n', function () { location.reload(); });
                        }
                    }
                    else if (data == -2) {
                        ShowOkMessage("", "SECRETARY dose not exist in member list", function () { });
                    }
                    else if (data == -3) {
                        ShowOkMessage("", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court." : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती|", function () { });
                    }
                    else {
                        $(".se-pre-con").fadeOut("slow");
                        if ($scope.ApplicationFlowMaster.StatusId == 14) {
                            ShowOkMessage("", data.toString(), function () { });
                        } else {
                            ShowOkMessage("", _language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n', function () { });
                        }
                    }
                }).
                error(function (data, status) {
                    $(".se-pre-con").fadeOut("slow");
                    alert("Error while insert");
                });
        }
        $scope.showLoader = false;
    };

    $scope.RedirectToESPportalOTP = function (type) {
        if ($scope.SocietyDetailsData.BasicDetails.RegistrationNo == "1/JAIPUR/1896") {
            ShowOkMessage("Note:", _language == 'en-us' ? "No action can be taken on this application due to objection raised by the High Court. <a href='../Content/SocietyProfiling/1JAIPUR1896/HeighCourtObjection.pdf' target='_blank'>View More..</a>" : "उच्च न्यायालय द्वारा उठाई गई आपत्ति के कारण इस आवेदन पर कोई कार्रवाई नहीं की जा सकती  <a href='../Content/SocietyProfiling/1JAIPUR1896/HeighCourtObjection.pdf' target='_blank'>View More..</a>", function () { });
            return;
        }
        if ($scope.ApplicationFlowMaster.StatusId != 0 && $scope.ApplicationFlowMaster.Remark && $scope.ApplicationFlowMaster.Remark.trim()) {
            $scope.GenerateAmendmentLatter(type).then(function (data) {
                $scope.dataPayload = data.data;
                $scope.esignData = {
                    SiteUrl: SiteUrl,
                    DocType: $scope.dataPayload.DocType,
                    ReturnPath: $scope.dataPayload.ReturnPath,
                    DocumentPath: $scope.dataPayload.DocPath,
                    DocumentName: $scope.dataPayload.DocName,
                    docid: $scope.AmendmentId,
                    SocietyIDEnc: $scope.ApplicationFlowMaster.SocietyIDEnc,
                    Remark: $scope.ApplicationFlowMaster.Remark,
                    StatusId: $scope.ApplicationFlowMaster.StatusId,
                    IsAmendment: true,
                    AmendmendAmount: "",
                    ReceiptNumber: "",
                    Location: $scope.dataPayload.Location,
                    Desination: $scope.dataPayload.Designation
                };
                if (!$scope.esignData.DocumentPath || !$scope.esignData.DocumentName) {
                    alert("Not valid document");
                    return;
                }
                EsignCommonData.validateEsign($http, $scope.esignData, function () {
                    console.log($scope.esignData);
                    EsignCommonData.startEsign($http, $scope.esignData, function (xml) {
                        console.log('xml', xml);
                        EsignCommonData.redirectToESP(xml);
                    });
                });

            }).catch(function (err) {
                console.error(err);
                alert("Error generating eSign certificate");
            });
        }
        else {
            alert(_language == 'en-us' ? 'Please Select Status and Remark\n' : 'कृपया स्थिति और टिप्पणी जोड़ें|\n');
        }
    };

    $scope.GenerateAmendmentLatter = function (type) {
        $(".se-pre-con").fadeIn("slow");
        $scope.IsType = type;
        return $http.post(SiteUrl + "/ApplicationFlow/GenerateAmendmentCertificateIssue", {
            "SocietyIDEnc": $scope.ApplicationFlowMaster.SocietyIDEnc, "StatusId": $scope.ApplicationFlowMaster.StatusId, "Remark": $scope.ApplicationFlowMaster.Remark, "IsAmendment": true, "AmendmentId": $scope.AmendmentId, "type": $scope.IsType, "AmedmentRequestType": false

        }).success(function (data, status) {
            $(".se-pre-con").fadeOut("slow");
            return data;
        }).error(function (data, status) {
            $(".se-pre-con").fadeOut("slow");
        });
    };


    $scope.OnPageLoad();

    $scope.openesigndocuemnt = function (item) {

        // /*
        AadhaarAuth("", $http, "OTP", true, function (data) {
            $(".se-pre-con").fadeIn("slow");
            $http.post(SiteUrl + "/ApplicationFlow/EsingDocument", { "TXN": data.TransId, "SocietyIDEnc": "", "document": item }).
                success(function (data, status) {
                    $(".se-pre-con").fadeOut("slow");
                    $scope.ApplicationFlowMaster.OfficeId = '0';
                    $scope.OfficerData = data;
                    if (data.length > 0) {
                        $("#ddlOffice").attr("disabled", 'disabled');
                        $scope.ApplicationFlowMaster.OfficeId = data[0].userid;
                    }
                }).
                error(function (data, status) {
                    $(".se-pre-con").fadeOut("slow");
                    $scope.OfficerData = [];
                });

        });
        // */

        /*
        AadhaarAuthEsign($http, function (authData) {
            // debugger;                       
            if (authData.TransId != '' && (authData.TransId).indexOf('NO') < 0) {
                $(".se-pre-con").fadeIn("slow");
                $http.post(SiteUrl + "/ApplicationFlow/EsingDocument", { "TXN": authData.TransId, "SocietyIDEnc": "", "document": item }).
                    success(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        $scope.ApplicationFlowMaster.OfficeId = '0';
                        $scope.OfficerData = data;
                        if (data.length > 0) {
                            $("#ddlOffice").attr("disabled", 'disabled');
                            $scope.ApplicationFlowMaster.OfficeId = data[0].userid;
                        }
                    }).
                    error(function (data, status) {
                        $(".se-pre-con").fadeOut("slow");
                        $scope.OfficerData = [];
                    });
            }
            else if (authData.TransId == "NO#Cancelled By User") { }
            else {
                alert(_language == 'en-us' ? 'Some Error is Occured \n' : 'कुछ त्रुटि हुई है \n');
            }
            $(".se-pre-con").fadeOut("slow");
        });
        */

    }
    $scope.IsPDFfile = function (filename) {
        try {
            var ext = filename.split('.')[filename.split('.').length - 1];
            if (ext.toLowerCase() == "pdf")
                return true;
            else
                return false;
        } catch (ex) {
            return false;
        }
    }





    $scope.filesModal = { 'Id': 0, 'FileType': '', 'File': '', 'Title': '', FileName: "", FileId: "", IsFileUpload: false }
    $scope.FileCollection = [];

    $scope.IsFileUpload = function (id) {
        return $scope.FileCollection.filter(function (x) { return x.FileId === id && x.IsFileUpload === true }).length > 0;
    }
    $scope.GetFileUploaded = function (id) {
        try {
            return $scope.FileCollection.filter(function (x) { return x.FileId === id && x.IsFileUpload === true })[0].FileName;
        } catch (ex) {
            return "";
        }
    }
    $scope.SocietyAmendment = { IsAmendment: false, ChangeByeLaws: false, ChangeName: false, ChaneAddress: false, ChaneExecutiveMember: false };

    $scope.AmendmentDocuments = [];
    $scope.SocietyAmendment = { ChangeName: false };
    //$scope.AmendmentDocuments.push({ Id: 1, Name: "Notice to Registrar Signed by Secretary & Seven Members", FileId: "Notice_to_Registrar_Signed_by_Secretary_Seven_Members", IsShow: $scope.SocietyAmendment.ChangeName });
    $scope.AmendmentDocuments.push({ Id: 2, Name: "Board meeting resolution Notice with delivery proof", FileId: "Board meeting resolution Notice with delivery proof", IsShow: true });
    $scope.AmendmentDocuments.push({ Id: 3, Name: "Board meeting resolution MOM And Attendance Sheet", FileId: "Board meeting resolution MOM And Attendance Sheet", IsShow: true });
    $scope.AmendmentDocuments.push({ Id: 4, Name: "1st SGM(Special General meeting) Notice with delivery proof", FileId: "1st SGM(Special General meeting) Notice with delivery proof", IsShow: true });
    $scope.AmendmentDocuments.push({ Id: 5, Name: "1st SGM(Special General meeting) MOM And Attendance Sheet", FileId: "1st SGM(Special General meeting) MOM And Attendance Sheet", IsShow: true });
    $scope.AmendmentDocuments.push({ Id: 6, Name: "2nd SGM(Special General meeting) Notice with delivery proof", FileId: "2nd SGM(Special General meeting) Notice with delivery proof", IsShow: true });
    $scope.AmendmentDocuments.push({ Id: 7, Name: "2nd SGM(Special General meeting) MOM And Attendance Sheet", FileId: "2nd SGM(Special General meeting) MOM And Attendance Sheet", IsShow: true });
    $scope.AmendmentDocuments.push({ Id: 8, Name: "Comparative Document Of By-Laws", FileId: "Comparative Document Of By-Laws", IsShow: true });
    // $scope.AmendmentDocuments.push({ Id: 8, Name: "Original Certificate To be deposited in Registrar office", FileId: "Original_Certificate_To_be_deposited_in_Registrar_office", IsShow:true });

    $scope.checkNameChange = function () {
        $scope.AmendmentDocuments = [];
        if ($scope.SocietyAmendment.ChangeName) {
            $scope.AmendmentDocuments.push({ Id: 1, Name: "Notice to Registrar Signed by Secretary & Seven Members", FileId: "Notice to Registrar Signed by Secretary & Seven Members", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 2, Name: "Board meeting resolution Notice with delivery proof", FileId: "Board meeting resolution Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 3, Name: "Board meeting resolution MOM And Attendance Sheet", FileId: "Board meeting resolution MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 4, Name: "1st SGM(Special General meeting) Notice with delivery proof", FileId: "1st SGM(Special General meeting) Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 5, Name: "1st SGM(Special General meeting) MOM And Attendance Sheet", FileId: "1st SGM(Special General meeting) MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 6, Name: "2nd SGM(Special General meeting) Notice with delivery proof", FileId: "2nd SGM(Special General meeting) Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 7, Name: "2nd SGM(Special General meeting) MOM And Attendance Sheet", FileId: "2nd SGM(Special General meeting) MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 8, Name: "Comparative Document Of By-Laws", FileId: "Comparative Document Of By-Laws", IsShow: true });

        } else if ($scope.SocietyAmendment.AmendmentSection == 4) {
            // $scope.AmendmentDocuments.push({ Id: 1, Name: "Notice to Registrar Signed by Secretary & Seven Members", FileId: "Notice_to_Registrar_Signed_by_Secretary_Seven_Members", IsShow: false});
            $scope.AmendmentDocuments.push({ Id: 1, Name: "Board meeting resolution Notice with delivery proof", FileId: "Board meeting resolution Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 2, Name: "Board meeting resolution MOM And Attendance Sheet", FileId: "Board meeting resolution MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 3, Name: "AGM(Annual General meeting) Notice with delivery proof", FileId: "AGM(Annual General meeting) Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 4, Name: "AGM(Annual General meeting) MOM And Attendance Sheet", FileId: "AGM(Annual General meeting) MOM And Attendance Sheet", IsShow: true });

        } else {
            // $scope.AmendmentDocuments.push({ Id: 1, Name: "Notice to Registrar Signed by Secretary & Seven Members", FileId: "Notice_to_Registrar_Signed_by_Secretary_Seven_Members", IsShow: false});
            $scope.AmendmentDocuments.push({ Id: 2, Name: "Board meeting resolution Notice with delivery proof", FileId: "Board meeting resolution Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 3, Name: "Board meeting resolution MOM And Attendance Sheet", FileId: "Board meeting resolution MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 4, Name: "1st SGM(Special General meeting) Notice with delivery proof", FileId: "1st SGM(Special General meeting) Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 5, Name: "1st SGM(Special General meeting) MOM And Attendance Sheet", FileId: "1st SGM(Special General meeting) MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 6, Name: "2nd SGM(Special General meeting) Notice with delivery proof", FileId: "2nd SGM(Special General meeting) Notice with delivery proof", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 7, Name: "2nd SGM(Special General meeting) MOM And Attendance Sheet", FileId: "2nd SGM(Special General meeting) MOM And Attendance Sheet", IsShow: true });
            $scope.AmendmentDocuments.push({ Id: 8, Name: "Comparative Document Of By-Laws", FileId: "Comparative Document Of By-Laws", IsShow: true });
        }

    }

    //Added new function for esign button visible
    $scope.IsAmendmentEsignVisible = function () {
        debugger;
        if ($scope.ApplicationFlowMaster != null && $scope.SocietyAmendment != null) {
            let statusId = $scope.ApplicationFlowMaster.StatusId;
            let esignStage = $scope.ApplicationFlowMaster.IsEsignStage ?? 0;

            let changeName = $scope.SocietyAmendment.ChangeName;
            let changeByeLaws = $scope.SocietyAmendment.ChangeByeLaws;
            let changeAddress = $scope.SocietyAmendment.ChaneAddress;
            let changeExecutiveMember = $scope.SocietyAmendment.ChaneExecutiveMember;


            //Amendment Certificate
            if (statusId == 17 && esignStage > 0 && esignStage == 1 && (changeName == true && changeByeLaws == true && changeAddress == true)) { return 1; }
            if (statusId == 17 && esignStage > 0 && esignStage == 1 && (changeName == true && changeByeLaws == true && changeAddress == false)) { return 1; }
            if (statusId == 17 && esignStage > 0 && esignStage == 1 && (changeName == true && changeByeLaws == false && changeAddress == true)) { return 1; }
            if (statusId == 17 && esignStage > 0 && esignStage == 1 && (changeName == true && changeByeLaws == false && changeAddress == false)) { return 1; }

            //Amendment bylaws
            if (statusId == 17 && esignStage > 0 && esignStage == 2 && (changeName == true && changeByeLaws == true && changeAddress == true)) { return 3; }
            if (statusId == 17 && esignStage > 0 && esignStage == 2 && (changeName == true && changeByeLaws == true && changeAddress == false)) { return 3; }
            if (statusId == 17 && esignStage > 0 && esignStage == 2 && (changeName == true && changeByeLaws == false && changeAddress == true)) { return 3; }
            if (statusId == 17 && esignStage > 0 && esignStage == 2 && (changeName == true && changeByeLaws == false && changeAddress == false)) { return 3; }
            if (statusId == 17 && esignStage > 0 && esignStage == 1 && changeName == false && (changeByeLaws == true || changeAddress == true)) { return 3; }
            if (statusId == 17 && esignStage > 0 && esignStage == 1 && changeName == false && (changeByeLaws == true && changeAddress == true)) { return 3; }
            //Amendment Member
            if (statusId == 17 && changeExecutiveMember == true && esignStage > 0) { return 2; }
        }
    };
});