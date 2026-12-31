/// <autosync enabled="true" />
/// <reference path="../app.js" />

(function ($) {

    //获取并初始化积分兑换的商户列表选择页面
    function InitMallList() {
        var mallListUrl = homeApi + "Mall/GetListByMallID";
        var data = {
            MallID: mallId
        };
        invokeAPIAsync(mallListUrl, data, false, "post",
            function (res) {
                var mallListHtml = mallListTemp.render({ mallList: res.d.MallList });
                $("#div_MallList").html(mallListHtml);
            }, null, null, null, true, true
        )
    }

    function Exchange() {
        this.init = function () {
            //没有获取到来源商场，则让用户选择一个商场去兑换
            //初始化良食局所属集团下除良食局外的所有商场列表
            if (maId <= 0 || maId == mallId) {
                InitMallList();
            }
            else //有来源商场，则直接使用来源商场（不需要用户再去选择商场）
            {
                var maListHtml = maListTemp.render();
                $("#div_MallList").html(maListHtml);
            }
        };
        this.action = function () {

        }
    }

    window.exchange = new Exchange;

})(Zepto || jQuery);