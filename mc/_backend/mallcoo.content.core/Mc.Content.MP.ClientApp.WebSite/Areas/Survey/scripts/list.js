var Survey = function () {
    var form = $('form');
    var pageContent = $('#divList');

    var getList = function (pageIndex, isRefresh) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "Survey.getList",
            isRefresh: isRefresh || 0,
            mallId: $("#MallID").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/survey/survey/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var copyAddress = function (id) {
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("复制成功");
    }

    return {
        init: function () {
            getList();
        },
        getList: getList,
        copyAddress: copyAddress
    }
}();
