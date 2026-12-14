let CommonData = (function () {
    function AuditorActiveTab(tabId, pageKey, actionUrl, scope) {

        let currentPath = window.location.pathname.toLowerCase().replace(/\/$/, "");
        let targetPath = actionUrl.toLowerCase().replace(/\/$/, "");
        if (currentPath === targetPath) {
            scope.SelectedTabId = parseInt(tabId);
            if (!scope.$$phase) {
                scope.$apply();
            }
            if (typeof scope.GetAuditAccountHeaderMaster === "function") {
                scope.GetAuditAccountHeaderMaster(tabId);
            }
        }
        else {
            window.location.href = actionUrl; //+ "?TabId=" + tabId;
        }
    }
    return {
        AuditorActiveTab: AuditorActiveTab
    };

})();

