var List = function () {
    var _currentPageIndex = 0;
    var form = $('#formSetStock');
    var selectStock = 0;
    var getting = false;
    //获取分页列表
    var getActivityList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        _currentPageIndex = pageIndex;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            name: $("#name").val(),
            type: $("#type").val(),
            jsFunc: "List.getActivityList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Tuan/ActivityListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    fixedTableColumn('', '', 3);
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    //执行删除操作
    var changeActivityStatus = function (id) {

        var rqData = {
            id: id,
            mallId: $("#mallID").val()
        };
        if (confirm("确定删除该营销活动？")) {
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Tuan/ChangeActivityStatus",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getActivityList(_currentPageIndex);
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('删除营销活动失败，请重试！');
                }
            });
        }

    }

    var handle = function () {     
        $("#btnSearch").click(function () {
            getActivityList();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getActivityList();
        },
        changeActivityStatus: changeActivityStatus,
        getActivityList: getActivityList
    };
}();