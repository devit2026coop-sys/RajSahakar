var KVSSAuditActionAuditorModule = angular.module("kvssReport", []);

KVSSAuditActionAuditorModule.controller("ReportCtrl", ["$rootScope", "$scope", "$http",
    function ($rootScope, $scope, $http) {
        "use strict";

        var root = document.getElementById("report");
        var status = document.getElementById("reportStatus");
        var general, saved, registrationTab, savedRegistration;
        var r = $scope.reg = { ready: false };

        // Page initialization
        $scope.OnPageLoad = function () {
            $scope.ReportId = root.querySelector("#hdnReportId").value;
            $scope._language = String(window._language || $rootScope._language ||
                document.documentElement.lang || "hi").toLowerCase();
            $scope.translation = {};
            $scope.loaded = false;
            $scope.busy = false;
            $scope.tabs = [];
            $scope.GetTranslation();
            return $scope.GetGeneral();
        };

        $scope.GetTranslation = function () {
            // Layout = null on this page. Derive the virtual application path when SiteUrl is absent.
            var base = window.SiteUrl || root.getAttribute("data-get")
                .replace(/\/KVSSAuditAction\/GetGeneral(?:[?#].*)?$/i, "");
            var file = /^en(?:-|$)/i.test($scope._language)
                ? "/Translations/Translation_EN.json"
                : "/Translations/Translation_HI.json";

            return $http.get(base.replace(/\/$/, "") + file).then(function (response) {
                $scope.translation = response.data || {};
            }, function () {
                $scope.translation = {};
                if (window.console) window.console.warn("Error while translation");
            });
        };

        // Common request and response helpers
        function postForm(action, values) {
            var form = new FormData();
            form.append('__RequestVerificationToken', root.querySelector('input[name="__RequestVerificationToken"]').value);
            Object.keys(values).forEach(function (name) {
                form.append(name, values[name] == null ? '' : values[name]);
            });
            return $http.post(root.getAttribute('data-' + action), form, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined }
            });
        }

        function message(text, error) {
            $scope.message = text;
            $scope.failed = !!error;
        }

        // General Information
        $scope.GetGeneral = function () {
            var reportId = $scope.ReportId;
            return postForm('get', { reportId: reportId }).then(function (response) {
                var initial = response.data;
                if (angular.isString(initial)) initial = angular.fromJson(initial);
                $scope.BindGeneral(initial);
                $scope.loaded = true;
                status.style.display = 'none';
            }).then(null, function (err) {
                status.textContent = err.status === 403 ? 'रिपोर्ट की अनुमति जाँचें।' :
                    err.status === 404 ? 'रिपोर्ट उपलब्ध नहीं है।' :
                        'रिपोर्ट लोड नहीं हुई। कृपया पुनः प्रयास करें।';
                if (window.console) window.console.error(err);
            });
        };

        $scope.BindGeneral = function (initial) {
            if (!initial || !initial.Header || !initial.Header[0]) throw Error('Report header missing.');
            if (!Array.isArray(initial.Tabs)) throw Error('Report tabs missing.');
            initial.Tabs.forEach(function (t) {
                t.Code = String(t.Code || '').trim();
                if (/^general$/i.test(t.Code)) t.Code = 'General';
            });
            $scope.h = initial.Header[0];
            $scope.tabs = initial.Tabs;
            $scope.fields = [['नाम सोसायटी', 'SocietyName'], ['मुख्यालय, शाखाएँ – क्षेत्रीय कार्यालय', 'OfficeAddress'],
            ['पंजीयन क्रमांक', 'RegistrationNo'], ['पंजीयन दिनांक', 'RegistrationDate'],
            ['नाम लेखापरीक्षक – गत', 'PreviousAuditor'], ['नाम लेखापरीक्षक – वर्तमान', 'CurrentAuditor'], ['ऑडिट अवधि', 'AuditPeriod']];
            $scope.keys = ['Opening', 'Added', 'Removed'];
            general = $scope.tabs.filter(function (t) { return t.Code === 'General'; })[0];
            if (!general) throw Error('General tab missing from TabMaster.');
            if (!Array.isArray(initial.Members) || initial.Members.length !== 4) throw Error('Expected 4 General member rows.');
            general.IsReady = /^(1|true)$/i.test(String(general.IsReady).trim());
            if (!general.IsReady) throw Error('General tab disabled in TabMaster.');
            saved = { PreviousGrade: $scope.h.PreviousGrade, ProposedGrade: $scope.h.ProposedGrade, Members: initial.Members };
            $scope.tab = general;
            registrationTab = $scope.tabs.filter(function (t) {
                return /^(reg|registration)$/i.test(t.Code) || /पंजीयन|पंजीकरण/.test(t.Title || '');
            })[0] || $scope.tabs[$scope.tabs.indexOf($scope.tab) + 1];
            $scope.reset();
        };

        $scope.closing = function (r) { return (r.Opening || 0) + (r.Added || 0) - (r.Removed || 0); };
        $scope.total = function (key) {
            return $scope.data.Members.reduce(function (sum, r) { return sum + (key ? (r[key] || 0) : $scope.closing(r)); }, 0);
        };

        $scope.canEdit = function () {
            return !!general && $scope.tab === general && (general.IsReady === true || Number(general.IsReady) === 1);
        };

        $scope.reset = function () {
            $scope.data = angular.copy(saved);
            if ($scope.entry) $scope.entry.$setPristine();
            message('');
        };

        $scope.open = function (tab) {
            if ($scope.busy || $scope.tab === tab) return;
            if ($scope.entry && $scope.entry.$dirty && !window.confirm('बिना सेव किए बदलाव हटाएँ?')) return;
            if ($scope.reg.selected()) $scope.reg.restore();
            $scope.reset();
            $scope.tab = tab;
            $scope.reg.enter();
            console.log($scope.tab);
        };

        $scope.save = function (form, draft) {
            if ($scope.reg.selected()) return $scope.SaveRegistration(form, draft);
            return $scope.SaveGeneral(form, draft);
        };

        $scope.SaveGeneral = function (form, draft) {
            if ($scope.busy || !$scope.canEdit()) return;
            var valid = $scope.data.Members.every(function (row) {
                return $scope.keys.every(function (key) {
                    var value = row[key];
                    return typeof value === 'number' && value >= 0 && value <= 2147483647 && value % 1 === 0;
                }) && $scope.closing(row) >= 0 && $scope.closing(row) <= 2147483647;
            });
            if (form.$invalid || !valid) {
                message('सभी श्रेणियों में पूर्ण संख्या भरें। शेष सदस्य ऋणात्मक नहीं हो सकते।', true);
                return;
            }
            var copy = angular.copy($scope.data);
            var values = {
                ReportId: $scope.h.ReportId, TabId: general.TabId, Revision: $scope.h.Revision,
                IsDraft: draft, PreviousGrade: copy.PreviousGrade || '', ProposedGrade: copy.ProposedGrade || ''
            };
            copy.Members.forEach(function (row, i) {
                ['CategoryId', 'Opening', 'Added', 'Removed'].forEach(function (k) {
                    values['Members[' + i + '].' + k] = row[k];
                });
            });
            $scope.busy = true;
            message('सेव हो रहा है…');
            return postForm('save', values).then(function (res) {
                $scope.busy = false;
                var result = res.data || {};
                if (result.Revision !== $scope.h.Revision + 1) {
                    message(result.Error || 'सेव की पुष्टि नहीं हुई। रिपोर्ट पुनः खोलें।', true);
                    return;
                }
                saved = copy;
                $scope.h.Revision = result.Revision;
                $scope.h.IsDraft = draft;
                form.$setPristine();
                var next = $scope.tabs[$scope.tabs.indexOf(general) + 1];
                if (!draft && next) $scope.open(next);
                message(draft ? 'ड्राफ्ट सेव हो गया।' : 'सामान्य विवरण सेव हो गया।');
            }, function (res) {
                $scope.busy = false;
                message(res.status === 403 ? 'रिपोर्ट की अनुमति जाँचें।' : 'सेव की पुष्टि नहीं हुई। पुनः प्रयास से पहले रिपोर्ट जाँचें।', true);
            });
        };

        // Registration and licences
        function choice(x) { return x == null ? '' : (x === true || x === 1 || x === 'true' ? 'true' : 'false'); }

        function text(x) { return String(x || '').trim(); }

        function dateString(d) {
            if (!d) return '';
            return ('0000' + d.getFullYear()).slice(-4) + '-' + ('0' + (d.getMonth() + 1)).slice(-2) + '-' + ('0' + d.getDate()).slice(-2);
        }

        r.selected = function () { return !!registrationTab && $scope.tab === registrationTab; };

        r.previous = function () { $scope.open($scope.tabs[$scope.tabs.indexOf(registrationTab) - 1] || $scope.tabs[0]); };

        r.explain = function (q) {
            return ((q.QuestionNo === '1.2.1' || q.QuestionNo === '1.2.2') && q.Answer === 'false') ||
                (q.QuestionNo === '1.3.1' && q.Answer === 'true');
        };

        r.restore = function () {
            if (!savedRegistration) return;
            var data = angular.copy(savedRegistration);
            r.answers = data.answers;
            r.rows = data.rows;
            r.groups = [
                { no: '1.1', title: 'क्या पंजीयन पत्र एवं अद्यतन संशोधित उपनियम सोसाइटी के पास सुरक्षित हैं?' },
                { no: '1.2', title: 'क्या सोसाइटी ने अन्य आवश्यक अनुज्ञापत्र जैसे सेल्स टैक्स, फूडग्रेन, ड्रग लाइसेन्स, शॉप एण्ड कमर्शियल एक्ट के अन्तर्गत लाइसेन्स, श्रम अधिनियम के अन्तर्गत लाइसेन्स इत्यादि प्राप्त कर लिये हैं व इनका नवीनीकरण समय पर करवाया जाता रहा है। यदि नहीं तो कारण व इससे सम्भावित हानि अंकित करते हुए उत्तरदायित्व के बारे में उल्लेख करें।' },
                { no: '1.3', title: 'वर्ष में उपनियमों में संशोधन एवं उसका औचित्य।' }
            ];
            r.groups.forEach(function (g) {
                g.questions = r.answers.filter(function (q) { return q.QuestionNo.indexOf(g.no + '.') === 0; });
            });
        };

        $scope.GetRegistration = function () {
            if (r.loading || r.ready) return;
            r.loading = true; r.error = '';
            var token = root.querySelector('input[name="__RequestVerificationToken"]');
            if (!token || !token.value || !root.getAttribute('data-reg-get')) {
                r.loading = false; r.error = 'Registration form token or URL missing. Reload the report.'; return;
            }
            return postForm('reg-get', { ReportId: $scope.h.ReportId }).then(function (res) {
                var d = res.data;
                if (!d || !d.State || !d.State[0] || !d.Answers || d.Answers.length !== 5 || !d.Fixed || !d.Fixed.length)
                    throw Error('पंजीयन के प्रश्न और लाइसेन्स मास्टर जाँचें।');
                var state = d.State[0];
                registrationTab = $scope.tabs.filter(function (t) { return +t.TabId === +state.TabId; })[0];
                if (!registrationTab) throw Error('पंजीयन टैब नहीं मिला।');
                r.revision = +state.Revision; r.draft = choice(state.IsDraft) === 'true';
                d.Answers.forEach(function (q) { q.Answer = choice(q.Answer); q.Objection = choice(q.Objection); q.ActionCode = q.ActionCode || ''; });
                var rows = d.Fixed.concat(d.Extra || []);
                rows.forEach(function (l) {
                    l.IsAvailable = choice(l.IsAvailable);
                    if (l.IssueDate) {
                        var p = l.IssueDate.split('-');
                        l.Issue = new Date(+p[0], +p[1] - 1, +p[2]);
                    }
                });
                savedRegistration = { answers: d.Answers, rows: rows };
                r.restore(); r.ready = true; r.loading = false;
            }).then(null, function () {
                r.loading = false; r.error = 'पंजीयन विवरण लोड नहीं हुआ। पंजीयन की SQL scripts, अनुमति और मास्टर जाँचें।';
            });
        };

        r.add = function () { r.rows.push({ IsAvailable: '', OtherLicenceName: '' }); $scope.entry.$setDirty(); };

        r.remove = function (l) {
            var i = r.rows.indexOf(l);
            if (i >= 0 && !l.LicenceId && window.confirm('यह अन्य लाइसेन्स हटाएँ?')) { r.rows.splice(i, 1); $scope.entry.$setDirty(); }
        };

        r.availability = function (l) {
            if (l.IsAvailable !== 'true') {
                l.LicenceNumber = l.Issue = l.IssueDate = l.ValidityPeriod = l.RenewalStatus = null;
            }
        };

        $scope.SaveRegistration = function (form, draft) {
            if ($scope.busy || !r.ready || !r.selected()) return;
            if (form.$invalid) return message('कृपया दर्ज की गई तारीख और अन्य विवरण जाँचें।', true);
            var data = { ReportId: $scope.h.ReportId, TabId: registrationTab.TabId, Revision: r.revision, IsDraft: draft };
            var errors = [], names = Object.create(null);
            function put(prefix, row, fields) {
                fields.forEach(function (key) { data[prefix + '.' + key] = row[key]; });
            }
            r.answers.forEach(function (q, i) {
                if (!draft && (!q.Answer || !q.Objection || !q.ActionCode || (r.explain(q) && !text(q.Remarks))))
                    errors.push('प्रश्न ' + q.QuestionNo + ' का विवरण पूरा करें।');
                put('Answers[' + i + ']', q, ['QuestionId', 'Answer', 'Objection', 'ActionCode', 'Remarks']);
            });
            r.rows.forEach(function (l, i) {
                var name = text(l.LicenceNameHindi || l.OtherLicenceName).toLowerCase();
                if (!name || names[name]) errors.push('पंक्ति ' + (i + 1) + ' में अलग लाइसेन्स नाम भरें।');
                names[name] = true;
                if (!draft && (!l.IsAvailable || (l.IsAvailable === 'true' && !text(l.LicenceNumber))))
                    errors.push('पंक्ति ' + (i + 1) + ' में उपलब्धता और लागू होने पर नम्बर भरें।');
                r.availability(l);
                l.IssueDate = dateString(l.Issue);
                put('Licences[' + i + ']', l, ['LicenceId', 'OtherLicenceName', 'IsAvailable', 'LicenceNumber', 'IssueDate', 'ValidityPeriod', 'RenewalStatus']);
            });
            if (errors.length) return message(errors[0], true);
            $scope.busy = true; message('सेव हो रहा है…');
            return postForm('reg-save', data).then(function (res) {
                $scope.busy = false;
                var result = res.data || {};
                if (result.Revision !== r.revision + 1) return message(result.Error || 'सेव की पुष्टि नहीं हुई। रिपोर्ट पुनः खोलें।', true);
                r.revision = result.Revision; r.draft = draft;
                savedRegistration = angular.copy({ answers: r.answers, rows: r.rows });
                form.$setPristine();
                var next = $scope.tabs[$scope.tabs.indexOf(registrationTab) + 1];
                if (!draft && next) $scope.open(next);
                message(draft ? 'ड्राफ्ट सेव हो गया।' : 'पंजीयन विवरण सेव हो गया।');
            }, function (res) {
                $scope.busy = false;
                message(res.status === 403 ? 'अनुमति जाँचें।' : 'सेव की पुष्टि नहीं हुई। पुनः प्रयास से पहले रिकॉर्ड जाँचें।', true);
            });
        };

        r.enter = function () {
            if (!r.selected() || r.ready || r.loading) return;
            try { $scope.GetRegistration(); } catch (err) {
                r.loading = false; r.error = 'Registration could not start. Check the browser console.';
                if (window.console) window.console.error(err);
            }
        };

        // Preserve the existing partial view bindings.
        r.load = $scope.GetRegistration;
        r.save = $scope.SaveRegistration;

        $scope.OnPageLoad();
    }]);
