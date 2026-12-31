var List = function () {
    var getList = function (pageIndex) {

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "List.getList",
        };

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/PlugIn/ApplyListView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#divList").html(res);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    return {
        init: function () {
            getList();
        },
        getList: getList,
    }
}()