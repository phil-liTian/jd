var couponList = []; //全局券对象
var couponCode = -1; //数组index
var isUseBonus = false; //是否使用积分
var isAccessPC = false; //是否接入支付中心

var plate = util.getQueryString("plate") || '';
var barcode = util.getQueryString("barcode") || '';
var orderid = util.getQueryString("orderid");
var canPayAgain = true;
var now = new Date();

var parkfee = {
    init: function (res, paytypes) {
        parkfee.initCoupon(res);
        parkfee.initPayTypes(paytypes);

        now = curdate;

        // 初始化基本数据
        parkfee.initdata(res, function () {
            if ($('.sticky-topFixed').length == 0) {
                var elm = $('.sticky-top'); //原型
                $('body').append(elm.clone().addClass('sticky-topFixed')); //复制原型
                elmFixed = $('.sticky-topFixed');

                function stickyTopFun() { if ($(window).scrollTop() >= elm.offset().top) { elmFixed.show(); } else { elmFixed.hide(); } };

                $(window).resize(function () { stickyTopFun(); }); //屏幕旋转
                $(window).scroll(function () { stickyTopFun(); }); //屏幕拖动
            }
        });
    },
    initdata: function (res, callback) {
        if (res != null && res.d != null) {
            $("#plate").text(res.d.PlateNo);
            if (res.d.PlateNo == '') {
                $('#plate').parent().find('strong').text('小票号');
                $("#plate").text(res.d.Barcode);
            }
            $("#entrytime").text(res.d.EntryTime);
            $("#parkingminutes").text(revert(res.d.ParkingMinutes));
            var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0);
            var parkingFee = parseFloat(res.d.ParkingFee / 100.0);
            var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0);
            var paidAmount = parseFloat(res.d.PaidAmount / 100.0);
            if (parkingFee == 0) {
                couponCode = -1;
            }

            isAccessPC = res.d.IsAccessPC; // 是否接入支付中心
            if ((!$IsSpMall || !isAccessPC) && needPayAmount > 0) {
                $("#Pay").show();
            }
            else {
                $("#Pay").hide();
            }
            if (paidAmount > 0) {
                $("#paidamount").text(paidAmount + "元");
                $(".paidamountdiv").show();
            }
            $("#parkingfee").text(parkingTotalFee > 0 ? parkingTotalFee : 0);
            $("#needPay").text(needPayAmount > 0 ? needPayAmount : 0);

            // 会员权益金额
            var MemberRightAmount = res.d.MemberRightAmount;
            // 会员权益时长
            var MemberRightTime = res.d.MemberRightTime;
            if (MemberRightTime > 0) {
                $(".viprights").addClass("cur");
                //$(".viprights span:first").html("-" + parseFloat((res.d.MemberRightTime / 60.0)).toFixed(2) + "小时");
                $(".viprights span:first").html("-" + revert(res.d.MemberRightTime));
                $(".viprights").show();
            }
            else if (MemberRightAmount > 0) {
                $(".viprights").addClass("cur");
                $(".viprights span:first").html("-" + parseFloat((res.d.MemberRightAmount / 100.0)).toFixed(2) + "元");
                $(".viprights").show();
            }
            else {
                $(".viprights").hide();
            }

            // 第三方优惠
            if (res.d.ThirdPrivileges != "无") {
                $('.otherOffers .itemtouch span').html("-" + (res.d.ThirdPrivilegesAmount == 0 ? revert(res.d.ThirdPrivilegesTime) : parseFloat((res.d.ThirdPrivilegesAmount / 100.0)).toFixed(2) + "元"));
                $('.otherOffers .itemtouch h3').html(res.d.ThirdPrivilegeDescribe);
                $('.otherOffers p').html(res.d.ThirdPrivileges);
                $(".otherOffers").show();
            }
            else {
                $(".otherOffers").hide();
            }

            if (res.d.Bonus > 0) {
                //$('#pointpop label').html("-" + parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + "元");
                //$('#pointpop p').html(res.d.Bonus + "积分抵扣" + parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + "元");

                var hour = Math.floor(res.d.BonusOffsetTime / 60);
                var min = res.d.BonusOffsetTime % 60;
                var str = (hour == 0) ? res.d.BonusOffsetTime + "分钟" : (min == 0) ? hour + "小时" : hour + "小时" + min + "分钟";
                $('#pointpop label').html("-" + (res.d.BonusOffsetTime == 0 ? parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + "元" : str));
                $('#pointpop p').html(res.d.Bonus + "积分抵扣" + (res.d.BonusOffsetTime == 0 ? parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + "元" : str));
                $('#pointpop p').show();
            }
            else {
                $("#pointpop").hide();
            }
            //补贴金额
            var MallAllowanceAmount = res.d.MallAllowanceAmount;
            //补贴时间
            var MallAllowanceTime = res.d.MallAllowanceTime;
            if (MallAllowanceTime > 0) {
                $(".malldiscount").addClass("cur");
                $(".malldiscount .dis_box span:first").text("-" + revert(MallAllowanceTime));
                $(".malldiscount").show();
            }
            else if (MallAllowanceAmount > 0) {
                $(".malldiscount").addClass("cur");
                $(".malldiscount .dis_box span:first").text("-" + parseFloat((MallAllowanceAmount / 100.0)).toFixed(2) + "元");
                $(".malldiscount").show();
            }
            else {
                $(".malldiscount").hide();
            }
            $("#hdentotal").val(needPayAmount);

            if (parkingFee == 0) {
                $('.viprights, .malldiscount, .coupsdiscount, #pointpop, .carPark-totail').hide();
                $('.carPark-errorInfo').html('<i class="Sicon-time"></i>未进入计费时间范畴，请您尽快离场');
                $('.carPark-errorInfo').show();
            }

            //var end = +new Date(res.d.ExpireTime);
            //parkfee.countdown(end);
            var end = new Date(res.d.ExpireTime);
            parkfee.countdown(end);

            $(".carPark-container").show();

            if (callback) {
                callback();
            }
        }
    },
    initPayTypes: function (data) {
        if (data != null && data.length > 0) {
            var html = '';
            for (var key in data) {
                html += '<div class="box-contents payonline">';
                html += '<input type="hidden" autocomplete="off" value="' + data[key].pt + '">';
                html += '<i class="icon-bank item-' + (data[key].pt == 10 || data[key].pt == 2 ? "1" : "2") + '"></i>';
                html += '<strong>' + (data[key].pt == 10 || data[key].pt == 2 ? "支付宝" : "微信") + '</strong>';
                html += '<div class="fr radiobar"><span></span></div>';
                html += '</div>';
            };
            $('#Pay .box-container').html(html);
        }
    },
    initCoupon: function (res) {
        if (res.d.CouponTimeOffset > 0) {
            $('.coupsdiscount label').text("-" + revert(res.d.CouponTimeOffset));
            $('.coupsdiscount').show();
        }
        else if (res.d.CouponAmountOffset > 0) {
            $('.coupsdiscount label').text("-" + parseFloat(res.d.CouponAmountOffset / 100.0).toFixed(2) + "元");
            $('.coupsdiscount').show();
        }
        else {
            $('.coupsdiscount').hide();
        }
    },
    //商场简介
    feedetails: function (callback) {
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            OrderID: orderid
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeSnapShot", postData, {
            successCallback: function (res) {
                parkfee.initdata(res, callback);
            },
            errorCallback: function (res) {
                var msg = "";
                if (res.e != null) {
                    msg = res.e;
                }
                else {
                    msg = "请求失败";
                }
                //app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + msg + "&pid=" + parkid));

                ui_ctrl.mcDialog(msg + "，请重新下单", "确定", function () {
                    app.gotoPage(CreateWholeUrl("/Park/Details?pid=" + parkid));
                });
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    payparkfee: function () {
        var starttotal = $("#hdentotal").val();
        parkfee.feedetails(function () {
            var endtotal = $("#hdentotal").val();//点击提交订单的时候再次获取应支付总金额（以防用户过长时间停在支付页面上，造成价格误差）
            if (endtotal > 0) {
                var i = 0;
                $("#Pay .payonline").each(function () {
                    if ($(this).hasClass("active")) {
                        i = 1;
                    }
                })
                if (!$IsSpMall && i == 0) {
                    lib.showError("请选择支付方式");
                    return;
                }
            }
            if (parseFloat(endtotal) > parseFloat(starttotal)) {
                lib.showError("支付价格已过期请刷新页面再进行支付");
                return;
            }
            else {
                var parkid = util.getQueryString("pid");//停车场ID
                if (parkid == "") {
                    parkid = 1;
                }

                //支付类型
                var paytype = $("#Pay .payonline.active input").val() || "99";
                if (endtotal == 0) paytype = "99";

                var CouponID = "", IsUseMallAllowance = false;
                if ($(".bonusdiscount .dis_box div").hasClass("active")) {
                    isUseBonus = true;
                }
                else {
                    isUseBonus = false;
                }
                if (couponCode > -1) {
                    CouponID = couponList[couponCode].CouponId;
                }
                if ($(".malldiscount .dis_box div").hasClass("active")) {
                    IsUseMallAllowance = true;
                }
                var postData = {
                    paytype: paytype,
                    parkid: parkid,
                    plate: plate != null ? decodeURIComponent(plate) : "",
                    barcode: barcode,
                    couponId: CouponID,
                    isUseBonus: isUseBonus,
                    orderId: orderid,
                    isAccessPC: isAccessPC
                };

                lib.showLoading();
                $("#btnPay").addClass("disabled");
                if (canPayAgain) {
                    canPayAgain = false;
                    $.ajax({
                        type: "POST",
                        url: CreateWholeUrl("/ParkFee/PayParkFee?_token=" + (util.getQueryString($TokenName) || "")),
                        data: postData,
                        dataType: "json",
                        success: function (res) {
                            lib.hideLoading();
                            if (res.success == true) {
                                if (_type == 1 || _type == 2) {
                                    if (paytype == "9") {
                                        appNative.pay.weixinpay(encodeURIComponent(res.payUrl), encodeURIComponent(res.redirectUrl));
                                    }
                                    else if (paytype == "2") {
                                        appNative.pay.alipay(encodeURIComponent(res.payUrl), encodeURIComponent(res.redirectUrl));
                                    }
                                    else {
                                        if (res.pf == "1") {
                                            window.location.href = CreateWholeUrl("/Order/Details?orderid=" + res.oid + "&pid=" + parkid);
                                        }
                                        else {
                                            app.gotoPage(res.url);
                                        }
                                    }
                                    canPayAgain = true;
                                    $("#btnPay").removeClass("disabled");
                                }
                                else {
                                    if (res.pf == "1") {
                                        var url = CreateWholeUrl("/Order/Details?orderid=" + res.oid + "&pid=" + parkid);
                                        app.gotoPage(url);
                                        canPayAgain = true;
                                        $("#btnPay").removeClass("disabled");
                                    }
                                    else {
                                        app.gotoPage(res.url);
                                        canPayAgain = true;
                                        $("#btnPay").removeClass("disabled");
                                    }
                                }
                            }
                            else {
                                var url = CreateWholeUrl("/Error/Error?msg=" + res.message + "&pid=" + parkid);
                                app.gotoPage(url);
                                canPayAgain = true;
                                $("#btnPay").removeClass("disabled");
                            }
                        }
                    });
                }
            }
        });
    },
    //倒计时处理
    countdown: function (end) { //obj:dom对象 end:过期时间

        //var now = new Date();

        //if (now < end) {
        //    var leftTime = parseInt((end - now) / 1000);
        //    var s = leftTime % 60; //秒
        //    var m = parseInt(leftTime / 60 % 60); //分

        //    var html = '<i class="Sicon-time"></i>温馨提示：请您' + m + '分' + s +
        //        '秒内去支付，逾时将 <a href="javascript:;" class="f-blue cancelOrder">取消订单</a>';
        //    $('#pay-time').html(html);

        //    setTimeout(function () {
        //        parkfee.countdown(end);
        //    }, 1000);
        //} else {
        //    ui_ctrl.mcDialog("订单超时，请重新下单", "确定", function () {
        //        parkfee.feedetails();
        //        app.gotoPage(CreateWholeUrl("/Park/Details?pid=" + parkid));
        //    });
        //}
        var seconds = (end.getTime() - now.getTime()) / 1000;
        console.log(seconds);
        var clock = setInterval(function () {
            seconds--;
            if (seconds <= 0) {
                clearInterval(clock);
                ui_ctrl.mcDialog("订单超时，请重新下单", "确定", function () {
                    parkfee.feedetails();
                    app.gotoPage(CreateWholeUrl("/Park/Details?pid=" + parkid));
                });
            } else {
                var s = seconds % 60; //秒
                var m = parseInt(seconds / 60); //分
                var html = '<i class="Sicon-time"></i>温馨提示：请您' + m + '分' + s +
                    '秒内去支付，逾时将 <a href="javascript:;" class="f-blue cancelOrder">取消订单</a>';
                $('#pay-time').html(html);
            }
        }, 1000);
    }
}

//展开必用项信息
$(".feebar .itemtouch").click(function () {
    $(this).parent().find(".showcon").toggle();
    $(this).find(".feetoggle").toggleClass("feerotate");
})

//支付方式选择
$('.form-radio').on('click', '.box-contents', function () {
    $('.form-radio .box-contents').not(this).removeClass('cur');
    $(this).toggleClass('cur');
});

//取消订单
$('#pay-time').on('click', '.cancelOrder', function () {
    var postData = {
        MallID: $mid,
        OrderID: orderid
    };

    invokeAPI($SiteDomain_API + "ParkFee/CancelParkFeeOrder", postData, {
        successCallback: function (res) {
            ui_ctrl.mcDialog("取消订单成功，请重新下单", "确定", function () {
                app.gotoPage(CreateWholeUrl("/Park/Details?pid=" + parkid));
            });
        },
        errorCallback: function (res) {
            var msg = "";
            if (res.e != null) {
                msg = res.e;
            }
            else {
                msg = "请求失败";
            }
            ui_ctrl.mcDialog(msg + "，请重新下单", "确定", function () {
                app.gotoPage(CreateWholeUrl("/Park/Details?pid=" + parkid));
            });
        },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }
    }, 1);
});

$("#btnPay").click(function () {
    if ($("#btnPay").hasClass("disabled"))
        return false;
    parkfee.payparkfee();
})