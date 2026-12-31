var _id = '', _sessionID = '', _signInfo = '',_selectSessionList=[];
_id = util.getQueryString('id');
_sessionID = util.getQueryString('sessionid');
var promotionStartTime;
var confirm = {

    init: function () {
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            SessionID: _sessionID
        };
        _signInfo = localStorage.getItem("SignInfo");
        _selectSessionList = localStorage.getItem("SelectSession");
        postData.ChoiseSessionList =_selectSessionList;
        invokeAPI($SiteDomain_Promotion_API + "Activity/ActivityInfoConfirm", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    $('#proCateTitle').html('确认信息');//标题
                    document.title = '确认信息';
                    promotionStartTime = res.d.StartTime;
                    $("#pic").attr("src", util.formatImgUrl(res.d.Photo, 70, 70, 1, 100, "jpg")); //头图
                    $('#name').html(res.d.PromotionName);//名称
                    //var sessionStartTime = util.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm');
                    //var sessionEndTime = util.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm');
                    //$('#sessionTime').html(sessionStartTime + " 至 " + sessionEndTime);//时间
                   
                    // 场次时间与入参时间
                    var sessionTimeHtml = "";
                    var enterTimeHtml = "";
                    res.d.SessionComfirmList.forEach(function (item, index) {
                        sessionTimeHtml += '<div class="sbar">'+ util.dateFormat(item.SessionStartTime, "yyyy年MM月dd日") +' '+
                            util.dateFormat(item.SessionStartTime, "HH:mm") + "-" +
                            util.dateFormat(item.SessionEndTime, "HH: mm") + '</div>';

                        enterTimeHtml += '<div class="sbar">' + util.dateFormat(item.EnterStartTime, "yyyy年MM月dd日") + ' ' +
                            util.dateFormat(item.EnterStartTime, "HH:mm") + "-" +
                            util.dateFormat(item.EnterEndTime, "HH: mm") + '</div>';
                    });
                    $('#sessionTime').html(sessionTimeHtml);
                    $("#ulEnterTime").html(enterTimeHtml);
                    var type = res.d.PayType;
                    var tips = '';
                    if (type == 0) {
                        $("#signCost").html('免费参与');
                        $(".countnum").html('免费参与');
                    } else if (type == 1) {
                        //积分支付

                        //$("#bonus").html(res.d.DeductionBonus);
                        //$("#scoreUnit").show();
                        //$("#scoreUnit").html(" 积分");
                        $("#signCost").html('<span class="font12"><em class="fc_default font16">' + res.d.DeductionBonus +'</em> 积分</span><br>');

                        //$("#bonus1").html(res.d.DeductionBonus);
                        //$("#scoreUnit1").show();
                        //$("#scoreUnit1").html(" 积分");
                        $(".countnum").html('<em>' + res.d.DeductionBonus +'</em> 积分');
                        tips = '（若未报名成功，则会返还积分）';
                    } else if (type == 2) {
                        //金额支付

                        //$("#bonus").hide();
                        //$("#price").show();
                        //$("#priceUnit").show();
                        //$("#price").html(res.d.PayAmount);

                        $("#signCost").html('<span class="font12"><em class="fc_default font16">' + res.d.PayAmount.toFixed(2) + '</em> 元</span><br>');

                        //$("#bonus1").hide();
                        //$("#price1").show();
                        //$("#priceUnit1").show();
                        //$("#price1").html(res.d.PayAmount.toFixed(2));
                        $(".countnum").html('<em>' + res.d.PayAmount.toFixed(2) + '</em> 元');
                        tips = '（若未报名成功，则会返还金额）';
                    } else if (type == 3) {
                        //混合支付
                        //$("#scoreUnit").show();
                        //$("#price").show();
                        //$("#priceUnit").show();
                        //$("#bonus").html(res.d.DeductionBonus);
                        //$("#price").html(res.d.PayAmount);

                        $("#signCost").html('<span class="font12"><em class="fc_default font16">' + res.d.DeductionBonus + '</em> 积分+<em class="fc_default font16">' + res.d.PayAmount.toFixed(2) + '</em> 元</span><br>');

                        //$("#scoreUnit1").show();
                        //$("#price1").show();
                        //$("#priceUnit1").show();
                        //$("#bonus1").html(res.d.DeductionBonus);
                        //$("#price1").html(res.d.PayAmount.toFixed(2));

                        tips = '（若未报名成功，则会返还支付金额和积分）';
                        $(".countnum").html('<em>' + res.d.DeductionBonus + '</em> 积分+<em>' + res.d.PayAmount.toFixed(2) + '</em> 元');
                    }
                    //$('#tips').html(tips);//提示
                }

                $(".inforlist .mshow").each(function () {
                    console.log(101);
                    if ($(this).find('.sbar').length > 1) {
                        $(this).addClass("arwup");
                    }

                    $(this).click(function () {
                        if ($(this).hasClass('arwup')) {
                            $(this).removeClass('arwup').addClass('arwdown')
                        } else {
                            $(this).removeClass('arwdown').addClass('arwup')
                        }
                    })
                })

            },
            errorCallback: function (res) {
                //lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                //    app.gotoPage($SiteDomain_Hone + $mid);
                //});
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                });
            }
        });
    },
    ButtonBind: function () {
        $(document).tapDelegate("#btnStart", function () {

            if (typeof _signInfo == 'undefined' || _signInfo == null || _signInfo == '') {
                confirm.SignPost();
            } else {
                confirm.SignPostWithInfo();
            }
        });
    },

    SignPostWithInfo: function () {
        $("#btnStart").addClass("disabled").html("提交中...");
        $("#btnStart").attr("disabled", "true");
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            PromotionName: $('#name').html(),
            PromotionStartTime: promotionStartTime,
            SignUpInfo: _signInfo,
            SessionID: _sessionID,
            ChoiseSessionList: _selectSessionList
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/ActivitySignUpWithSignInfo", postData, {
            successCallback: function (res) {
                if (res && res.d && res.d.SignResult) {
                    //var isFree = false;
                    //判断是否是无积分无金额报名
                    //if (!res.d.IsNeedDeduBonus && !res.d.IsNeedFee) {
                    //    isFree = true;
                    //}               
                    if (res.d.IsNeedFee) {
                        var parUrl = res.d.PayUrl;
                        app.gotoPage(parUrl);
                        return;
                    }
                    var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
                    localStorage.removeItem("SignInfo");
                    app.gotoPage(signUpResult);

                } else {
                    confirm.ShowFail(res, "提交失败");
                }
            },
            errorCallback: function (res) {
                if (res.m == 329) {
                    ui_ctrl.mcDialog("您还没有绑定手机号，无法报名此活动。是否去绑定手机号？", "确定", function () {
                        app.gotoPage($Bindmobile);
                    });
                }
                else if (res.m == 403) {
                    ui_ctrl.mcDialog('您还不是会员，无法报名此活动。是否先去开通会员卡？', '确定', function () { app.gotoPage($ObcUrl) }, '取消');
                }
                else {
                    confirm.ShowFail(res);
                }
            }
        });
    },

    SignPost: function () {
        $("#btnStart").addClass("disabled").html("提交中...");
        $("#btnStart").attr("disabled", "true");
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            PromotionName: $('#name').html(),
            PromotionStartTime: promotionStartTime,
            SessionID: _sessionID,
            ChoiseSessionList: _selectSessionList
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/SignUp", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res && res.d && res.d.SignResult) {
                    //var isFree = false;
                    //判断是否是无积分无金额报名
                    //if (!res.d.IsNeedDeduBonus && !res.d.IsNeedFee) {
                    //    isFree = true;
                    //}
                    if (res.d.IsNeedFee) {
                        var parUrl = res.d.PayUrl;
                        app.gotoPage(parUrl);
                        return;
                    }
                    var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
                    app.gotoPage(signUpResult);
                } else {
                    confirm.ShowFail(res, "提交失败");
                }
            },
            errorCallback: function (res) {
                if (res.m == 329) {
                    ui_ctrl.mcDialog("您还没有绑定手机号，无法报名此活动。是否去绑定手机号？", "确定", function () {
                        app.gotoPage($Bindmobile);
                    });
                }
                else if (res.m == 403) {
                    ui_ctrl.mcDialog('您还不是会员，无法报名此活动。是否先去开通会员卡？', '确定', function () { gsPage.gotoObc(); }, '取消');
                }
                else {
                    confirm.ShowFail(res);
                }
            }
        });

    },
    ShowFail: function (res, message) {
        //console.log(message);
        if (message) {
            ui_ctrl.showError(message);
        }
        else {
            if (res.m == 505) {
                ui_ctrl.showError(res.e);
            } else if (res.m == 540) {
                ui_ctrl.showError(res.e);
            }else if (res.m == 508) {
                ui_ctrl.showError("太火爆了，名额刚刚被抢光了");
            } else if (res.m == 520) {
                ui_ctrl.showError("来晚了一步，该场次报名时间已结束");
            } else if (res.m == 523) {
                ui_ctrl.showError("积分不足，报名失败");
                var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=false&sessionid=' + _sessionID;
                app.gotoPage(signUpResult);
            } else {
                ui_ctrl.showError(res.e);
            }
        }
        $("#btnStart").addClass("disabled").html("提交失败");
        $("#btnStart").attr("disabled", "true");
    },
}