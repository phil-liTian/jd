var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&userid=" + $("#userid").val().trim();

        rqData += "&cardNo=" + $("#cardNo").val().trim();
        rqData += "&loginOffWays=" + $("#loginOffWays").val();
        rqData += "&cardTitle=" + $("#cardTitle").val().trim();
        rqData += "&cardTypeID=" + $("#cardTypeID").val().trim();

        rqData += "&loginOffTimeStart=" + $('#LoginOffTimeStart').val();
        rqData += "&loginOffTimeEnd=" + $('#LoginOffTimeEnd').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
      
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/LoginOffMemberListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#list').html(res);
                    const { Data, PageIndex, PageSize, TotalCount} = res.Data
                    const mockData = {
                        list: Data,
                        totalCount: TotalCount,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                        loginOffWaysDict: LoginOffWaysDict
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: mockData,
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
                //fixedTableColumn();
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

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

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