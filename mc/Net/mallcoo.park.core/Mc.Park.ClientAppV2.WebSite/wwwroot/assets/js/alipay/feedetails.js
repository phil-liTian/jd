var isVerifyWaitPay = true; // 是否检测待支付订单

var couponList = []; //全局券对象
var couponCode = -1; //数组index

var isUseBonus = false; //是否使用积分
var chooseBonus = 0;//选择积分抵扣
var canPayAgain = true;

var feedetails = {
    init: function (res, coupon) {
        // 初始化基本数据
        feedetails.initdata(res, function () {
            if (isVerifyWaitPay && (res.d.WaitPayOrderId != 0)) {
                ui_ctrl.mcDialog("您有待支付的订单", "取消", function () {
                    isVerifyWaitPay = false;
                }
                , "去支付", function () {
                    app.gotoPage(CreateWholeUrl("/Alipay/FeeSnapShot?orderid=" + res.d.WaitPayOrderId + "&pid=" + parkid + '&plateNo=' + plateNo));
                });
            }
        });

        // 初始化券
        if (parseFloat(res.d.NeedPayAmount / 100.0) > 0) {
            feedetails.initCoupon(coupon);
            //parkfee.feedetails();
        }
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

            // 会员权益
            if (res.d.MemberRights != "无") {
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
                    $(".bonus .info-checker .icon-goInPage").hide();
                } else {
                    $(".bonus .info-checker .icon-goInPage").show();
                    feedetails.initBonus(res.d);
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
                $('.btnPay').text('确认');
            }
            else {
                $('.itemcheck').not('.cur').removeClass('disabled');
                $('.btnPay').text('立即付款');
            }

            if (parkingFee == 0) {
                $('.viprights, .malldiscount, .coupons, .bonus, .carPark-totail').hide();
                $('.atipheader').html('<i class="Sicon-time"></i>未进入计费时间范畴，请您尽快离场').show();
                $('.atipfixed').hide();
            }
            $(".apaypg").show();

            if (callback) {
                callback();
            }
        }
    },
    initCoupon: function (data) {
        //券张数限制
        if (data.m == 1159) {
            $('.coupons').show();
            $(".coupons .info-checker label").text(data.e);
            $(".coupons .info-checker .icon-goInPage").hide();
        }
        else {
            if (data.m == 1) {
                couponList = data.d;
                if (couponList != null && couponList.length > 0) {
                    var html = '';
                    couponCode = 0;
                    for (var key in couponList) {
                        html += '<div class="bar dis_box">';
                        html += '<div class="box_flex">';
                        html += '<span class="flag flag1">券</span><em>' + couponList[key].CouponName + '</em>';
                        html += '<div class="notebox f_color999">' + '' + '</div>';
                        html += '</div>';
                        html += '<div class="radiobar"><span></span></div>';
                        html += '</div>';
                    };

                    $('.couponspop .inner').append(html);
                }
                else {
                    $(".coupons .info-checker label").text("无停车券可用");
                    $(".coupons .info-checker .icon-goInPage").hide();
                }
                if (uid > 0)
                    $('.coupons').show();
            } else {
                couponList = [];
                $('.coupons').hide();
            }
        }
    },
    initBonus: function (data) {
        var html = '<div class="bar dis_box" data-value="0.00"><div class="box_flex">不使用积分</div><div class="radiobar"><span class=""></span></div></div>';

        //0：积分抵扣金额  1：积分抵扣时长
        if (data.DeductionType == 0) {
            for (var key in data.DicBonusConvertTime) {
                html += '<div class="bar dis_box" data-value="' + key + '">';
                html += '<div class="box_flex">';
                html += '<span class="flag flag2">抵</span><em>抵扣' + parseFloat((data.DicBonusConvertTime[key] / 100.0)).toFixed(2) + '元</em>';
                html += '</div>';
                html += '<div class="radiobar"><cite class="point">' + key + '积分</cite><span></span></div>';
                html += '</div>';
            }
        }
        if (res.d.DeductionType == 1) {
            if (res.d.NewBonusConvertTimeUnit == 0) {
                for (var key in data.DicBonusConvertTime) {
                    var hour = Math.floor(data.DicBonusConvertTime[key] / 60);
                    var min = data.DicBonusConvertTime[key] % 60;
                    var desc = (hour == 0) ? min + "分钟" : (min == 0) ? hour + "小时" : hour + "小时" + min + "分钟";

                    html += '<div class="bar dis_box" data-value="' + key + '">';
                    html += '<div class="box_flex">';
                    html += '<span class="flag flag2">抵</span><em>抵扣' + desc + '</em>';
                    html += '</div>';
                    html += '<div class="radiobar"><cite class="point">' + key + '积分</cite><span></span></div>';
                    html += '</div>';
                }
            }
            if (res.d.NewBonusConvertTimeUnit == 1) {
                for (var key in data.DicBonusConvertTime) {
                    html += '<div class="bar dis_box" data-value="' + key + '">';
                    html += '<div class="box_flex">';
                    html += '<span class="flag flag2">抵</span><em>抵扣' + data.DicBonusConvertTime[key] + '小时</em>';
                    html += '</div>';
                    html += '<div class="radiobar"><cite class="point">' + key + '积分</cite><span></span></div>';
                    html += '</div>';
                }
            }
        }
        $(".bonuspop .inner").html(html);

        $(".bonuspop .inner .bar span").removeClass("cur");
        var $dom = $(".bar[data-value='" + data.Bonus.toFixed(2) + "']");
        $dom.find(".radiobar span").addClass("cur");

        var label = $dom.find('cite').text() + $dom.find('em').text();
        if (label == '') {
            label = "不使用积分";
            $('.bonus label').text(label);
            $(".bonus .type").text('');
        } else {
            $('.bonus label').text('');
            $(".bonus .type").text(label);
        }
        if (chooseBonus != data.Bonus) chooseBonus = 0;
    },
    feedetails: function (callback) {
        var couponids = "", isusemallallowance = false, isuseviprights = false;
        if (couponCode > 0) {
            couponids = couponList[couponCode - 1].CouponId;
        }
        if ($(".malldiscount").hasClass("cur")) {
            isusemallallowance = true;
        }
        if ($(".viprights").hasClass("cur")) {
            isuseviprights = true;
        }
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            PlateNo: decodeURIComponent(plateNo),
            Barcode: barcode != null ? barcode : "",
            CouponID: couponids,
            IsUseBonus: isUseBonus,
            ChooseBonus: chooseBonus,
            IsUseMallAllowance: isusemallallowance,
            IsVerifyWaitPay: isVerifyWaitPay,
            isUseVipRights: isuseviprights,
        };

        invokeAPI($SiteDomain_API + "Alipay/GetParkFeeInAlipay", postData, {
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
                if (res.m == 1129) {
                    app.gotoPage(CreateWholeUrl("/Alipay/FeeSnapShot?orderid=" + res.d.WaitPayOrderId + "&pid=" + parkid + '&plateNo=' + plateNo));
                } else {
                    app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + msg + "&pid=" + parkid));
                }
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
                var couponids = "", isusemallallowance = false, isuseviprights = false;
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
                if ($(".viprights").hasClass("cur")) {
                    isuseviprights = true;
                }
                var postData = {
                    parkid: parkid,
                    plateNo: plateNo != null ? decodeURIComponent(plateNo) : "",
                    barcode: barcode,
                    couponId: couponids,
                    isUseBonus: isUseBonus,
                    chooseBonus: chooseBonus,
                    isUseMallAllowance: isusemallallowance,
                    isUseVipRights: isuseviprights,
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
    }
}


