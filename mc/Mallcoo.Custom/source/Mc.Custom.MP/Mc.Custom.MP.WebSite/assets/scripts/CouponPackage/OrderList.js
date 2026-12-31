var List = function () {
    //获取分页列表
    var getOrderList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            sendCouponStatus: $("#SendCouponStatus").val(),
            payOrderStatus: $("#PayOrderStatus").val(),
            uid: $("#UID").val(),
            ruleID: $("#RuleID").val(),
            mobile: $("#Mobile").val(),
            name: $("#Name").val(),
            jsFunc: "List.getOrderList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var effectiveTime = $('#EffectiveTime').val()
        if (effectiveTime) {
            var times = effectiveTime.split("~")
            postData.begin = $.trim(times[0]) + " 00:00:00"
            postData.end = $.trim(times[1]) + " 23:59:59"
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CouponPackage/OrderListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    handleFancybox();

                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }

    var Initial = function () {
        $('#EffectiveTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().add(-1, 'days').format('YYYY-MM-DD')],
                '上周': [moment().add(-6, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '当月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
            },
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#EffectiveTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#EffectiveTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $('#EffectiveTime').val('');

        $('#btnSearch').click(function () {
            getOrderList();
        });
    }

    var reSendCoupon = function (id,mid) {
        if (confirm("确定重试发券吗?")) {
            $.ajax({
                url: "/CouponPackage/ReSendCoupon",
                type: "POST",
                data: { id: id,mallid:mid},
                success: function (res) {
                    if (res.success) {
                        App.showTips('发券成功', 1500, function () {
                            getOrderList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    //导出
    var exportOrderList = function () {
        var rqData = "mallId=" + $('#mallID').val();
        rqData += "&sendCouponStatus=" + $('#SendCouponStatus').val();
        rqData += "&payOrderStatus=" + $('#PayOrderStatus').val();
        rqData += "&uid=" + $('#UID').val();
        rqData += "&mobile=" + $("#Mobile").val();
        rqData += "&name=" + $("#Name").val();
        rqData += "&ruleID=" + $("#RuleID").val();
        rqData += "&" + Math.random();
        location.href = "/CouponPackage/ExportOrderList?" + rqData;
    }


    // Handles Image Preview using jQuery Fancybox plugin
    var handleFancybox = function () {
        if (!jQuery.fancybox) {
            return;
        }

        if (jQuery(".fancybox-button").size() > 0) {
            jQuery(".fancybox-button").fancybox({
                groupAttr: 'data-rel',
                prevEffect: 'none',
                nextEffect: 'none',
                closeBtn: true,
                helpers: {
                    title: {
                        type: 'inside'
                    }
                }
            });
        }
    }

    var showLog = function (id, mid) {
        $.ajax({
            type: "POST",
            data: { id: id, mallid: mid },
            url: "/CouponPackage/LogView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#divLogList').html(res);
                    $("#divLog").modal("show")
                } 
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }


    return {
        init: function () {
            getOrderList();
            Initial();
            handleFancybox(); // handle fancy box

        },
        getOrderList: getOrderList,
        exportOrderList: exportOrderList,
        reSendCoupon: reSendCoupon,
        showLog: showLog
    };

}();