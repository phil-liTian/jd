var page = {
    init: function () {
        this.queryBalance();
    },
    queryBalance: function () {
        var postData = { MallID: $mid };
        invokeAPI($SiteDomain_API + 'svc/QuerySvcBalance', postData, {
            successCallback: function (res) {
                $("#balance em").text(res.d.toFixed(2));
            }, errorCallback: function (res) {
                lib.showError(res.e);
            }
        });
    },
}