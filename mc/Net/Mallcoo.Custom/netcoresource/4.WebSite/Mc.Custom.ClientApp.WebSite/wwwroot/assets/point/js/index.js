var page = {
    init: function () {
        var postData = { MallID: $mid, FN: decodeURIComponent(page.getFN("FN") || util.getQueryString("d")), CustomType: (util.getQueryString("ct") || ""), Other: (util.getQueryString("m") || "") };
        invokeAPI($SiteDomain_API + "point/GetBonus", postData, {
            successCallback: function (res) {
                if (typeof (res.d.CallBack) != 'undefined' && res.d.CallBack != "") {
                    app.gotoPage(res.d.CallBack);
                    return;
                }
                $("#div_Get_Success").show().find(".span_point").html(res.d.Bonus);
            },
            errorCallback: function (res) {
                if (res.m == 320) { app.gotoPage($login_url); return false; }
                if (res.m == 403) {
                    $("#div_Get").show();
                    return;
                }
                $("#div_Error").show();
                if (res.e != "") {
                    $("#p_errorInfo").html(res.e);
                }
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    eventRegister: function () {
        $('#btn_goHome').click(function () {
            app.gotoPage($C_HomeURL);
            // window.location.href = $HomeUrl;
        });

        $(document).on("click", "#btn_ViewBonus", function () {
            var url = $SiteDomain_UserCenter_WebSite + "point/list/index?mid=" + $mid;
            app.gotoPage(url);
        });

        $(document).on("click", "#div_NoCardGoto", function () {
            //var url = $SiteDomain_UserCenter_WebSite + $mid + "/Identity/MobileUser?callbackUrl=" + encodeURIComponent(location.href);
            //app.gotoPage(url);
            app.gotoPage($login_url);
        })
    },
    getFN: function (name) {
        var val = window.location.search.substr(1)
        if (util.isNullOrEmpty(val)) {
            return null;
        }

        name = name || "";
        name = name.toLowerCase();

        var array = val.split("&");
        for (var i = 0; i < array.length; i++) {
            var temp = array[i].split("=");
            if (temp[0].toLowerCase() === name) {
                if (temp.length == 2) {
                    return temp[1];
                }
                else if (temp.length > 2) {
                    return array[i].substr(temp[0].length + 1);
                }
                else {
                    return null;
                }
            }
        }

        return null;
    }
}