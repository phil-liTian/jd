;
var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = '';//图形验证码
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');

var redirectUrl = util.getQueryString('redirectUrl');
if (util.isNullOrEmpty(redirectUrl)) {
    redirectUrl = $HomeUrl;
}

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    user.getGraphicVcode();
})


var user = {
    fillCheckMobile: function () {
        if (!util.isNullOrEmpty(mobi)) {
            //$('#input_mobile').val(mobi);
            var arrShowMobile = mobi.split('-');
            var strShowMobileCode = '86';
            if (arrShowMobile.length > 1) {
                strShowMobileCode = arrShowMobile[0];
                mobi = arrShowMobile[1];
            } else {
                mobi = arrShowMobile[0];
            }
            $('#internationalMobileCodeSpan').text(strShowMobileCode);
            $('#internationalMobileCode').val(strShowMobileCode);
            $('#input_mobile').val(mobi);
        }
        url = $SiteDomain_Home_API + "MallConfig/GetByMallID";
        data = { MallID: _mid}
        invokeAPI(url, data, {
            successCallback: function (res) {
                isGraphicVcode = res.d.IsRegVerifiCode;
                //显示图形验证码
                if (isGraphicVcode) {
                    $('#graphicVcodeBox').show();
                    user.getGraphicVcode();
                }
            }
        });
    },
    getSteps: function () {
        $("#registerpg>a:eq(0)").show();
        $("#registerpg>a:eq(1)").hide();
        $("#registerpg>a:eq(2)").show();
        $("#registerpg>a:eq(2)").find('em').text(2);
        $('#checkMobilePlan').html('重置密码前需要验证您的手机号')
    },
    //获取图形验证码
    getGraphicVcode: function () {
        url = $SiteDomain_API + "GraphicVcode/Get";
        data = { MallID: _mid, Width: 60, Height: 30, Scene: 2, Type: 2 }
        invokeAPI(url, data, {
            successCallback: function (res) {
                util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
                $('#icode').attr('src', res.d.Image);
            }
        });
    },
    //验证图形验证码
    checkGraphicVcode: function (gotoFunction) {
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
            data = { MallID: _mid, Scene: 2, Type: 2, Keyword: keyword, VCode: graphicVCode }
            invokeAPI(url, data, {
                successCallback: function (res) {
                    $("#codeinput").parent().removeClass("errorbor");
                    gotoFunction();
                    //user.getCode();
                },
                errorCallback: function (res) {
                    ui_ctrl.showTip("图形验证码错误或已过期，请刷新后重新输入");
                    $("#codeinput").parent().addClass("errorbor");
                }
            });
        }
    },
    //获取短信验证码
    getCode: function () {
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
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var url = $SiteDomain_API + "user/CheckMobileAndGetCodeLogin"; 
        var postData = { Mobile: mobi, MallID: $mid, SMSType: 4, Scene: 2, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                lib.showError("验证码发送成功")
            }, errorCallback: function (err) {
                if (err.m == 329) {
                    ui_ctrl.mcDialog('账号（' + mobi + '）不存在，请去注册', '确定', function () {
                        app.gotoPage(domain + $mid + '/register?loginmobile=' + mobi + '&redirectUrl=' + redirectUrl)
                    }, '取消')
                } else {
                    if (err.m == 1801 || err.m == 2203) {
                        //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                        $('#codeinput').val('');
                        user.getGraphicVcode();
                    }
                    lib.showError(err.e)
                }
            }
        });
    },
    //验证短信验证码
    checkCode: function () {
        var para = '&mobi=' + mobi + '&vc=' + code;
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var postData = { MallID: $mid, Mobile: mobi, VCode: code, SMSType: 4, Scene: 2, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI($SiteDomain_API + 'user/CheckCode', postData, {
            successCallback: function (res) {
                window.history.replaceState(null, '', '#p=checkmobile' + para);
                spa._showContent('#p=pwd' + para);
            }, errorCallback: function (res) {
                if (res.m == 1801 || res.m == 2203) {
                    //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                    $('#codeinput').val('');
                    $('#input_code').val('');
                    user.getGraphicVcode();
                }
                ui_ctrl.showTip(res.e);
            }
        })
    },
    //修改密码
    updatePwd: function (pwd) {
        var curUrlSG = location.href.substr(location.href.indexOf('&') + 1);
        mobi = util.queryStringToObj(curUrlSG)["mobi"] || '';
        code = util.queryStringToObj(curUrlSG)["vc"] || '';
        var postData = { MallID: $mid, Pwd: pwd, Mobile: mobi, VCode: code, SMSType: 4, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 2, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI($SiteDomain_API + "user/UpdateUserPwdForForget", postData, {
            successCallback: function (res) {
                $('#error').show().html('密码重置成功，请使用新密码重新登录');
                //3秒钟后 隐藏错误提示
                setTimeout(function () {
                    $('#error').hide();
                    app.gotoPage(domain + $mid + '/login?lormobile=' + mobi + '&redirectUrl=' + redirectUrl);
                }, 3000)
            }
        });
    }
}

//获取短信验证码
$(document).tapDelegate('#get_code', function () {
    mobi = $('#input_mobile').val();
    mobi = user_global.getInternationalMobile(mobi);
    if (!(!util.isNullOrEmpty(mobi) && util.isMobile(mobi))) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }
    user.getCode();

    //user.checkGraphicVcode(user.getCode);
    //if (!isGraphicVcode) {
    //    user.getCode();
    //}
})

//下一步
$(document).tapDelegate('#btn_step1', function () {
    mobi = $('#input_mobile').val();
    mobi = user_global.getInternationalMobile(mobi);
    code = $('#input_code').val();
    if (!(!util.isNullOrEmpty(mobi) && util.isMobile(mobi))) {
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        lib.showError("请输入正确的手机号");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }

    if (isGraphicVcode) {
        //图形验证码
        graphicVCode = $('#codeinput').val();
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput").parent().addClass("errorbor");
            return false;
        } else {
            $("#codeinput").parent().removeClass("errorbor");
        }
    }

    if (util.isNullOrEmpty(code)) {
        lib.showError("请输入正确的验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    } else {
        $("#input_code").parent().removeClass("errorbor");
    }

    //user.checkGraphicVcode(user.checkCode);
    //if (!isGraphicVcode) {
    //    user.checkCode();
    //}
    user.checkCode();
})

//确定重置密码
$(document).tapDelegate('#btn_submit', function () {
    var pwd = $('#password').val();
    if (!util.isPwd(pwd)) {
        $("#password").parent().addClass("errorbor");
        lib.showError("请输入 6-20 位数字与字母组合的密码。");
        return false;
    }
    else {
        $("#password").parent().removeClass("errorbor");
    }
    user.updatePwd(pwd);
})

/*密码可见*/
$(document).tapDelegate('#pwdIcon', function () {
    if ($(this).hasClass('slicon-invisible')) {
        $(this).removeClass('slicon-invisible').addClass('slicon-visible');
        $('#password').attr('type', 'text');
    }
    else {
        $(this).removeClass('slicon-visible').addClass('slicon-invisible');
        $('#password').attr('type', 'password');
    }
})