var mallSpecialList = function () {
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
                MallId: $("#mallId").val(),
            jsFunc: "mallSpecialList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallSpecialChannel/ListView",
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
        $(document).delegate("a[name=del]", "click", function () {
            if (window.confirm("确定删除吗？")) {
                var id = $(this).data("id");
                $.ajax({
                    type: "POST",
                    url: "/MallSpecialChannel/Remove/" + id,
                    success: function (res) {
                        if (res.Code == 1) {
                            getlist();
                        } else {
                            alert(res.Message);
                        }
                    },
                    error: function (res) {
                        //alert("获取列表失败");
                    }
                });
            }
        });
        $("#btnSearch").click(function () {
            getlist();
        });
    }

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist
    }
}()