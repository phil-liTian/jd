//1、问卷ID
var $st_rid = '', $st_title='';
$st_rid = util.getQueryString('wid');
$st_isLazy = true;//是否延迟调用埋点方法
var page = (function () {
    return {
        getAward: function () {
            $mcShare.URL = $SiteDomain + $mid + "/survey/Index?wid=" + util.getQueryString("wid");
            var postData = { wid: util.getQueryString("wid"), ds: _type, mallid: $mid };
            invokeAPI($SiteDomain_API + "survey/GetAward", postData, {
                successCallback: function (res) {
                    var award = res.d;
                    
                    statistics.doTrackPv();//埋点方法

                    if (award != null && award.IsAnswered && (award.Bonus > 0 || award.Voucher != null || award.Lottery != null)) {
                        $(".content .msg .tit").text("答题完毕，恭喜获得奖励（限领一次）！");
                        if (award.Bonus > 0 && award.IsMember)
                        {
                            $(".content .msg p").show().find(".jifen").html((award.Bonus || 0) + "积分");
                        }
                        if (award.Voucher != null) {
                            var $voucherDiv = $("#voucherDiv").show();
                            $voucherDiv.find(".tuan em").text(award.Voucher.VoucherTypeName.substring(0, 1));
                            $voucherDiv.find(".inner .tit").text(award.Voucher.VorcherName);
                            var countDis = ""
                            if (award.Voucher.CountPerPerson > 1) {
                                countDis = "数量：" + award.Voucher.CountPerPerson + "张";
                            }
                            $voucherDiv.find(".inner .time").eq(0).text(countDis);
                            var t = "有效期：" + award.Voucher.EffectiveTips;
                            $voucherDiv.find(".inner .time").eq(1).text(t);
                        }

                        if (award.Lottery != null) {
                            var $lotteryDiv = $("#lotteryDiv").show();
                            $lotteryDiv.find(".tips").text("您获得抽奖机会" + award.Lottery.Chance + "次");
                            $lotteryDiv.find("span").eq(0).text(award.Lottery.Name);

                            $lotteryDiv.find(".linkbox").on("click", function () { app.gotoPage(award.Lottery.URL) });
                        }
                        $("#awards").show();
                        if (award.Bonus > 0 && !award.IsMember) {
                            var tipMsg = "您有" + award.Bonus + "积分未领取，需要开通会员才能领哦~";
                            lib.mcDialog(tipMsg, "开通会员", function () {
                                var openCardUrl = $SiteDomain_UserCenter_WebSite + $mid + "/" + "obc?isGoSuccessPage=0&redirectUrl=" + encodeURIComponent(location.href);
                                app.gotoPage(openCardUrl);
                            }, "取消", function () {
                                $("#noCardSpan").html(tipMsg).show();
                            })
                        }
                    }
                    else if (award.IsAnswered && !(award.Bonus > 0 || award.Voucher != null || award.Lottery != null)) {
                        $("#finish").show();
                    }
                    else if (!award.IsAnswered) {
                        $("#loading").show();
                        setTimeout(checkIsAnswered, 3000);
                        function checkIsAnswered() {
                            var postData = { wid: util.getQueryString("wid"), ds: _type, mallid: $mid };
                            invokeAPI($SiteDomain_API + "survey/IsAnswered", postData, {
                                successCallback: function (res) {
                                    if (!res.d) {
                                        $("#notanswer").show();
                                        $("#loading").hide();
                                    }
                                    else {
                                        location.reload(true);
                                    }
                                },
                                errorCallback: function (res) {
                                    if (res.Code == 320) { app.gotoPage($login_url); return false; }
                                    lib.showError(res.e);
                                },
                                showLoadingFun: function () {
                                    //lib.showLoading();
                                },
                                hideLoadingFun: function () {
                                    //lib.hideLoading();
                                }
                            }, 1);
                        }
                    }
                },
                errorCallback: function (res) {
                    if (res.Code == 320) { app.gotoPage($login_url); return false; }
                    lib.showError(res.e);
                },
                showLoadingFun: function () {
                    lib.showLoading("加载中");
                },
                hideLoadingFun: function () {
                    lib.hideLoading();
                }
            }, 1);
        }
    }
})();