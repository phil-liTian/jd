var List = function () {

    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($("#Mobile").val()));
        rqData += "&expTimeStart=" + $("#ExpTimeStart").val();
        rqData += "&expTimeEnd=" + $("#ExpTimeEnd").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Message/SMSVCodeListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $("#list").html(res);

                    const { Data, TotalCount, PageIndex, PageSize} = res.Data
                    const mockData = {
                        dataList: Data,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                        totalCount:TotalCount
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: mockData
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex || mockData.pageIndex,
                        pageSize: mockData.pageSize || 10,
                        totalPageCount:mockData.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    //Excel导出
    var listExport = function () {
        var params = "?mallID=" + $('#MallID').val() + "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim())) + "&expTimeStart=" + $("#ExpTimeStart").val() + "&expTimeEnd=" + $("#ExpTimeEnd").val();
        window.open(mpGlobalUtils.createRequestPath("/Message/ExportSMSVodeByCondition" + params));
    }

    var handleEdit = function () {
        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            minuteStep: 1,
            language: 'cn',
        });

    }

    $('#btnExport').click(function () {
        listExport();
    });

    $('#btnSearch').click(function () {
        searchData();
    });

    return {
        //main function to initiate the module
        init: function () {
            handleEdit();
            // window.searchData = searchData;
            searchData();
        },
        searchData: searchData
    };

}();
