;
app.onReady(function () {
    user.getMallCardSetting();
})

var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = ''; //图形验证码
var urlLogin = $SiteDomain_API + "user/Login";
var mobi = '';
var authID = util.getCookie($AuthIDName);
var lorMobile = util.getQueryString('lormobile');
$('#mobile_p').val(lorMobile);
$('#mobile').val(lorMobile);
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');
var snsType = user_global.getSNSType();

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic_sms,#graphicVcodePic_pwd', function () {
    user.getGraphicVcode();
})

// 短息验证码登录
$("#btnLoginSMS").click(function () {
    mobi = $("#mobile").val().trim();
    var internationalMobileCode = $('#internationalMobileCode_sms').val();
    if (!!internationalMobileCode) {
        if (internationalMobileCode == '86') {
            internationalMobileCode = '';
        } else {
            internationalMobileCode = internationalMobileCode + '-';
        }
    }
    mobi = internationalMobileCode + mobi;
    graphicVCode = $('#codeinput_sms').val();
    var code = $("#code").val().trim();
    if (util.isNullOrEmpty(mobi) || !util.isMobile(mobi)) {
        lib.showError("请输入正确的手机号");
        $("#mobile").parents('.enterbar').addClass("errorbor");
        return false;
    }
    else {
        $("#mobile").parents('.enterbar').removeClass("errorbor");
    }
    if (isGraphicVcode) {
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput_sms").parent().addClass("errorbor");
            return false;
        }
    }
    if (util.isNullOrEmpty(code)) {
        lib.showError("请输入手机验证码");
        $("#code").parent().addClass("errorbor");
        return false;
    }
    var requestData = { MallID: _mid, Mobile: mobi, SNSType: snsType, Pwd: '', VCode: code, LoginType: 2, OauthID: authID, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 4, GraphicType: 2, GraphicVCode: graphicVCode };
    user.login(urlLogin, requestData, 1);
})

// 密码登陆
$("#btnLoginPwd").live("click", function () {
    mobi = $("#mobile_p").val().trim();
    mobi = user_global.getInternationalMobile(mobi);
    graphicVCode = $('#codeinput_pwd').val();
    var pwd = $("#pwd").val();
    //var code = $("#code").val();
    if (util.isNullOrEmpty(mobi) || !util.isMobile(mobi)) {
        lib.showError("请输入正确的手机号");
        $("#mobile_p").parents('.enterbar').addClass("errorbor");
        return false;
    }
    else {
        $("#mobile_p").parents('.enterbar').removeClass("errorbor");
    }

    if (pwd.length < 6) {
        ui_ctrl.showTip("请输入6-20位的密码");
        //lib.showError("请输入登录密码");
        $("#pwd").parent().addClass("errorbor");
        return false;
    }
    var requestData = { MallID: _mid, Mobile: mobi, SNSType: snsType, Pwd: pwd, VCode: '', LoginType: 1, OauthID: authID, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 4, GraphicType: 2, GraphicVCode: graphicVCode };
    user.login(urlLogin, requestData, 2);
});
//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    user.getGraphicVcode();
})


