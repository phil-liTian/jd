var YDBonusIndex = function () {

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
        getList(1, 0, 1);
    }

    //查询支付记录分页列表
    var getList = function (pageIndex, pageID, pageType) {
        if (DateDiff($("#TimeRange").val().split('~')[0], $("#TimeRange").val().split('~')[1]) != 2)
            return;

        $('#btnSearch').attr("disabled", "disabled");
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
      
        var postData = {
            mallID: $("#mallidKey").val(),
            startTime: $("#TimeRange").val().split('~')[0],
            endTime: $("#TimeRange").val().split('~')[1],
            phone: $.trim($("#SCphoneNo").val()),
            uid: $.trim($("#SCUID").val()),
            cyphone: $.trim($("#CYphoneNo").val()),
            mcTradeNo: $.trim($("#MCTradeNo").val()),
            cyTradeNo: $.trim($("#CYTradeNo").val()),
            orderTradeNo: $.trim($("#OrderTradeNo").val()),
            resultStatue: $("#resultStatue").val(),
            status: $("#status").val(),
            jsFunc: "ParkFeeOrder.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: ($("#pageSize_wrap").val() || 20), //App.PageSize
            pageID: pageID,
            pageType: pageType
        };
        var url = "/DiscountManage/YDBonusListView";
        
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                $('#btnSearch').removeAttr("disabled");
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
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

    //导出
    var orderExport = function () {

        if (DateDiff($("#TimeRange").val().split('~')[0], $("#TimeRange").val().split('~')[1]) != 2)
            return;
        var rqData = "mallID=" + $("#mallidKey").val();
        rqData += "&startTime=" + $("#TimeRange").val().split('~')[0];
        rqData += "&endTime=" + $("#TimeRange").val().split('~')[1];
        rqData += "&phone=" + $.trim($("#SCphoneNo").val());
        rqData += "&uid=" + $.trim($("#SCUID").val());
        rqData += "&cyphone=" + $.trim($("#CYphoneNo").val());
        rqData += "&mcTradeNo=" + $.trim($("#MCTradeNo").val());
        rqData += "&cyTradeNo=" + $.trim($("#CYTradeNo").val());
        rqData += "&orderTradeNo=" + $.trim($("#OrderTradeNo").val());
        rqData += "&resultStatue=" + $("#resultStatue").val();
        rqData += "&status=" + $("#status").val();

        location.href = mpGlobalUtils.createPageRoutePath("/DiscountManage/YDBonusListExport?" + rqData);
    }

    //下载列表页
    var exportList = function () {
        location.href = mpGlobalUtils.createPageRoutePath("/OrderExport/ExportTaskList?" + "mallID=" + $("#mallID").val() + "&groupId=" + Menu.groupID());
    }

    var handleOrder = function () {
        
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $("#btnCurRule").click(function () {
            location.href = mpGlobalUtils.createPageRoutePath("/DiscountManage/YDBonusCofingSet?" + "mallID=" + $("#mallID").val() + "&groupId=" + Menu.groupID());
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handleOrder();
            dateTime();
            getList();
        },
        getList: getList,
        orderExport: orderExport,
        exportList: exportList,
        PageSelect: PageSelect
    };
}();