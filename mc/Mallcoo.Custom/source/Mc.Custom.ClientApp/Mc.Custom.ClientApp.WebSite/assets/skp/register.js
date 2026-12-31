/// <reference path="../ui_global.js" />
/// <reference path="../global.js" />
/// <reference path="../app.js" />
;
var skipOpenCard = 0;//是否跳过开卡流程（0：否；1：是）
var isSkipSuccessPage = 0;//是否跳过开卡成功页（0：否；1：是）【redirectUrl内中的参数】
var refID = '';//第三方卡号ID

var backUrl = '';
if (redirectUrl != null && redirectUrl != 'null' && typeof (redirectUrl) != 'undefined') {
    backUrl = redirectUrl;
} else if (callbackUrl != null && callbackUrl != 'null' && typeof (callbackUrl) != 'undefined') {
    backUrl = callbackUrl;
} else if (document.referrer == '') {
    backUrl = $HomeUrl;
}
if (util.isNullOrEmpty(backUrl)) {
    backUrl = $HomeUrl;
}
//是否跳过开卡流程（0：否；1：是）
var parasQuery = backUrl.substr(backUrl.indexOf('?') + 1);
var arrQuery = util.queryStringToObj(parasQuery.toLowerCase());
skipOpenCard = arrQuery.skipopencard;//是否跳过开卡流程
isSkipSuccessPage = arrQuery.isskipsuccesspage;

//var isDefaultUserAgreementContent = false;
var userAgreementVer = 0; //用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
var userAgreementDiyDesc; //自定义用户协议入口
var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = util.queryStringToObj(curUrlSG)["grapvc"] || '';//图形验证码
var hasBonus = 0;//开卡成功后能获得多少积分
var isCountDown = false;//是否显示倒计时
var rocSuccessTip = '恭喜您注册成功';//注册、开卡成功后的展示文案
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');//图形验证码
var snsType = user_global.getSNSType();
var bindcardFieldList;
var haveBindCardFieldsList = false;//是否有绑卡字段

var cd_n = 5;
var cd_t1;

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
    uData.mobile = mobile;
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
        return false;
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }


    user.checkUserByMobileForSendCode();
    //user.checkGraphicVcode(user.checkUserByMobileForSendCode);
    //if (!isGraphicVcode) {
    //    user.checkUserByMobileForSendCode();
    //}
})

