;
var mobi = '';
var isChangeAccount = false;//是否允许更换账号
var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = ''; //图形验证码
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');
var authID = util.getCookie($AuthIDName);//微信openid

app.onReady(function () {
    user.getMallCardSetting();
})

var user = {
    //验证文本框输入的值
    check_data_input: function (mobi, graphicVCode, code, pwd) {
        //验证手机号
        mobi = user_global.getInternationalMobile(mobi);
        if (util.isNullOrEmpty(mobi) || !util.isMobile(mobi)) {
            lib.showError("请输入正确的手机号");
            $("#mobile").parents('.enterbar').addClass("errorbor");
            return false;
        }
        else {
            $("#mobile").parents('.enterbar').removeClass("errorbor");
        }
        if ($('#change_login').data('type') == 2) {
            //验证图形验证码
            if (isGraphicVcode) {
                if (util.isNullOrEmpty(graphicVCode)) {
                    lib.showError("请输入验证字符");
                    $("#codeinput").parent().addClass("errorbor");
                    return false;
                } else {
                    $("#codeinput").parent().removeClass("errorbor");
                }
            }

            //验证短信验证码
            if (typeof (code) == "undefined") {
            } else {
                if (util.isNullOrEmpty(code)) {
                    lib.showError("请输入短信验证码");
                    $("#code").parent().addClass("errorbor");
                    return false;
                }
            }
        }
        //验证密码
        if (pwd) {
            if (pwd.length < 6 || pwd.length > 20) {
                ui_ctrl.showTip("请输入6-20位的密码");
                $("#pwd").parent().addClass("errorbor");
                return false;
            }
        }
    },
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "mallcardsetting/GetMallCardSettingAndMallConfig";
        data = { MallID: $mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                var res = data.d;
                hap = res.HaveAppPassword; //是否有猫酷密码
                isGraphicVcode = res.IsRegVerifiCode;

                //不是默认生成用户 且 是否允许更换账号 
                if (!res.IsWXCreatUser && res.IsChangeAccount) {
                    isChangeAccount = true;
                }
                if (!res.IsChangeAccount) {
                    ui_ctrl.mcDialog('暂不支持切换账号', '确定', function () {
                    });
                    return false;
                }
                if (hap) {
                    $('#pwd_password').show();
                }
                else { 
                    $('#sms_code').show();
                    $('#pwd_password').hide();
                    $('#change_login').parent().hide();

                    if (isGraphicVcode) {
                        $('#graphicVcodeBox').show();
                        user.getGraphicVcode();
                    }
                }
            }
        });
    },
    //获取图形验证码
    getGraphicVcode: function () {
        url = $SiteDomain_API + "GraphicVcode/Get";
        data = { MallID: _mid, Width: 60, Height: 30, Scene: 4, Type: 2 }
        invokeAPI(url, data, {
            successCallback: function (res) {
                util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
                $('#icode').attr('src', res.d.Image);
            }
        });
    },
    //验证手机号是否已使用，再获取验证码
    checkMobile: function () {
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var url = $SiteDomain_API + "user/CheckMobileAndGetCodeLogin";
        var postData = { Mobile: mobi, MallID: $mid, SMSType: 2, Scene: 4, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                lib.showError("验证码发送成功")
            }, errorCallback: function (res) {
                $("#pwd").val("");

                switch (res.m) {
                    case 329://手机号不存在
                        //user.errorTip();
                        lib.showError('该账号不存在');
                        break;
                    case 331:
                        lib.showError('您的账号已删除');
                        break;
                    case 332:
                        $("#codeinput").parent().addClass("errorbor");
                        ui_ctrl.showTip(res.e);
                        break;
                    default:
                        lib.showError(res.e);
                        break;
                }
            },
        });
    },
    //获取手机验证码
    getCode: function () {
        var url = $SiteDomain_API + "user/getcode";
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 2, Scene: 4, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                lib.showError("验证码发送成功")
            }
        });
    },
    //提交按钮
    submitData: function () {
        mobi = $("#mobile").val().trim();
        graphicVCode = $('#codeinput').val().trim();
        var pwd = $('#pwd').val();
        var code = $("#code").val().trim();//短信验证码
        var loginType = $('#change_login').data('type');
        if (!hap) {
            loginType = 2;
        }

        //验证手机号
        mobi = user_global.getInternationalMobile(mobi);
        if (util.isNullOrEmpty(mobi) || !util.isMobile(mobi)) {
            lib.showError("请输入正确的手机号");
            $("#mobile").parents('.enterbar').addClass("errorbor");
            return false;
        }
        else {
            $("#mobile").parents('.enterbar').removeClass("errorbor");
        }

        if (loginType == 2) {
            //验证图形验证码
            if (isGraphicVcode) {
                if (util.isNullOrEmpty(graphicVCode)) {
                    lib.showError("请输入验证字符");
                    $("#codeinput").parent().addClass("errorbor");
                    return false;
                } else {
                    $("#codeinput").parent().removeClass("errorbor");
                }
            }
            //验证短信验证码
            if (util.isNullOrEmpty(code)) {
                lib.showError("请输入短信验证码");
                $("#code").parent().addClass("errorbor");
                return false;
            }
        } else {
            //验证密码
            if (pwd.length < 6 || pwd.length > 20) {
                ui_ctrl.showTip("请输入6-20位的密码");
                $("#pwd").parent().addClass("errorbor");
                return false;
            }
        }

        var snsType = user_global.getSNSType(); 
        var requestData = { MallID: _mid, Mobile: mobi, SNSType: snsType, Pwd: pwd, VCode: code, LoginType: loginType, OauthID: authID, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 4, GraphicType: 2, GraphicVCode: graphicVCode };
        user.login(requestData, loginType);
    },
    //提交
    login: function (requestData, type) {
        invokeAPI($SiteDomain_API + "user/ChangeAcount", requestData, {
            successCallback: function (res) {
                var t = res.d.Token + ',' + res.d.ProjectType;
                var uid = res.d.UID;
                //将用户登录信息保存在token中
                SetAuthCookie(uid, res.d.Token, res.d.ProjectType);
                user_global.setUserInfoCookie('mobile', mobi);
                //util.setCookie($Cookie_UserInfo, 'mobile=' + mobi, $CookieExpiresDays, "/", $CookieCommonDomain);
                appNative.onUserLoginV2({ UserToken: t, UID: uid });//APP用
                //app.backPage();
                app.gotoPage(redirectUrl);
            },
            errorCallback: function (res) {
                switch (res.m) {
                    case 329://手机号不存在
                        //user.errorTip();
                        lib.showError('该账号不存在');
                        break;
                    case 312:
                    case 328:
                        //lib.showError('您的账号或密码错误');
                        if (type == 1) {
                            lib.showError('用户名或密码错误，请重试。如果连续输错五次，系统将暂时冻结您密码登录功能。');
                        } else {
                            lib.showError('您的验证码错误');
                        }
                        break;
                    case 330:
                        lib.showError('您的账号已冻结');
                        break;
                    case 331:
                        lib.showError('您的账号已删除');
                        break;
                    case 333:
                        ui_ctrl.mcDialog(res.e)
                        break;
                    default:
                        lib.showError(res.e);
                        break;
                }
            },
        });
    },
    errorTip: function () {
        $.Zebra_Dialog('', {
            'source': { 'inline': $('.customer_pop2').html() },
            'buttons': false,
            'custom_class': 'customer_pop',
        });
    }
}

