var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var promotionID = $("#PromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.unblockUI(pageContent);
            App.showTips("活动ID格式不正确");

            return false;
        }
        if ($("#OrderTime").val() == "") {
            App.unblockUI(pageContent);
            App.showTips("下单时间不能为空");
            return false;
        }

        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#OrderTime").val().split('~')[0],
            endTime: $("#OrderTime").val().split('~')[1],
            orderNo: $.trim($("#OrderNo").val()),
            mobile: $.trim($("#Mobile").val()),
            promotionPayChanel: $("#PromotionPayChanel").val(),
            promotionOrderStatus: $("#PromotionOrderStatus").val(),
            promotionSignStatus: $("#PromotionSignStatus").val(),
            promotionID: $.trim(promotionID),
            promotionName: $.trim($("#PromotionName").val()),
            promotionCouponStatus: $("#PromotionCouponStatus").val(),
            promotionRefundStatus: $("#PromotionRefundStatus").val(),
            organizer: $("#Organizer").val(),
            organizerName: $("#OrganizerName").val(),
            jsFunc: "getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 20//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Activity/OrderListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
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


    var showOrderLog = function (orderNo) {

        var postData = {
            orderNo: orderNo,
            mallID: Tools.GetParam("mallid")
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Activity/OrderLogListView",
            success: function (res) {

                if (res != null && res != "") {
                    $('#divLogList').html(res);
                } else {
                    $('#divLogList').html("暂无数据");
                }

                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

        $('#divOrderLog').modal('show');
    }

    //导出订单
    var exportOrder = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var promotionID = $("#PromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.showTips("活动ID格式不正确");

            return false;
        }
        if ($("#OrderTime").val() == "") {
            App.showTips("下单时间不能为空");
            return false;
        }

        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#OrderTime").val().split('~')[0],
            endTime: $("#OrderTime").val().split('~')[1],
            orderNo: $.trim($("#OrderNo").val()),
            mobile: $.trim($("#Mobile").val()),
            promotionPayChanel: $("#PromotionPayChanel").val(),
            promotionOrderStatus: $("#PromotionOrderStatus").val(),
            promotionSignStatus: $("#PromotionSignStatus").val(),
            promotionID: $.trim(promotionID),
            promotionName: $.trim($("#PromotionName").val()),
            promotionCouponStatus: $("#PromotionCouponStatus").val(),
            promotionRefundStatus: $("#PromotionRefundStatus").val(),
            organizer: $("#Organizer").val(),
            organizerName: $("#OrganizerName").val(),
        };

        //var rqData = "mallID=" + postData.mallID;
        //if (postData.startTime != '') { rqData += "&startTime=" + postData.startTime; }
        //if (postData.endTime != '') { rqData += "&endTime=" + postData.endTime; }
        //if (postData.orderNo != '') { rqData += "&orderNo=" + postData.orderNo; }
        //if (postData.mobile != '') { rqData += "&mobile=" + postData.mobile; }
        //if (postData.promotionPayChanel != '') { rqData += "&promotionPayChanel=" + postData.promotionPayChanel; }
        //if (postData.promotionOrderStatus != '') { rqData += "&promotionOrderStatus=" + postData.promotionOrderStatus; }
        //if (postData.promotionSignStatus != '') { rqData += "&promotionSignStatus=" + postData.promotionSignStatus; }
        //if (postData.promotionID != '') { rqData += "&promotionID=" + postData.promotionID; }
        //if (postData.promotionName != '') { rqData += "&promotionName=" + postData.promotionName; }
        //if (postData.promotionCouponStatus != '') { rqData += "&promotionCouponStatus=" + postData.promotionCouponStatus; }

        //location.href = "/Activity/ExportOrder?" + rqData;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Activity/ExportOrderList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    showTipsMess(res.mess);
                } else {
                    $("#downLoadUrlDiv").hide();
                    $("#divMPMsg").html(res.mess);
                    $('#divMpConfirm').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("导出异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    }
    //显示提示信息
    var showTipsMess = function (mess) {
        $("#downLoadUrlDiv").show();
        $("#divMPMsg").html(mess);
        $("#divMpConfirm").modal('show');
    };

    var handleList = function () {
        if (!!Tools.GetParam("mobile")) {
            $("#Mobile").val(Tools.GetParam("mobile"));
        }
        loadDateRange($("#OrderTime"));

        $("#btnSearch").click(function () {
            getList();
        });
    }


    /*验证正整数*/
    var myint = function (value) {
        var reg = /^[1-9]\d*$/;
        return reg.test(value);
    };

    var loadDateRange = function (obj) {

        $(obj).daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }//,
            //"startDate": new Date(),
            //"endDate": new Date(),
        });


        $(obj).on('apply.daterangepicker', function (ev, picker) {
            var v_startTime = picker.startDate._d.dateAdd('y', 1);
            if (v_startTime < picker.endDate._d) {
                App.showTips("抱歉，时间选择周期不能超过1年");
                return;
            } else {
                picker.startDate._d.dateAdd('y', -1);
                $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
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
    };

    /**
     补券
    */
    var replenishCoupon = function (id, mid) {
        $("#spTipsContent").html("确定补发入场券吗？");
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
                url: "/Activity/ReplenishOrRetreatCoupon",
                success: function (res) {
                    $("#divPromotionTips").modal('hide');
                    if (res.success) {
                        getList(1);
                        App.showTips(res.mess);
                        //if (res.allSuccess) {
                        //    //全部成功
                            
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
                    $("#divPromotionTips").modal('hide');
                    $('#modal_tip_body').html("补券异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });        
    };

    /**
        取消订单
    */
    var cancelOrder = function (id, mid) {
        $("#spTipsContent").html("确定取消订单吗？");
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
                url: "/Activity/ReplenishOrRetreatCoupon",
                success: function (res) {
                    $("#divPromotionTips").modal('hide');
                    if (res.success) {
                        getList(1);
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
                    $('#modal_tip_body').html("取消订单异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    }


    return {
        //main function to initiate the module
        init: function () {
            handleList();
            getList();

            window.getList = getList;
            window.showOrderLog = showOrderLog;
            window.exportOrder = exportOrder;
        },
        replenishCoupon: replenishCoupon,
        cancelOrder: cancelOrder
    };
}();