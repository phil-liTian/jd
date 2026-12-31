var List = function () {

    var getlist=function(pageIndex)
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            phone: $("#txt_phone").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Contact/ListView",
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

    var deleteById=function(id)
    {
        if (!window.confirm('确定删除吗？')) {
            return;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { 'id':id},
            url: "/Contact/DelByID",
            success: function (res) {
                App.unblockUI(pageContent);
                if(res.success)
                {
                    alert("删除成功！");
                    getlist();
                }else
                {
                    alert(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    var handForm = function () {
        $("#btnSearch").click(function () {
            getlist();
        })
        getlist();
    }

    return {
        init: function () {
            handForm();
        },
        deleteById: deleteById
    }
}();