;
var openid = util.getCookie($OpenIDCookieName) || '';
var isBindWX = false;//是否已绑定微信；
var vcode = '';
var cbUrl = !util.isNullOrEmpty(util.getQueryString('redirectUrl')) ? util.getQueryString('redirectUrl') : '';
cbUrl = cbUrl ? decodeURIComponent(cbUrl) : '';
var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = '';//图形验证码
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    user.getGraphicVcode();
})

//发送短信验证码
$(document).tapDelegate("#get_code", function () {
    // 30s内禁用按钮
    if ($(this).hasClass('disabled')) { return false }
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    }

    user.getCode();
    //user.checkGraphicVcode();
    //if (!isGraphicVcode) {
    //    user.getCode();
    //}
})

//绑定按钮
$(document).tapDelegate('#btnBind', function () {
    graphicVCode = $('#codeinput').val();
    vcode = $('#input_code').val().trim();
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }

    if (isGraphicVcode) {
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput").parent().addClass("errorbor");
            return false;
        } else {
            $("#codeinput").parent().removeClass("errorbor");
        }
    }

    if (util.isNullOrEmpty(vcode)) {
        lib.showError("请输入正确的验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    }
    user.bindMobile();
})

var user = {
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "mallcardsetting/Get";
        data = { MallID: _mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                //isDefaultUserAgreementContent = data.d.IsDefaultUserAgreementContent;
                //if (isDefaultUserAgreementContent) {
                //    $('#IsDefaultAgreement').show();
                //}
                isGraphicVcode = data.d.IsRegVerifiCode;
                if (isGraphicVcode) {
                    $('#graphicVcodeBox').show();
                    user.getGraphicVcode();
                }

                //userAgreementContent = data.d.UserAgreementContent;
            },
            errorCallback: function (err) {
                $('#registerpg>a:eq(1)').show();
                if (err) {
                    lib.showError(err.e);
                }
                else {
                    lib.showError("加载失败，请稍后重试");
                }
            }
        });
    },
    //获取图形验证码
    getGraphicVcode: function () {
        url = $SiteDomain_API + "GraphicVcode/Get";
        data = { MallID: _mid, Width: 60, Height: 30, Scene: 3, Type: 2 }
        invokeAPI(url, data, {
            successCallback: function (res) {
                util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
                $('#icode').attr('src', res.d.Image);
            }
        });
    },
    //发送短信验证码
    getCode: function () {
        //验证图形验证码
        if (isGraphicVcode) {
            graphicVCode = $('#codeinput').val();
            if (util.isNullOrEmpty(graphicVCode)) {
                lib.showError("请输入验证字符");
                $("#codeinput").parent().addClass("errorbor");
                return false;
            } else {
                $("#codeinput").parent().removeClass("errorbor");
            }
        }
        var url = $SiteDomain_API + "user/GetCode";
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 5, Scene: 3, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                ui_ctrl.showTip("验证码发送成功")
            }, errorCallback: function (res) {
                switch (res.m) {
                    case 332:
                        $("#codeinput").parent().addClass("errorbor");
                        ui_ctrl.showTip(res.e);
                        break;
                    case 1801:
                    case 2203:
                        //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                        $('#codeinput').val('');
                        $('#input_code').val('');
                        user.getGraphicVcode();
                        ui_ctrl.showTip(res.e);
                        break;
                    default:
                        ui_ctrl.showTip(res.e);
                        break;
                }
            },
        });
    },
    //展示验证手机页面，并且填充此页
    fillCheckMobile: function () {
        //if (isDefaultUserAgreementContent) {
        //    $('#IsDefaultAgreement').show();
        //}

        //显示图形验证码
        if (isGraphicVcode) {
            $('#graphicVcodeBox').show();
            user.getGraphicVcode();
        }

        //$("#useregdesc").text(urDesc);

        if ($('#input_mobile').val() == '') {
            $('#input_mobile').val(util.getQueryString('loginmobile'));
        }

    },
    //验证图形验证码
    checkGraphicVcode: function () {
        //显示图形验证码
        if (isGraphicVcode) {
            graphicVCode = $('#codeinput').val();
            if (util.isNullOrEmpty(graphicVCode)) {
                lib.showError("请输入验证字符");
                $("#codeinput").parent().addClass("errorbor");
                return false;
            } else {
                $("#codeinput").parent().removeClass("errorbor");
            }
            //flagGraphicVcode = true;
            var url = $SiteDomain_API + "GraphicVcode/CheckWeb";
            var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
            data = { MallID: _mid, Scene: 3, Type: 2, Keyword: keyword, VCode: graphicVCode }
            invokeAPI(url, data, {
                successCallback: function (res) {
                    $("#codeinput").parent().removeClass("errorbor");
                    user.getCode();
                },
                errorCallback: function (res) {
                    ui_ctrl.showTip("图形验证码错误或已过期，请刷新后重新输入")
                    $("#codeinput").parent().addClass("errorbor");
                }
            });
        }
    },
    //绑定手机号
    bindMobile: function () {
        var url = $SiteDomain_API + "user/CheckAndBindMobile";
        var snsType = user_global.getSNSType();
        var postData = { Mobile: mobile, MallID: _mid, OauthID: openid, SNSType: snsType, VCode: vcode, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 3, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.IsBindSucess) {
                    user_global.setUserInfoCookie('mobile', mobile);
                    //util.setCookie($Cookie_UserInfo, 'mobile=' + mobile, $CookieExpiresDays, "/", $CookieCommonDomain);
                    //app.gotoPage($HomeUrl + "/error/index?type=3&hn=绑定手机号成功&msg=恭喜您绑定手机号码成功&callbackUrl=" + cbUrl);
                    //history.go(-1);
                    app.gotoPage(cbUrl);
                    return false;
                }
            },
            errorCallback: function (res) {
                if (res.m == 326) {//手机号已绑定用户，合并积分
                    ui_ctrl.mcDialog('该手机号已存在绑定的会员卡，合并现有积分到该卡？', '确定', function () { user.merge(); }, '取消')
                    return false;
                }
                else if (res.m == 322) {//手机号已绑定微信，更换手机号
                    ui_ctrl.showTip('该手机号已被其他微信账号绑定，请更换手机号~');
                    return false;
                }else if (res.m == 1801 || res.m == 2203) {
                    //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                    $('#codeinput').val('');
                    $('#input_code').val('');
                    user.getGraphicVcode(); 
                }if (res.d.IsBindSucess) {
                    user_global.setUserInfoCookie('mobile', mobile);
                    //util.setCookie($Cookie_UserInfo, 'mobile=' + mobile, $CookieExpiresDays, "/", $CookieCommonDomain);
                    //app.gotoPage($HomeUrl + "/error/index?type=3&hn=绑定手机号成功&msg=恭喜您绑定手机号码成功&callbackUrl=" + cbUrl);
                    //history.go(-1);
                    app.gotoPage(cbUrl);
                    return false;
                }
                ui_ctrl.showTip(res.e)
            }
        });
    },
    //合并积分
    merge: function () {
        var url = $SiteDomain_API + "user/MergeWX";
        var snsType = user_global.getSNSType();
        var postData = { Mobile: mobile, MallID: _mid, OauthID: openid, SNSType: snsType };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                //将用户登录信息保存在token中
              /*  SetAuthCookie(res.d.UID, res.d.Token, res.d.ProjectType);
                util.setCookie($MIDCookieName, $mid, $CookieExpiresDays, "/", $CookieCommonDomain);
                user_global.setUserInfoCookie('mobile', mobile);*/
                //util.setCookie($Cookie_UserInfo, 'mobile=' + mobile, $CookieExpiresDays, "/", $CookieCommonDomain);
                //app.gotoPage($HomeUrl + "/error/index?type=3&hn=绑定手机号成功&msg=恭喜您绑定手机号码成功&callbackUrl=" + cbUrl);
                app.gotoPage(cbUrl);
            }
        });
    },
    //展示用户协议页面
    fillAgreement: function () {
        $('#agreement').html(userAgreementContent);
    },
}

//跳转至用户协议页面
$(document).tapDelegate('#gotoAgreement', function () {
    mobile = $('#input_mobile').val().trim();
    code = $('#input_code').val().trim();
    window.history.replaceState(null, '', '#p=bindmobile&mobi=' + mobile + '&vc=' + code);
    spa._showContent('#p=agreement&mobi=' + mobile + '&vc=' + code);
})
//输入验证码不能是汉字和空格、特殊符号
function check_zh(obj) {
    obj.value = obj.value.replace(/[\u4E00-\u9FA5]|[\uFE30-\uFFA0]/g, '')  //汉字
    obj.value = obj.value.replace(/^ +| +$/g, ''); //空格
    obj.value = obj.value.replace(/[^u4e00-u9fa5w]/g,'') //特殊符号
} 

//验证符
var flag = true;
$('#codeinput').on('compositionstart', function () {
    flag = false;
})
$('#codeinput').on('compositionend', function () {
    flag = true;
})
$('#codeinput').on('input', function () {
    setTimeout(function () {
        if (flag) {
            var val = $('#codeinput').val();
            $('#codeinput').val(val.match(/^[A-Za-z0-9]+$/g))
        }
    }, 0)
})
