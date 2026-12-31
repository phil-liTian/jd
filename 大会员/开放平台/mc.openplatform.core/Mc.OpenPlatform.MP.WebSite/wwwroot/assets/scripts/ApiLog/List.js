var List = function () {

    var getList = function (pageIndex) {
        var postData = {
            startTime: $("#txtStartTime").val(),
            endTime: $("#txtEndTime").val(),
            apiName: $("#txtAPIName").val(),
            appID: $("#txtAppID").val(),
            publicKey: $("#txtPublicKey").val(),
            sign: $("#txtSign").val(),
            traceID: $("#txtTraceID").val(),
            context: $("#txtContext").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
        if (postData.startTime && postData.endTime && new Date(postData.startTime).getMonth() != new Date(postData.endTime).getMonth()) {
            alert("不支持跨月查询，请重新选择日期！")
            return false;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ApiLog/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                alert("获取列表失败");
            }
        });
    }

    var handForm = function () {
        loadTime($("#txtTime"), { startTime: $("#txtStartTime"), endTime: $("#txtEndTime") });
        //查询列表
        $("#btnSearch").click(function () {
            getList(App.pageIndex);
        });
        $("#btnClear").click(function () {
            $("#txtTime").val("");
            $("#txtStartTime").val("");
            $("#txtEndTime").val("");
            $("#txtAPIName").val("");
            $("#txtAppID").val("");
            $("#txtPublicKey").val("");
            $("#txtSign").val("");
            $("#txtTraceID").val("");
            $("#txtContext").val("");
        });
        getList(1);
    }

    var initDetail = function (context) {
        $("#content_detail").text(JSON.stringify(context, null, 2));
    }
    //初始时间控件
    var loadTime = function (d, options) {
        if (options == null || options == undefined) {
            $(d).daterangepicker({
                "timePicker": true,
                "singleDatePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date()// "2017-02-01 12:34:56",
            });

            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        }
        else {
            $(d).daterangepicker({
                "ranges": {
                    '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                    '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                    '前7天': [moment().add(-7, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                    '上个月': [moment().startOf('month').add(-1, 'months').format('YYYY-MM-DD'), moment().startOf('month').add(-1, 'second').format('YYYY-MM-DD HH:mm:ss')],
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
                "startDate": new Date(),// '2018-02-20 00:00:00',
                "endDate": new Date()//"2017-02-21 00:00:00"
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
        }
    }
    return {
        init: function () {
            handForm();
            window.initDetail = initDetail;
        },
        getList: getList
    }
}();