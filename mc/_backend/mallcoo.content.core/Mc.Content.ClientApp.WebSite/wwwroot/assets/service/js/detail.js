var page = (function () {
    return {
        getDetail: function () {
            var postData = { id: util.getQueryString("id") };
            var _this = this;
            invokeAPI($SiteDomain_API + "ServiceModule/GetDetail", postData, {
                successCallback: function (res) {
                    var templateId = "detail";
                    var html = new EJS({ text: $('#' + templateId).html() }).render({ data: res.d, mid: $mid });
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
        },
        goMap: function (floor, searchVal) {
            var url = "";
            var searchType = 3;
            if (isNaN(searchVal)) {
                searchType = 0;
            }
            if (!$ISSPMall) {
                url = $lapp_url + "Shop/map_p0?_mid=" + $mid + "#p=map_p1&mode=shop&fid=" + floor + "&searchType=" + searchType + "&searchVal=" + searchVal;
            }
            else {
                url = $MapWebSite + $mid + "/Shop/p0#p=p1&mode=shop&fid=" + floor + "&searchType=" + searchType + "&searchVal=" + searchVal;
            }
            app.gotoPage(url)
        }
    }
})();