
var _oid = util.getQueryString('oid');//详单编号

var coupon = {
    get: function () {
        var postData = {
            OrderId: _oid,
            MallId: $mid
        };
        invokeAPI($SiteDomain_API + "Order/CouponList", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var data = res.d;
                    var html = '';
                    for (var i in data) {
                        var icon, icontext;
                        switch (data[i].Type) {
                            case 1:
                                icon = 'icobg1';
                                icontext = '代';
                                break;
                            case 2:
                                icon = 'icobg2';
                                icontext = '折';
                                break;
                            case 3:
                                icon = 'icobg3';
                                icontext = '兑';
                                break;
                            case 4:
                                icon = 'icobg4';
                                icontext = '优';
                                break;
                            case 5:
                                icon = 'icobg5';
                                icontext = '停';
                                break;
                            case 6:
                                icon = 'icobg6';
                                icontext = '团';
                                break;
                        };
                        html += '<div class="architem"><div class="event_bar" data-href="' + $SiteDomain_Coupon + $mid + "/myCoupon/Details?couponID=" + data[i].Id + '"><div class="event_icon">' + icontext + '</div><div class="event_line"><div class="border-dashed"></div></div><div class="inner"><span class="event_title font16">' + data[i].Name + '</span><span class="event_time">有效期:' + data[i].LifeTime + '</span></div></div></div>';
                    }
                    $('#purchaselist').html(html);
                }
            }
        });
    }
}