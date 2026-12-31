//满赠参与结果页

var info = {
    //查看赠品详情
    btn_detail: function () {
        var url = $SiteDomain + $mid + "/order/Detail?id=" + id;
        app.gotoPage(url);
        
    },
    //查看其他满赠
    btn_otherIC: function () {
        var url = $SiteDomain + $mid + "/IncentiveInfo/index";
        app.gotoPage(url);
    },
    //
    htmlChange: function () {
        //订单已完全下单成功
        if (isSuccess == 1) {
            info.setTip("tipsuc", "恭喜您参与成功");
        }
        else {
            //获取订单状态（为了支持用户在“提交订单中”手动刷新页面时，状态会变）
            info.getOrderState();
        }
    },
    //获取当前订单状态
    getOrderState: function () {
        var postData = {
            MallID: $mid,
            OrderID: id
        };
        invokeAPI($SiteDomain_API + "order/GetOrderStateByID", postData, {
            successCallback: function (res) {
                if (res.d.OrderState == 1) {
                    info.setTip("tipsuc", "恭喜您参与成功");
                }
                else if (res.d.OrderState == 2 || res.d.OrderState == 3) {
                    info.setTip("tipProcessing", "提交处理中");
                }
                else if (res.d.OrderState == 4) {
                    info.setTip("tipfail", "参与失败");
                }
            }
        });
    },
    //根据不同状态设置不同提示信息
    setTip: function (addCls, title) {
        var i = $("#i_tip");
        var p = $("#p_tip");
        i.removeClass("tipProcessing").removeClass("tipsuc").removeClass("tipfail").addClass(addCls);
        i.removeAttr("style");
        p.html(title);
    },
    initData: function () {
        info.htmlChange();
    },
    initEvent: function () {
        //查看赠品详情
        $(document).tapDelegate("#btn_detail", function () {
            info.btn_detail();
        });

        //查看其他满赠
        $(document).tapDelegate("#btn_otherIC", function () {
            info.btn_otherIC();
        });
    }
}