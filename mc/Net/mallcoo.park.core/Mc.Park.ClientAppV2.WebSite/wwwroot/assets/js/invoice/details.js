//记录id
var id = util.getQueryString("id");
var invoice = {
    initData: function (res) {
        $(".price").text(parseFloat(res.d.Price / 100).toFixed(2) + "元");
        $(".time").text(res.d.CreateTime);
        $(".status").text((res.d.IsGetInvoice ? '已申领' : '待领取'));
        $(".vcode").text(res.d.VCode);
        //$(".telNum").text(res.d.Tel);
        if (res.d.Tel != null && res.d.Tel.length > 0) {
            var html = '<div class="que_item"><span class="q_tit"><i class="Sicon-call color_orange"></i>' + res.d.Tel.split(',')[0] + '</span><button data-tel="' + res.d.Tel + '" data-telList="' + res.d.Tel + '" class="takeque">拨打</button></div>';
            $('.tel').append(html);
            $('.tel').parents(".carPark-sliderBox").show();
        }
        $(".invoiceIntro").text(res.d.InvoiceIntro);
        $(".carPark-QRcode").find('img').attr('src', $HomeWebSite + 'service/CreateQrCode?w=156&h=156&code=' + res.d.VCode)

        $('.carPark-container').show();
    },

    //发票详情
    detail: function () {
        var postData = {
            MallID: $mid,
            InvoiceID: id
        };
        var that = this;
        invokeAPI($SiteDomain_API + "Invoice/Detail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    that.initData(res);
                    $(".carPark-container").show();
                }
            }
        }, 1);
    },
}