;
var List = function () {
    //获取分页列表
    var getRegisterTypeList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            name: $("#name").val(),
            jsFunc: "List.getCategoryList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/HGY/TypeListView?groupID=" + App.getQueryStringByName('groupID'),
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

    var ChangeStatus = function (id, status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定冻结吗?" : "确定删除吗?");
        if (confirm(msg)) {
            $.ajax({
                url: "/HGY/UpdateTypeStatus",
                type: "POST",
                data: { id: id, status: status },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getRegisterTypeList();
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
            getRegisterTypeList();
        },
        ChangeStatus:ChangeStatus,
        getRegisterTypeList: getRegisterTypeList,
    };

}();