////点击文档时，判断是否提示“暂不支持切换账号”
//$(document).tapDelegate(function (ev) {
//    var $tar = $(ev.target);
//    if ($tar.closest('.ZebraDialog').length || $tar.closest('.ZebraDialogOverlay').length) { return; }



//    if ($tar.is('#btnSubmit')) {
//        user.submitData();
//        return;
//    }
//    else if ($tar.closest('.ZebraDialog').length || $tar.closest('.ZebraDialogOverlay').length) { return; }
//    //user.getMallCardSetting();
//    if (!isChangeAccount) {
//        return;
//    }
//});

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    user.getGraphicVcode();
})

/* 获取动态密码 */
$('#get_code').click(function () {
    // 30s内禁用按钮
    if ($(this).hasClass('disabled')) { return false }
    mobi = $("#mobile").val().trim();
    mobi = user_global.getInternationalMobile(mobi);
    graphicVCode = $('#codeinput').val().trim();
    //验证手机号
    if (util.isNullOrEmpty(mobi) || !util.isMobile(mobi)) {
        lib.showError("请输入正确的手机号");
        $("#mobile").parents('.enterbar').addClass("errorbor");
        return false;
    }
    else {
        $("#mobile").parents('.enterbar').removeClass("errorbor");
    }

    //验证图形验证码
    if (isGraphicVcode) {
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput").parent().addClass("errorbor");
            return false;
        } else {
            $("#codeinput").parent().removeClass("errorbor");
        }
    }

    user.checkMobile();
})

//提交按钮
$('#btnSubmit').tapDelegate(function () {
    user.submitData();
})

//跳转至注册
$(document).tapDelegate('#gotoRegister', function () {
    mobi = $("#mobile").val().trim();
    var gotoUrl = domain + $mid + '/register?loginmobile=' + mobi + '&redirectUrl=' + encodeURIComponent(redirectUrl);
    var isGoSuccessPage = util.getQueryString('isGoSuccessPage');
    if (!util.isNullOrEmpty(isGoSuccessPage)) {
        gotoUrl = domain + $mid + '/register?isGoSuccessPage=' + isGoSuccessPage + '&loginmobile=' + mobi + '&redirectUrl=' + encodeURIComponent(redirectUrl);
    }
    app.gotoPage(gotoUrl);
})

//切换方式登录
//$('#change_login').tapDelegate(function () {
$(document).tapDelegate('#change_login', function () {
    if ($(this).data('type') == '1') {//短信验证码
        $(this).data('type', '2');
        $(this).html('使用密码登录')
        $('#sms_code').show();
        $('#pwd_password').hide();

        if (isGraphicVcode) {
            $('#graphicVcodeBox').show();
            user.getGraphicVcode();
        }
    } else {//密码
        $(this).data('type', '1');
        $(this).html('使用短信验证码登录')
        $('#pwd_password').show();
        $('#sms_code').hide();
        $('#graphicVcodeBox').hide();
    }
})

/*密码可见*/
$('.enterbar .slicon-invisible').click(function () {
    if ($(this).hasClass('slicon-invisible')) {
        $(this).removeClass('slicon-invisible').addClass('slicon-visible');
        $('#pwd').attr('type', 'text');
    }
    else {
        $(this).removeClass('slicon-visible').addClass('slicon-invisible');
        $('#pwd').attr('type', 'password');
    }
})
