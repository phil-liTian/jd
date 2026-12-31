var List = function () {
    //搜索数据
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = {
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            jsfunc: "searchData"
        };

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Account/LoginLogSelfListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //固定表格右侧
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }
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
                    '后7天': [moment().format('YYYY-MM-DD'), moment().add(7, 'days').format('YYYY-MM-DD')],
                    '后30天': [moment().format('YYYY-MM-DD'), moment().add(30, 'days').format('YYYY-MM-DD')],
                    '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
                    '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth()],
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
    var handleForm = function () {

        loadTime($("#txt_ActivityTime"), { startTime: $("#StartTime"), endTime: $("#EndTime") });  //活动时间控件初始化

        $('#keywords').keypress(function (e) {
            if (e.which == 13) {
                searchData();
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        searchData();
    }
    return {
        init: function () {
            handleForm();

            window.searchData = searchData;
        }
    };
}();