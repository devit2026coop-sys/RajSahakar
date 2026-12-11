var AccountTabsCommonData = (function () {
    function SelectAccountTab(tabId, pageKey, actionUrl, scope) {
        debugger;
        var currentPath = window.location.pathname.toLowerCase().replace(/\/$/, "");
        var targetPath = actionUrl.toLowerCase().replace(/\/$/, "");
        if (currentPath === targetPath && pageKey === "AuditorEquityLiabilities") {
            scope.SelectedTabId = tabId;
            if (typeof scope.GetAuditAccountHeaderMaster === "function") {
                scope.GetAuditAccountHeaderMaster(tabId);
            }
        }
        else {
            window.location.href = actionUrl + "?TabId=" + tabId;
        }
    }
    return {
        SelectAccountTab: SelectAccountTab
    };
})();

