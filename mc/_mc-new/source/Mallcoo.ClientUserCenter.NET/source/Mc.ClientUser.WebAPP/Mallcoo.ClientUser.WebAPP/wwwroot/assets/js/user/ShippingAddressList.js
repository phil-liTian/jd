
var DelShippingAddressURL = $SiteDomain_API + 'user/DelShippingAddress'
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

                    $(".editbtns .del").click(function () {
                        var that = $(this);
                        var id = $(this).parents(".item").attr("data-ID");
                        ui_ctrl.mcDialog("确认删除此地址吗？", "确认删除", function () {
                            invokeAPI(DelShippingAddressURL, { ID: id }, {
                                successCallback: function (res) {
                                    if (res.m == 1 && res != null) {
                                        that.parents(".item").remove();
                                        var address = util.getCookie("_SelShippingAddress");
                                        var addressobj = JSON.parse(address);
                                        if (!util.isNullOrEmpty(address)&&addressobj!=null&&addressobj.ID==id)
                                        {
                                            util.delCookie("_SelShippingAddress", "", $CookieCommonDomain);
                                        }
                                    }
                                },
                                errorCallback: function (res) {
                                    ui_ctrl.showError(errMsg(res.e));
                                }
                            });
                        }, "取消", function () { });
                    });

                    $(".editbtns .edit").click(function () {
                        var id = $(this).parents(".item").attr("data-ID");
                        app.gotoPage($domain + $mid + "/ShippingAddressSubmit?id=" + id);
                    });
                }
            }
        },
        errorCallback: function (res) {
            ui_ctrl.showError(errMsg(res.e));
        }
    });
};

var delShippingAddres = function (id) {
    invokeAPI(DelShippingAddressURL, { ID: id }, {
        successCallback: function (res) {
            if (res.m == 1 && res != null && res.d != null) {
                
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

