var List = function () {
    /* 查询 */
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $("#selSearchGroupId").val($("#selCatMenuGroup").val());
        var postData = {
            groupId: $("#selCatMenuGroup").val(),
            menuType: $("#selMenuType").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
      
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatMenu/ListView",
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

    var deleteMenu = function (id) {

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
            url: "/CatMenu/Delete",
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
    var handForm = function (searchGroupId) {
        $("#selCatMenuGroup").val(searchGroupId)
        /* 点击查询按钮 */
        $("#btnSearch").click(function () {
            getlist(0);
        });
        $("#btnAdd").click(function () {
            window.open("/CatMenu/Add?searchGroupId=" + $("#selSearchGroupId").val(), "_self");
        });
      
        getlist(0);
        }
    
    var editMenu = function (id) {
        location.href = "/CatMenu/Add?menuId=" + id + "&searchGroupId=" + $("#selSearchGroupId").val();
}
    return {
        init: function (searchGroupId) {
            handForm(searchGroupId);
        },
        getlist: getlist,
        update: editMenu,
        delete: deleteMenu
    };
}();