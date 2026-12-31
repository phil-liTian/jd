var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "keyWords=" + encodeURIComponent($('#KeyWords').val().trim());
        rqData += "&groupID=" + ($('#GroupID').val() || '');
        rqData += "&mallType=" + ($('#MallType').val() || '');
        rqData += "&crmType=" + ($('#CRMType').val() || '');
        rqData += "&status=" + ($('#Status').val() || '');
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=20";
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/MallGroup/MallListView?groupID=" + (App.getQueryStringByName('groupID') || '')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.success) {
                    var data = res.Data || {};
                    var renderData = {
                        list: data.list || data.List || [],
                        mallGroupList: data.mallGroupList || data.MallGroupList || [],
                        totalCount: data.totalCount || data.TotalCount || 0,
                        page: pageIndex,
                        pageSize: data.pageSize || data.PageSize || 20
                    };

                    // 渲染列表
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: renderData
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: renderData.pageSize,
                        totalPageCount: renderData.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                } else {
                    $('#list').html('<div style="text-align:center;padding:20px;">暂无数据</div>');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //处理表单
    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    var handleConfigLink = function () {
        $(document).on('click', 'a[data-href]', function (e) {
            e.preventDefault();
            var url = $(this).data('href');
            if (url) {
                window.open(mpGlobalUtils.createRequestPath(url), '_blank');
            }
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            handleConfigLink();
            window.searchData = searchData;
        },
        searchData: searchData
    };
}();