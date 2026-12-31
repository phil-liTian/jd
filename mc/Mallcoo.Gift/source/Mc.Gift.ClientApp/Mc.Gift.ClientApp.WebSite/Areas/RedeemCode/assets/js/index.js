//事件绑定
function inital() {
    if ($("#code").val().trim() != "")
        $("button").removeClass("disabled");


    var isLoading = false;
    $("button").on("click", function () {
        if ($(this).hasClass("disabled") || isLoading)
            return;
        isLoading = true;
        var postData = { mid: $mid, c: $("#code").val(), _s: _type };
        invokeAPI($SiteDomain_API + "redeemcode/doRedeem", postData, {
            successCallback: function (res) {
                isLoading = false;
                app.gotoPage($SiteDomain + $mid + "/redeemcode/success?c=" + encodeURIComponent(res.d.Message));
            },
            errorCallback: function (res) {
                isLoading = false;
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                switch (res.m) {
                    case 101: ui_ctrl.mcAlert("<p style='text-align:center'>" + res.e + "</p>", "兑换失败"); break;
                    case 102: ui_ctrl.mcAlert("<p style='text-align:center'>" + res.e + "</p>", "验证失败", function () {
                        $("#code").val("").trigger("propertychange");
                    }, "确定"); break;
                    default: lib.showError(res.e);
                }
            },
            showLoadingFun: function () {
                lib.showLoading("加载中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    })


    $("#code").on("input propertychange", function () {
        if ($(this).val().trim() != "")
            $("button").removeClass("disabled");
        else
            $("button").addClass("disabled");
    })
}