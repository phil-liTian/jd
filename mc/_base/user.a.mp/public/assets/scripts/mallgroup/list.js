var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "keyWords=" + encodeURIComponent($('#KeyWords').val().trim());
        rqData += "&filterGroupID=" + ($('#GroupID').val() || '');
        rqData += "&isNullGroup=" + ($('#IsNullGroup').val() || '');
        rqData += "&crmType=" + ($('#CRMType').val() || '');
        rqData += "&status=" + ($('#Status').val() || '');
        rqData += "&mallType=" + ($('#MallType').val() || '');
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=20";
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/MallGroup/ListView?groupID=" + (App.getQueryStringByName('groupID') || '')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.success) {
                    var data = res.Data || {};
                    var renderData = {
                        list: data.Data || data.List || [],
                        mallGroupList: data.mallGroupList || data.MallGroupList || [],
                        totalCount: data.totalCount || data.TotalCount || 0,
                        page: data.pageIndex,
                        pageSize: data.pageSize || data.PageSize || 20,
                        SiteDomain_CRMSaasMp: App.SiteDomain_CRMSaasMp,
                        SiteDomain_CRMMp: App.SiteDomain_MallMp
                    };

                    // 渲染列表
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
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

    return {
        init: function () {
            handleForm();
            searchData();
            // window.searchData = searchData;
        },
        searchData: searchData
    };
}();