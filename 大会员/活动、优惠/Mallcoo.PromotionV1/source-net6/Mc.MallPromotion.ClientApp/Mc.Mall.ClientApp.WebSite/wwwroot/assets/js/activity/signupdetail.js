var _id = '', _sessionID = '', _oid = '', _vcodeUrl = '', _vcode = '', _couponID = '', _parUrl = '', _orderExpireTime, _countDown, _currentTime;
_id = util.getQueryString('id');
_sessionID = util.getQueryString('sessionid');
_oid = util.getQueryString('oid');
$PayDetail = $SiteDomain_Pay + '/Pay/PayOrder?id=';
var _timer = 0;
var _orderStatue = 0;// 1、未支付； 2：待审核；

var detail = {

    get: function () {
        $("#countdown").hide();
        $("#pay").hide();
        $("#paydiv").hide();
        $("#paycanceldiv").hide();
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            SessionID: _sessionID,
            OrderID: _oid,
            Version:1
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetActivitySignDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    $('#proCateTitle').html('活动详情');//标题
                    document.title = '活动详情';
                    //if (res.d.CouponID == 0 && res.d.OrderStatus != 2 && res.d.OrderStatus != 6 && res.d.SignStatus != 2 && res.d.SignStatus!=3) {
                    if (localStorage.getItem("SelectSession") != null && localStorage.getItem("SelectSession") != undefined) {
                        if ($SiteDomain.endsWith("/")) {
                            app.gotoPage($SiteDomain + $mid + "/Activity/SignUpRecord");
                        } else {
                            app.gotoPage($SiteDomain + "/" + $mid + "/Activity/SignUpRecord");
                        }
                        return;
                    }
                    $('#name').html(res.d.Name);//名称
                    console.log(util.formatImgUrl(res.d.Photo, 70, 70, 1, 100, "jpg"));
                    $("#pic").attr("src", util.formatImgUrl(res.d.Photo, 70, 70, 1, 100, "jpg")); //头图
                    var VCode = res.d.VCode;
                    var activityStartTime = util.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm:ss');
                    var activityEndTime = util.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm:ss');
                    var consumeDate = util.dateFormat(res.d.ConsumeEndTime, 'yyyy年MM月dd日');
                    var consumeStartTime = util.dateFormat(res.d.ConsumeStartTime, 'HH:mm');
                    var consumeEndTime = util.dateFormat(res.d.ConsumeEndTime, 'HH:mm');
                    $PayDetail += res.d.OrderNo;


                    if (res.d.SessionType == 3) {
                        $("#activityTime").html('<div class="sbar">' + util.dateFormat(res.d.SessionStartTime, "MM月dd日 HH:mm") + '-'+ util.dateFormat(res.d.SessionEndTime, "MM月dd日 HH:mm") + '</div>');                        
                        $("#enterSessionTime").html('<div class="sbar">' + util.dateFormat(res.d.ConsumeStartTime, "MM月dd日 HH:mm") + '-' + util.dateFormat(res.d.ConsumeEndTime, "MM月dd日 HH:mm") + '</div>');
                    } else {
                        //$("#activityTime").html(activityStartTime + " 至 " + activityEndTime);
                        $("#activityTime").html('<div class="sbar">' + util.dateFormat(res.d.SessionStartTime, "yyyy年MM月dd日") + ' ' + util.dateFormat(res.d.SessionStartTime, "HH:mm") + '-' + util.dateFormat(res.d.SessionEndTime, "HH:mm") + '</div>');
                        //$("#enterDate").html(consumeDate);
                        //$("#enterTime").html(consumeStartTime + "-" + consumeEndTime);
                        $("#enterSessionTime").html('<div class="sbar">' + consumeDate + ' ' + consumeStartTime + '-' + consumeEndTime + '</div>');
                    }
                    var sessionTimeHtml = "";
                    var enterTimeHtml = "";
                    if (res.d.SessionComfirmList != null && res.d.SessionComfirmList != undefined && res.d.SessionComfirmList.length > 0) {
                        res.d.SessionComfirmList.forEach(function (item, index) {
                            sessionTimeHtml += '<div class="sbar">' + util.dateFormat(item.SessionStartTime, "yyyy年MM月dd日") + ' ' +
                                util.dateFormat(item.SessionStartTime, "HH:mm") + "-" +
                                util.dateFormat(item.SessionEndTime, "HH: mm") + '</div>';

                            enterTimeHtml += '<div class="sbar">' + util.dateFormat(item.EnterStartTime, "yyyy年MM月dd日") + ' ' +
                                util.dateFormat(item.EnterStartTime, "HH:mm") + "-" +
                                util.dateFormat(item.EnterEndTime, "HH: mm") + '</div>';
                        });
                        $("#activityTime").html(sessionTimeHtml);
                        $("#enterSessionTime").html(enterTimeHtml);
                    }
                    
                    _vcodeUrl = res.d.CodeUrl;
                    _vcode = res.d.VCode;
                    _couponID = res.d.CouponID;
                    _orderExpireTime = res.d.OrderExpireTime;
                    _parUrl = res.d.PayUrl;
                    _currentTime = res.d.CurrentTime;
                    if (typeof VCode == 'undefined' || VCode == null || VCode == '') {
                        $("#vcodeView").hide();
                    } else {
                        $("#vcodeView").show();
                        $("#vcodenumber").html(_vcode);       
                        $("#vcodeShow").show();
                        if (res.d.IsExpire) {
                            $("#vcodestate").html("已过期");
                            $("#vcodestate").attr("class", "f_color999 marr10");
                            $("#vcodeShow").hide();
                        }
                        if (res.d.IsUseCoupon) {
                            $("#vcodestate").html("已使用");
                            $("#vcodestate").attr("class", "cor-green marr10");
                            $("#vcodeShow").hide();
                        }
                    }
                    var signUpTime = util.dateFormat(res.d.SignDateTime, 'yyyy-MM-dd HH:mm:ss');
                    $("#refundReasonDiv").hide();
                    $("#refunddiv").hide();
                    $("#tipsDiv").hide();
                    $('#signuptime').html(signUpTime);//时间
                    if (res.d.PayType == 0) {
                        $("#bonus").html('免费参与');
                        $("#orderDetail").hide();
                        $("#checkDetail").hide();
                        $("#pay").hide();
                        $("#paydiv").hide();
                    } else if (res.d.PayType == 1) {
                        //积分支付
                        $("#bonus").html(res.d.Bonus);
                        $("#orderBonus").html(res.d.Bonus);
                        $("#scoreUnit").show();
                        $("#orderPriceView").hide();
                        $("#checkDetail").hide();
                        $("#scoreUnit").html(" 积分");                       
                    } else if (res.d.PayType == 2) {
                        //金额支付
                        $("#bonus").hide();
                        $("#orderBonusView").hide();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#price").html(res.d.Amount);
                        $("#orderPrice").html("￥"+res.d.Amount);                      
                    } else if (res.d.PayType == 3) {
                        //混合支付
                        $("#scoreUnit").show();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#bonus").html(res.d.Bonus);
                        $("#price").html(res.d.Amount);   
                        $("#orderBonus").html(res.d.Bonus);
                        $("#orderPrice").html("￥" +res.d.Amount);                                 
                    }
                    var signState = res.d.SignStatus;
                    if (signState == 1) {
                        //报名成功
                        $("#signUpState").html("已报名");
                    } else if (signState == 2) {
                        //报名失败
                        $("#signUpState").html("已取消");
                        //$("#activityDateView").hide();
                        //$("#enterTimeView").hide();                    
                    } else if (signState == 3) {
                        //待审核
                        _orderStatue = 2;
                        $("#signUpState").html("报名审核中");
                        $("#signUpState").attr("class", "f_blue");
                        $("#paycanceldiv").show();
                    } else if (signState == 4) {                        
                        $("#signUpState").html("报名审核驳回");
                    } else if (signState == 5) {
                        $("#signUpState").html("退款审核中");
                    } else if (signState == 6) {
                        $("#signUpState").html("退款审核驳回");
                    } 
                    var orderStatus = res.d.OrderStatus;
                    detail.initOrderStatus(orderStatus, res.d.RefundReason);
                    if (res.d.IsShowRefundBtn && orderStatus !=11) {
                        $("#refunddiv").show();
                        if (res.d.IsShowRefundTips) {
                            if (res.d.CountDownHour > 0) {
                                $("#tipsDiv").html("友情提醒：场次开始前" + res.d.CountDownHour+"小时内不再支持退款");
                            } else {
                                $("#tipsDiv").html("友情提醒：场次开始后不再支持退款");
                            }
                            $("#tipsDiv").show();
                        }
                    }
                    $("#orderNumber").html(res.d.OrderNo);
                    var orderTime = util.dateFormat(res.d.OrderDateTime, 'yyyy-MM-dd HH:mm:ss');
                    $("#orderTime").html(orderTime);
                    $("#orderType").html(res.d.OrderTypeName);
                    
                    $("#vcodeUrl").attr("src", $SiteDomain_ClientApp_WebSite + _vcodeUrl);
                    $("#vcode").html(res.d.VCode);
                    if (res.IsNotPayToCancel) {
                        $("#countdown").hide();
                        $("#checkDetail").hide();
                        $("#paycanceldiv").hide();
                        $("#paydiv").hide();
                        $("#orderState").html("订单关闭");
                    }

                    //报名时间展开收起
                    $(".inforlist .mshow").each(function () {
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
                }
            },
            errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    
                });
            }
        });
    },

    initOrderStatus: function (orderStatus,reason) {
        console.log("orderStatus == " + orderStatus);
        if (orderStatus == 1) {
            $("#orderState").html("待审核");
        } else if (orderStatus == 2) {
            _orderStatue = 1;
            $("#orderState").html("待支付"); 
            $("#countdown").show();
            //$("#pay").show();
            $("#paydiv").show();
            $("#checkDetail").hide();
            $("#signUpState").hide();
            $("#signUpStateView").hide();
            _countDown = setInterval("detail.countDown()", 1000);
        } else if (orderStatus == 3) {
            $("#orderState").html("已支付");  
        } else if (orderStatus == 4) {
            $("#orderState").html("已退款");  
        } else if (orderStatus == 5) {
            $("#orderState").html("退款失败");  
        } else if (orderStatus == 6) {
            $("#orderState").html("订单关闭");  
            //$("#activityDateView").hide();
            //$("#enterTimeView").hide();  
            $("#signUpStateView").hide();
        } else if (orderStatus == 7) {
            $("#orderState").html("已退还");
        } else if (orderStatus == 8) {
            $("#orderState").html("退还中...");
        } else if (orderStatus == 9) {
            $("#orderState").html("已退还");
        } else if (orderStatus == 10) {
            $("#refundReason").html(reason);
            $("#refundAuditdiv").show();
            $("#refundReasonDiv").show();
            $("#orderState").html("已支付");
        } else if (orderStatus == 11) {           
            $("#refundAuditdingdiv").show();
            $("#orderState").html("已支付");
        }
    },

    countDown: function () {
        var nowTimw = new Date(_currentTime);//当前时间
        var expireTime = new Date(_orderExpireTime);//过期时间
        var timeDifference = expireTime.getTime() - nowTimw.getTime() - _timer;  //时间差的毫秒数
        var leave1 = timeDifference % (24 * 3600 * 1000);
        //计算相差分钟数
        var leave2 = leave1 % (3600 * 1000);        //计算小时数后剩余的毫秒数
        var minutes = Math.floor(leave2 / (60 * 1000));
        //计算相差秒数
        var leave3 = leave2 % (60 * 1000);      //计算分钟数后剩余的毫秒数
        var seconds = Math.round(leave3 / 1000);
        if (minutes <= 0) {
            minutes = 0;
        }
        if (seconds == 60) {
            minutes += 1;
            seconds = 0;
        }
        if (minutes == 0 && seconds <= 0) {
            seconds = 0;
        }
        _timer += 1000;
        $("#countdown").html("请在" + minutes + "分" + seconds + "秒内完成支付，超时将取消订单");
        if (minutes == 0 && seconds == 0) {
            setTimeout("detail.refresh()", 1000);
        }
    },

    refresh: function () {
        console.log("倒计时结束刷新页面");
        //倒计时结束刷新页面
        clearInterval(_countDown);
        detail.get();
    },

    cancelOrderTips: function () {
        lib.mcConfirm("确定取消订单？","提示", function () {
            detail.cancelOrderBtnClick();
        }, "确定", function () {
               
        }, "取消")
    },

    cancelActivitySignTips: function () {
        lib.mcConfirm("确定取消活动报名？", "提示", function () {
            detail.cancelOrderBtnClick();
        }, "确定", function () {

        }, "取消")
    },

    refundTips: function () {
        lib.mcConfirm("确定取消活动并申请退款么？", "提示", function () {
            detail.refundBtnClick(false);
        }, "确定", function () {

        }, "取消")
    },
    cancelRefundTips: function () {
        lib.mcConfirm("确定取消退款申请吗？", "提示", function () {
            detail.refundBtnClick(true);
        }, "确定", function () {

        }, "取消")
    },
    cancelOrderBtnClick: function () {
        if (_orderStatue == 1 || _orderStatue == 2) {
            var postData = {
                MallID: $mid,
                ActivityID: _id,
                CancelType: _orderStatue,
                OrderID: _oid
            };
            invokeAPI($SiteDomain_Promotion_API + "Activity/CancelOrder", postData, {
                successCallback: function (res) {
                    if (res != null) {
                        $("#countdown").hide();
                        $("#paycanceldiv").hide();
                        $("#paydiv").hide();
                        $("#orderState").html("订单关闭");
                        setTimeout(function () {
                            window.location.reload();
                        }, 1000);
                    }
                },
                errorCallback: function (res) {
                    lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {

                    });
                }
            });
        }
    },
    // 申请退款
    refundBtnClick: function (isCancelRefund) {
        var postData = {
            MallID: $mid,
            ActivityID: _id,
            OrderID: _oid,
            IsCancelRefund: isCancelRefund
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/RefundOrder", postData, {
            successCallback: function (res) {
                if (res != null) {
                    $("#countdown").hide();
                    $("#paycanceldiv").hide();
                    $("#paydiv").hide();
                    $("#orderState").html("订单关闭");
                    setTimeout(function () {
                        window.location.reload();
                    }, 1000);
                }
            },
            errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {

                });
            }
        });
    },

    ButtonBind: function () {
        $(document).tapDelegate("#checkDetail", function () {         
            app.gotoPage($PayDetail);
        });
        $(document).tapDelegate("#pay", function () {
            app.gotoPage(_parUrl);
        });
        $(document).tapDelegate("#paybtn", function () {
            app.gotoPage(_parUrl);
        });
        $(document).tapDelegate("#cancelOrder", function () {
            detail.cancelOrderTips();
        });
        $(document).tapDelegate("#auCancelOrder", function () {
            detail.cancelActivitySignTips();
        });
        $("#vcodeShow").click(function () {
            ui_ctrl.mcAlert($("#div_PwdForVerify").removeAttr("style"), '入场券', false, '取消');
            return false;
        });
        $("#vcodeView").click(function () {
            app.gotoPage($SiteDomain_MyCoupon_WebSite + '/MyCoupon/Details?couponID= ' + _couponID);
        });
        $(document).tapDelegate("#auRefundOrder", function () {
            detail.refundTips();
        });
        $(document).tapDelegate("#btnRefundAuditing", function () {
            detail.cancelRefundTips();
        });
    },
    
}