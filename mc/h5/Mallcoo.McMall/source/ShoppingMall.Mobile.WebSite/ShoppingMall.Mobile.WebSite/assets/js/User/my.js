/// <autosync enabled="true" />
/// <reference path="../app.js" />

(function ($) {
    //初始化用户基本信息（包括积分）
    function InitUserInfo() {
        invokeAPIAsync("UserInfo/GetUserAndBonus", null, true, "post",
                function (res) {
                    var userInfoHtml = userInfoTemp.render({ userInfo: res.d });
                    $("#div_UserInfo").html(userInfoHtml);
                }
            )
    }

    //分享APP
    function InitShareModel() {
        var getShareUrl = homeApi + "mall/GetAppShare";
        var data = {
            ProjectAppID: util.getQueryString("_appId"),
            MallID: mallId
        };
        invokeAPIAsync(getShareUrl, data, false, "post",
            function (res) {
                if (res.m == 1 && res.d) {
                    var shareContent = res.d.Desc + "（" + res.d.ShareUrl + "）";
                    var iconUrl = dynamicImagePath + res.d.Icon;
                    iconUrl = util.formatImgUrl(iconUrl);
                    appNative.webview.share(shareContent, shareContent, res.d.ShareUrl, "", iconUrl, res.d.Title);
                }
            }, null, null, null, true, true
        )
    }

    function My() {
        this.init = function () {
            //分享APP
            $(document).tapDelegate("#shardApp", function () {
                if (_type == 1 || _type == 2) {
                    dialog("该功能尚未开放，敬请期待！");
                    //InitShareModel();
                }
                else {
                    dialog("请在APP中使用此功能");
                }
            });
        };
        this.action = function () {
            //初始化用户信息和积分
            InitUserInfo();
        };
        this.GoFeedBack = function () {
            app.gotoPage(fbUrl);
        };
    }

    window.my = new My;

})(Zepto || jQuery);