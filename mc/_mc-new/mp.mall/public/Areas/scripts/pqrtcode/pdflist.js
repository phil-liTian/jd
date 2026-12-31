var List = function () {

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        var mallId = Number($('#hidMallID').val());
        if (!mallId) {
            pageContent.html('缺少商场ID');
            return;
        }

        var status = Number($('#selStatus').val());
        var postData = {
            mallId: mallId,
            startTime: $('#txt_TimeBegin').val() || null,
            endTime: $('#txt_TimeEnd').val() || null,
            status: status,
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        App.blockUI(pageContent, false);
        $.ajax({
            type: 'POST',
            url: '/api/mp/PQRTCodeV2/pdfListView',
            data: JSON.stringify(postData),
            contentType: 'application/json',
            success: function (res) {
                App.unblockUI(pageContent);
                if (!res || res.m !== 1 || !res.d || !Array.isArray(res.d.data)) {
                    pageContent.html('获取PDF列表失败');
                    return;
                }

                var data = res.d.data.map(function (item) {
                    return Object.assign({}, item, {
                        downLoadTimeText: item.isDownLoad && item.downLoadTime
                            ? String(item.downLoadTime).replace('T', ' ').substring(0, 19)
                            : ''
                    });
                });
                pageContent.html(nunjucks.renderString($('#PDFListTemplate').html(), { data: data }));
                $('#pageContainer').mcPager({
                    pageIndex: Number(res.d.pageIndex) || 1,
                    pageSize: Number(res.d.pageSize) || App.PageSize,
                    className: 'pagination',
                    // 分页组件此参数实际接收总记录数。
                    totalPageCount: Number(res.d.totalCount) || 0,
                    ajaxProviderFormat: 'List.getlist({0})'
                });
            },
            error: function () {
                App.unblockUI(pageContent);
                pageContent.html('获取PDF列表失败');
            }
        });
    };

    var handForm = function () {
        $('.date-picker').datepicker({
            orientation: 'right',
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        $('#btnSearch').click(function () {
            getlist();
        });
        getlist();
    };

    return {
        init: handForm,
        getlist: getlist
    };
}();