// 积分、商场补贴
$('.malldiscount').click(function () {
    $item = $(this);
    if ($item.hasClass('disabled')) {
        return false;
    };
    $item.toggleClass('cur');

    feedetails.feedetails(function () { $item.find('.type').toggle(); });

});

//会员权益
$('.viprights').click(function () {
    $item = $(this);
    if ($item.hasClass('disabled')) {
        return false;
    };
    $item.toggleClass('cur');

    feedetails.feedetails(function () { $item.find('.type').toggleClass('dis_block'); });

});


$(".coupons").click(function () {
    if (couponList.length > 0) {
        $(".mask").show();
        $(".couponspop").css("bottom", "0");
        if ($(this).data('iscroll') == undefined) {
            new iScroll('inner');
            $(this).data('iscroll', 1);
        }
        document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        document.querySelector('.couponspop') && document.querySelector('.couponspop').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
    }
})

//单选框切换
$(".couponspop").on('click', '.bar', function () {
    $(".couponspop .bar .radiobar span").removeClass("cur");
    $(this).find(".radiobar span").addClass("cur");
    couponCode = $(this).index();

    if (couponCode < 1) {
        $('.coupons label').text("不使用停车券");
        $(".coupons .type").text('');
    } else {
        $('.coupons label').text('');
        $(".coupons .type").text($(this).find("em").html());
    }

    feedetails.feedetails();
})

//关闭弹框
$(".couponspop").on('click', '.bar', function () {
    $(".couponspop").css({ bottom: "-100%" });
    $(".mask").hide();
})

$(".bonus").click(function () {
    if ($(".bonuspop .bar").length > 0) {
        $(".mask").show();
        $(".bonuspop").css("bottom", "0");
        if ($(this).data('iscroll') == undefined) {
            new iScroll('inner');
            $(this).data('iscroll', 1);
        }
        document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        document.querySelector('.bonuspop') && document.querySelector('.bonuspop').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
    }
})

//单选框切换
$(".bonuspop").on('click', '.bar', function () {
    $(".bonuspop .bar .radiobar span").removeClass("cur");
    $(this).find(".radiobar span").addClass("cur");
    chooseBonus = $(this).attr('data-value');

    feedetails.feedetails();
})

//关闭弹框
$(".bonuspop").on('click', '.bar', function () {
    $(".bonuspop").css({ bottom: "-100%" });
    $(".mask").hide();
})

//点击阴影关闭弹框
$(".mask").on("click", function () {
    $(".mask").hide();
    $(".couponspop,.bonuspop").css({ bottom: "-100%" });
})

$(".btnPay").click(function () {
    if ($(".btnPay").hasClass("disabled"))
        return false;
    feedetails.payparkfee();
})