var serviceList = function () {
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            jsFunc: "accountList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ServiceAccount/ListView",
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
            var id = $(this).data("id");
            $.ajax({
                type: "POST",
                url: "/ServiceAccount/Remove/" + id,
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