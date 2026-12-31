var page = {
    goDetail: function (id, title) {
        app.gotoPage($SiteDomain + $mid + "/service/detail?id=" + id + "&t=" + encodeURIComponent(title));
    },
    getList: function () {
        var postData = { mallid: $mid };
        var _this = this;
        invokeAPI($SiteDomain_API + "ServiceModule/getlist", postData, {
            successCallback: function (res) {
                var templateId = "list";
                var html = new EJS({ text: $('#' + templateId).html() }).render({ mylist: res.d.List, mid: $mid });
                $(".all-scroll").append(html);
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading("加载中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    }
}

