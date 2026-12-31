var ParkFeeOrder = function () {

    var isOpenEs = false;

    var dateTime = function () {
        const today = new Date();
        const threeYearsAgo_S = new Date(today.getFullYear() - 3, 11, 01);
        const threeYearsAgo_E = new Date(today.getFullYear() - 3, 11, 31);
        console.log(threeYearsAgo_S)
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
            "startDate": threeYearsAgo_S,
            "endDate": threeYearsAgo_E,
            "opens": 'left',
            //"ranges": {
            //    '今日': [moment().startOf('day'), moment()],
            //    '昨日': [moment().subtract('days', 1).startOf('day'), moment().subtract('days', 1).endOf('day')],
            //    '最近7日': [moment().subtract('days', 6), moment()],
            //    '最近30日': [moment().subtract('days', 29), moment()]
            //},
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "dateLimit": {
                days: 92
            }, //起止时间的最大间隔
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


    //日期判断
    function DateDiff(startDate, endDate) {
        if (startDate == "" || endDate == "") {
            alert("请选择订单时间!");
            return 0;//表示结束日
        }
        var startTime = (new Date(startDate)).getTime();//传过来的开始时间转换为毫秒
        var endTime = (new Date(endDate)).getTime()

        if (endTime < startTime) {
            alert("结束日期不能小于开始日期!");
            return 0;//表示结束日期不能小于开始日期
        }
        if (parseInt(Math.abs(startTime - endTime) / 1000 / 60 / 60 / 24) > 92) {
            alert("订单时长查询条件最长仅支持92天跨度的时间段，请更改后重新查询!");
            return 1;//大于15天不允许查询
        }
        return 2;
    }

    var PageSelect = function () {
        getOrderList(1, 0, 1);
    }

    //查询支付记录分页列表
    var getOrderList = function (pageIndex, pageID=0, pageType=1) {
        if (DateDiff($("#TimeRange").val().split('~')[0], $("#TimeRange").val().split('~')[1]) != 2)
            return;
        var start = $("#TimeRange").val().split('~')[0];
        var end = $("#TimeRange").val().split('~')[1];
        // 将日期字符串转换为毫秒数
        var startMs = Date.parse(start);
        var endMs = Date.parse(end);
        // 创建 Date 对象
        var startDate = new Date(startMs);
        var endDate = new Date(endMs);
        if (startDate.getFullYear() !== endDate.getFullYear()) {
            alert("订单时长查询条件仅支持同一年的日期，请更改后重新查询!");
            return;
        }


        $('#btnSearch').attr("disabled", "disabled");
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
            pageSize: ($("#pageSize_wrap").val() || 20), //App.PageSize
            pageID: pageID,
            pageType: pageType
        };
        var url = "/ParkFeeExtend/HistoryListView";
        //if (isOpenEs) {
        //    // 对于只查今天的订单，则不进行ES查询，保证实时性
        //    var dateNowObj = new Date()
        //    var dateNow = (dateNowObj.getFullYear() + '-' + (dateNowObj.getMonth() + 1 < 10 ? '0' + (dateNowObj.getMonth() + 1) : (dateNowObj.getMonth() + 1)) + '-' + (dateNowObj.getDate() < 10 ? '0' + dateNowObj.getDate() : dateNowObj.getDate()))
        //    if (!(postData.startTime == postData.endTime &&  postData.startTime == dateNow)) {
        //        url = "/ParkFeeExtend/ListView_ES";
        //    }
        //}

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath(url),
            success: function (res) {
                $('#btnSearch').removeAttr("disabled");
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    const mockData = {
                        parkFeeOrderList: res.d.ParkFeeOrderList,
                        dic: res.d.Dic,
                        invoiceSet: res.d.InvoiceSet,
                        pageSize: App.pageSize,
                        totalCount: res.d.TotalCount,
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
                $('#btnSearch').removeAttr("disabled");
            }
        });
    }

    //订单导出
    var orderExport = function () {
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

        location.href = mpGlobalUtils.createPageRoutePath("/ParkFeeExtend/ParkFeeOrderHistoryExport?" + rqData);
    }

    //下载列表页
    var exportList = function () {
       location.href = mpGlobalUtils.createPageRoutePath("/OrderExport/ExportTaskList?" + "mallID=" + $("#mallID").val() + "&groupId=" + Menu.groupID());
    }

    var handleOrder = function (isOpenEsParam) {
        
        isOpenEs = isOpenEsParam;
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

    return {
        //main function to initiate the module
        init: function (isOpenEsParam) {
            handleOrder(isOpenEsParam);
            dateTime();
            getOrderList();
        },
        getBoxCheck: getBoxCheck,
        getOrderList: getOrderList,
        orderExport: orderExport,
        exportList: exportList,
        showParkFeeListLog: showParkFeeListLog,
        showParkFeeRefund: showParkFeeRefund,
        PageSelect: PageSelect
        //groupOrderExport: groupOrderExport
    };
}();