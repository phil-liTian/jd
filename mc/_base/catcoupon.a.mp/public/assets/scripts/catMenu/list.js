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
            url: "/api/catcoupon/CatMenu/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.data) {
                    var container = document.getElementById('divListView');
                    var template = document.getElementById('catmenu-listview-template').innerHTML;
                    const list = res.data.List?.length ? res.data.List.map(m => {
                        if(m.Icon) m.Icon = Menu.GetImageUrl(m.Icon, 20, 20)
                        return m
                    }) : []
                    container.innerHTML = nunjucks.renderString(template, {
                        list: list,
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.data.totalPageCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                    $('.cvr-tooltip').tooltip();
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
            url: "/api/catcoupon/CatMenu/Delete",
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
            window.open("/CatMenu/Add.html?searchGroupId=" + $("#selSearchGroupId").val(), "_self");
        });
      
        getlist(0);
        }
    
    var editMenu = function (id) {
        location.href = Menu.sitePath + "/CatMenu/Add.html?menuId=" + id + "&searchGroupId=" + $("#selSearchGroupId").val();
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