//验证手机号的下一步按钮
$(document).tapDelegate('#btn_step1', function () {
    graphicVCode = $('#codeinput').val();
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getInternationalMobile(mobile);
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        ui_ctrl.showTip("请输入正确的手机号");
        $("#input_mobile").parents('.enterbar').addClass("errorbor");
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

    code = $('#input_code').val().trim();
    if (util.isNullOrEmpty(code)) {
        ui_ctrl.showTip("请输入正确的手机验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    } else {
        $("#input_code").parent().removeClass("errorbor");
    }

    user.checkUserByMobileForCheckCode();
})

//成为会员的下一步
$(document).tapDelegate('#btn_step2', function () {
    user.checkMallCard();
})

$(document).tapDelegate('#btn_step3', function () {
    btn_step3();
})

function btn_step3() {
    if (!isHAP) {//如果没有密码，则直接注册
        user.registerOpenCard();
        return false;
    }
    var para = '&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode
    window.history.replaceState(null, '', '#p=checkmobile' + para);
    // spa._showContent('#p=pwd' + para);
}

//设置密码的注册按钮
$(document).tapDelegate('#btn_submit', function () {
    pwd = $('#password').val();
    if (!util.isPwd(pwd)) {
        ui_ctrl.showTip("请输入 6-20 位数字与字母组合的密码。");
        return false;
    }
    if (isROC || (isROC && isThiC && isOC) || (isROC && isThiC && isBC)) {
        user.registerOpenCard(settings);
    } else {
        user.register(pwd);
    }
})

//选择卡
//$(".carditems .item").delegate(function () {
$(document).tapDelegate(".carditems .item", function () {
    if (!$(this).hasClass("cur")) {
        cardSelectedIndex = $(".carditems .item").index(this);
        $(".item").removeClass("cur").siblings();
        $(this).removeClass("cur").addClass("cur").siblings();
    }
})

var user = {
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_User_API + "mallcardsetting/GetForOpenCard";
        data = { MallID: _mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                //console.log(data)
                mallCardSetting = data.d;
                isHAP = data.d.HaveAppPassword; //是否有猫酷密码
                isROC = data.d.IsRegisterOpenCard; //是否注册即开卡
                if (skipOpenCard == 1) {
                    isROC = false;
                }

                isOC = data.d.IsOpenCard;//是否支持开卡
                isBC = data.d.IsBindCard;//是否支持绑卡
                isThiC = data.d.IsThirdCRM;//是否是第三方会员卡
                urDesc = data.d.UseRegDesc;//新用户注册说明
                fieldList = data.d.RequiredFieldsList;//必填和选填信息
                bindcardFieldList = data.d.BindCardFieldsList;//绑卡字段
                haveBindCardFieldsList = data.d.HaveBindCardFieldsList;//是否有绑卡字段
                skipStep2 = fieldList != null && fieldList.length > 0 ? false : true;//如果只有手机号时跳过第2步

                spa._fnPopStateHandler('#p=checkmobile');
                //isDefaultUserAgreementContent = data.d.IsDefaultUserAgreementContent;
                userAgreementVer = data.d.UserAgreementVer; //用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
                isGraphicVcode = data.d.IsRegVerifiCode;
                userAgreementDiyDesc = data.d.UserAgreementDiyDesc;
                userAgreementContent = data.d.UserAgreementContent;

                var regSuccTip = data.d.RegisterSuccessTip;//注册成功提示文案
                var obcSuccTip = data.d.OpenSuccsessTip;//开卡成功提示文案
                rocSuccessTip = regSuccTip || rocSuccessTip;
                if (isROC || (isROC && isThiC && isOC) || (isROC && isThiC && isBC)) {
                    rocSuccessTip = obcSuccTip || '您的线上会员卡开通请求已受理，预计10分钟内开卡完成';
                }
                //user.fillCheckMobile();var d = '#p=checkmobile';
                //$("#useregdesc").text(urDesc);
                //user.fillCheckMobile();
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
        url = $SiteDomain_User_API + "GraphicVcode/Get";
        data = { MallID: _mid, Width: 60, Height: 30, Scene: 1, Type: 2 }
        invokeAPI(url, data, {
            successCallback: function (res) {
                util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
                $('#icode').attr('src', res.d.Image);
            }
        });
    },
    //显示的步骤
    getSteps: function () {
        if (isROC || (isROC && isThiC && isOC) || (isROC && isThiC && isBC)) {//如果是注册即开卡，
            if (skipStep2) {//如果只有手机号时跳过第2步
                if (isHAP) {
                    backNum = 2;
                    if (haveBindCardFieldsList) {
                        $('#btn_step3').text('注册');
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(1)").show();
                        $("#registerpg>a:eq(2)").show();
                    } else {
                        $('#btn_step3').text('注册');
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(1)").hide();
                        $("#registerpg>a:eq(2)").show();

                        $("#registerpg>a:eq(2)").find('em').text(2);
                    }
                }
                else {
                    if (haveBindCardFieldsList) {
                        backNum = 2;
                        $('#btn_step2').text('注册');
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(1)").show();
                        $("#registerpg>a:eq(2)").hide();
                    } else {
                        backNum = 1;
                        $('#btn_step1').text('注册');
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(1)").hide();
                        $("#registerpg>a:eq(2)").hide();
                    }
                }
            } else {
                if (isHAP) {
                    backNum = 3
                    $("#registerpg>a").show();
                }
                else {
                    backNum = 2;
                    $("#registerpg>a:eq(0)").show();
                    $("#registerpg>a:eq(1)").show();
                    $("#registerpg>a:eq(2)").hide();
                    $('#btn_step2,#btn_step3').text('注册');
                }
            }
        }
        else {
            $("#registerpg>a:eq(0)").show();
            $("#registerpg>a:eq(1)").hide();
            $("#registerpg>a:eq(2)").show();
            $("#registerpg>a:eq(2)").find('em').text(2);

            if (!isHAP) {
                $("#registerpg>a:eq(2)").hide();
                $('#btn_step1').text('注册');
            }
        }
        $('#steps').show()
    },
    //展示验证手机页面，并且填充此页
    fillCheckMobile: function () {
        //if (isDefaultUserAgreementContent) {
        if (userAgreementVer != 0) {
            $('#IsDefaultAgreement').show();
            $('#btn_step1').addClass('disabled');
            $('#btn_step1').attr('disabled', true);
            if (userAgreementVer == 2) {
                $('#userAgreement').html(userAgreementDiyDesc);
            }
        } else {
            $('#btn_step1').removeClass('disabled');
            $('#btn_step1').removeAttr('disabled');
        }

        //显示图形验证码
        if (isGraphicVcode) {
            $('#graphicVcodeBox').show();
            user.getGraphicVcode();
        }

        $("#useregdesc").text(urDesc);

        if ($('#input_mobile').val() == '') {
            mobile = util.getQueryString('loginmobile');
            if (!mobile) {
                return false;
            }
            var arrShowMobile = mobile.split('-');
            var strShowMobileCode = '86';
            if (arrShowMobile.length > 1) {
                strShowMobileCode = arrShowMobile[0];
                mobile = arrShowMobile[1];
            } else {
                mobile = arrShowMobile[0];
            }
            $('#internationalMobileCodeSpan').text(strShowMobileCode);
            $('#internationalMobileCode').attr('value', strShowMobileCode);
            $('#input_mobile').val(mobile);
            mobile = user_global.getInternationalMobile(mobile);
            if (!isGraphicVcode && mobile) {
                user.checkUserByMobileForSendCode();
            }
        }
    },
    //展示用户协议页面
    fillAgreement: function () {
        $('#agreement').html(userAgreementContent);
    },
    //发送短信验证码时，检查该手机号所在用户是否存在，存在跳登录页，不存在next
    checkUserByMobileForSendCode: function () {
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

        var url = $SiteDomain_User_API + "user/CheckUserByMobileForSendCode";
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 1, OauthID: openid, SNSType: snsType, Scene: 1, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.IsMobileHas) {//如果手机号已存在，则跳转至登录页
                    //ui_ctrl.mcDialog('该手机号已注册，请直接登录使用。', "确定", function () { app.gotoPage(loginUrl + '&lormobile=' + $('#input_mobile').val()); }, "取消");
                    ui_ctrl.mcDialog('该手机号已注册，请直接登录使用。', "确定", function () { app.gotoPage(loginUrl + '?redirectUrl=' + encodeURIComponent(redirectUrl)); }, "取消");
                }
                else {//如果手机号不存在，切验证码发送成功
                    if (res.d.IsSendCode) {
                        global.countdown("get_code");
                        ui_ctrl.showTip("验证码发送成功")
                    }
                }
            },
            errorCallback: function (res) {
                if (res.m == 408) {
                    ui_ctrl.showTip('您已存在线下会员卡，请联系商场客服人员');
                    return false;
                } else if (res.m == 332) {//验证字符错误，请刷新后重新输入
                    $("#codeinput").parent().addClass("errorbor");
                    ui_ctrl.showTip(res.e);
                    return false;
                }
                ui_ctrl.showTip(res.e);
                return false;
            }
        });
    },
    //验证短信验证码 
    //checkCode: function () {
    checkUserByMobileForCheckCode: function () {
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
        var url = $SiteDomain_User_API + "user/CheckUserByMobileForCheckCode";
        var postData = { Mobile: mobile, MallID: _mid, VCode: code, SMSType: 1, OauthID: openid, SNSType: snsType, Keyword: keyword, Scene: 1, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.IsCodeSuccess && res.d.HaveBindCardFieldsList && (isROC && isBC)) {//如果有绑卡字段，则跳绑卡字段页面
                    util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', $CookieExpiresDays, '', $CookieCommonDomain);
                    user.checkOpenCard(res.d.HaveBindCardFieldsList);
                } else {
                    if (res.d.IsCodeSuccess && res.d.IsRegisterAndOpenCard) {//如果是选卡，并且是注册即开卡，则选卡
                        if (res.d.IsChooseCard) {
                            user.checkChooseCard();
                        } else {
                            window.history.replaceState(null, '', '#p=ChooseCard');
                            spa._showContent('#p=pwd&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                        }
                        return false;
                    }
                    if (res.d.IsMobileHas) {//如果手机号已存在，则跳转至登录页
                        ui_ctrl.mcDialog('该手机号已注册，请直接登录使用。', "确定", function () { app.gotoPage(loginUrl + '?redirectUrl=' + encodeURIComponent(redirectUrl)); }, "取消");
                    }
                    else {//如果手机号不存在，继续注册
                        if (res.d.IsCodeSuccess) {
                            //继续注册
                            if (!isROC) {//如果不是注册即开卡,跳转至设置密码页。
                                if (!isHAP) {//如果没有密码，则直接注册
                                    user.register();
                                    return false;
                                }
                                var para = '&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode
                                window.history.replaceState(null, '', '#p=checkmobile' + para);
                                spa._showContent('#p=pwd' + para);
                            }
                            else {//如果是注册即开卡，则判断是否是第三方卡
                                if (skipStep2) {
                                    if (!isHAP) {//如果没有密码，则直接注册
                                        user.registerOpenCard();
                                        return false;
                                    }
                                    window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                                    spa._showContent('#p=pwd&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                                }
                                else {
                                    if (isThiC) {//如果是第三方卡，判断是否选卡
                                        user.checkChooseCard();
                                    } else {//如果不是第三方卡，则跳转至开卡
                                        user.checkOpenCard();
                                    }
                                }
                            }
                        }
                        else {
                            ui_ctrl.showTip("请输入正确的手机验证码");
                            $("#input_code").parent().addClass("errorbor");
                            return false;
                        }
                    }
                }
            },
            errorCallback: function (res) {
                if (res.m == 408) {
                    ui_ctrl.showTip('您已存在线下会员卡，请联系商场客服人员');
                } else {
                    if (res.m == 332) {//验证字符错误，请刷新后重新输入
                        $("#codeinput").parent().addClass("errorbor");
                        ui_ctrl.showTip(res.e);
                        return false;
                    }
                    ui_ctrl.showTip("请输入正确的手机验证码");
                    $("#input_code").parent().addClass("errorbor");
                    ui_ctrl.showTip(res.e);
                }
                return false;
            }
        });
    },
    //判断是否支持开卡，如果不支持开卡，则跳转至设置密码页
    checkOpenCard: function (haveBindCardFieldsList) {
        if (haveBindCardFieldsList) {
            window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
            spa._showContent('#p=openorbindcard&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode + '&haveBindCardFieldsList=1');
        } else {
            if (isROC || (isROC && isThiC && isOC) || (isROC && isThiC && isBC)) {//是否支持开卡，则跳至开卡页
                window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                if (fieldList != null && fieldList.length > 0) {
                    spa._showContent('#p=openorbindcard&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                } else {
                    if (!isHAP) {//如果没有密码，则直接注册
                        user.registerOpenCard();
                        return false;
                    } else {//如果有密码，则跳转至密码页
                        window.history.replaceState(null, '', '#p=openorbindcard');
                        spa._showContent('#p=pwd');
                    }
                }
            } else {//如果不支持开卡，则跳至设置密码页
                window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                spa._showContent('#p=pwd&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
            }
        }
    },
    checkOpenCardV2: function () {
        if (isROC || (isROC && isThiC && isOC) || (isROC && isThiC && isBC)) {//是否支持开卡，则跳至开卡页
            window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
            if (isROC && isThiC && isOC) {
                if (fieldList != null && fieldList.length > 0) {
                    spa._showContent('#p=openorbindcard&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                } else {
                    if (!isHAP) {//如果没有密码，则直接注册
                        user.registerOpenCard();
                        return false;
                    } else {//如果有密码，则跳转至密码页
                        window.history.replaceState(null, '', '#p=openorbindcard');
                        spa._showContent('#p=pwd');
                    }
                }
            }
        } else {//如果不支持开卡，则跳至设置密码页
            window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
            spa._showContent('#p=pwd&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
        }
    },
    //判断是否支持选卡，如果不支持选卡，则跳至开卡页
    checkChooseCard: function (userInfo) {
        if (isBC) {//如果支持选卡，则去选卡
            url = $SiteDomain_User_API + "MallCard/GetThirdList";
            invokeAPI(url, { MallID: _mid, Mobile: mobile, UserInfo: userInfo, BindSearchType: 1 }, {
                successCallback: function (res) {
                    util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', -1, '', $CookieCommonDomain);
                    //存在,显示卡相关信息
                    var cardList = res.d.ThirdCardList;
                    if (res.d.OVList && cardList) {
                        bindCardField = JSON.parse(res.d.OVList);
                        cardNo = bindCardField[0].CardNo;
                        refID = bindCardField[0].RefID;
                        //微信上，点击绑卡就完成,不设置密码
                        if ($IsFromMp) {
                            $("#bindCard").val("提交");
                        }
                        var strTC = JSON.stringify(cardList);
                        param.thiCList = strTC;
                        window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                        spa._showContent('#p=ChooseCard&thiCList=' + strTC);
                    }
                    else {
                        user.checkOpenCardV2();
                        //checkBeforeSubmit();
                    }
                },
            });
        } else {//如果不支持选卡，则去开卡
            user.checkOpenCard();
        }
    },
    //展示开卡页面，并且填充此页HaveBindCardFieldsList
    fillOpenCard: function () {
        var openCardList;
        //判断是否是绑卡字段
        if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
            openCardList = mallCardSetting.BindCardFieldsList;
        } else {//开卡字段
            openCardList = mallCardSetting.RequiredFieldsList;
        }
        var tempOC = doT.template($('#openCard').html(), undefined);
        var html = tempOC(openCardList)
        $("#CardSettingFiled").prepend(html);
        //初始化日期
        lib.calendarInit();
        $('#UserName').val(param.name);
        $('#IDNum').val(param.idnum);
        $('#Birthday').val(param.birth);
        $('#Address').val(param.add);
        $('#Business').val(param.occ);
        $('#XingYUNCardNO').val(param.thirdCardNo);
        if (param.sex == 2) {
            $("#Gender select").find("option:selected").text('女');
        } else {
            $("#Gender select").find("option:selected").text('男');
        }

        //动态加载开卡、绑卡字段的值
        user_global.includeCardValueList(openCardList, mobile);

        user_global.include($SiteDomain + 'assets/wfj/keyboard.js', user_global.include_plate);
        var input = $("#Remark20");
        if (input !== undefined) {
            input.val(skpShopNo);
            input.parent().hide();
        }
    },
    //展示选卡页面，并且填充此页
    fillChooseCard: function () {
        var cardHtml = '';
        var tcList = JSON.parse(param.thiCList);
        if (tcList.length > 1) {
            for (i = 0; i < tcList.length; i++) {
                var div1 = '<div class="item">';
                if (i == 0) {
                    div1 = '<div class="item cur">';
                }
                cardHtml += div1 +
                    '<div class="inner">' +
                    '<img src="' + util.formatImgUrl(tcList[i].CardPhoto, 750, 0, 3) + '" />' +
                    '<i class="Sicon-nocheck"></i>' +
                    '</div>' +
                    '<p class="cardtype">' + tcList[i].CardTitle + '<em>' + tcList[i].CardNO + '</em></p></div>'
            }
            $("#cardList").html(cardHtml);
        } else {
            cardHtml = '正在为您自动绑定会员卡，请稍后 >>>';
            $('#cardMsg').html(cardHtml);
            setTimeout("btn_step3()", 3000);
            $('#btn_step3').hide();
        }
        //$("#step3").prepend(cardHtml);
    },
    //注册即开卡，验证卡信息
    checkMallCard: function () {
        $("body").css("height", "auto");
        //判断是否是绑卡字段
        if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
            settings = global.getReturnString(bindcardFieldList);
            if (!util.isNullOrEmpty(settings) && !settings) {
                return false;
            }
            util.setCookie('_BindCardFieldsValueList_' + $mid + '_' + mobile, settings, $CookieExpiresDays, '', $CookieCommonDomain)
            user.checkChooseCard(settings);
            return;
        }
        settings = global.getReturnString(fieldList);
        if (!util.isNullOrEmpty(settings) && !settings) {
            return false;
        }
        url = $SiteDomain_User_API + "user/CheckMallCard";
        param.name = $('#UserName').val() || '';
        param.sex = $("#Gender select").find("option:selected").data("value") || -1;
        param.birth = $('#Birthday').val() || '';
        param.occ = $('#Business').val() || '';
        param.idnum = $('#IDNum').val() || '';
        param.add = $('#Address').val() || '';
        param.thirdCardNo = $('#XingYUNCardNO').val() || '';
        var para = '&mobi=' + mobile + '&vc=' + code + '&un=' + param.name + '&sex=' + param.sex + '&birth=' + param.birth + '&occ=' + param.occ + '&idnum=' + param.idnum + '&add=' + param.add + '&thirdCardNo=' + param.thirdCardNo + '&grapvc=' + graphicVCode

        var postData = { MallID: _mid, Mobile: $('#input_mobile').val(), mcSetting: settings };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                //如果需要设置密码
                if (isHAP) {
                    window.history.replaceState(null, '', '#p=openorbindcard' + para);
                    spa._showContent('#p=pwd' + para);
                }
                else {
                    user.registerOpenCard(settings);
                }
            }
        })
    },
    //提交注册
    register: function (pwd) {
        var url = $SiteDomain_User_API + "user/Register";
        var postData = { Mobile: mobile, SNSType: snsType, VCode: code, MallID: _mid, NewPwd: pwd, IsHavePwd: isHAP, DataSource: $ds, OpenID: openid, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 1, GraphicType: 2, GraphicVCode: graphicVCode, BusinessSourceID: businessSourceID, BusinessSourceData: businessSourceData };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                ////将用户登录信息保存在token中
                //SetAuthCookie(res.d.UID, res.d.Token, res.d.ProjectType);
                //util.setCookie($MIDCookieName, _mid, $CookieExpiresDays, "/", $CookieCommonDomain);
                uData.id = res.d.UID;
                uData.token = res.d.Token;
                uData.pt = res.d.ProjectType;
                uData.b = res.d.Bonus;

                user.setInfoCookie();//蒋用户信息存入cookie中

                //window.history.pushState(null, '', redirectUrl);
                if (isGoSuccessPage == '0' || isSkipSuccessPage == 1) {
                    app.gotoPage(backUrl);
                    return false;
                }
                spa._showContent('#p=registerSuccess&hn=' + encodeURIComponent('恭喜您注册成功'));
                //app.gotoPage($SiteDomain_UserCenter_WebSite + $mid + "/Register#p=registerSuccess");
                //spa._showContent('#p=registerSuccess');
            },
        });
    },
    //注册 即 （选卡）开卡
    registerOpenCard: function (mcSetting) {
        //var settings = global.getReturnString(fieldList);//必填 和 选填
        var pwd = $("#password").val();
        if (isHAP && (pwd.length < 6 || pwd.length > 20)) {
            ui_ctrl.showTip("请输入6-20位的密码");
            return false;
        }
        //选卡
        if (cardNo != "") {
            mcSetting = JSON.stringify(bindCardField[cardSelectedIndex]);
        }
        mcSetting = mcSetting.replace(",", ",\"Remark20\":\"" + skpShopNo + "\",");
        var postData = { MallID: _mid, Mobile: mobile, VCode: code, IsHavePwd: isHAP, Pwd: pwd, mcSetting: mcSetting, OauthID: openid, SNSType: snsType, Access_Token: util.getCookie($Cookie_Ali_Access_Token), RefID: refID, DataSource: $ds, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 1, GraphicType: 2, GraphicVCode: graphicVCode, InvitedUID: util.getCookie($Cookie_InviterID), BusinessSourceID: businessSourceID, BusinessSourceData: businessSourceData };
        util.setLocalData('OpenCardField_' + $mid + '_' + mobile, mcSetting);//开卡字段
        invokeAPI($SiteDomain_User_API + "user/RegisterAndOpenCard", postData, {
            successCallback: function (res) {
                hasBonus = res.d.Bonus;
                uData.id = res.d.UID;
                uData.token = res.d.Token;
                uData.pt = res.d.ProjectType;
                uData.b = hasBonus;

                user.setInfoCookie();//将用户信息存入cookie中
                if (isGoSuccessPage == '0') {
                    app.gotoPage(backUrl);
                    return false;
                }
                //app.gotoPage($SiteDomain_UserCenter_WebSite + $mid + "/Register#p=registerSuccess");
                spa._showContent('#p=registerSuccess');
                //spa._showContent('#p=registerSuccess&hn=' + encodeURIComponent('您的线上会员卡请求已受理，请稍后去个人中心查看结果，受理成功后可获得' + hasBonus + '积分'));
                //user.registerSuccess(res, "注册成功");恭喜您成功获得线上会员卡
            },
        })
    },
    //将用户信息存入cookie中
    setInfoCookie: function () {
        //将用户登录信息保存在cookie中
        SetAuthCookie(uData.id, uData.token, uData.pt);
        util.setCookie($MIDCookieName, $mid, $CookieExpiresDays, "/", $CookieCommonDomain);
        user_global.setUserInfoCookie('mobile', mobile);
        //util.setCookie($Cookie_UserInfo, 'mobile=' + mobile, $CookieExpiresDays, "/", $CookieCommonDomain);
        //appNative.onUserLogin(uData.token + ',' + uData.pt);//APP用
        appNative.onUserLoginV2({ UserToken: uData.token + ',' + uData.pt, UID: uData.id });//APP用
    },
}

