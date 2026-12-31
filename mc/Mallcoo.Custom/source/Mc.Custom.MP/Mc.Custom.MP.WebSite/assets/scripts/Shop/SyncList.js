var List = function () {
    //获取分页列表
    var getSyncDataList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            syncType: 0,
            keyword: $("#name").val(),
            jsFunc: "List.getSyncDataList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Shop/SyncListView?groupID=" + App.getQueryStringByName('groupID'),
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

    var reSyncData = function () {
        if (confirm("确定重新同步吗？")) {
            $.ajax({
                url: "/Shop/ReSyncData",
                type: "POST",
                data: { mallid: $("#mallID").val() },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功，请稍后刷新', 1500, function () {
                            getSyncDataList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    return {
        init: function () {
            getSyncDataList();
        },
        reSyncData: reSyncData,
        getSyncDataList: getSyncDataList
    };

}();