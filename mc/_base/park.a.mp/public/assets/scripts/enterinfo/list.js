var EnterInfo = function () {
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
    

    //查询记录分页列表
    var getEnterInfoList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        
        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#TimeRange").val().split('~')[0],
            endTime: $("#TimeRange").val().split('~')[1],
            keyword: $.trim($("#keyword").val()),
            jsFunc: "EnterInfo.getEnterInfoList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 20 //App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/EnterInfo/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var enterInfoList = res.d.EnterInfoList || [];
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            enterInfoList: enterInfoList
                        },
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: 20, // App.pageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "EnterInfo.getEnterInfoList({0})"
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
            getEnterInfoList();
        });
        
    }

    
    return {
        //main function to initiate the module
        init: function () {
            handleOrder();
            dateTime();
            getEnterInfoList();
        },
        getEnterInfoList: getEnterInfoList
    };
}();