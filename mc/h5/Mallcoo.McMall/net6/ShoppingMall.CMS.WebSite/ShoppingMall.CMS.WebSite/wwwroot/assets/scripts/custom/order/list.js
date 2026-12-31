
var _pageIndex = 1;
var List = function () {
    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/CustomOrder/ListView";
        _pageIndex = pageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    var isSubmit = false;
    var confirmRemit = function (mallId, orderTradeId) {
        App.showConfirm({
            msg: "确定已收到用户打款？由于线下转账涉及资金金额较大，建议仔细与用户核对打款账户和转账金额后再确认。", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                if (isSubmit) {
                    App.showTips("正在提交中，请勿重复点击");
                    return;
                }
                isSubmit = true;

                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: {
                        mallId,
                        orderTradeId
                    },
                    url: "/CustomOrder/ConfirmRemit",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code == 1) {
                            App.showTips("确认收款成功");
                        } else {
                            App.showTips("确认收款失败：" + res.Message);
                        }
                        isSubmit = false;
                        getList(_pageIndex);
                    },
                    error: function (res) {
                        isSubmit = false;
                        App.unblockUI(pageContent);
                    }
                });
            }, cancelBtnShow: true
        })
      
    }

    var orderCancel = function (mallId, orderTradeId) {
        App.showConfirm({
            msg: "确定取消该笔交易订单？取消前建议核实客户是否已完成打款。", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                if (isSubmit) {
                    App.showTips("正在提交中，请勿重复点击");
                    return;
                }
                isSubmit = true;

                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: {
                        mallId,
                        orderTradeId
                    },
                    url: "/CustomOrder/OrderCancel",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code == 1) {
                            App.showTips("订单取消成功");
                        } else {
                            App.showTips("订单取消失败：" + res.Message);
                        }
                        isSubmit = false;
                        getList(_pageIndex);
                    },
                    error: function (res) {
                        isSubmit = false;
                        App.unblockUI(pageContent);
                    }
                });
            }, cancelBtnShow: true
        })

    }
    var handle = function () {

        $("#btnSearch").click(function () {
            getList();
        });

        $('#StartTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#StartTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#EndTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#EndTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#OrderStartTime,#OrderEndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    }
    var clearTime = function (id) {
        $("#" + id).val("");
    }
    var orderRemark = function (orderid,e) {
        var note = $(e).siblings(".txtNote").val();
        $("#OrderNoteOrderId").val(orderid);
        $("#TxtOrderNote").val(note);
        $("#orderNote").modal("show");
    }
    var saveNote = function () {
        var orderid=  $("#OrderNoteOrderId").val();
        var note = $("#TxtOrderNote").val();
        if (!note) {
            App.showTips("请输入备注信息");
            return;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            COrderID: orderid,
            Note: note
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CustomOrder/SaveOrderNote",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    App.showTips("保存成功")
                    $("#orderNote").modal("hide");
                    getList(_pageIndex);
                } else {
                    App.showTips("保存失败：" + res.Message)
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    var returnDeposit = function (cOrderId) {
        var data = {
            cOrderId: cOrderId,
            mallId: mallId
        }
        App.showConfirm({
            msg: "确定退还押金？请确保品鉴箱已经由经销商退回", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: data,
                    url: "/CustomOrder/ReturnDeposit",
                    success: function (res) {
                        if (res.Code == 1) {
                            App.showTips("操作成功：请稍后查看",);
                            getList(_pageIndex);
                        } else {
                            App.showTips("操作失败：" + res.Message, 2000);
                        }
                        App.unblockUI(pageContent);
                    },
                    error: function (res) {
                    }
                });
            }, cancelBtnShow: true
        })
    }
    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
            window.confirmRemit = confirmRemit;
            window.orderCancel = orderCancel;
            window.orderRemark = orderRemark;
            window.saveNote = saveNote;
            window.returnDeposit = returnDeposit;
        },
        getList: getList,
        clearTime: clearTime,
    };
}();