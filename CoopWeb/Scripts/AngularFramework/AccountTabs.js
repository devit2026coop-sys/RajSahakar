let CommonData = (function () {

    function AuditorActiveTab(tabId, pageKey, actionUrl, scope) {

        tabId = Number(tabId);

        if (!actionUrl || !actionUrl.trim()) {
            alert("Tab URL not found.");
            return;
        }

        let url = new URL(actionUrl.trim(), window.location.origin);

        let currentPath = window.location.pathname
            .toLowerCase()
            .replace(/\/$/, "");

        let targetPath = url.pathname
            .toLowerCase()
            .replace(/\/$/, "");

     
        url.searchParams.delete("TabId");
        url.searchParams.set("TabNo", tabId);

      
        if (currentPath === targetPath) {

           
            if ((tabId === 3 || tabId === 4) &&
                typeof scope.ChangeAccount === "function") {

                scope.ChangeAccount(tabId);

            }
            else {

                scope.SelectedTabId = tabId;

                if (typeof scope.GetAuditAccountHeaderMaster === "function") {
                    scope.GetAuditAccountHeaderMaster(tabId);
                }
            }

            if (!scope.$$phase && !scope.$root.$$phase) {
                scope.$apply();
            }
        }
        else {

           
            window.location.href =
                url.pathname + url.search + url.hash;
        }
    }

    return {
        AuditorActiveTab: AuditorActiveTab
    };

})();