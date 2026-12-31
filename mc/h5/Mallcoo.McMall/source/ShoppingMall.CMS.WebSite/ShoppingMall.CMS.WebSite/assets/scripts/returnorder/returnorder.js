var Order = function () {
    //获取分页列表
    var isPCL = 0;
    var _pageIndex = 1;
    var getOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        _pageIndex = postData.PageIndex;

        //公共商品库逻辑
        var url = "/ReturnOrder/ReturnOrders";
        if (isPCL == 1)
            url = "/pcl/ReturnOrder/ReturnOrdersForPCL";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
                $(".checkAll").attr("checked", false)
                $(".checkAll").change(function () {
                    $(".refundSelect").attr("checked", $(this).is(":checked"))
                    $(".checkAll").attr("checked", $(this).is(":checked"))
                })
                $("#batchDelivered").click(function () {
                    batchDelivered();
                })
            },
            error: function (res) {
            }
        });
    }
    $('#MallIDs').on('change', function () {
        var mallID = $("#MallIDs").val();
        $("#MallID").val(mallID);
        $("#ShopID").val(0);
        $('#ShopIDs').attr("disabled", "disabled");
        if (mallID > 0) {
            $('#ShopIDs').empty();
            $('#ShopIDs').html("<option value='0'>全部</option>");
            $.ajax({
                type: "POST",
                data: {
                    MallId: mallID
                },
                url: "/Order/GetShops",
                success: function (res) {
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    } else {
                        if (res != null && res.model != "") {
                            for (var i = 0; i < res.model.length; i++) {
                                $('#ShopIDs').append("<option value=" +
                                    res.model[i].ID +
                                    ">" +
                                    res.model[i].Name +
                                    "</option>");
                            }
                            $("#ShopIDs").removeAttr("disabled");
                        }
                    }
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        } else {
            $('#ShopIDs').attr("disabled", "disabled");
        }
    });
    $('#ShopIDs').on('change',
        function () {
            var shopID = $("#ShopIDs").val();
            $("#ShopID").val(shopID);
        });
    //审核通过
    var approve = function (id, mallId, showSpecTips) {
        var msg = "确认要审核通过吗？";
        if (showSpecTips) {
            msg += "<br/> <div style='color:#609ffe;font-size:12px;margin-top: 5px;'>友情提示：退款后会同步撤销核销优惠券，券撤销核销后依然会触发发券业务（如团购）的过期自动退，请知悉</div>";
        }
        App.showConfirm({
            msg: msg, yesBtnShow: true, yesBtnCallback: function () {
                approveAjax(id, mallId, false);
            }, cancelBtnShow: true
        });

    }

    //重新获取商家收货地址
    var regainShopAddress = function (orderID, returnOrderID) {
        $.ajax({
            type: "POST",
            url: "/ReturnOrder/regainShopAddress?orderID=" + orderID + "&returnOrderID=" + returnOrderID + "&mallId=" + $("#MallID").val(),
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 2500, function () {
                        getOrderList(_pageIndex);
                    });
                }
                else {
                    App.showTips(res.Message, 2500);
                }
            },
            error: function (res) {
            }
        });
    }
    //确认退款
    //审核通过ajax
    var approveAjax = function (id, mallId, isForce) {
        var mallID = $("#MallID").val();
        if (!mallID || mallID == "0") {
            mallID = mallId;
        }
        $.ajax({
            type: "POST",
            url: "/ReturnOrder/Approve?id=" + id + "&isForce=" + isForce + "&mallId=" + mallID,
            success: function (res) {
                if (res.AlertMessage) {
                    App.showConfirm({
                        msg: res.AlertMessage, yesBtnShow: true, yesBtnText: "退款审核通过", yesBtnCallback: function () {
                            approveAjax(id, mallId, true);
                        }, cancelBtnShow: true, cancelBtnText: "关闭"
                    });
                }
                else {
                    App.showTips("审核成功", 2500, function () {
                        getOrderList(_pageIndex);
                    });
                }
            },
            error: function (res) {
            }
        });
    };

    //重置审核
    var approveReset = function (id, mallId) {
        var mallID = $("#MallID").val();
        if (!mallID || mallID == "0") {
            mallID = mallId;
        }
        App.showConfirm({
            msg: "确认重置到未审核状态吗？", yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    url: "/ReturnOrder/ApproveReset/" + id + "?mallId=" + mallID,
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("重置审核", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    }
                });
            }, cancelBtnShow: true
        });
    }

    //确认退款
    var delivered = function (id, mallId) {
        var mallID = $("#MallID").val();
        if (!mallID || mallID == "0") {
            mallID = mallId;
        }
        App.showConfirm({
            msg: "确认退款给买家吗？", yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    url: "/ReturnOrder/Delivered/" + id + "?mallID=" + mallID,
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("确认退款", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    }
                });
            }, cancelBtnShow: true
        });
    }
    var _mallID = $("#MallID").val();
    //驳回
    var reject = function () {
        var id = $("#returnid").val();
        var reason = $("#reason").val();
        if (reason == "") {
            App.showTips("请输入驳回原因", 2500);
            return;
        }
        $.ajax({
            type: "POST",
            data: {
                reason: reason
            },
            url: "/ReturnOrder/Reject/" + id + "?mallID=" + _mallID,
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips(res.Message, 2500);
                }
                else {
                    App.showTips(res.Message, 2500, function () {
                        $('#reject').modal('hide');
                        getOrderList(_pageIndex);
                    });
                }
            },
            error: function (res) {
            }
        });
    }

    //退款重试
    var reDelivered = function (id) {
        App.showConfirm({
            msg: "确认重试么？", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    url: "/ReturnOrder/ReDelivered?id=" + id + "&mallId=" + _mallID,
                    success: function (res) {

                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("确认退款", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                        App.unblockUI(pageContent);
                    },
                    error: function (res) {
                    }
                });
            }, cancelBtnShow: true
        });
    }

    //退单标记 弹框
    var orderRemarkModal = function (id) {
        $("#orderRemarkModal").modal("show");
        $("#txtreturnid").val(id);
        $("#txtDealMethod").val("");
        $("#txtDealTime").val("");
    }

    //退单标记 提交
    var orderRemark = function () {
        var returnOrderId = $("#txtreturnid").val();
        var dealMethod = $("#txtDealMethod").val();
        var dealTime = $("#txtDealTime").val();
        if (dealMethod === "" || dealMethod === null) {
            App.showTips("请输入处理方式", 1500);
            return;
        }
        if (dealTime === "" || dealTime === null) {
            App.showTips("请输入处理时间", 1500);
            return;
        }
        var postData = {
            returnOrderId,
            dealMethod,
            dealTime
        }
        var pageContent = $('#orderRemarkModal');
        App.blockUI(pageContent, false);
        $.post("/ReturnOrder/RefundRemark?mallid=" + _mallID, postData, function (res) {
            if (res.Code === 1) {
                App.showTips("操作成功！", 1500);
                $("#orderRemarkModal").modal("hide");
                getOrderList(_pageIndex);
            } else {
                App.showTips(res.Message, 1500);
            }
            App.unblockUI(pageContent);
        })
    }

    //查看标记内容
    var getOrderRemark = function (id) {


        $.post("/ReturnOrder/GetRefundRemark?returnOrderId=" + id, null, function (res) {
            if (res.Code === 1) {
                $("#spanDealMethod").html(res.Data.DealMethod)
                $("#spanReturnTime").html(res.Data.DealTime)
                $("#getOrderRemarkModal").modal("show");
            } else {
                App.showTips(res.Message);
            }
        });
    }

    var flag = true;
    var retry3TPRefund = function (returnOrderId) {
        if (flag) {
            flag = false;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: {
                    returnOrderId: returnOrderId
                },
                url: urlChange("/ReturnOrder/Retry3TPRefund"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    }
                    flag = true;
                    getOrderList(_pageIndex);
                },
                error: function (res) {
                    flag = true;
                }
            });
        }
    }

    //加载数据
    var handleOrder = function () {
        $("#btnSearch").click(function () {
            getOrderList();
        });

        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#ReturnedTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#ReturnedTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        $('#txtDealTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'zh-CN',
            autoclose: true,
        });
        var date = new Date();
        $('#txtDealTime').datetimepicker('setEndDate', date);
    }

    var batchDelivered = function () {
        var ids = [];
        $(".refundSelect:checked").each(function (index, element) {
            ids.push($(element).data("id"))
        })
        if (ids.length === 0) {
            App.showTips("请选择退款单", 1000)
            return;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        App.showConfirm({
            msg: "是否同意对所选退单进行批量退款处理", yesBtnShow: true, yesBtnText: "同意", yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    data: {
                        IdList: ids,
                        MallID: $("#MallID").val()
                    },
                    url: "/ReturnOrder/BatchDelivered/",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code != 1) {
                            App.showTips(res.Message, 2500);
                        }
                        else {
                            App.showTips("批量退款成功", 1500, function () {
                                getOrderList(1);
                            });
                        }
                    },
                    error: function (res) {
                    }
                })
            }, cancelBtnShow: true, cancelBtnText: "再想想", cancelBtnCallback: function () {
                App.unblockUI(pageContent);
            }
        });
    }


    return {
        init: function (_isPCL) {
            isPCL = _isPCL
            handleOrder();
            getOrderList();
        },
        getOrderList: getOrderList,
        reject: reject,
        approve: approve,
        regainShopAddress: regainShopAddress,
        delivered: delivered,
        reDelivered: reDelivered,
        approveReset: approveReset,
        retry3TPRefund: retry3TPRefund,
        orderRemarkModal: orderRemarkModal,
        orderRemark: orderRemark,
        getOrderRemark: getOrderRemark
        //returnd: returnd
    };

}();