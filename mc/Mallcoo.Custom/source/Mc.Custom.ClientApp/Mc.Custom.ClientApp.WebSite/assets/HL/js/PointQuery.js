var page = {
    MallID: $mid,
    UID: util.getCookie("_uid"),
    init: function (mallid, uid) {
        this.MallID = mallid;
        this.UID = uid;
    },
    GetPoint: function () {
        var postData = { MallID: this.MallID, UID: this.UID };
        invokeAPI($SiteDomain_API + "hl/GetPointAccountInfo", postData, {
            successCallback: function (res) {
                if (res.d !== null) {
                    var data = JSON.parse(res.d);
                    console.log(data);
                    var str = doT.template($('#point_list_temp').html())(data.AvailablePointsSummary);
                    $('#point_list').html(str);
                    $('#point_total').html(data.AvailablePoints);
                } else {
                    lib.showError(res.e);
                }
                lib.hideLoading();
            },
            errorCallback: function (res) {
                lib.hideLoading();
                if (res.Code === 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    CheckVIP: function () {
        var postData = { MallID: this.MallID};
        invokeAPI($SiteDomain_API + "hl/CheckVIP", postData, {
            successCallback: function (res) {
                lib.hideLoading();
                if (res.d === 1) {
                    page.GetPoint();
                } else {
                    app.gotoPage($SiteDomain + $mid + '/hl/pointnotvip');
                }
            },
            errorCallback: function (res) {
                lib.hideLoading();
                if (res.Code === 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    }
};