;

var refID = '';//第三方卡号ID
var backUrl = '';
if (redirectUrl != null && redirectUrl != 'null' && typeof (redirectUrl) != 'undefined') {
    backUrl = redirectUrl;
} else if (callbackUrl != null && callbackUrl != 'null' && typeof (callbackUrl) != 'undefined') {
    backUrl = callbackUrl;
} else if (document.referrer == '') {
    backUrl = $HomeUrl;
}

var bindCardFieldsList;//绑卡字段
var haveBindCardFieldsList = false;//是否有绑卡字段
var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = util.queryStringToObj(curUrlSG)["grapvc"] || '';
var hasBonus = 0;//开卡成功后能获得多少积分
var rocSuccessTip = '您的线上会员卡开通请求已受理，预计10分钟内开卡完成';//开卡成功后的展示文案

// 用户协议
var agreement = {
    ID: '',
    IsEnable: false,
    TipsCopywritingPrefix: '',
    IsOpenUserAgreement: false,
    IsAgreementContent: false,
    AgreementName: '',
    AgreementShowType: 0,
    AgreementVersionName: '',
    PrivacyAgreementName: '',
    IsForcedConfirmation: true,
    IsDefultChecked: false
};
var isConfirmAgreement = false;
var agreementData = {
    userAgreementList: [],
};
var agreementList = [];
var agreementIDList = [];
var acceptAgreementData = {};
var agreementContentHtml = '';

util.setLocalData('GraphicVcodeKeyword_' + $mid, '');//图形验证码

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    user.getGraphicVcode();
})

//选择卡
$(document).tapDelegate(".carditems .item", function () {
    if (!$(this).hasClass("cur")) {
        cardSelectedIndex = $(".carditems .item").index(this);
        $(".item").removeClass("cur").siblings();
        $(this).removeClass("cur").addClass("cur").siblings();
    }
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
    } else {
        $("#input_mobile").parents('.enterbar').removeClass("errorbor");
    }
    user.getCode();
    //user.checkGraphicVcode(user.getCode);
    //if (!isGraphicVcode) {
    //    user.getCode();
    //}
})

