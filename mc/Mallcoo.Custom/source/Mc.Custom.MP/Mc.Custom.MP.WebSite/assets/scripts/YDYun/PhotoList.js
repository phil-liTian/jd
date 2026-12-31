var List = function () {

    var ChangeStatus = function (id,status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定冻结吗?" : "确定删除吗?");
        if(confirm(msg))
        {
            $.ajax({
                url: "/YDYun/UpdateFocusPhotoStatus",
                type: "POST",
                data: { id: id, status: status },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            location.reload();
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
            
        },
        ChangeStatus: ChangeStatus
    };
}();