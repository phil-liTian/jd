var CouponVerify = function () {
    var getCouponList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange("/Order/DeliveryCoupons"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    $("#divList").html(res);
                }
            },
            error: function (res) {

            }
        });
    }

    //显示券对应订单详情
    var getOrderdetail = function () {
        $.ajax({
            type: "POST",
            data: $("#formCouponVerify").ToMVCData(),
            url: urlChange("/Order/DeliveryDetail"),
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    $("#divOrderDetail").html(res);
                    $('#divOrderDetail').modal('show');
                }
            },
            error: function (res) {

            }
        });
    }


    var handleEdit = function () {
        $('#btnSearch').click(function () {
            getCouponList();
        });

        $('#btnSearchOrderDetail').click(function () {
            getOrderdetail();
        });

        //验证相关
        $('#VCode').focus();

    }

    var getLogs = function (orderID, orderDetailID) {
        $.ajax({
            type: "POST",
            data: { orderID, orderDetailID, mallId },
            url: urlChange("/Order/DeliveryLog"),
            success: function (res) {
                $("#divDeliveryLog").html(res);
                $('#divDeliveryLog').modal('show');

            },
            error: function (res) {

            }
        });
    }

    return {
        init: function () {
            handleEdit();
            getCouponList();
            window.getOrderdetail = getOrderdetail;
            window.getLogs = getLogs;
        },
        getCouponList: getCouponList,
    };

}();