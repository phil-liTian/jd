var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData ="&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/McRVMallGroupingListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if(res.success) {
                    const { RVMallGroupingList, TotalCount, MallList } = res.Data
                    RVMallGroupingList.forEach(function (item) {
                        if (item.MallIDList && item.MallIDList.length > 0) {
                            item.mallStr = item.MallIDList.map(function (mallId) {
                                var mall = MallList.find(function (m) { return m.Id === mallId; });
                                return mall ? mall.Name : '';
                            }).filter(Boolean).join(',');
                        } else {
                            item.mallStr = '';
                        }
                    });
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: RVMallGroupingList
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        }
    };
}();