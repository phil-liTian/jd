var List = function () {

    // 获取页面修改历史
    var getList = function (pageIndex) {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#MallID").val(),
            jsFunc: "List.getList",
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: 10
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/PageLogListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    var handForm = function () {
        getList(1);
    }

    return {
        init: function () {
            handForm();
        },
        getList: getList
    }
}();