//验证手机号的下一步按钮
$(document).tapDelegate('#btn_step1', function () {
    mobile = $('#input_mobile').val().trim();
    mobile = user_global.getInternationalMobile(mobile);
    graphicVCode = $('#codeinput').val();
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

    //短信验证码
    code = $('#input_code').val().trim();
    if (util.isNullOrEmpty(code)) {
        ui_ctrl.showTip("请输入正确的手机验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    } else {
        $("#input_code").parent().removeClass("errorbor");
    }

    //user.checkGraphicVcode(user.checkCode);
    //if (!isGraphicVcode) {
    //    user.checkCode();
    //}

    // 验证弹窗协议是否勾选
    if(agreementData.userAgreementList.length && !isConfirmAgreement) {
        agreementList = JSON.parse(JSON.stringify(agreementData.userAgreementList));
        user.renderAgreementModal();
        return;
    }

    user.checkCode();
})

//成为会员的下一步
$(document).tapDelegate('#btn_step2', function () {
    param.name = $('#UserName').val() || '';
    param.sex = $("#Gender select").find("option:selected").data("value") || 0;
    param.birth = $('#Birthday').val() || '';
    param.occ = $('#Business').val() || '';
    param.idnum = $('#IDNum').val() || '';
    param.add = $('#Address').val() || '';
    param.thirdCardNo = $('#XingYUNCardNO').val() || '';

    user.checkMallCard();
})

$(document).tapDelegate('#btn_step3', function () {
    btnStep3();
})

function btnStep3() {
    if (!(isSetPwd) && isHasPwd) {
        var para = '&hm=' + isHasMobile + '&mobi=' + mobile + '&vc=' + code + '&un=' + param.name + '&sex=' + param.sex + '&birth=' + param.birth + '&occ=' + param.occ + '&idnum=' + param.idnum + '&add=' + param.add;
        window.history.replaceState(null, '', '#p=ChooseCard');
        spa._showContent('#p=pwd&mobi=' + mobile + '&vc=' + code);
        return false;
    }
    user.openOrBindCard();
}

//设置密码的注册按钮
$(document).tapDelegate('#btn_submit', function () {
    pwd = $('#password').val();
    //if (pwd.length < 6) {
    //    ui_ctrl.showTip("请输入6-20位的密码");
    //    return false;
    //}请输入 6-20 位数字、字母或者数字与字母组合的密码。
    if (!util.isPwd(pwd)) {
        ui_ctrl.showTip("请输入 6-20 位数字与字母组合的密码。");
        return false;
    }
    user.openOrBindCard();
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

//注册成功后返回来源页，如果没有来源页，跳转至首页
$(document).tapDelegate('#successBackUrl', function () {
    app.gotoPage(backUrl);
    //location.href = $HomeUrl;
    //ui_ctrl.showLoading('页面跳转中')
    //var backUrl = redirectUrl;
    //if (util.isNullOrEmpty(backUrl)) {
    //    backUrl = $HomeUrl;
    //}
    //location.href = backUrl;
})


//用户协议。
$(document).tapDelegate('#IsDefaultAgreement',function () {
    if ($(this).hasClass('cur')) {
        $(this).removeClass('cur')
        $('#btn_step1').addClass('disabled');
        $('#btn_step1').attr('disabled', true);
    } else {
        $(this).addClass('cur');
        $('#btn_step1').removeClass('disabled');
        $('#btn_step1').attr('disabled', false);
    }
    agreement.IsDefultChecked = !agreement.IsDefultChecked;
    user.setSingleAgreementData();
})

//var isShowUserGiftPackage = true;
var isHasUserGiftPackage = util.getLocalData('_IsHasUserGiftPackage') || 0;
var isShowUserGiftPackage = true;

var user = {
    //获取会员卡配置
    checkOBC: function () {
        url = $SiteDomain_API + "mallcardsetting/CheckOBC";
        data = { MallID: _mid, Mobile: mobile, OauthID: openid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                spa._fnPopStateHandler('#p=checkmobile');
            },
            errorCallback: function (err) {
                mobile = err.d.Mobile;
                isSetPwd = err.d.IsSetPwd;
                fieldList = err.d.RequiredFieldsList;
                bindCardFieldsList = err.d.BindCardFieldsList;
                haveBindCardFieldsList = err.d.HaveBindCardFieldsList;
                isHasPwd = err.d.IsHasPwd;
                isThiC = err.d.IsThirdCRM;
                isBC = err.d.IsBindCard;
                isOC = err.d.IsOpenCard;
                isGraphicVcode = err.d.IsRegVerifiCode;
                urDesc = err.d.UseRegDesc;//新用户注册说明

                rocSuccessTip = err.d.OpenSuccsessTip || rocSuccessTip;//开卡成功提示文案

                mallCardSetting = err.d;

                // 获取用户协议
                user.getAgreement();

                if (fieldList.length == 0) {
                    isHasOC = false;
                }
                if (!isHasOC && err.m == 324) {//当开卡字段为空时，并且必须是324（开卡时）直接开卡
                    user.openOrBindCard();
                }
                if (err.m == 302) {//手机号不存在，填写手机号
                    isHasMobile = false;
                    spa._fnPopStateHandler('#p=checkmobile&hm=' + isHasMobile + '&hoc=' + isHasOC);
                }
                if (err.m == 326) {//手机号已存在user
                    ui_ctrl.showTip(err.e);
                    return false;
                } else {
                    if (haveBindCardFieldsList) {
                        util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', $CookieExpiresDays, '', $CookieCommonDomain);
                    }
                    switch (err.m) {
                        case 322://手机号已绑定微信，合并用户
                            user.merge();
                            spa._fnPopStateHandler('#p=openorbindcard');
                            return false;
                        case 323://是否合并该用户
                            ui_ctrl.mcDialog('该手机号已存在绑定的会员卡，合并现有积分到该卡？', "确定", function () { user.merge(); }, "取消")
                            return false;
                        case 324://开卡 
                            spa._fnPopStateHandler('#p=openorbindcard');
                            return false;
                        case 325://绑卡
                            if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
                                spa._fnPopStateHandler('#p=openorbindcard');
                                return;
                            }
                            //if (cardList != null) {
                            //}

                            var cardList = err.d.ThirdCardList;
                            if (err.d.OVList && cardList) {
                                bindCardField = JSON.parse(err.d.OVList);
                                cardNo = bindCardField[0].CardNo;
                                refID = bindCardField[0].RefID;
                                var strTC = JSON.stringify(cardList);
                                param.thiCList = strTC;
                                spa._fnPopStateHandler('#p=ChooseCard&thiCList=' + strTC);
                                return false;
                            }
                            spa._fnPopStateHandler('#p=choosecard');
                            return false;
                        case 408://已存在线下会员卡，但是绑卡开关未打开
                            ui_ctrl.showTip('您已存在线下会员卡，3秒钟将自动跳转');
                            setTimeout(function () {
                                if (history.length == 1 && document.referrer == '') {
                                    app.redirectUrl($HomeUrl);
                                    return false;
                                } else {
                                    history.go(-1);
                                }
                            }, 3000)
                            return false;
                        case 5://配置信息错误，返回来源页
                            ui_ctrl.showTip('配置信息错误，3秒钟将自动跳转')
                            setTimeout(function () {
                                if (history.length == 1 && document.referrer == '') {
                                    app.redirectUrl($HomeUrl);
                                    return false;
                                } else {
                                    history.go(-1);
                                }
                            }, 3000)
                            return false;
                    }
                }
            }
        });
    },
    //显示的步骤
    getSteps: function () {
        if (isHasMobile) {//如果手机号已存在，则第一步不显示
            $("#registerpg>a:eq(0)").hide();
            $("#registerpg>a:eq(1)").find('em').text(1);
            $("#registerpg>a:eq(2)").find('em').text(2);
        }
        //if (!isHasOC && !haveBindCardFieldsList) {//是否展示开卡页
        //    $('#registerpg>a:eq(1)').hide();
        //    $("#registerpg>a:eq(2)").find('em').text(2);
        //}
        if (isHasOC || haveBindCardFieldsList || (isOC && fieldList.length > 0) || (isBC && haveBindCardFieldsList)) {
        } else {
            $('#registerpg>a:eq(1)').hide();
            $("#registerpg>a:eq(2)").find('em').text(2);
        }
        if (isSetPwd || !isHasPwd) {
            $("#registerpg>a:eq(2)").hide();
        }
        if (!mobile && !isHasOC && (isSetPwd || !isHasPwd)) {
            $('#btn_step1').html('提交');
        }
        if (mobile && (isSetPwd || !isHasPwd)) {
            $('#btn_step2,#btn_step3').html('提交');
            if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
                $('#btn_step2').html('下一步');
            }
        }
    },
    //展示验证手机页面，并且填充此页3.
    fillCheckMobile: function () {
        // 重新渲染用户协议
        user.readerAgreement();

        //显示图形验证码
        if (isGraphicVcode) {
            $('#graphicVcodeBox').show();
            user.getGraphicVcode();
        }
      
        $("#useregdesc").text(urDesc);
    },
    //获取图形验证码
    getGraphicVcode: function () {
        url = $SiteDomain_API + "GraphicVcode/Get";
        data = { MallID: _mid, Width: 80, Height: 40, Scene: 1, Type: 2 }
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
            data = { MallID: _mid, Scene: 1, Type: 2, Keyword: keyword, VCode: graphicVCode }
            invokeAPI(url, data, {
                successCallback: function (res) {
                    $("#codeinput").parent().removeClass("errorbor");
                    gotoFunction();
                    //user.getCode();
                },
                errorCallback: function (res) {
                    ui_ctrl.showTip("图形验证码错误或已过期，请刷新后重新输入")
                    $("#codeinput").parent().addClass("errorbor");
                }
            });
        }
    },
    //展示用户协议页面
    fillAgreement: function () {
        $('#agreement').html(agreementContentHtml);
    },
    //发送短信验证码时，检查该手机号所在用户是否存在，存在跳登陆页，不存在next
    getCode: function () {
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
        var url = $SiteDomain_API + "user/GetCode";
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 1, Scene: 1, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                ui_ctrl.showTip("验证码发送成功");
            }, errorCallback: function (res) {
                switch (res.m) {
                    case 332:
                        $("#codeinput").parent().addClass("errorbor");
                        ui_ctrl.showTip(res.e);
                        break;
                    default:
                        ui_ctrl.showTip(res.e);
                        break;
                }
            },
        });
    },
    //验证短信验证码 
    checkCode: function () {
        code = $('#input_code').val();
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        var url = $SiteDomain_API + "user/CheckUserByMobileForCheckCode";
        var snsType = user_global.getSNSType();
        var postData = { Mobile: mobile, MallID: _mid, VCode: code, SMSType: 1, OauthID: openid, SNSType: snsType, Keyword: keyword, Scene: 1, GraphicType: 2, GraphicVCode: graphicVCode };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.IsCodeSuccess && res.d.HaveBindCardFieldsList) {//如果有绑卡字段，则跳绑卡字段页面
                    util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', $CookieExpiresDays, '', $CookieCommonDomain);
                    user.checkOpenCard(res.d.HaveBindCardFieldsList);
                } else {
                    if (res.d.IsMobileHas) {//如果手机号已经存在，判断是否是微信
                        if ($IsFromMp || $IsFromALi) {//如果是在“微信”或“阿里”中，判断是否绑定“微信”或“阿里”
                            if (res.d.IsBindISV) {//手机号已绑定过微信
                                ui_ctrl.showTip('该手机号已被其他微信账号绑定，请更换手机号~');
                                //ui_ctrl.mcDialog('手机号已绑定过微信，是否更换手机号？', '确定', function () { })
                            } else {//手机号未绑定过微信
                                ui_ctrl.mcDialog('该手机号已存在绑定的会员卡，合并现有积分到该卡？', '确定', function () {
                                    user.merge(function() {
                                        user.acceptCurrentAgreement({
                                            detail: acceptAgreementData,
                                            autoAccept: true
                                        });
                                    });
                                }, '取消');
                                return false;
                            }
                        }
                        else {//如果不在微信中，，，
                            ui_ctrl.showTip('手机号已绑定过用户，请更换手机号');
                        }
                    } else {//如果手机号不存在，则开卡
                        var parm = '&hoc=' + isHasOC + '&hm=' + isHasMobile + '&mobi=' + mobile + '&vc=' + code;
                        if (isThiC) {//如果是第三方会员卡，则选卡
                            user.checkChooseCard();
                        }
                        else {
                            if (isHasOC) {
                                window.history.replaceState(null, '', '#p=checkmobile' + parm);
                                spa._showContent('#p=openorbindcard' + parm);
                            }
                            else {
                                if (!(isSetPwd) && isHasPwd) {
                                    window.history.replaceState(null, '', '#p=checkmobile' + parm);
                                    spa._showContent('#p=pwd' + parm);
                                }
                                else {
                                    user.openOrBindCard();
                                }
                            }
                        }
                    }
                }
            },
            errorCallback: function (res) {
                if (res.m == 408) {
                    ui_ctrl.showTip('您已存在线下会员卡，请联系商场客服人员');
                } else {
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
                spa._showContent('#p=openorbindcard&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
            } else {//如果不支持开卡，则跳至设置密码页
                window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
                spa._showContent('#p=pwd&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode);
            }
        }
    },
    //判断是否支持选卡，如果不支持选卡，则跳至开卡页
    checkChooseCard: function () {
        if (isBC) {//如果支持选卡，则去选卡
            url = $SiteDomain_API + "user/GetUserCardThirdListAsync";
            invokeAPI(url, { MallID: _mid, Mobile: mobile }, {
                successCallback: function (res) {
                    //存在,显示卡相关信息
                    var cardList = res.d.ThirdCardList;
                    if (res.d.OVList && cardList) {
                        util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', -1, '', $CookieCommonDomain);
                        bindCardField = JSON.parse(res.d.OVList);
                        cardNo = bindCardField[0].CardNo;
                        refID = bindCardField[0].RefID;
                        //微信上，点击绑卡就完成,不设置密码
                        if ($IsFromMp) {
                            $("#bindCard").val("提交");
                        }
                        var strTC = JSON.stringify(cardList);
                        param.thiCList = strTC;
                        window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code);
                        spa._showContent('#p=ChooseCard&thiCList=' + strTC);
                        //user.displayMallCard(res.d.CardHtml);
                    }
                    else {
                        var parm = '&hoc=' + isHasOC + '&hm=' + isHasMobile + '&mobi=' + mobile + '&vc=' + code + '&grapvc=' + graphicVCode;
                        if (isHasOC) {
                            if (!isHasMobile) {
                                util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', -1, '', $CookieCommonDomain);
                                window.history.replaceState(null, '', '#p=checkmobile' + parm);
                                if (isOC) {
                                    spa._showContent('#p=openorbindcard' + parm);
                                } else {
                                    spa._showContent('#p=ChooseCard&thiCList=');
                                }
                            } else {
                                if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
                                    if (isOC) {
                                        util.setCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile, '1', -1, '', $CookieCommonDomain);
                                        spa._showContent('#p=openorbindcard' + parm);
                                    } else {
                                        spa._showContent('#p=ChooseCard&thiCList=');
                                    }
                                } else {
                                    if (isOC) {
                                        spa._fnPopStateHandler('#p=openorbindcard' + parm);
                                    } else {
                                        spa._fnPopStateHandler('#p=ChooseCard&thiCList=');
                                    }
                                }
                            }
                        }
                        else {
                            if (isOC) {
                                if (!(isSetPwd) && isHasPwd) {
                                    window.history.replaceState(null, '', '#p=checkmobile' + parm);
                                    spa._showContent('#p=pwd' + parm);
                                    return;
                                }
                                user.openOrBindCard();
                            } else if (isBC) {
                                spa._showContent('#p=ChooseCard&thiCList=');
                                return;
                            }
                            if (!(isSetPwd) && isHasPwd) {
                                window.history.replaceState(null, '', '#p=checkmobile' + parm);
                                spa._showContent('#p=pwd' + parm);
                            }
                            //if (!(isSetPwd) && isHasPwd) {
                            //    window.history.replaceState(null, '', '#p=checkmobile' + parm);
                            //    spa._showContent('#p=pwd' + parm);
                            //} else if (isOC) {
                            //    user.openOrBindCard();
                            //} else {
                            //    spa._showContent('#p=ChooseCard&thiCList=');
                            //}
                        }
                    }
                },
            });
        } else {//如果不支持选卡，则去开卡
            //user.fillOpenCard();
            var parm = '&hoc=' + isHasOC + '&hm=' + isHasMobile + '&mobi=' + mobile + '&vc=' + code;
            window.history.replaceState(null, '', '#p=checkmobile' + parm);
            if (isOC && fieldList.length > 0) {
                spa._showContent('#p=openorbindcard' + parm);
            } else {
                spa._showContent('#p=pwd' + parm);
            }
        }
    },
    //展示开卡页面，并且填充此页
    fillOpenCard: function () {
        //var openCardList = mallCardSetting.RequiredFieldsList;
        var openCardList;
        //判断是否是绑卡字段
        if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
            openCardList = mallCardSetting.BindCardFieldsList;
            //$('#btn_step2').html('提交');
        } else {//开卡字段
            openCardList = mallCardSetting.RequiredFieldsList;
        }
        var tempOC = doT.template($('#openCard').html(), undefined);
        var html = tempOC(openCardList)
        $("#CardSettingFiled").prepend(html);
        //$("#CardSettingFiled").prepend(mallCardSetting.Html);
        //初始化日期
        ui_ctrl.calendarInit();
        param.name = user_global.getUserInfoCookie('username') || param.name;
        param.birth = user_global.getUserInfoCookie('birthday') || param.birth;
        param.sex = user_global.getUserInfoCookie('sex') || param.sex;
        $('#UserName').val(param.name);
        $('#IDNum').val(param.idnum);
        $('#Birthday').val(param.birth);
        $('#Address').val(param.add);
        $('#Business').val(param.occ);
        if (param.sex == 2) {
            $("#txtGender").attr({ "data-val": "2", "value": "女" });
        } else if (param.sex == 1) {
            $("#txtGender").attr({ "data-val": "1", "value": "男" });
        }


        //动态加载开卡、绑卡字段的值
        user_global.includeCardValueList(openCardList, mobile);

        user_global.include($SiteDomain + 'assets/js/user/keyboard.js', user_global.include_plate);
    },
    //展示选卡页面，并且填充此页
    fillChooseCard: function () {
        var cardHtml = '';
        if (!util.isNullOrEmpty(param.thiCList)) {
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
                $('#btn_step3').hide();
                setTimeout("btnStep3()", 2000)
            }
        } else {
            cardHtml = '对不起，您未开通线下会员卡';
            $('#cardMsg').html(cardHtml);
            $('#btn_step3').hide();
        }
    },
    //合并积分
    merge: function (cb) {
        var url = $SiteDomain_API + "user/MergeWX";
        var snsType = user_global.getSNSType();
        var postData = { Mobile: mobile, MallID: _mid, OauthID: openid, SNSType: snsType };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.d.MergeUserHasMallCard) {//如果有卡，则直接跳转
                    //将用户登录信息保存在token中
                   /* SetAuthCookie(res.d.UID, res.d.Token, res.d.ProjectType);
                    util.setCookie($MIDCookieName, $mid, $CookieExpiresDays, "/", $CookieCommonDomain);
                    user_global.setUserInfoCookie('mobile', mobile);*/
                    //util.setCookie($Cookie_UserInfo, 'mobile=' + mobile, $CookieExpiresDays, "/", $CookieCommonDomain);
                    if (typeof cb === 'function') cb();
                    app.redirectUrl(backUrl);
                }
                else {//如果没有卡，则去开卡/绑卡
                    spa._fnPopStateHandler('#p=openorbindcard');
                }
            }
        });
    },
    //注册即开卡，验证卡信息
    checkMallCard: function () {
        //判断是否是绑卡字段
        if (util.getCookie('_HaveBindCardFieldsList_' + $mid + '_' + mobile) == '1') {
            settings = global.getReturnString(bindCardFieldsList);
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
        url = $SiteDomain_API + "user/CheckMallCard";

        //选卡
        if (cardNo != "") {
            settings = JSON.stringify(bindCardField[cardSelectedIndex]);
        }

        var postData = { MallID: _mid, Mobile: $('#input_mobile').val(), mcSetting: settings };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (!(isSetPwd) && isHasPwd) {
                    var para = '&hm=' + isHasMobile + '&mobi=' + mobile + '&vc=' + code + '&un=' + param.name + '&sex=' + param.sex + '&birth=' + param.birth + '&occ=' + param.occ + '&idnum=' + param.idnum + '&add=' + param.add + '&thirdCardNo=' + param.thirdCardNo;
                    window.history.replaceState(null, '', '#p=openorbindcard' + para);
                    spa._showContent('#p=pwd' + para);
                    return false;
                }
                user.openOrBindCard();
            }
        })
    },
    //开卡 绑卡
    openOrBindCard: function () {
        var url = $SiteDomain_API + "user/OpenOrBindCard";

        if ($IsFromALi) {
            var jsonSettingPre = (new Function('return ' + settings))();
            var jsonUserInfo = util.queryStringToObj(util.getCookie($Cookie_UserInfo));
            var jsonSetting = $.extend(jsonUserInfo, jsonSettingPre);

            settings = '{'
            for (var item in jsonSetting) {
                if (item.toLocaleLowerCase() == 'provincialareas') {
                    settings += '"' + item + '":\'' + jsonSetting[item] + '\',';
                } else {
                    settings += '"' + item + '":"' + jsonSetting[item] + '",';
                }
            }
            settings += '}'
        }

        var snsType = user_global.getSNSType();
        var postData = { MallID: _mid, Mobile: mobile, IsHavePwd: true, Pwd: pwd, mcSetting: settings, OauthID: openid,UnionID: util.getCookie($Cookie_UnionID), SNSType: snsType, Access_Token: util.getCookie($Cookie_Ali_Access_Token), RefID: refID, DataSource: $ds, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 1, GraphicType: 2, GraphicVCode: graphicVCode, InvitedUID: util.getCookie($Cookie_InviterID), BusinessSourceID: businessSourceID, BusinessSourceData: businessSourceData };

        util.setLocalData('OpenCardField_' + $mid + '_' + mobile, settings);//开卡字段
        invokeAPI(url, postData, {
            successCallback: function (res) {
                hasBonus = res.d.Bonus;
                uData.id = res.d.UID;
                uData.token = res.d.Token;
                uData.pt = res.d.ProjectType;
                uData.b = hasBonus;

                //将用户登录信息保存在token中
                SetAuthCookie(uData.id, uData.token, uData.pt);
                util.setCookie($MIDCookieName, $mid, $CookieExpiresDays, "/", $CookieCommonDomain);
                user_global.setUserInfoCookie('mobile', mobile);

                 // 开绑卡完成后立即接受协议
                user.acceptCurrentAgreement({
                    detail: acceptAgreementData,
                });

                if (isGoSuccessPage == '0') {
                    app.gotoPage(backUrl);
                    return false;
                }
                spa._showContent('#p=registerSuccess');
            },
            errorCallback: function (res) {
                if (res.m == 307) {
                    ui_ctrl.mcDialog(res.e, '确定', function () { app.gotoPage(backUrl); }, '取消')
                    return false;
                }
                else {
                    ui_ctrl.showTip(res.e);
                }
            }
        });
    },
    // 获取用户协议
    getAgreement: function () {
        var postData = { MallID: util.getCookie('_mid') };
        invokeAPI($SiteDomain_API + 'Agreement/GetNewUserAgreementConfig', postData, {
            successCallback: function (res) {
                if(res != null && res.m === 1 && res.d != null){
                    if (!res.d.IsOpenUserAgreement) return;
                    var Type = res.d.Type;
                    if (res.d.UserAgreement) {
                        var agreementObj = {};
                        var AgreementShowType =  res.d.UserAgreement.AgreementShowType;
                        if (AgreementShowType === 0 || AgreementShowType === 1) {
                            var item = res.d.UserAgreement;
                            var ID = item.ID;
                            var AgreementDiyContent = item.AgreementDiyContent;
                            var AgreementName = item.AgreementName;
                            var PrivacyAgreementName = item.PrivacyAgreementName;
                            var IsForcedConfirmation = item.IsForcedConfirmation;
                            var IsDefultChecked = item.IsDefultChecked;

                            agreementObj = {
                                ID: ID,
                                IsEnable: true,
                                TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
                                IsOpenUserAgreement: true,
                                IsAgreementContent: true,
                                AgreementShowType: AgreementShowType,
                                AgreementDiyContent, AgreementDiyContent,
                                AgreementName: AgreementName,
                                PrivacyAgreementName: PrivacyAgreementName,
                                IsForcedConfirmation: IsForcedConfirmation,
                                IsDefultChecked: IsDefultChecked,
                                Type,
                                UserAgreementID: ID,
                                Config: JSON.stringify({
                                    Title: AgreementName,
                                    ID,
                                    Type,
                                    AgreementShowType,
                                }),
                                Config1: JSON.stringify({
                                    Title: PrivacyAgreementName,
                                    ID,
                                    Type,
                                    AgreementShowType,
                                }),
                            };
                        } else if (AgreementShowType === 2) {
                            if (res.d.CustomUserAgreementList && res.d.CustomUserAgreementList.length) {
                                if (res.d.CustomUserAgreementList.length === 1) {
                                    var item = res.d.CustomUserAgreementList[0];
                                    var ID = item.ID;
                                    var TipsCopywritingPrefix = item.TipsCopywritingPrefix;
                                    var IsAgreementContent = item.IsAgreementContent;
                                    var AgreementName = item.AgreementName;
                                    var IsForcedConfirmation = item.IsForcedConfirmation;
                                    var IsDefultChecked = item.IsDefultChecked;
            
                                    agreementObj = {
                                        ID: ID,
                                        IsEnable: true,
                                        TipsCopywritingPrefix: TipsCopywritingPrefix || '我已阅读并同意',
                                        IsOpenUserAgreement: true,
                                        IsAgreementContent: IsAgreementContent,
                                        AgreementShowType: AgreementShowType,
                                        AgreementDiyContent: '',
                                        AgreementName: AgreementName,
                                        PrivacyAgreementName: '',
                                        IsForcedConfirmation: IsForcedConfirmation,
                                        IsDefultChecked: IsDefultChecked,
                                        Type,
                                        UserAgreementID: res.d.UserAgreement.ID,
                                        Config: JSON.stringify({
                                          Title: AgreementName,
                                          ID,
                                          Type,
                                          AgreementShowType,
                                        }),
                                    };
                                } else {
                                    res.d.CustomUserAgreementList.forEach(function (item) {
                                        item.AgreementShowType = AgreementShowType;
                                        item.Type = Type;
                                        item.UserAgreementID = res.d.UserAgreement.ID;
                                        item.Config = JSON.stringify({
                                          Title: item.AgreementName,
                                          ID: item.ID,
                                          Type,
                                          AgreementShowType,
                                        });
                                    });
                                    agreementData.userAgreementList = res.d.CustomUserAgreementList;
                                    user.initProtocolDomEvent();
                                }
                            }
                        }

                        if (Object.keys(agreementObj).length) {
                            agreement = agreementObj;
                            user.setSingleAgreementData();
                            user.readerAgreement();
                        }
                    }
                }
            },
        });
    },
    readerAgreement: function() {
        // 渲染协议数据
        if(agreement.IsOpenUserAgreement && agreement.IsEnable){
            var htmlStr = '';
            if(agreement.AgreementShowType === 0){
                var str = '';
                var str1 = '';
                var str2 = '';
                if(agreement.TipsCopywritingPrefix){
                    str = agreement.TipsCopywritingPrefix;
                }
                if(!!agreement.AgreementName && agreement.IsAgreementContent){
                    str1 = '<a id="gotoAgreement" data-type="agre">《'+agreement.AgreementName+'》</a>';
                    if(!!agreement.PrivacyAgreementName){
                        str1 += '及';
                    }
                }
                if(!!agreement.PrivacyAgreementName && agreement.IsAgreementContent){
                    str2 = '<a id="gotoAgreement" data-type="private">《'+agreement.PrivacyAgreementName+'》</a>';
                }
                htmlStr = str + str1 + str2;
            }else if(agreement.AgreementShowType === 1){
                var str1 = '';
                if(!!agreement.AgreementDiyContent && agreement.IsAgreementContent){
                    str1 = '<a href="javascript:;">'+agreement.AgreementDiyContent+'</a>';
                }
                htmlStr = str1;
            }else if(agreement.AgreementShowType === 2) {
                var str = '';
                var str1 = '';
                if(agreement.TipsCopywritingPrefix){
                    str = agreement.TipsCopywritingPrefix;
                }
                if(!!agreement.AgreementName && agreement.IsAgreementContent){
                    str1 = '<a id="gotoAgreement" data-type="agre">《'+agreement.AgreementName+'》</a>';
                }
                htmlStr = str + str1;
            }
            if(htmlStr) {
                if(agreement.IsDefultChecked) {
                    $('#IsDefaultAgreement').addClass('cur');
                    $('#btn_step1').removeClass('disabled');
                    $('#btn_step1').attr('disabled', false);
                } else {
                    $('#btn_step1').addClass('disabled');
                    $('#btn_step1').attr('disabled', true);
                }
                $('#userAgreement').html(htmlStr);
                $('#IsDefaultAgreement').show();
                return;
            }
        }
        $('#btn_step1').removeClass('disabled');
        $('#btn_step1').attr('disabled', false);
    },
    renderAgreementModal: function () {
        var modal1StyleElem = document.createElement("style");
        var modal1HtmlElem = document.createElement("div");
        modal1StyleElem.setAttribute('id', 'globalproModal1Css');
        modal1HtmlElem.setAttribute('id', 'globalproModal1Html');

        var modalStyleStr = 'body.globalpro-modal-open {position: fixed;width: 100%;}'
            + '.globalpro-modal-mask{position:fixed;left:0;top:0;width:100%;height:100%;background:rgba(0,0,0,.6);z-index:1000}'
            + '.globalpro-modal{position:fixed;left:50%;top:50%;-webkit-transform:translate(-50%,-50%);transform:translate(-50%,-50%);width:85%;background:#fff;z-index:1001;border-radius:16px;overflow:hidden}'
            + '.globalpro-modal .globalpro-modal-head{padding:24px 16px 12px;text-align:center;font-size:18px;font-weight:700;color:#000;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}'
            + '.globalpro-modal .globalpro-modal-body{padding-bottom:22px}'
            + '.globalpro-modal .globalpro-modal-infor{font-size:16px;font-weight:400;color:#333}'
            + '.globalpro-modal .globalpro-modal-infor .infortext{color:#f5a623;word-break:break-all}'
            + '.globalpro-modal .globalpro-modal-footer{padding:0px 16px 9px}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn{width: 100%;display:-webkit-flex;display:flex;-webkit-align-items:center;align-items:center;-webkit-justify-content:center;justify-content:center;height:40px;font-size:16px;border-radius:20px}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:nth-of-type(1){background:linear-gradient(90deg,#f5a623 0,#ff722b 100%);color:#fff}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:nth-of-type(2){color:#999;background:transparent}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn.disabled{background:#ddd!important}'
            + '.mc-protocol .mc-protocol-desc{font-size:16px;color:#444;font-weight:400;line-height:25px;padding:0 16px}'
            + '.mc-protocol .mc-protocol-allcheck{display:-webkit-flex;display:flex;-webkit-align-items:center;align-items:center;margin-top:8px;margin-bottom:16px;padding:0 16px}'
            + '.mc-protocol .mc-protocol-allcheck .mc-protocol-label{font-size:14px;color:#999}'
            + '.mc-protocol .mc-protocol-allcheck .mc-protocol-sall{margin-left:auto;font-size:12px;color:#999;display:-webkit-flex;display:flex;-webkit-align-items:center;align-items:center}'
            + '.mc-protocol .mc-protocol-allcheck .mc-protocol-sall .mc-protocol-checkbox{margin-right:5px}'
            + '.mc-protocol .mc-protocol-checkbox{display:inline-block;vertical-align:middle;width:14px;height:14px;line-height:14px;border:1px #ccc solid;border-radius:4px;margin-right:5px;}'
            + '.mc-protocol .mc-protocol-checkbox.active{background-color:#f5a623;border-color:#f5a623;text-align:center}'
            + '.mc-protocol .mc-protocol-checkbox.active::after{content:"\\e91d";color:#fff;font-family:"smcfont";font-size:12px;-webkit-transform:scale(0.8);transform:scale(0.8);display:inline-block;vertical-align:top}'
            + '.mc-protocol .mc-protocol-scroll{max-height:250px;overflow-y: auto;-webkit-overflow-scrolling:touch;}'
            + '.mc-protocol .mc-protocol-group{padding:0 16px}'
            + '.mc-protocol .mc-protocol-group .mc-protocol-item{display:-webkit-flex;display:flex}'
            + '.mc-protocol .mc-protocol-group .mc-protocol-item:not(:first-child){margin-top:16px}'
            + '.mc-protocol .mc-protocol-group .mc-protocol-item .mc-protocol-text{flex:1;min-width:0;line-height:16px;font-size:12px;color:#999;word-break:break-all}'
            + '.mc-protocol .mc-protocol-group .mc-protocol-item .mc-protocol-text .mc-protocol-cur{color:#f5a623}';

        var modalContent = '';

        if (agreementList.length) {
            modalContent += '<div class="mc-protocol-allcheck"><div class="mc-protocol-label">协议授权</div><div class="mc-protocol-sall" id="gProAllCheckbox"><div class="mc-protocol-checkbox"></div>全部授权</div></div>'
                + '<div class="mc-protocol-scroll"><div class="mc-protocol-group" id="gProGroup">';

            for (var i = 0; i < agreementList.length; i++) {
                var item = agreementList[i];
                var content = '';

                if (item.IsAgreementContent) {
                    content += '<span class="mc-protocol-cur js-gPro-link" data-index="' + i + '" data-type="agre">《' + item.AgreementName + '》</span>';
                }

                var checkItemHtml = '<div class="mc-protocol-item">'
                    + '<div class="mc-protocol-checkbox js-gPro-checkbox" data-index="' + i + '"></div>'
                    + '<div class="mc-protocol-text">'
                    + (!!item.TipsCopywritingPrefix ? '<span class="mc-protocol-tip js-gPro-checkbox" data-index="' + i + '">' + item.TipsCopywritingPrefix + '</span>' : '')
                    + content
                    + '</div>'
                    + '</div>';

                modalContent += checkItemHtml;
            }

            modalContent += '</div></div>';
        }

        var modalHtmlStr = '<div class="globalpro-modal-mask"></div>'
            + '<div class="globalpro-modal">'
            + '<div class="globalpro-modal-head">协议授权</div>'
            + '<div class="globalpro-modal-body">'
            + '<div class="globalpro-modal-infor">'
            + '<div class="mc-protocol">'
            + '<div class="mc-protocol-desc">请使用前查阅并充分了解以下相关信息，并完成相应操作：</div>'
            + modalContent
            + '</div>'
            + '</div>'
            + '</div>'
            + '<div class="globalpro-modal-footer">'
            + '<button id="gProConfirm" class="globalpro-modal-footer--btn globalpro-modal-footer--btn disabled">授权登录</button>'
            + '<button id="gProCancel" class="globalpro-modal-footer--btn">取消并退出</button>'
            + '</div>'
            + '</div>';

        modal1StyleElem.innerHTML = modalStyleStr;
        modal1HtmlElem.innerHTML = modalHtmlStr;
        document.head.append(modal1StyleElem);
        document.body.append(modal1HtmlElem);
        user.modalHelp().afterOpen();

        // 执行首次渲染
        user.refreshAgreementStatus();
    },
    refreshAgreementStatus: function () {
        var checkAll = agreementList.every(function (item) { return item.IsDefultChecked; });
        var agreementIDListCheck = agreementList.filter(function (item) { return item.IsDefultChecked; }).map(function (item) { return item.ID });

        // 全选按钮状态
        $('#gProAllCheckbox .mc-protocol-checkbox').toggleClass('active', checkAll);

        // 单选按钮状态
        for (var i = 0; i < agreementList.length; i++) {
            $('#gProGroup').find('.mc-protocol-item .mc-protocol-checkbox').eq(i).toggleClass('active', agreementList[i].IsDefultChecked);
        }

        // 提交按钮状态
        $('#gProConfirm').toggleClass('disabled', user.isBtnDisabled());

        // 提交的ID列表
        agreementIDList = agreementIDListCheck;
    },
    isBtnDisabled: function () {
        var isDisabled = agreementList.length ? agreementList.filter(function (item) {
            return item.IsForcedConfirmation;
        }).some(function (item) { return !item.IsDefultChecked }) : true;
        return isDisabled;
    },
    removeAgreementModal: function () {
        // 移除dom
        var h = document.getElementById('globalproModal1Html');
        var c = document.getElementById('globalproModal1Css');
        h && h.parentNode.removeChild(h);
        c && c.parentNode.removeChild(c);
        user.modalHelp().beforeClose();
    },
    removeViewModal: function () {
        var h = document.getElementById('globalproModalHtml');
        var c = document.getElementById('globalproModalCss');
        h && h.parentNode.removeChild(h);
        c && c.parentNode.removeChild(c);
    },
    modalHelp: function () {
        var scrollTop;
        return {
            afterOpen: function () {
                scrollTop = $(window).scrollTop();
                $('body').addClass('globalpro-modal-open').css({ top: -scrollTop + 'px' });
            },
            beforeClose: function () {
                $('body').removeClass('globalpro-modal-open').css({ top: '' });
                $(window).scrollTop(scrollTop);
            }
        };
    },
    renderViewModal: function (d) {
        user.removeViewModal();

        var modalStyleElem = document.createElement("style");
        var modalHtmlElem = document.createElement("div");
        modalStyleElem.setAttribute('id', 'globalproModalCss');
        modalHtmlElem.setAttribute('id', 'globalproModalHtml');

        var modalStyleStr = '.globalpro-modal-mask{position:fixed;left:0;top:0;width:100%;height:100%;background:rgba(0,0,0,.6);z-index:1002}'
            + '.globalpro-modal{position:fixed;left:50%;top:50%;-webkit-transform:translate(-50%,-50%);transform:translate(-50%,-50%);width:93.6%;background:#fff;z-index:1003;border-radius:5px;overflow:hidden}'
            + '.globalpro-modal .globalpro-modal-head{padding:18px 18px 15px;text-align:center;font-size:16px;color:#000;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;border-bottom:1px solid #f4f4f4}'
            + '.globalpro-modal .globalpro-modal-body{padding:0 18px;}'
            + '.globalpro-modal .globalpro-modal-inner{padding:13px 0 20px;-webkit-overflow-scrolling:touch;overflow-y:auto;height:62vh}'
            + '.globalpro-modal .globalpro-modal-footer{display:flex;border-top:1px solid #f4f4f4}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn{flex:1;padding:15px 0;font-size:16px;text-align:center}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:not(:first-child){border-left:1px solid #f4f4f4}'
            + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:nth-of-type(2){color:#ff8500}';

        //追加富文本样式
        modalStyleStr += '.xheditorReset {overflow:hidden;font-size:14px;line-height:1.5;}'
            + '.xheditorReset * {max-width:100% !important;}'
            + '.xheditorReset pre {white-space:normal;}'
            + '.xheditorReset pre,'
            + '.xheditorReset p,'
            + '.xheditorReset ol,'
            + '.xheditorReset ul {margin:14px 0;}'
            + '.xheditorReset blockquote,'
            + '.xheditorReset ol,'
            + '.xheditorReset ul {margin-left:10px!important;}'
            + '.xheditorReset ol li {list-style-type: decimal;}'
            + '.xheditorReset ul li {list-style-type: disc;}'
            + '.xheditorReset em {font-style: italic;}'
            + '.xheditorReset u {font-style: italic;}'
            + '.xheditorReset a {color:rgb(0,0,238);}'
            + '.xheditorReset h1 {margin:18.76px 0;font-weight:bold;font-size:28px;}'
            + '.xheditorReset h2 {margin:17.43px 0;font-weight:bold;font-size:21px;}'
            + '.xheditorReset h3 {margin:16.38px 0;font-weight:bold;font-size:16.38px;}'
            + '.xheditorReset h4 {margin:18.62px 0;font-weight:bold;font-size:14px;}'
            + '.xheditorReset h5 {margin:20.04px 0;font-weight:bold;font-size:12px;}'
            + '.xheditorReset h6 {margin:27.96px 0;font-weight:bold;font-size:12px;}'
            + '.xheditorReset table {border-collapse:collapse;border-spacing:0;border:1px solid #ddd;border-width:1px 1px 0 0;}'
            + '.xheditorReset th,.xheditorReset td {padding:3px;border:1px solid #ddd;border-width:0 0 1px 1px;}';

        var modalHtmlStr = '<div class="globalpro-modal-mask"></div>'
            + '<div class="globalpro-modal">'
            + '<div class="globalpro-modal-head">'
            + d.AgreementName
            + '</div>'
            + '<div class="globalpro-modal-body">'
            + '<div class="globalpro-modal-inner">'
            + '<div class="xheditorReset">'
            + d.AgreementContent
            + '</div>'
            + '</div>'
            + '</div>'
            + '<div class="globalpro-modal-footer">'
            + '<div id="gProViewConfirm" class="globalpro-modal-footer--btn">关闭</div>'
            + '</div>'
            + '</div>';

        modalStyleElem.innerHTML = modalStyleStr;
        modalHtmlElem.innerHTML = modalHtmlStr;
        document.head.append(modalStyleElem);
        document.body.append(modalHtmlElem);
    },
    cancelProtocol: function () {
        agreementList = [];
        agreementIDList = [];
        isConfirmAgreement = false;
        user.removeAgreementModal();
    },
    confirmProtocol: function() {
        isConfirmAgreement = true;
        acceptAgreementData = {
            type: agreementData.userAgreementList[0].Type,
            userAgreementID: agreementData.userAgreementList[0].UserAgreementID,
            agreementIDList: agreementIDList,
            agreementShowType: agreementData.userAgreementList[0].AgreementShowType
        };
        user.removeAgreementModal();
    },
    initProtocolDomEvent: function () {
        $(document).tapDelegate('#gProCancel', function () {
            user.cancelProtocol();
        });
        $(document).tapDelegate('#gProConfirm', function () {
            if (user.isBtnDisabled()) return;
            user.confirmProtocol();
            // 确认协议立即进行下一步验证，简化用户操作
            user.checkCode();
        });
        $(document).tapDelegate('#gProViewConfirm', function () {
            user.removeViewModal();
        });
        $(document).tapDelegate('#gProAllCheckbox', function () {
            var isCheckAll = agreementList.every(function (item) { return item.IsDefultChecked });
            agreementList.forEach(function (item) {
                item.IsDefultChecked = !isCheckAll;
            });
            user.refreshAgreementStatus();
        });
        $(document).tapDelegate('#gProGroup .js-gPro-checkbox', function (e) {
            var dataset = e.currentTarget.dataset;
            var index = dataset.index;
            agreementList[index].IsDefultChecked = !agreementList[index].IsDefultChecked;
            user.refreshAgreementStatus();
        });
        $(document).tapDelegate('#gProGroup .js-gPro-link', function (e) {
            var dataset = e.currentTarget.dataset;
            var index = dataset.index;
            var config = agreementList[index].Config;

           // 调用接口获取用户协议
           user.getAgreementContent(config, function(res) {
               var agreementname = res.AgreementName;
               var agreementcontent = res.AgreementContent;
               // 预览自定义2.0协议
               user.renderViewModal({
                   AgreementName: agreementname,
                   AgreementContent: agreementcontent
               });
           });
        });
    },
    acceptCurrentAgreement: function(e) {
        var type = e.detail.Type;
        var userAgreementID = e.detail.userAgreementID;
        var agreementShowType = e.detail.agreementShowType;
        var agreementIDList = e.detail.agreementIDList;

        if(e.autoAccept){
            if((agreementShowType === 0 || agreementShowType === 1) && agreement.IsDefultChecked){
                var postData = {
                    MallID: util.getCookie('_mid'),
                    UserID: util.getCookie('_uid'),
                    Type: type,
                    UserAgreementID: userAgreementID,
                };
                invokeAPI($SiteDomain_API + 'Agreement/NewUserAgreementConfirm', postData, {
                    successCallback: function (res) {},
                    errorCallback: function (res) {}
                });
            }
        }
        
        if(agreementShowType === 2 && agreementIDList && agreementIDList.length) {
            var postData = {
                MallID: util.getCookie('_mid'),
                UserID: util.getCookie('_uid'),
                Type: type,
                UserAgreementID: userAgreementID,
                IsConfirmationCustomAgreement: true,
                CustomAgreementIDList: agreementIDList
            };
            invokeAPI($SiteDomain_API + 'Agreement/NewUserAgreementConfirm', postData, {
                successCallback: function (res) {},
                errorCallback: function (res) {}
            });
        }
    },
    //自定义2.0单选
    setSingleAgreementData: function() {
        if (agreement.AgreementShowType === 2) {
            if (agreement.IsDefultChecked) {
                acceptAgreementData = {
                    type: agreement.Type,
                    userAgreementID: agreement.UserAgreementID,
                    agreementShowType: agreement.AgreementShowType,
                    agreementIDList: [agreement.ID],
                };
            } else {
                acceptAgreementData = {};
            }
        } else {
            if (agreement.IsDefultChecked) {
                acceptAgreementData = {
                    type: agreement.Type,
                    userAgreementID: agreement.UserAgreementID,
                    agreementShowType: agreement.AgreementShowType,
                };
            } else {
                acceptAgreementData = {};
            }
        }
    },
    getAgreementContent: function(params, cb) {
        var postData = { 
            MallID: util.getCookie('_mid'),
            ID: params.ID,
            Type: params.Type,
            AgreementShowType: params.AgreementShowType,
        };
        invokeAPI($SiteDomain_API + 'Agreement/GetUserAgreementContent', postData, {
            successCallback: function (res) {
                if(res != null && res.m === 1 && res.d != null){
                    cb && cb({
                        AgreementName: params.Title,
                        AgreementContent: res.d.AgreementContent,
                        PrivacyAgreementName: params.Title,
                        PrivacyAgreementContent: res.d.PrivacyAgreementContent,
                    })
                }
            },
        });
    }
}

//跳转至用户协议页面
$(document).tapDelegate('#gotoAgreement', function (e) {
    e.stopPropagation();
    var dataset = e.currentTarget.dataset;
    var type = dataset.type;
    var config = {};

    if (type === 'agre') {
        config = agreement.Config;
    } else if (type === 'private') {
        config = agreement.Config1;
    }
    
    // 调用接口获取用户协议
    user.getAgreementContent(config, function(res) {
        if (type === 'agre') {
            agreementContentHtml = res.AgreementContent;
        } else if (type === 'private') {
            agreementContentHtml = res.PrivacyAgreementContent;
        }
        mobile = $('#input_mobile').val().trim();
        code = $('#input_code').val().trim();
        window.history.replaceState(null, '', '#p=checkmobile&mobi=' + mobile + '&vc=' + code);
        spa._showContent('#p=agreement&mobi=' + mobile + '&vc=' + code);
    });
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