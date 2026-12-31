var List = function () {

    // 获取页面修改历史
    var getList = function (pageIndex) {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#MallID").val(),
            jsFunc: "List.getList",
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: 10
        };
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/PageV2/PageLogListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        var template = $('#PageLogListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#divList').html(strHtml);
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.getList({0})"
                        });
                    } else if (typeof res === 'string') {
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    var handForm = function () {
        getList(1);
    }

    return {
        init: function () {
            handForm();
        },
        getList: getList
    }
}();