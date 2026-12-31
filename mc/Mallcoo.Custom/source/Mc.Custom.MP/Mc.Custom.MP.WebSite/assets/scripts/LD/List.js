var List = function () {
    //获取分页列表
    var getSyncDataList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            syncType: $("#syncType").val(),
            keyword: $("#name").val(),
            jsFunc: "List.getSyncDataList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/LD/ListView?groupID=" + App.getQueryStringByName('groupID'),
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

    var reSyncData = function (id) {
        if (confirm("确定重新同步吗？")) {
            $.ajax({
                url: "/Ld/ReSyncData",
                type: "POST",
                data: { id: id},
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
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

    var reSyncFailedSaleData = function () {
        if (confirm("确定重新同步所有同步失败的销售数据吗？")) {
            $.ajax({
                url: "/Ld/ReSyncData",
                type: "POST",
                data: { id: 0, mallid: $("#mallID").val()  },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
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
    

    var reAllSyncData = function () {
        if (confirm("确定全部数据重新同步吗？")) {
            $.ajax({
                url: "/Ld/ReAllSyncData",
                type: "POST",
                data: { mallid: $("#mallID").val() },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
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
        getSyncDataList: getSyncDataList,
        reAllSyncData: reAllSyncData,
        reSyncFailedSaleData: reSyncFailedSaleData
    };

}();