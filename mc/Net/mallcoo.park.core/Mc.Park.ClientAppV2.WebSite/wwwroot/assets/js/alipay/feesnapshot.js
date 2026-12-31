var isVerifyWaitPay = true; // 是否检测待支付订单

var couponList = []; //全局券对象
var couponCode = -1; //数组index
var chooseBonus = 0;
var canPayAgain = true;

var feedetails = {
    init: function (res) {
        // 初始化基本数据
        feedetails.initdata(res, function () { });

        feedetails.initCoupon(res);
    },
    initdata: function (res, callback) {
        if (res != null && res.d != null) {
            var mallName = res.d.MallName;
            if (mallName.length > 0) {
                mallName = mallName.substr(0, 1) + "****" + mallName.substr(mallName.length - 1, 1);
            }

            //$('.marking em').text(res.d.ParkName);
            $(".plateNo").text(res.d.PlateNo);
            $(".entrytime").text(res.d.EntryTime);
            $(".parkingminutes").text(revert(res.d.ParkingMinutes));
            $('.mallname').text(mallName);
            $('.delaytime').text(res.d.DelayTime);
            $('.proname a').attr('data-tel', res.d.ParkTel).text(res.d.ParkTel);

            var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0).toFixed(2);
            var parkingFee = parseFloat(res.d.ParkingFee / 100.0).toFixed(2);
            var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0).toFixed(2);
            var paidAmount = parseFloat(res.d.PaidAmount / 100.0).toFixed(2);
            var deduction = parkingFee - needPayAmount;
            if (parkingFee == 0) {
                couponCode = -1;
                chooseBonus = 0;
            }

            if (paidAmount > 0) {
                $(".paidamount").text(paidAmount.toFixed(2) + "元");
                $(".paidamountdiv").show();
            } else {
                $(".paidamountdiv").hide();
            }

            if (deduction > 0) {
                $(".deduction strong").text('-' + deduction.toFixed(2));
                $(".deduction").show();
            } else {
                $(".deduction").hide();
            }

            $(".parkingtotalfee").text(parkingTotalFee > 0 ? parkingTotalFee : 0);
            $(".parkingfee").text(parkingFee > 0 ? parkingFee : 0);
            $(".needPay").text(needPayAmount > 0 ? needPayAmount : 0);

            //// 会员权益
            //if (res.d.MemberRights != "无") {
            //    $('.viprights .type').html(res.d.MemberRights);
            //    $(".viprights").show();
            //}
            //else {
            //    $(".viprights").hide();
            //}
            // 会员权益金额
            var MemberRightAmount = res.d.MemberRightAmount;
            // 会员权益时长
            var MemberRightTime = res.d.MemberRightTime;
            if (MemberRightAmount > 0 || MemberRightTime > 0) {
                $('.viprights .type').html(res.d.MemberRights);
                $(".viprights").show();
            }
            else {
                $(".viprights").hide();
            }


            // 第三方优惠
            if (res.d.ThirdPrivileges != "无") {
                $('.otherOffers .type').html(res.d.ThirdPrivileges);
                $(".otherOffers").show();
            }
            else {
                $(".otherOffers").hide();
            }

            //初始化积分展示
            if (res.d.IsSupportBonus) {
                if (res.d.BonusMsg == "无积分可用" || res.d.BonusMsg == "您本日可用积分抵扣的次数不足" || res.d.BonusMsg == "当前积分暂不可抵扣车费" || res.d.BonusMsg == "0元无需使用积分") {
                    chooseBonus = 0;
                    $(".bonus .info-checker label").text(res.d.BonusMsg);
                } else {
                    feedetails.initBonus(res);
                }
                $(".bonus").show();
            }
            else {
                $(".bonus").hide();
            }

            //补贴金额
            var MallAllowanceAmount = res.d.MallAllowanceAmount;

            //补贴时间
            var MallAllowanceTime = res.d.MallAllowanceTime;
            if (MallAllowanceAmount > 0) {
                $(".malldiscount").show();
                $(".malldiscount .type").text('商场补贴抵扣' + parseFloat((MallAllowanceAmount / 100.0)).toFixed(2) + "元");
            }
            else if (MallAllowanceTime > 0) {
                $(".malldiscount").show();
                $(".malldiscount .type").text('商场补贴抵扣' + parseFloat((MallAllowanceTime / 60.0)).toFixed(2) + "小时");
            }
            else {
                $(".malldiscount").hide();
            }

            if (needPayAmount == 0) {
                $('.itemcheck').not('.cur').addClass('disabled');
            }
            else {
                $('.itemcheck').not('.cur').removeClass('disabled');
            }

            if (parkingFee == 0) {
                $('.viprights, .malldiscount, .coupons, .bonus, .carPark-totail').hide();
                $('.atipheader').html('<i class="Sicon-time"></i>未进入计费时间范畴，请您尽快离场').show();
            }

            $(".coupons .info-checker .icon-goInPage").hide();
            $(".bonus .info-checker .icon-goInPage").hide();

            var end = +new Date(res.d.ExpireTime);
            feedetails.countdown(end);

            $(".apaypg").show();

            if (callback) {
                callback();
            }
        }
    },
    initCoupon: function (res) {
        if (res.d.CouponTimeOffset > 0) {
            $(".coupons .type").text(parseFloat(res.d.CouponTimeOffset / 60.0).toFixed(2) + "小时停车券");
        }
        else if (res.d.CouponAmountOffset > 0) {
            $(".coupons .type").text(parseFloat(res.d.CouponAmountOffset / 100.0).toFixed(2) + "元停车券");
        }
        else {
            $(".coupons .info-checker label").text("无停车券可用");
            $(".coupons .info-checker .icon-goInPage").hide();
        }

        $('.coupons').show();
    },
    initBonus: function (res) {
        var hour = Math.floor(res.d.BonusOffsetTime / 60);
        var min = res.d.BonusOffsetTime % 60;
        var str = (hour == 0) ? res.d.BonusOffsetTime + "分钟" : (min == 0) ? hour + "小时" : hour + "小时" + min + "分钟";

        var label = res.d.Bonus + "积分抵扣" + (res.d.BonusOffsetTime == 0 ? parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + "元" : str);
        if (label == '') {
            label = "不使用积分";
            $('.bonus label').text(label);
            $(".bonus .type").text('');
        } else {
            $('.bonus label').text('');
            $(".bonus .type").text(label);
        }
    },
    feedetails: function (callback) {
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            OrderID: orderid
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeSnapShot", postData, {
            successCallback: function (res) {
                feedetails.initdata(res, callback);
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
                    app.gotoPage(CreateWholeUrl("/Alipay/FeeDetails?pid=" + parkid + '&plateNo=' + plateNo));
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
        var oldfee = $(".needPay").text();
        feedetails.feedetails(function () {
            var newfee = $(".needPay").text();//点击提交订单的时候再次获取应支付总金额（以防用户过长时间停在支付页面上，造成价格误差）

            if (parseFloat(newfee) > parseFloat(oldfee)) {
                lib.showError("支付价格已过期请刷新页面再进行支付");
                return;
            }
            else {
                var couponids = "", isusemallallowance = false;
                if (chooseBonus > 0) {
                    isUseBonus = true;
                } else {
                    isUseBonus = false;
                }
                if (couponCode > 0) {
                    couponids = couponList[couponCode - 1].CouponId;
                }
                if ($(".malldiscount").hasClass("cur")) {
                    isusemallallowance = true;
                }
                var postData = {
                    parkid: parkid,
                    plateNo: plateNo != null ? decodeURIComponent(plateNo) : "",
                    barcode: barcode,
                    couponId: couponids,
                    isUseBonus: isUseBonus,
                    chooseBonus: chooseBonus,
                    isUseMallAllowance: isusemallallowance,
                    orderId: orderid,
                };

                lib.showLoading();
                $(".btnPay").addClass("disabled");
                if (canPayAgain) {
                    canPayAgain = false;
                    $.ajax({
                        type: "POST",
                        url: CreateWholeUrl("/Alipay/PayParkFee?_token=" + (util.getQueryString($TokenName) || "")),
                        data: postData,
                        dataType: "json",
                        success: function (res) {
                            lib.hideLoading();
                            if (res.success == true) {
                                if (res.pf == "1") {
                                    var url = CreateWholeUrl("/Alipay/PayResult?orderid=" + res.oid + "&pid=" + parkid);
                                    app.gotoPage(url);
                                    canPayAgain = true;
                                    $(".btnPay").removeClass("disabled");
                                }
                                else {
                                    // app.gotoPage(res.url);
                                    // 调用支付中心提供的js
                                    var url = CreateWholeUrl("/Alipay/PayResult?orderid=" + res.oid + "&pid=" + parkid);
                                    pay.invoke(res.payId, payChannel.AliJsPay, url, $(".btnPay"));
                                    canPayAgain = true;
                                    $(".btnPay").removeClass("disabled");
                                }
                            }
                            else {
                                var url = CreateWholeUrl("/Error/Error?msg=" + res.message + "&pid=" + parkid);
                                app.gotoPage(url);
                                canPayAgain = true;
                                $(".btnPay").removeClass("disabled");
                            }
                        }
                    });
                }
            }
        });
    },
    //倒计时处理
    countdown: function (end) { //obj:dom对象 end:过期时间
        //console.log(end);
        var now = +new Date();
        if (now < end) {
            var leftTime = parseInt((end - now) / 1000);
            var s = leftTime % 60; //秒
            var m = parseInt(leftTime / 60 % 60); //分

            var html = ' <i></i>温馨提示：请您' + m + '分' + s +
                '秒内去支付，逾时将 <a href="javascript:;" class="f-blue cancelOrder">取消订单</a>';
            $('.pay_time').html(html).show();

            setTimeout(function () {
                feedetails.countdown(end);
            }, 1000);
        } else {
            ui_ctrl.mcDialog("订单超时，请重新下单", "确定", function () {
                app.gotoPage(CreateWholeUrl("/Alipay/FeeDetails?pid=" + parkid + '&plateNo=' + plateNo));
            });
        }
    }
}

//取消订单
$('.pay_time').on('click', '.cancelOrder', function () {
    var postData = {
        MallID: $mid,
        OrderID: orderid
    };

    invokeAPI($SiteDomain_API + "ParkFee/CancelParkFeeOrder", postData, {
        successCallback: function (res) {
            ui_ctrl.mcDialog("取消订单成功，请重新下单", "确定", function () {
                app.gotoPage(CreateWholeUrl("/Alipay/FeeDetails?pid=" + parkid + '&plateNo=' + plateNo));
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
                app.gotoPage(CreateWholeUrl("/Alipay/FeeDetails?pid=" + parkid + '&plateNo=' + plateNo));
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

$(".btnPay").click(function () {
    if ($(".btnPay").hasClass("disabled"))
        return false;
    feedetails.payparkfee();
})