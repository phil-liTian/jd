var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "OnTrialProductId=" + $('#OnTrialProductId').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&orderStatus=" + $('#Status').val();
        rqData += "&mobile=" + $('#mobile').val();
        rqData += "&CardNo=" + $('#CardNo').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/THGC/OnTrialOrderListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var doReturnOrder = function (orderid, UseStatus) {
        var pageContent = $('#list').closest('.portlet');
        rqData = {
            mallid: $('#MallID').val(),
            OrderId: orderid,
            UseStatus: UseStatus
        }
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/THGC/ReturnProduct",
            success: function (res) {
                console.info(res)
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('退货成功', 700, function () {
                        searchData()
                    });
                } else {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }

    var ReturnOrder = function (id,orderno) {

        if (confirm("确定为编号为：" + orderno+"的订单退货吗？")) {
            var pageContent = $('#list').closest('.portlet');
            rqData = {
                mallid: $('#MallID').val(),
                OrderId: id
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/THGC/checkOrderCoupon",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        if (res.UseStatus) {
                            if (confirm("订单：" + orderno + "试用券已使用，确定回收并执行退货吗？")) {
                                doReturnOrder(id, res.UseStatus)
                            }
                        } else {
                            doReturnOrder(id, res.UseStatus)
                        }
                        //App.showTips('删除成功', 700, function () {
                        //    searchData()
                        //});
                    } else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }

    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData()
        });
        $("#btndownload").click(function () {
            var rqData = "OnTrialProductId=" + $('#OnTrialProductId').val();
            rqData += "&mallId=" + $('#MallID').val();
            rqData += "&orderStatus=" + $('#Status').val();
            rqData += "&mobile=" + $('#mobile').val();
            rqData += "&CardNo=" + $('#CardNo').val();
            window.open("/THGC/OnTrialOrderListDownLoad?" + rqData)
        })
    }
    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData,
        ReturnOrder: ReturnOrder
    };
}();