//跳转至用户协议页面
$(document).tapDelegate('#gotoAgreement', function () {
    mobile = $('#input_mobile').val().trim();
    code = $('#input_code').val().trim();
    var para = '&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode
    window.history.replaceState(null, '', '#p=checkmobile' + para);
    spa._showContent('#p=agreement' + para);
    //window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
    //spa._showContent('#p=agreement&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
    //window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code);
    //spa._showContent('#p=agreement');
})

////显示用户协议
//$(document).tapDelegate('[data-trans]', function (e) {
//    e.stopPropagation();
//    var box_cls = $(this).data('trans'),
//        $box = $('.' + box_cls);
//    $box.show();
//    setTimeout(function () {
//        $box.addClass('modal-in');
//    }, 1)
//})
////点击用户协议返回
//$(document).tapDelegate('.close-trans', function () {
//    var $box = $(this).closest('.pg_trans_x')
//    $box.removeClass('modal-in').addClass('modal-out').css({ "-webkit-transform": "" });
//    $box.one('webkitTransitionEnd', function () {
//        $(this).removeClass('modal-out').hide();
//    })
//})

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

//注册成功后返回来源页，如果没有来源页，跳转至首页
$(document).tapDelegate('#successBackUrl', function () {
    app.gotoPage($HomeUrl)
    //location.href = $HomeUrl;
    //history.go(-3);
    //ui_ctrl.showLoading('页面跳转中')
    //var backUrl = redirectUrl;
    //if (util.isNullOrEmpty(backUrl)) {
    //    backUrl = $HomeUrl;
    //}
    //location.href = backUrl;
});
