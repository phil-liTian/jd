var List = function () {
    //查询列表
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
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/ImportPayData/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            dataList: res.d.List || []
                        }
                    });
                    $("#pager").mcPager({
                        pageIndex: pageIndex || 1,
                        pageSize: res.d.PageSize || 10,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }


    //批量处理弹出框
    var batchProcess = function () {
        $('#myModal').modal({ backdrop: 'static' });
    }
    //请求后台批量处理退款单
    var postCreateTask = function (data) {
        $.ajax({
            type: "POST",
            data: JSON.stringify(data),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/ImportPayData/CreateTask"),
            success: function (res) {
                if (res.m === 1) {
                    $('#myModal').modal('toggle');
                    getlist();
                } else {
                    alert(res.e || (res.d && res.d.Message) || '创建任务失败');
                }
            },
            error: function (res) {
                alert("添加任务失败");
            }
        });
    }
    var createTask = function () {
        var data = {
            AppId: $("#appid").val(),
            PayTarget: $("#payTarget").val()
        };
        postCreateTask(data);
    }


    var handForm = function () {
        $("#batchProcess").click(function () {
            batchProcess();
        });
        $("#btnCreateTask").click(function () {
            createTask();
        });
        $("#refresh").click(function () {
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
}();
