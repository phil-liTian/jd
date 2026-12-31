var List = function () {

    //获取分页列表
    var getRefundOrderList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var promotionID = $("#PromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.unblockUI(pageContent);
            App.showTips("活动ID格式不正确");

            return false;
        }

        if ($("#RefundTime").val() == "") {
            App.unblockUI(pageContent);
            App.showTips("退款时间不能为空");
            return false;
        }

        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#RefundTime").val().split('~')[0],
            endTime: $("#RefundTime").val().split('~')[1],
            refundOrderNo: $.trim($("#RefundOrderNo").val()),
            mobile: $.trim($("#Mobile").val()),
            //promotionPayChanel: $("#PromotionPayChanel").val(),
            promotionRefundOrderStatus: $("#PromotionRefundOrderStatus").val(),
            promotionID: $.trim(promotionID),
            promotionName: $.trim($("#PromotionName").val()),
            orderNo: $("#OrderNo").val(),
            organizer: $("#Organizer").val(),
            organizerName: $("#OrganizerName").val(),
            //selType: $("#selType").val(),
            jsFunc: "getRefundOrderList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 20//App.PageSize
        };
        if ($("#PromotionRefundOrderStatus").val() == "30")
        {
            postData.selType = $("#selType").val();
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/hui/Activity/RefundOrderListView",
            success: function (res) {
                App.unblockUI(pageContent);

                // 处理不同格式的响应数据
                if (res && res.success && res.d && res.d.data) {
                    // JSON格式数据，使用renderRefundOrderTable渲染
                    var tableHtml = renderRefundOrderTable(res);
                    $('#divList').html(tableHtml);
                } else if (typeof res === 'string' && res != "") {
                    // HTML格式数据，直接显示（兼容旧格式）
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();

                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }


    var showRefundOrderLog = function (refundOrderNo) {

        var postData = {
            refundOrderNo: refundOrderNo
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/hui/Activity/RefundOrderLogListView",
            success: function (res) {
                // 使用新的渲染函数处理响应数据
                if (typeof renderRefundOrderLogTable === 'function') {
                    renderRefundOrderLogTable(res);
                } else {
                    // 兼容旧格式，直接显示HTML
                    if (res != null && res != "") {
                        $('#divLogList').html(res);
                    } else {
                        $('#divLogList').html("暂无数据");
                    }
                }

                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

        $('#divRefundOrderLog').modal('show');
    }

    //导出订单
    var exportRefundOrder = function () {

        var promotionID = $("#PromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.showTips("活动ID格式不正确");

            return false;
        }

        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#RefundTime").val().split('~')[0],
            endTime: $("#RefundTime").val().split('~')[1],
            refundOrderNo: $.trim($("#RefundOrderNo").val()),
            orderNo: $("#OrderNo").val(),
            mobile: $.trim($("#Mobile").val()),
            //promotionPayChanel: $("#PromotionPayChanel").val(),
            promotionRefundOrderStatus: $("#PromotionRefundOrderStatus").val(),
            promotionID: $.trim(promotionID),
            promotionName: $.trim($("#PromotionName").val()),
            organizer: $("#Organizer").val(),
            organizerName: $("#OrganizerName").val(),
        };
        if ($("#PromotionRefundOrderStatus").val() == "30") {
            postData.selType = $("#selType").val();
        }

        var rqData = "mallID=" + postData.mallID;
        if (postData.startTime != '') { rqData += "&startTime=" + postData.startTime; }
        if (postData.endTime != '') { rqData += "&endTime=" + postData.endTime; }
        if (postData.refundOrderNo != '') { rqData += "&refundOrderNo=" + postData.refundOrderNo; }
        if (postData.mobile != '') { rqData += "&mobile=" + postData.mobile; }
        //if (postData.promotionPayChanel != '') { rqData += "&promotionPayChanel=" + postData.promotionPayChanel; }
        if (postData.promotionRefundOrderStatus != '') { rqData += "&promotionRefundOrderStatus=" + postData.promotionRefundOrderStatus; }
        if (postData.promotionID != '') { rqData += "&promotionID=" + postData.promotionID; }
        if (postData.promotionName != '') { rqData += "&promotionName=" + postData.promotionName; }
        if (postData.selType != '') { rqData += "&selType=" + postData.selType; }
        location.href = "/a/hui/Activity/ExportRefundOrder?" + rqData;
    }


    var handleList = function () {

        loadDateRange($("#RefundTime"));

        $("#btnSearch").click(function () {
            getRefundOrderList();
        });
    }


    /*验证正整数*/
    var myint = function (value) {
        var reg = /^[1-9]\d*$/;
        return reg.test(value);
    };

    var loadDateRange = function (obj) {
        // 获取当前日期和一个月前的日期
        var endDate = new Date();
        var startDate = new Date();
        startDate.setMonth(startDate.getMonth() - 1);

        $(obj).daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
            "startDate": startDate,
            "endDate": endDate
        });
        

        $(obj).on('apply.daterangepicker', function (ev, picker) {
            var v_startTime = picker.startDate._d.dateAdd('y', 1);
            if (v_startTime < picker.endDate._d) {
                App.showTips("抱歉，时间选择周期不能超过1年");
                return;
            } else {
                picker.startDate._d.dateAdd('y', -1);
                var startStr = picker.startDate.format('YYYY-MM-DD');
                var endStr = picker.endDate.format('YYYY-MM-DD');
                $(this).val(startStr + ' ~ ' + endStr);
            }
            
            // 设置初始显示值
            if (!$(this).val()) {
                var startStr = picker.startDate.format('YYYY-MM-DD');
                var endStr = picker.endDate.format('YYYY-MM-DD');
                $(this).val(startStr + ' ~ ' + endStr);
            }
        });

        $(obj).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }


    /**
     手动退款
    */
    var retreatMoney = function (id, mid) {
        $("#spTipsContent").html("确定退还当前用户已支付的金额吗？");
        $("#divPromotionTips").modal('show');
        //增加提示
        $("#btnSure").unbind().bind('click', function () {
            var postData = {
                ids: id,
                mallID: $("#mallID").val(),
                type: 1
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Activity/RetreatGoods",
                success: function (res) {
                    $("#divPromotionTips").modal('hide');
                    getRefundOrderList();
                    if (res.success) {
                        App.showTips(res.mess);
                        //if (res.allSuccess) {
                        //    //全部成功
                        //    App.showTips(res.mess);
                        //} else {
                        //    //部分成功
                        //    App.showTips("部分成功");
                        //}
                    } else {
                        //失败
                        App.showTips(res.mess);
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html("手动退款异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    };

    /**
     手动退积分
    */
    var retreatBonus = function (id, mid) {
        $("#spTipsContent").html("确定退还当前用户已支付的积分吗？");
        $("#divPromotionTips").modal('show');
        //增加提示
        $("#btnSure").unbind().bind('click', function () {
            var postData = {
                ids: id,
                mallID: $("#mallID").val(),
                type: 2
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Activity/RetreatGoods",
                success: function (res) {
                    $("#divPromotionTips").modal('hide');
                    getRefundOrderList();
                    if (res.success) {
                        App.showTips(res.mess);
                        //if (res.allSuccess) {
                        //    //全部成功
                        //    App.showTips(res.mess);
                        //} else {
                        //    //部分成功
                        //    App.showTips("部分成功");
                        //}
                    } else {
                        //失败
                        App.showTips(res.mess);
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html("手动退还积分异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    };

    /**
     退单状态变更 若退单状态选择的是退单失败 则增加一个 查询那个的退还失败(全部、金额、积分)
    */
    var refundOrderStateChange = function () {
        if ($("#PromotionRefundOrderStatus").val() == "30") {
            //选择了退还失败
            $("#selType").show();
        } else {
            //其他
            $("#selType").val("");
            $("#selType").hide();
        }
    };
    /**
     * 退款审核同意
     * */
    var agreeOrder = function (id,orderId,activityId) {
        $("#spTipsContent").html("确定退款审核通过？");
        $("#divPromotionTips").modal('show');
        //增加提示
        $("#btnSure").unbind().bind('click', function () {
            var postData = {
                ids: id,
                mallID: $("#mallID").val(),
                type: 3,
                orderId: orderId,
                activityId: activityId
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Activity/RetreatGoods",
                success: function (res) {
                    $("#divPromotionTips").modal('hide');
                    getRefundOrderList();
                    if (res.success) {
                        App.showTips(res.mess);
                    } else {
                        App.showTips(res.mess);
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html("退款审核同意异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    };
    /**
     * 退款审核驳回
     * */
    var rejectOrder = function (id,orderId,activityId) {
        $("#txtRefundReason").val("");
        $("#divRefundTips").modal('show');
        $("#btnRejectSure").unbind().bind('click', function () {
            var rejectReason = $("#txtRefundReason").val();
            if (rejectReason == "") {
                App.showTips("请输入驳回原因");
                return;
            }
            var postData = {
                ids: id,
                mallID: $("#mallID").val(),
                type: 4,
                orderId: orderId,
                activityId: activityId,
                rejectReason: rejectReason
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Activity/RetreatGoods",
                success: function (res) {
                    $("#divRefundTips").modal('hide');
                    getRefundOrderList();
                    if (res.success) {
                        App.showTips(res.mess);
                    } else {
                        App.showTips(res.mess);
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html("退款审核驳回异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    };
    /**
     * 手动重试
     * */
    var repeatOrder = function (id,orderId,activityId) {
        $("#spTipsContent").html("确定手动重试？");
        $("#divPromotionTips").modal('show');
        //增加提示
        $("#btnSure").unbind().bind('click', function () {
            var postData = {
                ids: id,
                mallID: $("#mallID").val(),
                type: 5,
                orderId: orderId,
                activityId: activityId
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Activity/RetreatGoods",
                success: function (res) {
                    $("#divPromotionTips").modal('hide');
                    getRefundOrderList();
                    if (res.success) {
                        App.showTips(res.mess);
                    } else {
                        App.showTips(res.mess);
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html("手动重试异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    };

    return {
        init: function () {
            handleList();
            // 初始化时设置默认时间范围为最近一个月
            var endDate = new Date();
            var startDate = new Date();
            startDate.setMonth(startDate.getMonth() - 1);
            
            // 使用moment.js格式化日期（项目中已引入）
            var startStr = moment(startDate).format('YYYY-MM-DD');
            var endStr = moment(endDate).format('YYYY-MM-DD');
            $("#RefundTime").val(startStr + ' ~ ' + endStr);
            getRefundOrderList()
        },
        getRefundOrderList: getRefundOrderList,
        retreatMoney: retreatMoney,
        retreatBonus: retreatBonus,
        refundOrderStateChange: refundOrderStateChange,
        agreeOrder: agreeOrder,
        rejectOrder: rejectOrder,
        repeatOrder: repeatOrder,
        showRefundOrderLog
    };
}();