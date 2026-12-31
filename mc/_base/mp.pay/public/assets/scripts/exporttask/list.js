var List = function () {

    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    // 动态加载listview.js并执行init
    var listviewLoaded = false;
    var loadListviewAndInit = function () {
        if (listviewLoaded) {
            listview.init();
            return;
        }
        var script = document.createElement('script');
        script.src = '/assets/scripts/listview.js';
        script.onload = function () {
            listviewLoaded = true;
            listview.init();
        };
        document.body.appendChild(script);
    };

    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#startExportTime").val();
        //var startTime = inputmaskHMS($("#startExportTime_HH").val());
        var endDate = $("#endExportTime").val();
        // var endTime = inputmaskHMS($("#endExportTime_HH").val());

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("导出结束时间必须大于导出开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    };

    //查询
    var getlist = function (pageIndex) {
        if (!declareDTime()) {
            return;
        }

        var currentPageIndex = (pageIndex == null) ? 1 : pageIndex;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            PageIndex: currentPageIndex,
            PageSize: App.PageSize,
            JsFunc: "List.getlist",
            MallId: parseInt($("#mallID").val()) || 0,
            Type: parseInt($("#sel_ExportTaskType").val()) || 0,
            Status: parseInt($("#sel_ExportTaskState").val()) || 0,
            StartExportTime: $("#startExportTime").val(),
            EndExportTime: $("#endExportTime").val()
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/ExportTask/ListView"),
            contentType: "application/json;charset=UTF-8",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var exportTaskTypeMap = {
                        1: '支付单列表', 2: '支付成功流水列表', 3: '退款单列表',
                        4: '退款流水列表', 5: '手动退款单流水列表', 6: '交易流水列表',
                        11: '补差订单列表', 12: '分账订单列表',
                        13: '分账回退订单列表', 15: '资金出境单列表'
                    };
                    var exportTaskStatusMap = {
                        1: '排队中', 2: '导出中', 3: '导出成功', 4: '失败', 5: '已失效'
                    };
                    var dataList = (res.d.List || []).map(function (item) {
                        return $.extend({}, item, {
                            ExportTaskTypeDesc: exportTaskTypeMap[item.ExportTaskType] || '',
                            StatusDesc: exportTaskStatusMap[item.Status] || ''
                        });
                    });

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'list-template',
                        data: {
                            dataList: dataList
                        }
                    });
                    loadListviewAndInit();
                    $("#pager").mcPager({
                        pageIndex: currentPageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                    fixedTableColumn('', '', 1);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                $('#divList').html("暂无数据");
            }
        });
    };

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $("#startExportTime").daterangepicker({
            singleDatePicker: true,
            timePicker: true,
            timePickerSeconds: true,
            timePicker24Hour: true,
            autoUpdateInput: false,
            locale: {
                format: 'YYYY-MM-DD HH:mm:ss',
                applyLabel: '确定',
                cancelLabel: '取消',
            }
        });
        $("#startExportTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#startExportTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        $("#endExportTime").daterangepicker({
            singleDatePicker: true,
            timePicker: true,
            timePickerSeconds: true,
            timePicker24Hour: true,
            autoUpdateInput: false,
            startDate: moment().endOf('day'),
            locale: {
                format: 'YYYY-MM-DD HH:mm:ss',
                applyLabel: '确定',
                cancelLabel: '取消',
            }
        });
        $("#endExportTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#endExportTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        //查询
        $("#btnSearch").click(function () {
            getlist();
        });
        getlist();

        //导出
        $(document).delegate("a[name=downLoad]", 'click', function () {
            var url = $(this).data("url");
            if (url.indexOf('download') != -1) {
                // TODO: 需要二次确认是否加前缀
                window.location.href = url;
            } else {
                // TODO：确认是否改成接口
                window.location.href = mpGlobalUtils.createRequestPath("/ExportTask/OssDownload?url=" + url);
            }
        });
    };

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    };
}();