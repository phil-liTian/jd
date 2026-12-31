;
var List = function () {
    var initPage = function () {
        
        $('#ActivityTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '后7天': [moment().format('YYYY-MM-DD'), moment().add(7, 'days').format('YYYY-MM-DD')],
                '后30天': [moment().format('YYYY-MM-DD'), moment().add(30, 'days').format('YYYY-MM-DD')],
                '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth()],
            },
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#ActivityTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#ActivityTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $('#ActivityTime').val('');
    }

    //获取分页列表
    var searchActivityList = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            activityName: $("#ActivityName").val(),
        };
        var activityTime = $('#ActivityTime').val()
        if (activityTime) {
            var times = activityTime.split("~")
            postData.startTime = $.trim(times[0]) + " 00:00:00"
            postData.endTime = $.trim(times[1]) + " 00:00:00"
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/HGY/IncentiveListView",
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
            initPage();
            searchActivityList();
        },
        searchActivityList: searchActivityList
    };

}();