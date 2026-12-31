var page = {
    mobile: "",
    getMobile: function () {
        var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
        if (userInfo != null && userInfo.mobile != undefined) {
            this.mobile = userInfo.mobile;
        }
    },
    getList: function () {
        // 初次加载
        var id = "",
            unit = 20,//一组10条
            over = false,//所有数据
            loading = false;//加载状态

        getData(id);
        // 继续加载
        window.addEventListener('scroll', loadonnew, false);

        function loadonnew() {
            var h = document.documentElement.clientHeight,
                h1 = document.documentElement.scrollHeight,
                h2 = document.body.scrollTop || document.documentElement.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 450 && !loading && !over) {
                getData();
            }
        }
        // 填充数据
        function getData() {
            if (over) {
                return false;
            }
            // 加载中
            loading = true;
            // 使用ajax替换

            var mobile = "";
            var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
            if (userInfo != null && userInfo.mobile != undefined) {
                mobile = userInfo.mobile;
            }
            var postData = { mallid: $mid, uid: util.getCookie("_uid"), Limit: unit, id: id, mobile: mobile };
            invokeAPI($SiteDomain_API + "PointExchange/GetExchangeRecord", postData, {
                successCallback: function (res) {
                    id = res.d.LastID;
                    var html = "";
                    var count = res.d.ExchangeRecordList.length;

                    $.each(res.d.ExchangeRecordList, function (index, item) {
                        html += '<li><span>' + item.GiftType + '<br>' + util.dateFormat(item.ExchangeTime, "yyyy-MM-dd") + '</span><span>+' + item.Cash + '元</span><span>' + util.dateFormat(item.EffectivityTime, "yyyy-MM-dd") + '</span><span>-' + item.UsedPoint + '</span></li>';
                    });

                    // 添加新条目
                    $('ul').append(html);
                    if (count < unit) {
                        if (id == "") {
                            if (count == 0)
                                $(".nomore").show().find("span").text("没有记录");
                            else {
                                $(".nomore").show().find("span").text("没有记录啦！");
                            }
                        }
                        else {
                            $(".nomore").show().find("span").text("没有记录啦！");
                        }
                        over = true;
                    }

                    // 加载结束
                    loading = false;
                },
                errorCallback: function (res) {
                    if (res.Code == 320) { app.gotoPage($lapplogin_url); return false; }
                },
                showLoadingFun: function () {
                    lib.showLoading();
                },
                hideLoadingFun: function () {
                }
            }, 1);
        }
    },
    getCouponMoney: function () {
        var postData = { MallID: $mid, Mobile: this.mobile, UID: util.getCookie("_uid") };
        invokeAPI($SiteDomain_API + "PointExchange/GetCouponMoney", postData, {
            successCallback: function (res) {
                $(".current_cash span").text(res.d + "元");
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    }
}