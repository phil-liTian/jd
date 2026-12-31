var List = function () {

    var initList = function () {
        $('#TradeTime,#CreateTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().add(-1, 'days').format('YYYY-MM-DD')],
                '近7天': [moment().add(-6, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-29, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '本月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
            },
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }
        },function(start, end, label) {
            //$("#TradeTime,#CreateTime").val(start.format('YYYY-MM-DD') + '~' + end.format('YYYY-MM-DD'));
        });

        $("#TradeTime,#CreateTime").on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TradeTime,#CreateTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: Menu.mallID,
            CardNo: $("#CardNo").val(),
            Mobile: $("#Mobile").val(),
            TicketNumber: $("#TicketNumber").val(),
            ShopName: $("#ShopName").val(),
            TradeNo: $("#TradeNo").val(),
            Status:$("#status").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var timeArea = $("#TradeTime").val();
        if (timeArea != "") {
            var times = timeArea.split("~");
            postData.TimeStart = times[0];
            postData.TimeEnd = times[1];
        }
        var ctimeArea = $("#CreateTime").val();
        if (ctimeArea != "") {
            var times = ctimeArea.split("~");
            postData.CreateStart = times[0];
            postData.CreateEnd = times[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/TradeRecord/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    return {
        init: function () {
            initList();
            getList();
        },
        getList: getList,
    };

}();