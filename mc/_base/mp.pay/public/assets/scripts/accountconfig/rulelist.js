var ruleList = function () {
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            jsFunc: "ruleList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/RouteRule/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var list = res.d.List || [];
                    var data = {
                        dataList: list.map(function (item) {
                            return {
                                ID: item.ID,
                                RuleName: item.RuleName,
                                ParamKeys: item.Paramers ? Object.keys(item.Paramers).join(',') : '',
                                CreateTime: item.CreateTime,
                                Creator: item.Creator,
                                UpdateTime: item.UpdateTime
                            };
                        })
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
                        ajaxProviderFormat: "ruleList.getlist({0})"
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
            if (!confirm("确定删除该条记录?")) {
                return;
            }
            $.ajax({
                type: "POST",
                url: mpGlobalUtils.createRequestPath("/RouteRule/Remove/" + id),
                success: function (res) {
                    if (res && res.m === 1) {
                        App.showTips(res.e || '删除成功', 1500, function () {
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
