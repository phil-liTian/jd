/// <reference path="../app.js" />
;
var mobile = '';
var currentStep = 1;
var openid = util.getCookie($OpenIDCookieName);
var cardNo = "";//卡号
var sex = '1';//1:男，2：女
var cardSelectedIndex = 0;//选卡的默认id（0）
var loaded = new Array(0, 0, 0, 0, 0);//是否已经加载过数据

app.onReady(function () {
    user.getMallCardSetting();
})

//发送短信验证码
$('#get_code').click(function () {
    mobile = $('#input_mobile').val();
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        lib.showError("请输入正确的手机号");
        $("#input_mobile").parent().addClass("errorbor");
        return false;
    }
    user.getCode();
})

//验证手机号
$('#btn_step1').click(function () {
    mobile = $('#input_mobile').val();
    if (util.isNullOrEmpty(mobile) || !util.isMobile(mobile)) {
        ui_ctrl.showTip("请输入正确的手机号");
        $("#input_mobile").parent().addClass("errorbor");
        return false;
    }
    $("#input_mobile").parent().removeClass("errorbor");
    code = $('#input_code').val();
    if (util.isNullOrEmpty(code)) {
        ui_ctrl.showTip("请输入正确的手机验证码");
        $("#input_code").parent().addClass("errorbor");
        return false;
    }
    $("#input_code").parent().removeClass("errorbor");
    user.checkCodeAndMobile();
    //userLib.step(2);
    //user.continueRegister(false);
})

//填写会员信息
$("#btn_step2").click(function () {
    user.checkMallCard();
})

//选卡
$('#btn_step3').click(function () {
    //如果需要设置密码
    if (hap == 1) {
        userLib.step(4);//显示密码
    }
})

//提交注册或绑卡
$("#btn_submit").click(function () {
    user.submitRegister();
})

//选择卡
$(document).delegate(".carditems .item", "click", function () {
    if (!$(this).hasClass("cur")) {
        cardSelectedIndex = $(".carditems .item").index(this);
        $(".item").removeClass("cur").siblings();
        $(this).removeClass("cur").addClass("cur").siblings();
    }
})

//返回上一步
$('#back_pre').click(function () {
    userLib.backPre();
})

