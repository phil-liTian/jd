var List = function () {

    //获取分页列表
    var getCheckinActivityList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            name: $("#Name").val(),
            applyTime: $("#applyTime").val(),
            status: $("#Status").val(),
            jsFunc: "List.getCheckinActivityList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/user/Checkin/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //action
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Checkin/ChangeStatus",
            success: function (res) {
                getCheckinActivityList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handleCheckinActivity = function () {

        $('#applyTime').daterangepicker({
            format: 'YYYY-MM-DD',
            separator: ' 至 ',
            //startDate: moment().subtract('days', 29),
            //endDate: moment(),
            //minDate: '01/01/2012',
            //language: 'cn',
            locale: {
                applyLabel: '确定',
                cancelLabel: '取消',
                fromLabel: '起始时间',
                toLabel: '结束时间',
                customRangeLabel: '自定义',
                daysOfWeek: ['日', '一', '二', '三', '四', '五', '六'],
                monthNames: ['一月', '二月', '三月', '四月', '五月', '六月',
                        '七月', '八月', '九月', '十月', '十一月', '十二月'],
            }
        }, function (start, end) {
            $('#applyTime input').val(start.format('YYYY-MM-DD') + '~' + end.format('YYYY-MM-DD'));
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $("#btnSearch").click(function () {
            getCheckinActivityList();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            getCheckinActivityList();
            handleCheckinActivity();
        },
        getCheckinActivityList: getCheckinActivityList,
        changeStatus: changeStatus
    };

}();