;
var mobile = '';
var code = '';//短信验证码
var graphicVCode = '';//图形验证码
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');
var callbackUrl = util.getQueryString('redirectUrl');
if (callbackUrl) {
    callbackUrl = decodeURIComponent(callbackUrl);
} else {
    callbackUrl = $HomeUrl;
}

var uData = {};

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    user.getGraphicVcode();
})

//验证原手机号 发送短信验证码
$(document).tapDelegate("#get_code", function () {
    // 30s内禁用按钮
    if ($(this).hasClass('disabled')) { return false }
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getShowInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }
    user.sendCode();
})

//验证新手机号 发送短信验证码
$(document).tapDelegate("#get_code_modify", function () {
    // 30s内禁用按钮
    if ($(this).hasClass('disabled')) { return false }
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }

    user.checkChangeMobileForSendCode();
})

//验证手机号的下一步按钮
$(document).tapDelegate('#btn_step1', function () {
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getShowInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        ui_ctrl.showTip("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }

    code = $('#input_code').val().trim();
    if (util.isNullOrEmpty(code)) {
        ui_ctrl.showTip("请输入正确的手机验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    } else {
        $("#input_code").parent().removeClass("errorbor");
    }
    user.checkCode();
})

//提交
$(document).tapDelegate('#btn_submit', function () {
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        ui_ctrl.showTip("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }

    code = $('#input_code').val().trim();
    if (util.isNullOrEmpty(code)) {
        ui_ctrl.showTip("请输入正确的手机验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    } else {
        $("#input_code").parent().removeClass("errorbor");
    }

    user.checkChangeMobileForCheckCode();
})

var user = {
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "mallcardsetting/GetMallCardSettingAndMallConfig";
        data = { MallID: _mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                isGraphicVcode = data.d.IsRegVerifiCode;
                if (!data.d.IsAllowChangeMobile) {
                    ui_ctrl.mcDialog('本商场暂不支持更换手机号，请联系商场服务人员~');
                }
                uData = data.d;
                console.log(uData);
                user.fillCheckMobile();
            },
            errorCallback: function (err) {
                if (err) {
                    lib.showError(err.e);
                }
                else {
                    lib.showError("加载失败，请稍后重试");
                }
            }
        });
    },
    //展示验证手机页面，并且填充此页
    fillCheckMobile: function () {
        //uData = history.state;
        //if (uData) {
        //    if (isGraphicVcode) {
        //        $('#codeinput').val(uData.graphicVCode);
        //    }
        //    $('#input_code').val(uData.code)
        //    //显示图形验证码
        //    if (isGraphicVcode) {
        //        $('#graphicVcodeBox').show();
        //        user.getGraphicVcode();
        //    }
        //} 
        if (isGraphicVcode) {
            $('#codeinput').val(uData.graphicVCode);
        }
        $('#input_code').val(uData.code)
        //显示图形验证码
        if (isGraphicVcode) {
            $('#graphicVcodeBox').show();
            user.getGraphicVcode();
        }

        //获取手机号
        var requestData = { MallID: _mid };
        invokeAPI($SiteDomain_API + "user/GetUser", requestData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    var showMobile = res.d.Mobile;
                    showMobile = user_global.showInternationalMobile(showMobile);
                    if (showMobile) {
                        $('#input_mobile').val(showMobile);
                    }
                }
            }
        });

        //if ($('#input_mobile').val() == '') {
        //    var showMobile = util.getCookie($Cookie_UserInfo);
        //    showMobile = util.queryStringToObj(showMobile);
        //    var nMobile = '';
        //    if (showMobile && showMobile.mobile) {
        //        nMobile = showMobile.mobile;
        //    }
        //    $('#input_mobile').val(nMobile);
        //}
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
    //验证原手机号 发送短信验证码
    sendCode: function () {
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
        }
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var url = $SiteDomain_API + "user/GetCodeForChangeMobile";
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 7, Keyword: keyword, Scene: 3, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                ui_ctrl.showTip("验证码发送成功")
            },
            errorCallback: function (res) {
                if (res.m == 332) {//验证字符错误，请刷新后重新输入
                    $("#codeinput").parent().addClass("errorbor");
                    //ui_ctrl.showTip(res.e);
                    //return false;
                }else if (res.m == 1801 || res.m == 2203) {
                    //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                    $('#codeinput').val('');
                    user.getGraphicVcode(); 
                }
                ui_ctrl.showTip(res.e);
                return false;
            }
        });
    },
    //验证原手机号 验证短信验证码
    checkCode: function () {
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
        }
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var url = $SiteDomain_API + "user/CheckCodeForChangeMobile";
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 7, VCode: code, Keyword: keyword, Scene: 3, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                uData.mobile = mobile;
                uData.graphicVCode = graphicVCode;
                uData.code = code;
                //history.pushState(uData, '', "#p=changemobilecheck");
                window.history.replaceState(uData, '', '#p=changemobilecheck');
                spa._showContent('#p=changemobilemodify');
                user.getGraphicVcode();
            },
            errorCallback: function (res) {
                if (res.m == 332) {//验证字符错误，请刷新后重新输入
                    $("#codeinput").parent().addClass("errorbor");
                    //ui_ctrl.showTip(res.e);
                    //return false;
                } else if (res.m == 1801 || res.m == 2203) {
                    //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
                    $('#codeinput').val('');
                    $('#input_code').val('');
                    user.getGraphicVcode(); 
                }
                ui_ctrl.showTip(res.e);
                return false;
            }
        });
    },
    //展示验证手机页面，并且填充此页
    fillModifyMobile: function () {
        //显示图形验证码
        if (isGraphicVcode) {
            $('#graphicVcodeBox').show();
            user.getGraphicVcode();
        }
    },
    //验证手机号，检查该手机号所在用户是否存在
    checkChangeMobileForSendCode: function () {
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
        }
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);

        var url = $SiteDomain_API + "user/CheckChangeMobileForSendCode";
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 7, Keyword: keyword, Scene: 3, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.IsMobileHas) {//如果手机号已存在，请更换其他手机号码
                    ui_ctrl.mcDialog('该手机号已存在，请更换其他手机号码。');
                }
                else {//如果手机号不存在，则验证码发送成功
                    if (res.d.IsSendCode) {
                        global.countdown_base("get_code_modify");
                        ui_ctrl.showTip("验证码发送成功")
                    }
                }
            },
            errorCallback: function (res) {
                if (res.m == 332) {//验证字符错误，请刷新后重新输入
                    $("#codeinput").parent().addClass("errorbor");
                    ui_ctrl.showTip(res.e);
                    return false;
                } else if (res.m == 1801) {
                    $('#codeinput').val('');
                    $('#input_code').val('');
                    user.getGraphicVcode();
                }
                ui_ctrl.showTip(res.e);
                return false;
            }
        });
    },
    checkChangeMobileForCheckCode: function () {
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
        }
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);

        code = $('#input_code').val();
        var url = $SiteDomain_API + "user/CheckChangeMobileForCheckCode";
        var postData = { Mobile: mobile, MallID: _mid, VCode: code, SMSType: 7, Keyword: keyword, Scene: 3, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.IsMobileHas) {//如果手机号已存在，请更换其他手机号码
                    ui_ctrl.mcDialog('该手机号已存在，请更换其他手机号码。');
                }
                else {//如果手机号不存在，继续注册
                    if (res.d.IsCodeSuccess) {
                        user_global.setUserInfoCookie('mobile', mobile);
                        //var arrInfo = util.queryStringToObj(util.getCookie($Cookie_UserInfo));
                        //arrInfo.mobile = mobile;
                        //util.setCookie($Cookie_UserInfo, util.objToQueryString(arrInfo), '', '', $CookieCommonDomain);
                        app.gotoPage(callbackUrl);
                    }
                    else {
                        ui_ctrl.showTip("请输入正确的手机验证码");
                        $("#input_code").parent().addClass("errorbor");
                        return false;
                    }
                }
            },
            errorCallback: function (res) {
                if (res.m == 332) {//验证字符错误，请刷新后重新输入
                    $("#codeinput").parent().addClass("errorbor");
                    ui_ctrl.showTip(res.e);
                    return false;
                } else if (res.m == 2203) {
                    $('#codeinput').val('');
                    $('#input_code').val('');
                    user.getGraphicVcode();
                }

                ui_ctrl.showTip(res.e);
                return false;
            }
        });
    }
}
//输入验证码不能是汉字和空格、特殊符号
function check_zh(obj) {
    obj.value = obj.value.replace(/[\u4E00-\u9FA5]|[\uFE30-\uFFA0]/g, '')  //汉字
    obj.value = obj.value.replace(/^ +| +$/g, ''); //空格
    obj.value = obj.value.replace(/[^u4e00-u9fa5w]/g,'') //特殊符号
} 


