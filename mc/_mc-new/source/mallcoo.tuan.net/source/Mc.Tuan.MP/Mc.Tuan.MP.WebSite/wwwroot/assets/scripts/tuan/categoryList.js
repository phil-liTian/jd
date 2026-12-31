var List = function () {
    var getting = false;
    //获取分页列表
    var getCategoryList = function (pageIndex) {

        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            keyword: $("#keyword").val(),
            jsFunc: "List.getCategoryList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Tuan/CategoryListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    fixedTableColumn();
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Tuan/ValidateTuanOffers",
            success: function (res) {
                if (res != null && res != "") {
                    debugger;
                    if (!res.success) {
                        if (confirm("此分类下存在已展示团购，是否删除分类？（此操作会下架当前分类下所有团购）")) {
                            doChangeStatus(id, status);
                        }
                    }
                    else {
                        doChangeStatus(id, status);
                    }
                } 
            },
            error: function (res) {
                App.showTips('验证失败，请重试!');
            }
        });
    }

    var doChangeStatus = function (id, status)
    {
        var rqData = {
            id: id,
            status: status,
            mallID: Tools.GetParam("mallid")
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Tuan/ChangeCategoryStatus",
            success: function (res) {
                getCategoryList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }
    //修改是否列表内显示
    var upInList = function (id, inList) {

        var rqData = {
            id: id,
            inList: inList
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Tuan/UpdateInList",
            success: function (res) {
                getCategoryList();
            },
            error: function (res) {
                App.showTips('修改失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    var handle = function () {

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getCategoryList();
            }
        });

        $("#btnSearch").click(function () {
            getCategoryList();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getCategoryList();
            
        },
        changeStatus: changeStatus,
        upInList: upInList,
        getCategoryList: getCategoryList,
    };

}();