var user = {
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "user/getmallcardsetting";
        data = { MallID: $mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                console.log(data)
                mallCardSetting = data.d;
                hap = data.d.HaveAppPassword; // 是否有猫酷密码
                mt = data.d.GetMemberInfoField; // 根据手机号 查询会员信息
                ump = data.d.UseMallPassword; //是否显示同步密码提示
                roc = data.d.RegistAndOpenCard; //是否注册即开卡
                if (ump == "1") {
                    $(".paswordmemo").show();
                }
                //必填和选填信息
                fieldList = data.d.RequiredFieldsList;
                skipStep2 = fieldList != null && fieldList.length > 0 ? false : true;//如果只有手机号时跳过第2步

                if (skipStep2) {//如果只有手机号时跳过第2步
                    if (hap) {
                        $('#btn_step3').val('注册');
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(2)").show();
                        $("#registerpg>a:eq(1)").hide();

                        $("#registerpg>a:eq(2)").find('em').text(2);
                    }
                    else {
                        $('#btn_step1').val('注册');
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(1)").hide();
                        $("#registerpg>a:eq(2)").hide();
                    }
                } else {
                    if (hap) {
                        $("#registerpg>a").show();
                    }
                    else {
                        $("#registerpg>a:eq(0)").show();
                        $("#registerpg>a:eq(1)").show();
                        $("#registerpg>a:eq(2)").hide();
                        $('#btn_step2').text('注册');
                    }
                }

                $(data.multiple).insertAfter(".mask");
                $(data.single).insertAfter(".mask");

                $("#useregdesc").text(data.d.UseRegDesc);

                $("#step1 .cardmes").text(data.d.MobileTips);
                $('#steps').show()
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
    getCode: function () {//获取手机验证码
        var url = $SiteDomain_API + "user/getcode";
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 1 };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                global.countdown("get_code");
                lib.showError("验证码发送成功")
            }
            //showLoadingFun: function () {
            //    lib.showLoadingEvent();
            //},
            //hideLoadingFun: function () {
            //    lib.hideLoadingEvent();
            //}
        });
    },
    //验证短信验证码及手机号
    checkCodeAndMobile: function () {
        var code = $('#input_code').val();
        var url = $SiteDomain_API + "user/CheckCodeAndMobile";
        var postData = { Mobile: mobile, MallID: _mid, VCode: code, SMSType: 1, OauthID: openid };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                //已经是会员，跳转，否则继续注册流程
                if (res.d && res.d.UserLoginCModel) {
                    //将用户登录信息保存在token中
                    SetAuthCookie(res.d.UserLoginCModel.UID, res.d.UserLoginCModel.Token, res.d.UserLoginCModel.ProjectType);
                    lib.mcAlert("<div class='taC'>手机号已存在，将为您自动登录！</div>", null, function redirect() {
                        app.redirectUrl(redirectUrl);
                    }, "确定");
                }
                else {//继续注册
                    if (skipStep2 && !res.d.IsNeedChooseCard) {//如果只有手机号 并且不需要选卡
                        if (!hap) {//如果没有密码，则直接注册
                            $("#btn_step1").val("完成");
                            user.registerOpenCard("");
                        }
                        else {
                            userLib.step(4);
                        }
                    }
                    else {
                        userLib.step(2);
                        user.continueRegister(res.d.IsNeedChooseCard);
                    }
                }
            },
            //showLoadingFun: function () {
            //    lib.showLoadingEvent();
            //}, 
            //hideLoadingFun: function () {
            //    lib.hideLoadingEvent();
            //}
        });
    },
    //判断开卡，还是选卡
    continueRegister: function (flag) {
        if (flag) {//需要选卡
            mobile = $('#input_mobile').val();
            url = $SiteDomain_API + "user/GetUserCardThirdListAsync";
            invokeAPI(url, { MallID: _mid, Mobile: mobile }, {
                successCallback: function (res) {
                    //存在,显示卡相关信息
                    if (res.d) {
                        bindCardField = JSON.parse(res.d.OVList);
                        cardNo = bindCardField[0].CardNo;
                        //微信上，点击绑卡就完成,不设置密码
                        if ($IsFromMp) {
                            $("#bindCard").val("完成");
                        }
                        user.displayMallCard(res.d.CardHtml);
                    }
                    else {
                        checkBeforeSubmit();
                    }
                },
                //showLoadingFun: function () {
                //    lib.showLoadingEvent();
                //},
                //hideLoadingFun: function () {
                //    lib.hideLoadingEvent();
                //}
            });
        } else {//开通会员卡
            //显示字段让用户填写
            user.generateAndDisplayField(mallCardSetting);
        }
    },
    //显示卡相关信息，让用户选择卡
    displayMallCard: function (res) {
        if (loaded[3] == 0) {
            $("#step3").prepend(res);
            loaded[3] = 1;
        }
        userLib.step(3);
    },
    generateAndDisplayField: function (data) {
        if (loaded[2] == 0) {
            $("#CardSettingFiled").prepend(data.Html);
            loaded[2] = 1;
        }
        //初始化日期
        lib.calendarInit();

        $(data.multiple).insertAfter(".mask");
        $(data.single).insertAfter(".mask");

        //隐藏手机号
        $("#Mobile").parent().hide();
        //$('.slicon-Mobile').hide();
        //$("#Mobile").val(mobile).attr("disabled", "disabled").hide();

        //判断异步开卡流程当前所处的状态
        var mToken = util.getCookie($TokenName);
        if (util.isNullOrEmpty(mToken)) {
            userLib.step(2);
            return false;
        }
        var postData = { MallID: $mid, OauthID: openid, Token: mToken };
        invokeAPI($SiteDomain_API + "user/GetMemberState", postData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    if (res.d == 0)//不存在；开卡未完成，继续开卡
                    {
                        userLib.step(2);
                    }
                    else if (res.d == 1 || res.d == 3)//处理中 或 失败；进入 “数据处理中” 页面
                    {
                        location.href = domain_mallid + "/Processing";
                    }
                    else if (res.d == 2)//成功；跳转至操作页面
                    {
                        app.redirectUrl(redirectUrl);
                    }
                }
            },
            //showLoadingFun: function () {
            //    lib.showLoadingEvent();
            //},
            //hideLoadingFun: function () {
            //    lib.hideLoadingEvent();
            //}
        })
    },
    //注册即开卡
    checkMallCard: function () {
        var settings = global.getReturnString(fieldList);
        url = $SiteDomain_API + "user/CheckMallCard";

        var postData = { MallID: _mid, Mobile: $('#input_mobile').val(), mcSetting: settings };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                //如果需要设置密码
                if (hap == 1) {
                    userLib.step(4);//显示密码
                }
                else {
                    user.registerOpenCard(settings);
                }
            }
        })
    },
    //注册 即 （选卡）开卡
    registerOpenCard: function (settings) {
        //选卡
        if (cardNo != "") {
            mcSetting = JSON.stringify(bindCardField[cardSelectedIndex]);
        }

        var postData = { MallID: _mid, Mobile: $('#input_mobile').val(), mcSetting: settings, OauthID: openid, RefID: cardNo };
        invokeAPI($SiteDomain_API + "user/RegisterAndOpenCard", postData, {
            successCallback: function (res) {
                user.registerSuccess(res, "注册成功");
            },
            //showLoadingFun: function () {
            //    lib.showLoadingEvent();
            //},
            //hideLoadingFun: function () {
            //    lib.hideLoadingEvent();
            //}
        })
    },
    //注册成功后
    registerSuccess: function (res, message) {
        var uid = res.d.UID;
        var t = res.d.Token + ',' + res.d.ProjectType;
        //将用户登录信息保存在token中
        SetAuthCookie(uid, res.d.Token, res.d.ProjectType);
        util.setCookie($MIDCookieName, $mid, $CookieExpiresDays, "/", $CookieCommonDomain);
        if (res.d.Bonus > 0) {
            $('#regBonus').show();
            $('#registerBonus').html(res.d.Bonus);
        }
        else {
            $('#regBonus').hide();
        }
        $('#register').hide();
        $('#registerSuccess').show();

        //lib.mcAlert(message, "提示", function () {
        //    var uid = res.d.UID;
        //    var t = res.d.Token + ',' + res.d.ProjectType;
        //    //将用户登录信息保存在token中
        //    SetAuthCookie(uid, res.d.Token, res.d.ProjectType);

        //}, "确定");
    },
    //提交注册
    submitRegister: function () {
        url = $SiteDomain_API + "user/RegisterAndOpenCard";
        var settings = global.getReturnString(fieldList);//必填 和 选填
        var pwd = $("#password").val();
        if (pwd.length < 6) {
            ui_ctrl.showTip("请输入6-20位的密码");
            return false;
        }

        //选卡
        if (cardNo != "") {
            settings = JSON.stringify(bindCardField[cardSelectedIndex]);
        }

        var postData = { MallID: _mid, Mobile: $('#input_mobile').val(), IsHavePwd: true, Pwd: pwd, mcSetting: settings, OauthID: openid, RefID: cardNo };
        //var postData = { MallID: _mid, Mobile: $('#input_mobile').val(), IsHavePwd: true, Pwd: pwd, mcSetting: settings, OauthID: openid };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                user.registerSuccess(res, "注册成功");
            }
        })
    }
    //checkCode: function () {//
    //    var url = "user/CheckCode";
    //    var code = $('#input_code').val();
    //    mobile = $('#input_mobile').val();
    //    var postData = { MallID: $mid, Mobile: mobile, VCode: code, SMSType: 1 };
    //    invokeAPI(url, postData, {
    //        successCallback: function (res) {
    //            console.log(res);
    //            userLib.step(2);
    //        }
    //    })
    //}
}

