(function(w){
    'use strict';
    w.setupKVSSRegistration = function(s,http,root,message){
        var r=s.reg={ready:false}, saved, tab;
        function post(action,data) {
            data.__RequestVerificationToken=root.querySelector('input[name="__RequestVerificationToken"]').value;
            var body=Object.keys(data).map(function(key){
                return encodeURIComponent(key)+'='+encodeURIComponent(data[key]==null?'':data[key]);
            }).join('&');
            return http.post(root.getAttribute('data-reg-'+action),body,
                {headers:{'Content-Type':'application/x-www-form-urlencoded; charset=UTF-8'}});
        }
        function choice(x){return x==null?'':(x===true || x===1 || x==='true'?'true':'false');}
        function text(x){return String(x || '').trim();}
        function dateString(d){
            if(!d) return '';
            return ('0000'+d.getFullYear()).slice(-4)+'-'+('0'+(d.getMonth()+1)).slice(-2)+'-'+('0'+d.getDate()).slice(-2);
        }
        r.selected=function(){return !!tab && s.tab===tab;};
        r.previous=function(){s.open(s.tabs[s.tabs.indexOf(tab)-1] || s.tabs[0]);};
        r.explain=function(q){
            return ((q.QuestionNo==='1.2.1'||q.QuestionNo==='1.2.2') && q.Answer==='false') ||
                (q.QuestionNo==='1.3.1' && q.Answer==='true');
        };
        r.restore=function(){
            if(!saved) return;
            var data=angular.copy(saved);
            r.answers=data.answers;
            r.rows=data.rows;
            r.groups=[
                {no:'1.1',title:'क्या पंजीयन पत्र एवं अद्यतन संशोधित उपनियम सोसाइटी के पास सुरक्षित हैं?'},
                {no:'1.2',title:'क्या सोसाइटी ने अन्य आवश्यक अनुज्ञापत्र जैसे सेल्स टैक्स, फूडग्रेन, ड्रग लाइसेन्स, शॉप एण्ड कमर्शियल एक्ट के अन्तर्गत लाइसेन्स, श्रम अधिनियम के अन्तर्गत लाइसेन्स इत्यादि प्राप्त कर लिये हैं व इनका नवीनीकरण समय पर करवाया जाता रहा है। यदि नहीं तो कारण व इससे सम्भावित हानि अंकित करते हुए उत्तरदायित्व के बारे में उल्लेख करें।'},
                {no:'1.3',title:'वर्ष में उपनियमों में संशोधन एवं उसका औचित्य।'}
            ];
            r.groups.forEach(function(g){
                g.questions=r.answers.filter(function(q){return q.QuestionNo.indexOf(g.no+'.')===0;});
            });
        };
        r.load=function(){
            if(r.loading || r.ready) return;
            r.loading=true; r.error='';
            return post('get',{ReportId:s.h.ReportId}).then(function(res){
                var d=res.data;
                if(!d || !d.State || !d.State[0] || !d.Answers || d.Answers.length!==5 || !d.Fixed || !d.Fixed.length)
                    throw Error('पंजीयन के प्रश्न और लाइसेन्स मास्टर जाँचें।');
                var state=d.State[0];
                tab=s.tabs.filter(function(t){return +t.TabId===+state.TabId;})[0];
                if(!tab) throw Error('पंजीयन टैब नहीं मिला।');
                r.revision=+state.Revision; r.draft=choice(state.IsDraft)==='true';
                d.Answers.forEach(function(q){q.Answer=choice(q.Answer); q.Objection=choice(q.Objection); q.ActionCode=q.ActionCode||'';});
                var rows=d.Fixed.concat(d.Extra||[]);
                rows.forEach(function(l){
                    l.IsAvailable=choice(l.IsAvailable);
                    if(l.IssueDate){
                        var p=l.IssueDate.split('-');
                        l.Issue=new Date(+p[0],+p[1]-1,+p[2]);
                    }
                });
                saved={answers:d.Answers,rows:rows};
                r.restore(); r.ready=true; r.loading=false;
            }).then(null,function(){
                r.loading=false; r.error='पंजीयन विवरण लोड नहीं हुआ। पंजीयन की SQL scripts, अनुमति और मास्टर जाँचें।';
            });
        };
        r.add=function(){r.rows.push({IsAvailable:'',OtherLicenceName:''}); s.entry.$setDirty();};
        r.remove=function(l){
            var i=r.rows.indexOf(l);
            if(i>=0 && !l.LicenceId && w.confirm('यह अन्य लाइसेन्स हटाएँ?')){r.rows.splice(i,1);s.entry.$setDirty();}
        };
        r.availability=function(l){
            if(l.IsAvailable!=='true'){
                l.LicenceNumber=l.Issue=l.IssueDate=l.ValidityPeriod=l.RenewalStatus=null;
            }
        };
        r.save=function(form,draft){
            if(s.busy || !r.ready || !r.selected()) return;
            if(form.$invalid) return message('कृपया दर्ज की गई तारीख और अन्य विवरण जाँचें।',true);
            var data={ReportId:s.h.ReportId,TabId:tab.TabId,Revision:r.revision,IsDraft:draft};
            var errors=[], names=Object.create(null);
            function put(prefix,row,fields){
                fields.forEach(function(key){data[prefix+'.'+key]=row[key];});
            }
            r.answers.forEach(function(q,i){
                if(!draft && (!q.Answer || !q.Objection || !q.ActionCode || (r.explain(q) && !text(q.Remarks))))
                    errors.push('प्रश्न '+q.QuestionNo+' का विवरण पूरा करें।');
                put('Answers['+i+']',q,['QuestionId','Answer','Objection','ActionCode','Remarks']);
            });
            r.rows.forEach(function(l,i){
                var name=text(l.LicenceNameHindi || l.OtherLicenceName).toLowerCase();
                if(!name || names[name]) errors.push('पंक्ति '+(i+1)+' में अलग लाइसेन्स नाम भरें।');
                names[name]=true;
                if(!draft && (!l.IsAvailable || (l.IsAvailable==='true' && !text(l.LicenceNumber))))
                    errors.push('पंक्ति '+(i+1)+' में उपलब्धता और लागू होने पर नम्बर भरें।');
                r.availability(l);
                l.IssueDate=dateString(l.Issue);
                put('Licences['+i+']',l,['LicenceId','OtherLicenceName','IsAvailable','LicenceNumber','IssueDate','ValidityPeriod','RenewalStatus']);
            });
            if(errors.length) return message(errors[0],true);
            s.busy=true; message('सेव हो रहा है…');
            return post('save',data).then(function(res){
                s.busy=false;
                var result=res.data||{};
                if(result.Revision!==r.revision+1) return message(result.Error||'सेव की पुष्टि नहीं हुई। रिपोर्ट पुनः खोलें।',true);
                r.revision=result.Revision; r.draft=draft;
                saved=angular.copy({answers:r.answers,rows:r.rows});
                form.$setPristine();
                var next=s.tabs[s.tabs.indexOf(tab)+1];
                if(!draft && next) s.open(next);
                message(draft?'ड्राफ्ट सेव हो गया।':'पंजीयन विवरण सेव हो गया।');
            },function(res){
                s.busy=false;
                message(res.status===403?'अनुमति जाँचें।':'सेव की पुष्टि नहीं हुई। पुनः प्रयास से पहले रिकॉर्ड जाँचें।',true);
            });
        };
        r.load();
    };
})(window);
