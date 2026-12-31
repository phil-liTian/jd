var List = function () {

    //获取分页列表
    var getList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/AlipayMini/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (typeof res === 'object' && res.m === 1 && res.d && res.d.List) {
                    // JSON格式数据，使用Nunjucks模板渲染
                    var template = $('#AlipayMiniListTemplate').html();
                    var strHtml = nunjucks.renderString(template, res.d);
                    $('#divList').html(strHtml);
                    
                    // 初始化分页控件
                    $("#pageContainer").mcPager({
                        pageIndex: res.d.pageIndex,
                        pageSize: res.d.pageSize,
                        className: "pagination",
                        totalPageCount: res.d.totalCount,
                        ajaxProviderFormat: "getList({0})"
                    });
                } else if (typeof res === 'string') {
                    // HTML格式数据，直接显示（兼容旧格式）
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var showAuthConfirm = function () {
        $('#divShow').modal('show');
    }

    var handleList = function () {
        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnToAuth").live("click", function () {
            $('#divShow').modal('hide');
        });
    }

    return {
        init: function () {
            handleList();
            getList();
        },

        showAuthConfirm: showAuthConfirm
    };
}();