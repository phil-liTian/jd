var List = function () {
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            keyword: $("#txt_Name").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/SmallTicketTemp/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var handForm = function () {
        $("#btnSearch").click(function () {
            getlist();
        });
        getlist();
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }
}();