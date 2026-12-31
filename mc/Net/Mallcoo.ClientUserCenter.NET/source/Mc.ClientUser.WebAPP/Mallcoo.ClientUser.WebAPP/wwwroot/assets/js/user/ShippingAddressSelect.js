
var shippingAdressListURL = $SiteDomain_API + 'user/GetShippingAddressList';

//初始化
var InitData = function () {
    invokeAPI(shippingAdressListURL, {}, {
        successCallback: function (res) {
            if (res.m == 1 && res != null && res.d != null) {
                if (res.d.length <= 0) {
                    app.gotoPage($domain + $mid + "/ShippingAddressSubmit?addType=1&id=" + 0);
                } else {
                    var tempOC = doT.template($('#shippingAddressTemplate').html(), undefined);
                    var html = tempOC(res.d)
                    $("#addresslist").html(html);

                    $(".addresslist .item").click(function () {
                        $(this).addClass("cur").siblings().removeClass("cur");
                        //$("#DataValue").attr("data-ID", $(this).attr("data-ID"));
                        //$("#DataValue").attr("data-ShippingName", $(this).attr("data-ShippingName"));
                        //$("#DataValue").attr("data-Mobile", $(this).attr("data-Mobile"));
                        //$("#DataValue").attr("data-Post", $(this).attr("data-Post"));
                        //$("#DataValue").attr("data-ProvincialAreas", $(this).attr("data-ProvincialAreas"));
                        //$("#DataValue").attr("data-Address", $(this).attr("data-Address"));
                    });


                }
            }
        },
        errorCallback: function (res) {
            ui_ctrl.showError(errMsg(res.e));
        }
    });
};

$("#addAddress").click(function () {
    if ($("div .item").length > 0) {
        app.gotoPage($domain + $mid + "/ShippingAddressSubmit");
    } else {
        app.gotoPage($domain + $mid + "/ShippingAddressSubmit?addType=1&id=" + 0);
    }
});

$("#btnSave").click(function () {
    var item = $(".addresslist .item.cur");
    if (item.length <= 0) {
        lib.showError("请选择收货地址");
        return;
    }

    var id = item.attr("data-ID");
    var shippingName = item.attr("data-ShippingName");
    var mobile = item.attr("data-Mobile");
    var post = item.attr("data-Post");
    var provincialAreas = item.attr("data-ProvincialAreas");
    var address = item.attr("data-Address");

    var jsonStr = '{"ID":"' + id + '","ShippingName":"' + shippingName + '","Mobile":"' + mobile + '","Post":"' + post + '","ProvincialAreas":"' + provincialAreas + '","Address":"' + address + '"}';
    util.setCookie('_SelShippingAddress', jsonStr, $CookieExpiresDays, '', $CookieCommonDomain);
    //var reAddress = util.getCookie("_ShippingCallbackUrl");
    //if (!util.isNullOrEmpty(reAddress)) {
    //    app.gotoPage(reAddress);
    //} else {
    //    app.backPage();
    //}
    app.backPage();
    //var reAddress = document.referrer;
    //if (util.isNullOrEmpty(reAddress))
    //{
    //    reAddress = util.getCookie('_ReAddress');
    //}
    //app.gotoPage(reAddress);
});