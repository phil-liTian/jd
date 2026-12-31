var FuseLogList = function () {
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


    //查询支付记录分页列表
    var getFuseLogList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#mallID").val(),
            startTime: $("#TimeRange").val().split('~')[0],
            endTime: $("#TimeRange").val().split('~')[1],
            method: $("#Method").val(),
            keyword: $("#Keyword").val(),
            jsFunc: "FuseLogList.getFuseLogList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/FuseLog/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    // 渲染页面
                    var fuseLogList = res.d.FuseLogList || [];
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            fuseLogList: fuseLogList
                        },
                    });
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "FuseLogList.getFuseLogList({0})"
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

    //执行修改状态操作
    var recovery = function (id) {
        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/FuseLog/Recovery"),
            success: function (res) {
                if (res && res.m === 1) {
                    getFuseLogList();
                } else {
                    App.showTips('恢复失败，请重试!');
                }
            },
            error: function (res) {
                App.showTips('恢复失败，请重试!');
            }
        });
    }

    //执行下载操作
    var downloadAction = function (id) {
        //todo 未找到页面 是否开发接口
        location.href = mpGlobalUtils.createPageRoutePath("/FuseLog/DownloadActionExport?id=" + id);
    }


    //下载列表页
    var exportList = function () {
        location.href = mpGlobalUtils.createPageRoutePath("/OrderExport/ExportTaskList?" + "mallID=" + $("#mallID").val() + "&groupId=" + Menu.groupID());
    }

    var handleFuseLogList = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $("#btnSearch").click(function () {
            getFuseLogList();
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
            dateTime();
            handleFuseLogList();
            getFuseLogList();
        },
        exportList: exportList,
        getFuseLogList: getFuseLogList,
        recovery: recovery,
        downloadAction: downloadAction
    };
}();