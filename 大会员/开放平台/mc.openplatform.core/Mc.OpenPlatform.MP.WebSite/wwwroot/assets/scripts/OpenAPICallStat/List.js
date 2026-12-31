var List = function () {

    var getList = function (pageIndex) {
        var postData = {
            startTime: $("#txtStartTime").val(),
            endTime: $("#txtEndTime").val(),
            apiName: $("#txtAPIName").val(),
            appID: $("#txtAppID").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/OpenAPICallStat/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                alert("获取列表失败");
            }
        });
    };

    var handForm = function () {
        loadTime($("#txtTime"), { startTime: $("#txtStartTime"), endTime: $("#txtEndTime") });
        $("#btnSearch").click(function () {
            getList(1);
        });
        $("#btnClear").click(function () {
            $("#txtTime").val("");
            $("#txtStartTime").val("");
            $("#txtEndTime").val("");
            $("#txtAPIName").val("");
            $("#txtAppID").val("");
        });
        getList(1);
    };

    var loadTime = function (d, options) {
        $(d).daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '前7天': [moment().add(-7, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '这个月': [moment().startOf('month').format('YYYY-MM-DD'), moment().endOf('month').format('YYYY-MM-DD HH:mm:ss')]
            },
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
            "endDate": new Date()
        });
        $(d).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            $(options.startTime).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            $(options.endTime).val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $(d).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $(options.startTime).val('');
            $(options.endTime).val('');
        });
    };

    return {
        init: function () {
            handForm();
        },
        getList: getList
    };
}();
