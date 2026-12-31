//提货券页面js
var getCount = {
    //显示订单编号二维码弹窗
    showOrderNoQR: function () {
        $(".sales-mask").show();
        $(".order-NoQR").show();
    },
    //显示提货券码
    showVCode: function () {
        $(".sales-mask").show();
        $(".vcodeshow").show();
    },
    //关闭遮罩层
    hideSalesMask: function () {
        $(".sales-mask").hide();
        $(".order-NoQR").hide();
        $(".vcodeshow").hide();
    },
    init: function () {
        var data = {
            oid:oid
        };
        invokeAPIAsync("/Coupon/GetCoupon", data, true, "post" , function (res) {
            if (res.m == 1) {
                var htmlCommentList = new EJS({ text: $('#CouponShow').html() }).render({ CouponShow: res.d.Coupon, detail: res.d.OrderDetailSModelList });
                $("#div_Show").html(htmlCommentList);
            }
            else {
                dialog(res.e);
            }
        });
    },
    event: function () {
        //订单编号二维码
        $(".orderNoDiv").tapLive(function () {
            getCount.showOrderNoQR();

            document.querySelector('.sales-mask') && document.querySelector('.sales-mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);//禁止阴影滚动
            document.querySelector('.order-NoQR') && document.querySelector('.order-NoQR').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);  //阻止弹出框滚动
        });

        //提货券
        $("#vcodeNow").tapLive(function () {
            getCount.showVCode();

            document.querySelector('.sales-mask') && document.querySelector('.sales-mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);//禁止阴影滚动
            document.querySelector('.vcodeshow') && document.querySelector('.vcodeshow').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);  //阻止弹出框滚动
        });

        //关闭遮罩层
        $(".user-close").tapLive(function () {
            getCount.hideSalesMask();
        });
        $(".sales-mask").tapLive(function () {
            getCount.hideSalesMask();
        });
    }
}