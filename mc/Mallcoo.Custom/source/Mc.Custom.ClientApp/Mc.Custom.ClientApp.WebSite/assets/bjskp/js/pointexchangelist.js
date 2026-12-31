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
            //unit = 10,//一组10条
            over = false,//所有数据
            loading = false;//加载状态

        getData(id);

        //无分页
        //// 继续加载
        //window.addEventListener('scroll', loadonnew, false);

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

            var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
            var postData = { mallid: $mid};
            invokeAPI($SiteDomain_API + "bjskp/GetExchangeRecord", postData, {
                successCallback: function (res) {
                    var html = "";
                    var count = res.d.ExchangeRecordList.length;
                    var dot = doT.template($('#coupon_list_temp').html());
                    html = dot(res.d.ExchangeRecordList);

                    // 添加新条目
                    $('#coupon_list').append(html);

                    $(".nomore").show();

                    //if (count < unit) {
                    //    if (id == "") {
                    //        if (count == 0) {
                    //            //$(".nomore").show().find("span").text("没有记录");
                    //        }
                    //        else {
                    //            $(".nomore").show().find("span").text("以上为全部");
                    //        }
                    //    }
                    //    else {
                    //        $(".nomore").show().find("span").text("以上为全部");
                    //    }
                    //    over = true;
                    //}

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
        invokeAPI($SiteDomain_API + "bjskp/GetCouponMoney", postData, {
            successCallback: function (res) {
                if (res.d.Coupons.Coupon.length > 0) {
                    $('#coupon1_name').html(res.d.Coupons.Coupon[0].CouponTypeName);
                    $('#coupon1_vale').html(res.d.Coupons.Coupon[0].Balance + "元");
                    if (res.d.Coupons.Coupon[1] !== undefined) {
                        $('#coupon2_name').html(res.d.Coupons.Coupon[1].CouponTypeName);
                        $('#coupon2_vale').html(res.d.Coupons.Coupon[1].Balance + "元");
                        $('#coupon2_tr').show();
                    }
                } else {
                    $('#coupon1_name').html("电子礼金");
                    $('#coupon1_vale').html(res.d.CouponBalance + "元");
                }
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