var userLib = {
    //返回上一步
    backPre: function () {
        switch (currentStep) {
            case 1: history.go(-1); break;
            case 2:
                userLib.step(1);
                //loaded = new Array(0, 0, 0, 0, 0);
                break;
            case 3:
                //loaded[3] = 0;
                if (mt == "1") {
                    userLib.step(1);
                }
                else {
                    userLib.step(2);
                } break;
            case 4:
                if (skipStep2) {
                    userLib.step(1);
                }
                else {
                    userLib.step(2);
                }
                break;
            default: userLib.step(1);
        }
    },
    //显示哪一步
    step: function (nextStep) {
        currentStep = nextStep;

        var stepIndex = nextStep - 1; //第几步显示
        var navIndex = 1;
        switch (nextStep) {
            case 1: navIndex = 0; break;
            case 2: navIndex = 1; break;
            case 3: navIndex = 1; break;
            case 4: navIndex = 2; break;
        }

        $("#registerpg>a:eq(" + navIndex + ")").addClass("cur").siblings().removeClass("cur");

        $("#steps>div:eq(" + stepIndex + ")").show().siblings().hide();
    },
}

/*密码可见*/
$('#pwdIcon').click(function () {
    if ($(this).hasClass('slicon-invisible')) {
        $(this).removeClass('slicon-invisible').addClass('slicon-visible');
        $('#password').attr('type', 'text');
    }
    else {
        $(this).removeClass('slicon-visible').addClass('slicon-invisible');
        $('#password').attr('type', 'password');
    }
})


//显示用户协议
$('[data-trans]').click(function (e) {
    e.stopPropagation();
    var box_cls = $(this).data('trans'),
        $box = $('.' + box_cls);
    $box.show();
    setTimeout(function () {
        $box.addClass('modal-in');
    }, 1)
})
//点击用户协议返回
$('.close-trans').click(function () {
    var $box = $(this).closest('.pg_trans_x')
    $box.removeClass('modal-in').addClass('modal-out').css({ "-webkit-transform": "" });
    $box.one('webkitTransitionEnd', function () {
        $(this).removeClass('modal-out').hide();
    })
})

//注册成功后返回来源页，如果没有来源页，跳转至首页
$('#successBackUrl').click(function () {
    var backUrl = redirectUrl;
    if (util.isNullOrEmpty(backUrl)) {
        backUrl = $HomeUrl;
    }
    location.href = backUrl;
})