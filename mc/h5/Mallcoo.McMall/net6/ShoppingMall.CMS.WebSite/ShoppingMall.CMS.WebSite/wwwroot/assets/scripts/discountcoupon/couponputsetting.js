var putsetting = function () {
    var getList = function (index) {
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);
        var postData = {
            mallID: mallId,
            CouponName: $("#CouponName").val(),
            CouponCode: $("#CouponCode").val(),
            pageIndex: index,
            pageSize: 10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PromotionCoupon/CouponPutSettingView?mallId=" + mallId,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                $('.tooltips').tooltip();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    }
    var confirmRecive = function (item, index) {
        var total = $(".receiveTotal_" + index).val();
        var perGetLimit = $(".perGetLimit_" + index).val();
        var dailyPerGetLimit = $(".dailyPerGetLimit_" + index).val();
        if (total == null || total == "" || parseInt(total) <= 0) {
            App.showTips("请输入正确的投放总量");
            return;
        }
        if (perGetLimit == null || perGetLimit == "" || parseInt(perGetLimit) <= 0) {
            App.showTips("请输入正确的人均领取上限");
            return;
        }
        if (dailyPerGetLimit == null || dailyPerGetLimit == "" || parseInt(dailyPerGetLimit) <= 0) {
            App.showTips("请输入正确的人均每日领取上限");
            return;
        }
        if (parseInt(perGetLimit)< parseInt(dailyPerGetLimit)) {
            App.showTips("人均每日领取上限需小于人均领取上限");
            return;
        }

        if (item.Quantity < total) {
            App.showTips("总投放量不能大于券可用库存");
            return;
        }
        if (item.Quantity < dailyPerGetLimit) {
            App.showTips("人均每日领取上限不能大于券可用库存");
            return;
        }
        if (item.Quantity < perGetLimit) {
            App.showTips("人均领取上限不能大于券可用库存");
            return;
        }
        App.showConfirm({
            msg: "是否确认投放", yesBtnShow: true, yesBtnText: "确定", yesBtnCallback: function () {
                var receiveLimitList = [
                    {
                        ReceiveLimitType: 1,
                        Quantity: perGetLimit
                    },
                    {
                        ReceiveLimitType: 2,
                        Quantity: dailyPerGetLimit
                    }
                ];
                var param = {
                    Type: 1,
                    MallId: item.MallID,
                    DiccountCouponId: item.DiscountCouponID,
                    CouponId: item.CouponID,
                    Id: item.ID,
                    Total: total,
                    ReceiveLimitList: receiveLimitList

                };

                $.ajax({
                    type: "POST",
                    url: "/PromotionCoupon/CouponReceive?mallId=" + mallId,
                    data: param,
                    dataType: "JSON",
                    success: function (res) {
                        if (res.Code == 1 && res.Data) {
                            App.showTips("投放成功");
                            getList(1);
                        } else {
                            App.showTips(res.Message);
                        }
                    }, error: function () {

                    }
                })
            }, cancelBtnShow: true
        });

       
    }

    var cancelRecive = function (item) {
        App.showConfirm({
            msg: "是否确认取消投放", yesBtnShow: true, yesBtnText: "确定", yesBtnCallback: function () {
                var param = {
                    Type: 3,
                    MallId: item.MallId,
                    DiccountCouponId: item.DiscountCouponID,
                    CouponId: item.CouponID,
                    Id: item.ID,
                    Total: item.ReceiveTotal,
                    ReceiveLimitList: item.ReceiveLimitList
                };
                $.ajax({
                    type: "POST",
                    url: "/PromotionCoupon/CouponReceive?mallId=" + mallId,
                    data: param,
                    dataType: "JSON",
                    success: function (res) {
                        if (res.Code == 1 && res.Data) {
                            App.showTips("取消投放成功");
                            getList(1);
                        } else {
                            App.showTips(res.Message);
                        }
                    }, error: function () {

                    }
                })
            }, cancelBtnShow: true
        });
    }
    var updateItem = null;
    var updateType = 0;
    var couponUpdateModal = function (item, type = 0) {
        updateType = type;
        updateItem = item;
        if (type == 0) {
            $("#update_input").val("");
            $("#couponName").html(item.CouponName);
            $("#couponCode").html(item.CouponCode);
            $("#couponCount").html(item.Quantity);
            $("#couponCounted").html(item.ReceiveTotal);
            $("#CouponUpdateModal").modal("show");
        } else if (type == 1) {
            $("#updateLimit_input").val("");
            $("#modal_tips").html("人均领取上限");
            var num = 0;
            for (var i = 0; i < item.ReceiveLimitList.length; i++) {
                if (item.ReceiveLimitList[i].ReceiveLimitType == 1) {
                    num = item.ReceiveLimitList[i].Quantity;
                }
            }
            $("#modal_Quantity").html(num);
            $("#CouponLimitModal").modal("show");
        } else {
            $("#updateLimit_input").val("");
            $("#modal_tips").html("人均每日领取上限");
            var num = 0;
            for (var i = 0; i < item.ReceiveLimitList.length; i++) {
                if (item.ReceiveLimitList[i].ReceiveLimitType == 1) {
                    num = item.ReceiveLimitList[i].Quantity;
                }
            }
            $("#modal_Quantity").html(num);
            $("#CouponLimitModal").modal("show");
        }
    }
    var updateConfirm = function (type = 0) {

        var updateTotal = type == 0 ? $("#update_input").val() : $("#updateLimit_input").val();
        if (type == 0) {
            if (updateTotal == null || updateTotal == "" || parseInt(updateTotal) <= 0) {
                App.showTips("请输入正整数");
                return;
            }
            if (parseInt($("input[name='updateType']:checked").val())>0&&updateItem.Quantity < updateTotal) {
                App.showTips("不能大于券可用库存");
                return;
            }
        } else {
            if (updateTotal == null || updateTotal == "") {
                updateTotal = 0;
            }
            if ( parseInt(updateTotal) <= 0) {
                App.showTips("请输入正整数");
                return;
            }
           
        }
        if (updateType!=0) {
            for (var i = 0; i < updateItem.ReceiveLimitList.length; i++) {
                if (updateItem.ReceiveLimitList[i].ReceiveLimitType == updateType) {
                    updateItem.ReceiveLimitList[i].Quantity = updateTotal;
                }
            }
        }
         
        var param = {
            Type: 2,
            MallId: updateItem.MallID,
            DiccountCouponId: updateItem.DiscountCouponID,
            CouponId: updateItem.CouponID,
            Id: updateItem.ID,
            Total: type == 0 ? updateTotal * parseInt($("input[name='updateType']:checked").val()) : 0,
            Surplus:updateItem.Surplus,
            ReceiveLimitList: updateItem.ReceiveLimitList

        };
        $.ajax({
            type: "POST",
            url: "/PromotionCoupon/CouponReceive?mallId=" + mallId,
            data: param,
            dataType: "JSON",
            success: function (res) {
                if (res.Code == 1 && res.Data) {
                    App.showTips("更新成功");
                    setTimeout(function () {
                    $("#CouponUpdateModal").modal("hide");
                    $("#CouponLimitModal").modal("hide");
                    }, 1000)
                    getList(1);
                } else {
                    App.showTips(res.Message);
                }
            }, error: function () {

            }
        })
    }

    return {
        init: function () {
            getList(1);
            window.getList = getList;
        },
        confirmRecive: confirmRecive,
        cancelRecive: cancelRecive,
        updateConfirm: updateConfirm,
        couponUpdateModal: couponUpdateModal
    }

}();