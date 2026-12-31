/// <autosync enabled="true" />
/// <reference path="~/assets_v2/js/_references.js" />
/// <reference path="../app.js" />

(function ($) {
    function GetShopList() {
        var data = {
            lat: app.deviceInfo.latitude,
            lon: app.deviceInfo.longitude
        }
        invokeAPIAsync("/Shop/GetShopList", data, true, "post",
            function (res) {
                var shopListHtml = shopListTemp.render({ shopList: res.d.SohpSModelList });
                $("#div_ShopList").html(shopListHtml);
            }
        )
    }

    function ShopList() {
        this.init = function () {
            //初始化并显示商户列表
            GetShopList();
        };
        this.action = function () {

        };
    }

    window.shoplist = new ShopList;

})(Zepto || jQuery);