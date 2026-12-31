var List = function () {

    //获取分页列表
    var getList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/AlipayMini/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var showAuthConfirm = function () {
        $('#divShow').modal('show');
    }

    var handleList = function () {
        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnToAuth").live("click", function () {
            $('#divShow').modal('hide');
        });
    }

    return {
        init: function () {
            handleList();
            getList();
        },

        showAuthConfirm: showAuthConfirm
    };
}();