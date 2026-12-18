(function (angular, w) {
    'use strict';
    angular.module('KVSSAuditActionMod', []).controller('KVSSAuditActionCont',
    ['$scope', '$http', function (s, http) {
        var base = (typeof SiteUrl === 'string' ? SiteUrl : '').replace(/\/$/, '') + '/Auditor/';
        var root = base.slice(0, -'/Auditor/'.length);
        var seq = 0, saving = false, pending = 0;
        var bits = 'IsDeterminedFormat IsApprovedByGeneralAssembly IsDesiredDocumentAttached IsAllAuditReportDocumentsAttached IsComplianceReportApprovedByGeneralAssembly IsIrregularity IsActionisrequired IsProfit'.split(' ');
        s._language = w._language || 'en-us';
        s.translation = angular.extend({
            Home:'Home', FincialYearHeading:'Financial Year', SelectOption:'Select', SocietyName:'Society Name',
            AuditStartDate:'Audit Start Date', AuditEndDate:'Audit End Date', AuditMetaData:'Audit Details',
            AuditReportDepartmentDetermined:'Report in prescribed format?', Yes:'Yes', No:'No',
            AuditReporteneralAssembly:'Approved by general assembly?', Requireddocuments:'Required documents attached?',
            Containsallaccounts:'All accounts included?', Auditcompliancereport:'Compliance report approved by general assembly?',
            Classificationofauditreports:'Audit Classification', ActivMembers:'Active Members', ACategory:'Category A',
            BCategory:'Category B', CCategory:'Category C', CEONAME:'CEO Name', Isirregularity:'Any irregularity?',
            IrregularityType:'Irregularity Type', AdministrativeIrregularity:'Administrative', FinancialIrregularity:'Financial',
            FinancialAdministrativeIrregularity:'Financial and Administrative', DescriptionofIrregularity:'Description of Irregularity',
            NameOfResponsibleOfficer:'Responsible Officer', NameChiefExecutiveOfficer:'Chief Executive Officer',
            Amount:'Amount', Actionisrequired:'Action required?', PeraNo:'Para No.', section:'Section',
            ProfitLoss:'Profit / Loss', Profit:'Profit', Loss:'Loss', TotalMember:'Total Members',
            Accumulated:'Accumulated Profit / Loss', Grossprofitorloss:'Gross Profit / Loss', Totalshareamount:'Total Share Amount',
            Membersshareamount:'Members’ Share Amount', Stategovernmentshareamount:'State Government Share Amount',
            SRNO:'Sr. No.', FileUploadType:'Document', FileInPDF:'PDF', Download:'Download', OtherFileUpload:'Additional Files',
            FileInExcel:'Excel / Word', PartialSave:'Partial Save', PermanentSave:'Permanent Save', Clear:'Clear',
            UploadeddocumentList:'Uploaded Documents', Name:'Name', WORD:'Word', EXCEL:'Excel', PDF:'PDF', Close:'Close',
            Act:'Act', AuditBy:'Audit By', AuditType:'Audit Type', RequestStatus:'Request Status', TakeAction:'Action',
            ByEmpanelledAgency:'Empanelled Agency', ByDepartment:'Department', Firm:'Firm', Individual:'Individual'
        }, w.translation, s.translation);
        s.FinancialYearList = [];
        s.ExtraFileCounter = [1,2,3,4,5,6,7,8,9,10];
        function busy(n) {
            pending += n;
            if (w.jQuery) w.jQuery('.se-pre-con').stop(true,true).toggle(pending > 0);
        }
        function post(action, payload, done, options) {
            var ticket = seq;
            busy(1);
            function fail() {
                busy(-1);
                if (options) saving = false;
                if (ticket === seq || options) w.alert(options ?
                    'Save could not be confirmed. Check the record before retrying.' : 'Unable to load ' + action);
            }
            return http.post(action.charAt(0)==='/' ? root + action : base + action, payload, options).then(function (res) {
                if (ticket !== seq && !options) return;
                var data = res.data;
                for (var i=0; i<2 && typeof data === 'string'; i++)
                    data = data.trim() ? JSON.parse(data) : [];
                done(data || [], ticket);
            }).then(function () { busy(-1); if (options) saving = false; }, fail);
        }
        function yes(v) { return /^(true|1)$/i.test(String(v)); }
        function list(d) {
            var rows = angular.isArray(d) ? d : d.Table;
            if (!angular.isArray(rows)) throw Error('Invalid list');
            return rows;
        }
        function reset(year, id) {
            seq++;
            s.AuditorAssign = {FinancialYear:String(year || 0), SocietyIdENC:String(id || 0), ClassificationId:'0', SectionId:'0'};
            s.ShowOldYearData = s.CurrentYearAuditorAppointed = s.divMoreFilesAdd = false;
            s.OtherFileUpload = {AddMoreFile:'0'};
            s.records = []; s.FileUploadTypes = []; s.EnclouserDetails = {};
            s.recordsOther = [];
        }
        s.ClearForm = function () {
            reset(0,0);
            s.AssignedAuditor = []; s.SocietyList = []; s.divAuditorData = false;
        };
        // The list returns SAA.RequestId as Id. OpenReport resolves the society on the server.
        s.OpenKVSSAuditAction = function (item, fYearId) {
            function validId(value) {
                return /^[1-9][0-9]*$/.test(String(value)) && Number(value) <= 2147483647;
            }
            if (!item || !validId(item.Id)) {
                w.alert('Assignment request ID is missing. Reload the assigned KVSS list.');
                return;
            }
            if (!validId(fYearId) || String(fYearId) !== String(s.AuditorAssign.FinancialYear)) {
                w.alert('Please select a valid financial year.');
                return;
            }
            var form = w.document.getElementById('kvssOpenReportForm');
            if (!form || !form.elements.namedItem('__RequestVerificationToken')) {
                w.alert('Report form unavailable. Refresh the page and try again.');
                return;
            }
            form.elements.namedItem('requestId').value = item.Id;
            form.elements.namedItem('fYearId').value = fYearId;
            form.submit();
        };
        s.GetKVSSListAssignedAuditor = function (year) {
            year = String(year || s.AuditorAssign.FinancialYear || 0);
            s.ClearForm();
            s.AuditorAssign.FinancialYear = year;
            if (year === '0') return;
            return post('GetKVSSListAssignedAuditor', {FYearId:year}, function (data) {
                var rows = list(data), seen = {};
                angular.forEach(rows, function (r) {
                    r.IsEmpanelledCA = yes(r.IsEmpanelledCA) ? 'True' : 'False';
                    r.SocietyId = r.SocietyId || r.SocietyID || r.SocietyIdENC;
                    if (r.SocietyId && !seen['s'+r.SocietyId]) {
                        seen['s'+r.SocietyId] = true;
                        s.SocietyList.push(r);
                    }
                });
                s.AssignedAuditor = rows;
                s.divAuditorData = rows.length > 0;
                if (!rows.length) w.alert('No assigned KVSS found for this financial year.');
            });
        };
        s.GetSocietyList = function () { return s.GetKVSSListAssignedAuditor(); };
        s.ResetOnFyearChange = s.GetSocietyList;
        function date(v) {
            var m = /^(\d{4})-(\d\d)-(\d\d)/.exec(v);
            if (m) return m[1]+'-'+m[2]+'-'+m[3];
            m = /^(\d{1,2})[\/-](\d{1,2})[\/-](\d{4})$/.exec(v);
            if (!m) return '';
            var d = new Date(+m[3],m[2]-1,+m[1]);
            return d.getDate()===+m[1] && d.getMonth()+1===+m[2] ?
                m[3]+'-'+('0'+m[2]).slice(-2)+'-'+('0'+m[1]).slice(-2) : '';
        }
        s.ShowOldYearDataDetailLower = function (year,id) {
            reset(year,id);
            if (!+year || !id || id==='0') return;
            var row = s.AssignedAuditor.filter(function (r) { return String(r.SocietyId)===String(id); })[0];
            if (!row) return;
            return post('GetSocietyAuditDataByFinYearId', {SocietyIdENC:row.SocietyIdENC || id, FinYearId:year}, function (ds) {
                if (!ds.Table || !ds.Table.length) {
                    w.alert('No audit assignment details found for this society.');
                    return;
                }
                var detail = ds.Table[0];
                s.recordsOther = ds.Table2 || [];
                var a = angular.extend({},row,detail,{FinancialYear:String(year), SocietyIdENC:String(id)});
                angular.forEach(bits,function (k) { if (a[k]!=null && a[k]!=='') a[k]=yes(a[k])?'1':'0'; });
                angular.forEach(['ClassificationId','SectionId','IrregularityType'],function(k){ if(a[k]!=null) a[k]=String(a[k]); });
                angular.forEach(['AuditStartDate','AuditEndDate'],function(k){ a[k]=date(a[k+'Show'] || a[k]).split('-').reverse().join('/'); });
                a.FeeDate = a.FeeDateForShow || a.FeeDate;
                a.ClassificationId = a.ClassificationId || '0';
                a.SectionId = a.SectionId || '0';
                a.IsPermanentSave = yes(a.IsPermanentSave) || (row.RequestStatus != null && +row.RequestStatus!==1);
                s.AuditorAssign = a;
                if (ds.Table1 && ds.Table1.length) bindDocuments(ds.Table1);
                else return s.FileUploadTypeList();
            });
        };
        function bindDocuments(types) {
            s.FileUploadTypes = types;
            s.MaxCountAddMoreFile = 0;
            angular.forEach(types, function (t) {
                t.Id = t.Id || t.UploadTypeId;
                s.MaxCountAddMoreFile = Math.max(s.MaxCountAddMoreFile, +t.Id || 0);
            });
            s.OtherFileUpload.AddMoreFile = String(s.recordsOther.length || 1);
            s.GetAddMoreFilesDiv();
            s.ShowOldYearData = true;
        }
        s.FileUploadTypeList = function () {
            return post('/Society/GetUploadFileType/', {}, function (data) { bindDocuments(list(data)); });
        };
        s.ShowOldYearDataDetail = function (year) { return s.ShowOldYearDataDetailLower(year,s.AuditorAssign.SocietyIdENC); };
        s.GetAddMoreFilesDiv = function () {
            var count = +s.OtherFileUpload.AddMoreFile;
            s.records = s.records.slice(0,count);
            while (s.records.length<count) {
                var index = s.records.length;
                s.records.push(angular.extend({}, s.recordsOther[index], {Id:s.MaxCountAddMoreFile+index+1}));
            }
            s.divMoreFilesAdd = count>0;
        };
        s.UploadEnclouserFile = function (files, input) {
            var scope = angular.element(input).scope(), row = scope.x || scope.p;
            var pdf = input.getAttribute('filetype')==='pdf', file = files[0];
            var pattern = pdf ? /\.pdf$/i : (input.getAttribute('filetype')==='worddocument' ? /\.docx?$/i : /\.xlsx?$/i);
            if (file && (file.size >= 2100000 || !pattern.test(file.name))) {
                input.value='';
                w.alert(file.size >= 2100000 ? 'File must be smaller than 2,100,000 bytes.' : 'Invalid file type.');
                file=null;
            }
            row[pdf?'_pdf':'_other'] = file;
        };
        s.SaveAuditorAssignmentOld = function (mode) {
            var a=s.AuditorAssign, fd=new FormData(), permanent=+mode===1, required=permanent?12:2;
            if (saving || a.IsPermanentSave || !s.ShowOldYearData) return;
            if (!(+a.Id>0)) return w.alert('Assignment ID unavailable.');
            var start=date(a.AuditStartDate), end=date(a.AuditEndDate), fee=date(a.FeeDate);
            if (!start || !end || start>end) return w.alert('Check audit dates (dd/MM/yyyy).');
            if (!fee) return w.alert('FeeDate missing from assignment details. Check the response.');
            var keys = bits.concat('ClassificationId TotalActivMembers ACategory BCategory CCategory CeoName TotalMembers AccumulateProfitLoss Grossprofitor TotalAmonut Membersshareamount StateGovtAmount'.split(' '));
            if (yes(a.IsIrregularity)) {
                keys.push('IrregularityType','DescriptionofIrregularity','ResponsibleOfficerName');
                if (+a.IrregularityType!==1) keys.push('IrregularityAmount');
            }
            if (yes(a.IsActionisrequired)) keys.push('ActionDescription','IrregularityOfficerName','SectionId');
            var missing = keys.filter(function(k) {
                return a[k]==null || String(a[k]).trim()==='' || ((k==='ClassificationId'||k==='SectionId') && !(+a[k]>0));
            });
            if (missing.length) return w.alert('Please complete '+missing.join(', '));
            var byId = {};
            angular.forEach(s.FileUploadTypes,function(t){ byId[+t.Id]=t; });
            for (var i=0;i<required;i++) {
                var t=byId[i+1];
                if (!t || !(+t.Id>0) || (!t._pdf && !t.UploadFileNamePDF)) return w.alert('PDF required for document ID '+(i+1));
            }
            angular.forEach(s.FileUploadTypes,function(t){ if(t._pdf) fd.append('PDFβ'+t.Id+'βNA',t._pdf); });
            for (i=0;i<s.records.length;i++) {
                var p=s.records[i], title=document.getElementById('Name'+p.Id).value.trim();
                if (!p._pdf && !p._other && (!title || title===p.Name)) continue;
                if (!title || /β|^na$/i.test(title) || (!p._pdf && !p.UploadFileNamePDF) || (!p._other && !p.UploadFileNameXLS)) return w.alert('Check additional document '+p.Id);
                if (p._pdf) fd.append('PDFβ'+p.Id+'β'+title,p._pdf);
                if (p._other) fd.append('Excelβ'+p.Id+'β'+title,p._other);
            }
            var fields='Id FinancialYear SocietyIdENC DistrictId AuditorId Auditorfees LastFinancialYear IsFirm ClassificationId TotalActivMembers ACategory BCategory CCategory CeoName IrregularityType DescriptionofIrregularity ResponsibleOfficerName IrregularityAmount ActionDescription IrregularityOfficerName SectionId TotalMembers AccumulateProfitLoss Grossprofitor TotalAmonut Membersshareamount StateGovtAmount';
            angular.forEach(fields.split(' '),function(k){
                if (/^(IrregularityType|DescriptionofIrregularity|ResponsibleOfficerName|IrregularityAmount|ActionDescription|IrregularityOfficerName|SectionId)$/.test(k) && keys.indexOf(k)<0) return;
                if(a[k]!=null) fd.append(k,a[k]);
            });
            angular.forEach(bits,function(k){ if(a[k]!=null && a[k]!=='') fd.append(k,String(yes(a[k]))); });
            fd.append('AuditStartDate',start); fd.append('AuditEndDate',end); fd.append('FeeDate',fee);
            fd.append('IsEmpanelledCA',String(yes(a.IsEmpanelledCA)));
            fd.append('IsPermanentSave',String(permanent));
            if (permanent && !w.confirm('Permanently submit this audit?')) return;
            saving=true;
            return post('AuditorUploadAuditFile',fd,function(result,ticket){
                if (+result===-2) return w.alert('Duplicate data.');
                if (!(+result>0)) throw Error('Save unconfirmed');
                w.alert('Server returned success. Verify the saved record.');
                if (ticket===seq) s.GetKVSSListAssignedAuditor(a.FinancialYear);
            },{withCredentials:true,transformRequest:angular.identity,headers:{'Content-Type':undefined}});
        };
        s.ClearForm();
        function master(path, key) {
            s[key] = [];
            busy(1);
            return http.get(root + path).then(function(res){
                var data = typeof res.data === 'string' ? JSON.parse(res.data) : res.data;
                s[key] = list(data);
            }).then(function(){ busy(-1); },function(){ busy(-1); w.alert('Unable to load '+key); });
        }
        s.GetAuditCategoryList = function(){ return master('/Lov/GetLovValuesByListId/?ListId=8','AuditCategoryList'); };
        s.GetCourtSectionList = function(){ return master('/Citizen/CourtSectionList','CourtSectionListData'); };
        s.getTranslation = function(){
            return http.get(root+'/Translations/Translation_HI.json').then(function(res){
                angular.extend(s.translation,res.data);
            },function(){ /* Keep the built-in labels. */ });
        };
        s.getTranslation();
        s.GetAuditCategoryList();
        s.GetCourtSectionList();
        master('/Master/GetMasterData/?MasterType=FINANCIALYEAR&MasterCode=-1','FinancialYearList');
        if (w.jQuery && w.jQuery.fn.datepicker) {
            w.jQuery(function(){
                w.jQuery('#AuditStartDate,#AuditEndDate').datepicker({
                    showOn:'both', changeMonth:true, changeYear:true, dateFormat:'dd/mm/yy',
                    buttonImage:'../images/calender.png', maxDate:0,
                    onSelect:function(){ w.jQuery(this).trigger('change'); }
                });
            });
        }
    }]);
})(window.angular, window);
