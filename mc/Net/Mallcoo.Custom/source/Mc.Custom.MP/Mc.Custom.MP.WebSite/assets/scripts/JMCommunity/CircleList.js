var List = function () {
    var _sortType;
    //获取分页列表
    var getCircleList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
   
        var postData = {
            circleName: $.trim($("#CircleName").val()),
            sortType: _sortType,
            jsFunc: "List.getCircleList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/JMCommunity/CircleListView?mallID=" + Menu.mallID,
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
        var msg = "";
        switch (status) {
            case -1:
                msg = "确定删除该圈子吗？"
                break;
            case 0:
                msg = "确定冻结该圈子吗？"
                break;
            case 1:
                msg = "确定将该圈子的状态设置为正常吗？"
                break;
            default:
        }
        if (confirm(msg)) {
            $.ajax({
                url: "/JMCommunity/ChangeCircleStatus",
                type: "POST",
                data: { id: id, status:status},
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getCircleList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败，请重试！');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var sort = function (type) {
        //偶数倒序，奇数正序
        _sortType = type % 3 == 2 ? type + 1 : type - 1;;
        getCircleList();
    }
    var copyUrl = function (obj) {
        var url = $(obj).data("url")
        var oInput = document.createElement('input');
        oInput.value = url;
        $(oInput).css({ opacity: '0' })
        $(oInput).attr({ name: "copy_content" })
        document.body.appendChild(oInput);
        oInput.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        $("input[name='copy_content']").remove()
        App.showTips("复制成功");
    }
    return {
        init: function () {
            getCircleList();
        },
        changeStatus: ChangeStatus,
        getCircleList: getCircleList,
        sort: sort,
        copyUrl: copyUrl
    };

}();