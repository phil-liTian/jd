var serviceList = function () {
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            jsFunc: "serviceList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ServiceAccount/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        dataList: res.d.List || []
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data
                    });
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "serviceList.getlist({0})"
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

    var handForm = function () {
        $(document).delegate("a[name=del]", "click", function () {
            var id = $(this).data("id");
            if (!window.confirm('确定删除该条记录?')) {
                return;
            }
            $.ajax({
                type: "POST",
                url: mpGlobalUtils.createRequestPath("/ServiceAccount/Remove"),
                data: {
                    id: id,
                },
                success: function (res) {
                    if (res && res.m === 1) {
                        App.showTips(res.d ? res.d.Message : '删除成功', 1500, function () {
                            setTimeout(function () {
                                getlist(1);
                            });
                        });
                    } else {
                        App.showTips(res.e || '删除失败');
                    }
                },
                error: function (res) {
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
}();
