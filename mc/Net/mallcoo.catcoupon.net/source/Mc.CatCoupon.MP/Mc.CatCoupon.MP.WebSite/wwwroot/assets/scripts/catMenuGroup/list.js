var List = function () {
    /* 查询 */
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
     
        var postData = {
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
      
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatMenuGroup/ListView",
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

    var deleteMenuGroup = function (id) {

        if (!confirm("确定要删除当前菜单吗？")) {
            return false;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatMenuGroup/Delete",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    getlist(0);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    /* 初始 */
    var handForm = function () {
        /* 点击查询按钮 */
        $("#btnSearch").click(function () {
            getlist(0);
        });
        $("#btnAdd").click(function () {
            window.open("/CatMenuGroup/Add", "_self");
        });
      
        getlist(0);
        }
    
    var editMenuGroup = function (id) {
    location.href = "/CatMenuGroup/Add?menuGroupId=" + id;
}
    return {
        init: function () {
            handForm();
        },
        getlist: getlist,
        update: editMenuGroup,
        delete: deleteMenuGroup
    };
}();