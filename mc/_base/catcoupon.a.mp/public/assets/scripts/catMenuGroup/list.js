var List = function () {
    /* 查询 */
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
     
        var postData = {
            jsFunc: "List.getlist",
            pageIndex: pageIndex || 1,
            pageSize: App.PageSize
        }
      
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/catcoupon/CatMenuGroup/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.data && res.data.List) {
                    var actionsContainer = document.getElementById('divListView');
                    var template = document.getElementById('catmenu-listview-template').innerHTML;
                    var data = {
                        list: res.data.List,
                    };
                    actionsContainer.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: pageIndex || 1,
                        pageSize: App.PageSize,
                        totalPageCount: res.data.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                } else {
                    // $('#divList').html("暂无数据");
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
            url: "/api/catcoupon/CatMenuGroup/Delete",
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
            window.open("/CatMenuGroup/Add.html", "_self");
        });
      
        getlist(0);
        }
    
    var editMenuGroup = function (id) {
    location.href = Menu.sitePath + "/CatMenuGroup/Add.html?menuGroupId=" + id;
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