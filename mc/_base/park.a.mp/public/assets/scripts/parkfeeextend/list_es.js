var ParkFeeOrder = function () {
    ////订单状态-异常
    //var parkfeeException = $("#OrderStatus").change(function () {
    //    var state = $(this).val();
    //    if (state == "false") {
    //        $("#Exception").val("-1");
    //        $("#exceptionGroup").fadeIn("slow");
    //        $("#Exception").focus();
    //    }
    //    else {
    //        $("#exceptionGroup").fadeOut("slow");
    //    }
    //});

    var dateTime = function () {
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
            "startDate": moment(),
            "endDate": moment(),
            "opens": 'left',
            "ranges": {
                '今日': [moment().startOf('day'), moment()],
                '昨日': [moment().subtract('days', 1).startOf('day'), moment().subtract('days', 1).endOf('day')],
                '最近7日': [moment().subtract('days', 6), moment()],
                '最近30日': [moment().subtract('days', 29), moment()]
            },
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }


    ////日期判断
    //function DateDiff(startDate, endDate) {
    //    var startTime = (new Date(startDate)).getTime();//传过来的开始时间转换为毫秒
    //    var endTime = (new Date(endDate)).getTime()

    //    if (endTime < startTime) {
    //        alert("结束日期不能小于开始日期!");
    //        return 0;//表示结束日期不能小于开始日期
    //    }
    //    if (parseInt(Math.abs(startTime - endTime) / 1000 / 60 / 60 / 24) > 15) {
    //        alert("只能导出时间跨度为半个月的订单!");
    //        return 1;//大于15天不允许查询
    //    }
    //    return 2;
    //}
    var PageSelect = function () {
        getOrderList(1);
    }

    //查询支付记录分页列表
    var getOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var plateNo = "";
        var barcode = "";
        var keyword = $.trim($("#Keyword").val());
        if (keyword != "") {
            if ($(':radio[name="plateNo"]:checked').val() == "0") {
                plateNo = keyword;
            } else {
                barcode = keyword;
            }
        }

        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#TimeRange").val().split('~')[0],
            endTime: $("#TimeRange").val().split('~')[1],
            //keyword: $.trim($("#Keyword").val()),
            plateNo: plateNo,
            barcode: barcode,
            phoneNo: $.trim($("#phoneNo").val()),
            OrderTradeNo: $.trim($("#OrderTradeNo").val()),
            PaymentPlatformTradeNo: $.trim($("#PaymentPlatformTradeNo").val()),
            FeeID: $.trim($("#FeeID").val()),
            PayChannel: $("#PayChannel").val(),
            PayType: $("#PayType").val(),
            OrderStatus: $("#OrderStatus").val(),
            ParkDiscountStatus: $("#ParkDiscountStatus").val(),
            ParkRefundStatus: $("#ParkRefundStatus").val(),
            ParkOrderStatus: $("#ParkOrderStatus").val(),
            rights: "",
            orderRecords: $("#orderRecords").val(),
            jsFunc: "ParkFeeOrder.getOrderList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: ($("#pageSize_wrap").val() || 20)//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/ListView_ES"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    const mockData = {
                        parkFeeOrderList: res.d.ParkFeeOrderList,
                        dic: res.d.Dic,
                        invoiceSet: res.d.InvoiceSet,
                        pageSize: App.pageSize,
                        totalCount: res.d.TotalCount
                    };

                    // 表格模板
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'list-template',
                        data: mockData,
                    });

                    // 表格分页
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: mockData.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "ParkFeeOrder.getOrderList({0})"
                    });

                    $("tbody tr").click(function () {
                        $("tbody tr").removeClass("tr-hover");
                        $(this).addClass("tr-hover");
                    });


                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
            }
        });
    }







    //订单导出
    var orderExport = function () {
        //////导出前判断
        ////var etime = $("#EndTime").val();
        ////var stime = $("#StartTime").val();
        ////if (DateDiff(stime, etime) != 2)
        ////    return;

        //var rqData = "mallID=" + $("#mallID").val();
        //rqData += "&startTime=" + $("#TimeRange").val().split('~')[0];
        //rqData += "&endTime=" + $("#TimeRange").val().split('~')[1];
        //rqData += "&orderstatus=" + $("#OrderStatus").val();
        //rqData += "&paystatus=" + $("#PayStatus").val();
        //rqData += "&paytype=" + $("#PayType").val();
        //rqData += "&keyword=" + $.trim($("#Keyword").val());
        //rqData += "&orderTradeNo=" + $.trim($("#OrderTradeNo").val());
        //rqData += "&phoneNo=" + $.trim($("#PhoneNo").val());
        //rqData += "&parkID=-1";

        if (DateDiff($("#TimeRange").val().split('~')[0], $("#TimeRange").val().split('~')[1]) != 2)
            return;

        var rqData = "mallID=" + $("#mallID").val();
        rqData += "&startTime=" + $("#TimeRange").val().split('~')[0];
        rqData += "&endTime=" + $("#TimeRange").val().split('~')[1];
        var keyword = $.trim($("#Keyword").val());
        if (keyword != "") {
            if ($(':radio[name="plateNo"]:checked').val() == "0") {
                rqData += "&plateNo=" + keyword;
            } else {
                rqData += "&barcode=" + keyword;
            }
        }
        //rqData += "&keyword=" + $.trim($("#Keyword").val());
        rqData += "&phoneNo=" + $.trim($("#phoneNo").val());
        rqData += "&OrderTradeNo=" + $.trim($("#OrderTradeNo").val());
        rqData += "&PaymentPlatformTradeNo=" + $.trim($("#PaymentPlatformTradeNo").val());
        rqData += "&FeeID=" + $.trim($("#FeeID").val());
        rqData += "&PayChannel=" + $("#PayChannel").val();
        rqData += "&PayType=" + $("#PayType").val();
        rqData += "&OrderStatus=" + $("#OrderStatus").val();
        rqData += "&ParkDiscountStatus=" + $("#ParkDiscountStatus").val();
        rqData += "&ParkRefundStatus=" + $("#ParkRefundStatus").val();
        rqData += "&ParkOrderStatus=" + $("#ParkOrderStatus").val();
        rqData += "&rights=";
        rqData += "&orderRecords=" + $("#orderRecords").val();

        location.href = mpGlobalUtils.createPageRoutePath("/ParkFeeExtend/ParkFeeOrderExport?" + rqData);
    }

    //订单导出（ajax）
    var orderExport_ajax = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var plateNo = "";
        var barcode = "";
        var keyword = $.trim($("#Keyword").val());
        if (keyword != "") {
            if ($(':radio[name="plateNo"]:checked').val() == "0") {
                plateNo = keyword;
            } else {
                barcode = keyword;
            }
        }

        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#TimeRange").val().split('~')[0],
            endTime: $("#TimeRange").val().split('~')[1],
            //keyword: $.trim($("#Keyword").val()),
            plateNo: plateNo,
            barcode: barcode,
            phoneNo: $.trim($("#phoneNo").val()),
            OrderTradeNo: $.trim($("#OrderTradeNo").val()),
            PaymentPlatformTradeNo: $.trim($("#PaymentPlatformTradeNo").val()),
            FeeID: $.trim($("#FeeID").val()),
            PayChannel: $("#PayChannel").val(),
            PayType: $("#PayType").val(),
            OrderStatus: $("#OrderStatus").val(),
            ParkDiscountStatus: $("#ParkDiscountStatus").val(),
            ParkRefundStatus: $("#ParkRefundStatus").val(),
            ParkOrderStatus: $("#ParkOrderStatus").val(),
            rights: "",
            orderRecords: $("#orderRecords").val()
        };
        $.ajax({
            type: "Post",
            data: postData,
            timeout: 10000,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/orderExport_down"),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $('#divConfirm').modal('show');
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            },
            complete: function (XMLHttpRequest, textStatus) {
                console.log(XMLHttpRequest);
                console.log(textStatus);
                App.unblockUI(pageContent);
                if (textStatus != "success") {
                    $("#divMsg").html("请等待一段时间后去下载页面下载");
                    $('#divConfirm').modal('show');
                }
            }
        });
    }

    //下载列表页
    var exportList = function () {
        location.href = mpGlobalUtils.createPageRoutePath("/OrderExport/ExportTaskList?" + "mallID=" + $("#mallID").val() + "&groupId=" + Menu.groupID());
    }

    //var groupOrderExport = function () {

    //    var postData = {
    //        mallID: $("#mallID").val(),
    //        startTime: $("#StartTime").val(),
    //        endTime: $("#EndTime").val(),
    //        status: $("#PayStatus").val(),
    //        keyword: $("#Keyword").val(),
    //        parkID: $("#ParkID").val(),
    //    };

    //    $.ajax({
    //        type: "POST",
    //        data: postData,
    //        url: "/ParkFee/GroupParkFeeOrderExport",
    //        success: function (res) {
    //            if (res != null && res != "") {
    //                App.showTips("已经开始下载，任务ID为：" + res.taskID + "，请去下载中心查看详情", 2500);
    //            } else {
    //                App.showTips("下载失败，请重试", 2500);
    //            }
    //        },
    //        error: function (res) {
    //        }
    //    });
    //}

    var handleOrder = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $("#btnSearch").click(function () {
            getOrderList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }


    //查看订单日志
    var showParkFeeListLog = function (elem, date) {

        var form = $('#formParkFeeOrderLog');
        form.validate().resetForm();
        //editTr = $(elem).parents("tr");
        var ParkFeeOrder = {
            orderTradeNo: elem,
            date: date
        };
        var pageContent = $('#ParkFeeOrderLog');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: ParkFeeOrder,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/LogView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#ParkFeeOrderLog").html(res);
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });

        $('#divParkFeeOrderLog').modal('show');
    }

    var showParkFeeRefund = function (elem) {

        var form = $('#formParkFeeOrderRefund');
        form.validate().resetForm();
        var ParkFeeOrder = {
            orderTradeNo: elem,
        };
        var pageContent = $('#ParkFeeOrderRefund');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: ParkFeeOrder,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/RefundView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#ParkFeeOrderRefund").html(res);
                }
            },
            error: function (res) {
            }
        });

        $('#divParkFeeOrderRefund').modal('show');
    }


    var getBoxCheck = function (id) {
        var $inputs = $(".checkbox-list .checkbox-inline input");
        var textValue = "";
        $inputs.each(function (index, item) {
            var $this = $(this);
            if ($this.prop("checked")) {
                textValue += $this.val() + (",");
            }
        });
        $('#' + id).val((textValue == "") ? "" : textValue.substring(0, textValue.length - 1));
    }

    var changeInvoiceStatus = function (elem) {
        if (confirm("你确认要将订单的发票状态修改未开票成功？")) {
            var dataParam = {
                mallID: $('#mallID').val(),
                orderTradeNo: elem
            };

            $.ajax({
                type: "POST",
                data: dataParam,
                url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/ChangeInvoiceStatus"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    return {
        //main function to initiate the module
        init: function () {
            handleOrder();
            dateTime();
            getOrderList();
        },
        getBoxCheck: getBoxCheck,
        getOrderList: getOrderList,
        orderExport: orderExport,
        exportList: exportList,
        showParkFeeListLog: showParkFeeListLog,
        showParkFeeRefund: showParkFeeRefund,
        PageSelect: PageSelect,
        changeInvoiceStatus: changeInvoiceStatus,
        //groupOrderExport: groupOrderExport
    };
}();