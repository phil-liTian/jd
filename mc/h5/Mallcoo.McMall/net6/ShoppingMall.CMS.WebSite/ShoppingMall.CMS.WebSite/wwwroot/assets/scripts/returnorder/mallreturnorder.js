var Order = function () {
    var _pageIndex = 1;
    //获取分页列表
    var getOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        _pageIndex = postData.PageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallReturnOrder/ReturnOrders",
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
            },
            error: function (res) {
            }
        });
    }

    var returnd = function (id) {
        $.ajax({
            type: "POST",
            url: "/MallReturnOrder/Return/" + id,
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    App.showTips("退款成功", 2500, function () {
                        getOrderList(_pageIndex);
                    });
                }
            },
            error: function (res) {
            }
        });
    }

    //审核通过
    var approve = function (id, mallId, showSpecTips) {
        var msg = "确认要审核通过吗？";
        if (showSpecTips == 1) {
            msg += "<br/> <div style='color:#609ffe;font-size:12px;margin-top: 5px;'>友情提示：退款后会同步撤销核销优惠券，券撤销核销后依然会触发发券业务（如团购）的过期自动退，请知悉</div>";
        }
        App.showConfirm({
            msg: msg, yesBtnShow: true, yesBtnCallback: function () {
                approveAjax(id, false);
            }, cancelBtnShow: true
        });
    }

    //审核通过ajax
    var approveAjax = function (id, isForce) {
        var mallID = $("#MallID").val();
        $.ajax({
            type: "POST",
            url: "/MallReturnOrder/Approve?id=" + id + "&isForce=" + isForce + "&mallId=" + mallID,
            success: function (res) {
                if (res.AlertMessage) {
                    App.showConfirm({
                        msg: res.AlertMessage, yesBtnShow: true, yesBtnText: "退款审核通过", yesBtnCallback: function () {
                            approveAjax(id, true);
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
    var approveReset = function (id) {
        var mallID = $("#MallID").val();
        App.showConfirm({
            msg: "确认重置到未审核状态吗？", yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    url: "/MallReturnOrder/ApproveReset/" + id + "?mallId=" + mallID,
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
    var delivered = function (id) {
        var mallID = $("#MallID").val();
        App.showConfirm({
            msg: "确认退款给买家吗？", yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    url: "/MallReturnOrder/Delivered/" + id + "?mallID=" + mallID,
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
            url: "/MallReturnOrder/Reject/" + id + "?mallID=" + _mallID,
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
    }


    return {
        init: function () {
            handleOrder();
            getOrderList();
        },
        getOrderList: getOrderList,
        returnd: returnd,
        approve: approve,
        delivered: delivered,
        approveReset: approveReset,
        reject: reject
    };

}();