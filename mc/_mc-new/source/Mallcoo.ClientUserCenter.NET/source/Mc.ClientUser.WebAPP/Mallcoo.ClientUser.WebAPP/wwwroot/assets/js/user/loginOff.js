// 倒计时
var countdown = 10;
var isSubmit = false;
var openid = util.getCookie($OpenIDCookieName) || '';
var LoginOff = {
    Init: function () {
        invokeAPI($SiteDomain_API + 'MallCardSetting/GetForOpenCard', { MallID: _mid }, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.IsUserAccountLogout) {
                    $("#tipsTitle").text("确认删除当前账号？");
                    $("#tipsContent").show();
                    $("#btnLoginOff").show();
                    LoginOff.SetTimer();
                } else {
                    $("#tipsTitle").text("商场暂未支持此功能");
                }
            },
            errorCallback: function (res) {
                ui_ctrl.showError(errMsg(res));
            }
        });
    },
    SetTimer: function () {
        $("#btnLoginOff").addClass("dis_abled");

        if (countdown != 0) {
            $("#btnLoginOff").html("同意以上内容并删除此账号(" + countdown + ")");
            countdown--;
        } else {
            $("#btnLoginOff").html("同意以上内容并删除此账号");
            $("#btnLoginOff").removeClass("dis_abled");
            $("#btnLoginOff").removeAttr("disabled");
            countdown = 10;
            return;//避免无限循环
        }
        setTimeout(function () {
            LoginOff.SetTimer(countdown)
        }, 1000)
    },
    UserAccountLoginOff: function () {
        if (isSubmit) {
            return;
        }

        isSubmit = true;
        invokeAPI($SiteDomain_API + 'user/UserAccountLoginOff', { MallID: _mid, OpenID: openid }, {
            successCallback: function (res) {
                var userClearCookieUrl = $SiteDomain + $mid + '/UserClearCookieAll';
                //LoginOff.ClearAllCookie();
                app.redirectUrl(userClearCookieUrl);
                //var loginOutUrl = $SiteDomain_ClientApp_WebSite + $mid ;
                //app.redirectUrl(loginOutUrl);
                setTimeout(function () {
                    isSubmit = false;
                }, 10000)
            },
            errorCallback: function (res) {
                ui_ctrl.showError(errMsg(res));
                setTimeout(function () {
                    isSubmit = false;
                }, 10000)
            }
        });
    },
    //清除所有cookie函数
    ClearAllCookie: function () {
        var date = new Date();
        date.setTime(date.getTime() - 10000);
        var keys = document.cookie.match(/[^ =;]+(?=\=)/g);
        //console.log("需要删除的cookie名字：" + keys);
        if (keys) {
            for (var i = keys.length; i--;) {
                document.cookie = keys[i] + "=0; expire=" + date.toGMTString() + "; path=/";
            }
        }
    }
}

$(document).delegate('#btnLoginOff', 'click', function () {
    LoginOff.UserAccountLoginOff();
});

