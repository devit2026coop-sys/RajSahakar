(function () {
    "use strict";

    angular.module("KVSSAuditExcelUploadMod", [])
        .controller("KVSSAuditExcelUploadCtrl", [
            "$scope", "$http", "$element", function ($scope, $http, $element) {
                var historyUrl = $element.attr("data-history-url");
                var recordsUrl = $element.attr("data-records-url");
                var historyRequest = 0;
                var recordsRequest = 0;

                $scope.formats = angular.fromJson($element.attr("data-formats"));
                $scope.selectedFormat = null;
                $scope.busy = false;

                $scope.historyRows = [];
                $scope.historyPage = 1;
                $scope.historyLoading = false;
                $scope.historyError = "";
                $scope.historyHasNextPage = false;
                $scope.records = null;
                //$scope.SelectedTabId = 14;
                $scope.loadHistory = function (page) {
                    var request = ++historyRequest;
                    var format = $scope.selectedFormat;

                    $scope.historyRows = [];
                    $scope.historyPage = page;
                    $scope.historyError = "";
                    $scope.historyHasNextPage = false;
                    $scope.historyLoading = !!format;

                    if (!format) {
                        return;
                    }

                    $http.get(historyUrl, {
                        params: { formatId: format.Id, page: page },
                        cache: false
                    }).then(function (response) {
                        if (request !== historyRequest) {
                            return;
                        }

                        var result = response.data;
                        if (!result || !angular.isArray(result.Items)) {
                            $scope.historyError =
                                "Upload history could not be loaded. Check your login.";
                            return;
                        }

                        $scope.historyRows = result.Items;
                        $scope.historyHasNextPage = result.HasNextPage === true;
                    }, function () {
                        if (request === historyRequest) {
                            $scope.historyError = "Upload history could not be loaded.";
                        }
                    }).finally(function () {
                        if (request === historyRequest) {
                            $scope.historyLoading = false;
                        }
                    });
                };

                $scope.closeRecords = function () {
                    recordsRequest++;
                    $scope.records = null;
                };

                $scope.viewRecords = function (item, page) {
                   
                    var request = ++recordsRequest;
                    var details = {
                        item: item,
                        page: page,
                        columns: [],
                        items: [],
                        hasNextPage: false,
                        loading: true,
                        error: ""
                    };

                    $scope.records = details;

                    $http.get(recordsUrl, {
                        params: { uploadId: item.UploadId, page: page },
                        cache: false
                    }).then(function (response) {
                        if (request !== recordsRequest) {
                            return;
                        }

                        var result = response.data;
                        if (!result || !angular.isArray(result.Items)
                            || !angular.isArray(result.Columns)) {
                            details.error =
                                "Saved records could not be loaded. Check your login.";
                            return;
                        }

                        details.columns = result.Columns;
                        details.items = result.Items;
                        details.hasNextPage = result.HasNextPage === true;
                    }, function () {
                        if (request === recordsRequest) {
                            details.error = "Saved records could not be loaded.";
                        }
                    }).finally(function () {
                        if (request === recordsRequest) {
                            details.loading = false;
                        }
                    });
                };

                $scope.changeFormat = function () {
                    $scope.closeRecords();

                    var input = $element[0].querySelector("#shareCapitalExcel");
                    if (input) {
                        input.value = "";
                    }

                    $scope.success = "";
                    $scope.error = "";
                    $scope.errors = [];
                    $scope.loadHistory(1);
                };

                $scope.upload = function (event) {
                    event.preventDefault();

                    var format = $scope.selectedFormat;
                    if ($scope.busy || !format || !format.UploadUrl) {
                        return;
                    }

                    var form = event.currentTarget;
                    var input = form.elements.namedItem("excelFile");
                    var file = input.files[0];

                    $scope.success = "";
                    $scope.error = "";
                    $scope.errors = [];

                    if (!file || !/\.xlsx$/i.test(file.name)
                        || !file.size || file.size > 3 * 1024 * 1024) {
                        $scope.error = "Select an .xlsx file up to 3 MB.";
                        return;
                    }

                    var body = new FormData();
                    body.append("excelFile", file);
                    body.append("formatId", format.Id);

                    var token = form.elements
                        .namedItem("__RequestVerificationToken").value;

                    $scope.busy = true;

                    $http.post(format.UploadUrl, body, {
                        transformRequest: angular.identity,
                        headers: {
                            "Content-Type": undefined,
                            "RequestVerificationToken": token
                        }
                    }).then(function (response) {
                        var result = response.data;

                        if (result && result.Success === true) {
                            $scope.success = result.Message;
                            input.value = "";
                            return;
                        }

                        $scope.error = (result && result.Message)
                            || "Upload could not be confirmed. Refresh the page and check your login.";
                        $scope.errors = (result && result.Errors) || [];
                    }, function (response) {
                        $scope.error = (response.data && response.data.Message)
                            || "Upload request failed. Check your session and server upload limit.";
                    }).finally(function () {
                        $scope.busy = false;
                        $scope.loadHistory(1);
                    });
                };

                $scope.SelectAccountTab = function (tabId, pageKey, actionUrl) {
                    CommonData.AuditorActiveTab(tabId, pageKey, actionUrl, $scope);
                };
            }
        ]);
}());