var user = {
    //获取图形验证码
    getGraphicVcode: function () {
        url = $SiteDomain_API + "GraphicVcode/Get";
        data = { MallID: _mid, Width: 60, Height: 30, Scene: 4, Type: 2 }
        invokeAPI(url, data, {
            successCallback: function (res) {
                util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
                $('#icode_sms').attr('src', res.d.Image);
            }
        });
    },
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "mallcardsetting/Get";
        data = { MallID: $mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                $('#loginPg').show();
                mallCardSetting = data.d;
                hap = data.d.HaveAppPassword; //是否有猫酷密码
                isGraphicVcode = data.d.IsRegVerifiCode;
                if (isGraphicVcode) {
                    $('#graphicVcodeBox_sms').show();
                    user.getGraphicVcode();
                }

                if (hap) {
                    $('#mobile_pwd').show();
                }
                else {
                    $('#mobile_sms').show();
                    $('#use_pwd').parent().hide();
                }
            }
        });
    },
    //验证手机号是否已使用，再获取验证码
    checkMobile: function () {
        if (isGraphicVcode) {
            graphicVCode = $('#codeinput_sms').val();
            if (util.isNullOrEmpty(graphicVCode)) {
                lib.showError("请输入验证字符");
                $("#codeinput_sms").parent().addClass("errorbor");
                return false;
            } else {
                $("#codeinput_sms").parent().removeClass("errorbor");
            }
        }
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var url = $SiteDomain_API + "user/CheckMobileAndGetCodeLogin";
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 2, Scene: 4, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                lib.showError("验证码发送成功")
            }, errorCallback: function (res) {
                $("#pwd").val("");

                switch (res.m) {
                    case 329://手机号不存在
                        user.errorTip();
                        break;
                    case 331:
                        lib.showError('您的账号已删除');
                        break;
                    case 332:
                        $("#codeinput").parent().addClass("errorbor");
                        ui_ctrl.showTip(res.e);
                        break;
                    case 1801:
                    case 2203:
                        //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                        $('#code').val('');
                        $('#codeinput_sms').val('');
                        user.getGraphicVcode();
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
    //登陆
    login: function (urlLogin, requestData, type) {
        invokeAPI(urlLogin, requestData, {
            successCallback: function (res) {
                var t = res.d.Token + ',' + res.d.ProjectType;
                var uid = res.d.UID;
                //将用户登录信息保存在token中
                SetAuthCookie(uid, res.d.Token, res.d.ProjectType);
                user_global.setUserInfoCookie('mobile', mobi);
                appNative.onUserLoginV2({ UserToken: t, UID: uid });//APP用
                app.gotoPage(redirectUrl);
            },
            errorCallback: function (res) {
                switch (res.m) {
                    case 329://手机号不存在
                        user.errorTip();
                        break;
                    case 312:
                    case 328:
                        if (type == 1) {
                            lib.showError('您的验证码错误');
                        } else {
                            lib.showError('用户名或密码错误，请重试。如果连续输错五次，系统将暂时冻结您密码登录功能。');
                        }
                        break;
                    case 330:
                        lib.showError('您的账号已冻结');
                        break;
                    case 331:
                        lib.showError('您的账号已删除');
                        break;
                    case 1801:
                    case 2203:
                        //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                        $('#code').val('');
                        $('#codeinput_sms').val('');
                        user.getGraphicVcode();
                        ui_ctrl.showTip(res.e);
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

//使用密码登录
$('#use_pwd').click(function () {
    $('#mobile_pwd').show();
    $('#mobile_sms').hide();
    var mobile_code = $('#internationalMobileCodeSpan_sms').text();
    $('#internationalMobileCodeSpan').text(mobile_code);
    $('#internationalMobileCode').attr('value', mobile_code)

    $('#mobile_p').val($('#mobile').val());
})

//使用短信验证码登录
$('#use_sms').click(function () {
    $('#mobile_sms').show();
    $('#mobile_pwd').hide();
    var mobile_code = $('#internationalMobileCodeSpan').text();
    $('#internationalMobileCodeSpan_sms').text(mobile_code);
    $('#internationalMobileCode_sms').attr('value', mobile_code);
    $('#mobile').val($('#mobile_p').val());
})

/* 获取动态密码 */
$('#get_code').click(function () {
    // 30s内禁用按钮
    if ($(this).hasClass('disabled')) { return false }
    mobile = $('#mobile').val();
    var internationalMobileCode = $('#internationalMobileCode_sms').val();
    if (!!internationalMobileCode) {
        if (internationalMobileCode == '86') {
            internationalMobileCode = '';
        } else {
            internationalMobileCode = internationalMobileCode + '-';
        }
    }
    mobile = internationalMobileCode + mobile;

    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#mobile").parents('.enterbar').addClass("errorbor");
        return false;
    }


    user.checkMobile();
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

//跳转至注册
$(document).tapDelegate('#gotoRegister,#btnGotoReigeterPwd,#btnGotoReigeterSMS', function () {
    mobi = $("#mobile").val().trim();
    if (util.isNullOrEmpty(mobi)) {
        mobi = $("#mobile_p").val().trim();
    }
    var mobiCode = $('#internationalMobileCode').val();
    if (!mobiCode) {
        mobiCode = $('#internationalMobileCode_sms').val();
    }
    mobiCode = mobiCode != '86' ? mobiCode + '-' : '';
    mobi = mobiCode + mobi;

    var _ops_id = util.getQueryString('_ops_id');
    var _ops_data = util.getQueryString('_ops_data');
    var isGoSuccessPage = util.getQueryString('isGoSuccessPage');
    var businessSourceID = util.getQueryString('businessSourceID');
    var businessSourceData = util.getQueryString('businessSourceData');
    var param = "";
    if (!util.isNullOrEmpty(_ops_id)) {
        param += "_ops_id=" + _ops_id + "&";
    }
    if (!util.isNullOrEmpty(_ops_data)) {
        param += "_ops_data=" + _ops_data + "&";
    }
    if (!util.isNullOrEmpty(isGoSuccessPage)) {
        param += "isGoSuccessPage=" + isGoSuccessPage + "&";
    }
    if (!!businessSourceID) {
        param += "_ops_id=" + businessSourceID + "&";
    }
    if (!!businessSourceData) {
        param += "_ops_data=" + businessSourceData + "&";
    }
    var gotoUrl = $SiteDomain + $mid + '/register?' + param + 'loginmobile=' + mobi + '&redirectUrl=' + encodeURIComponent(redirectUrl);
    //var isGoSuccessPage = util.getQueryString('isGoSuccessPage');
    //if (!util.isNullOrEmpty(isGoSuccessPage)) {
    //    gotoUrl = $SiteDomain + $mid + '/register?' + param + 'isGoSuccessPage=' + isGoSuccessPage + '&loginmobile=' + mobi + '&redirectUrl=' + encodeURIComponent(redirectUrl);
    //}
    app.gotoPage(gotoUrl);
})

//忘记密码
$(document).tapDelegate('#forgetPwdForCode,#forgetPwdForPwd', function () {
    mobi = $('#mobile_p').val();
    if (util.isNullOrEmpty(mobi)) {
        mobi = $("#mobile_p").val().trim();
    }
    var mobiCode = $('#internationalMobileCode').val();
    if (!mobiCode) {
        mobiCode = $('#internationalMobileCode_sms').val();
    }
    mobiCode = mobiCode != '86' ? mobiCode + '-' : '';
    mobi = mobiCode + mobi;
    app.gotoPage($SiteDomain + $mid + '/passwordForget?loginmobile=' + mobi + '&redirectUrl=' + encodeURIComponent(redirectUrl));
})