
var List = function () {
    var moneyOffType = 1;

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;
        postData.MoneyOffType = moneyOffType;

        var url = "/MoneyOff/ListView";
        
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);

                    if ($("tr th:nth-child(3)").outerWidth() > 400) {
                        $("tr th:nth-child(3)").outerWidth(400);
                    }
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var getTabList = function (tabType) {
        moneyOffType = tabType;
        List.getList(0);
    }

    var refreshTabList = function () {
        List.getList(0);
    }

    var confirmDelete = function (id) {
        if (confirm("确定删除？")) {
            doDelete(id);
        }
    };

    var confirmOffline = function (id) {
        if (confirm("确定下线？")) {
            doOffline(id);
        }
    };

    var doDelete = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/MoneyOff/DoDelete"),
            success: function (res) {
                if (res.success) {
                    App.showTips("删除成功！", 1500, function () {
                        refreshTabList();
                    });
                }
                else {
                    App.showTips('删除失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var confirmOnline = function (id) {
        if (confirm("确定上线？")) {
            doOnline(id);
        }
    }

    var doOnline = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/MoneyOff/DoOnline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("上线成功！", 1500, function () {
                        refreshTabList();
                    });
                }
                else {
                    App.showTips('上线失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var doOffline = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/MoneyOff/DoOffline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("下线成功！", 1500, function () {
                        refreshTabList();
                    });
                }
                else {
                    App.showTips('下线失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    $("#btnSearch").click(function () {
        getTabList(moneyOffType);
    });

    var shopDetail = function (obj) {
        $(".modal-body").text($(obj).parent().attr("content").replace(new RegExp("&#32;", "g"), " "));
    }

    return {
        init: function () {
            getList(0);

            window.getList = getList;
        },
        getList: getList,
        getTabList: getTabList,
        refreshTabList: refreshTabList,
        confirmDelete: confirmDelete,
        confirmOffline: confirmOffline,
        confirmOnline: confirmOnline,
        shopDetail: shopDetail,
        moneyOffType: moneyOffType
    };
}();