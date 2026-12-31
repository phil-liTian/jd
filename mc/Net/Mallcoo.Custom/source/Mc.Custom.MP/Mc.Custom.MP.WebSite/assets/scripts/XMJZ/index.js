var page = function () {
    //搜索
    let searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "&UserName=" + $('#UserName').val().trim();
        rqData += "&mobile=" + $('#mobile').val();
        rqData += "&CardNo=" + $('#CardNo').val();
        rqData += "&begin=" + $('#begin').val();
        rqData += "&end=" + $('#end').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=page.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/XMJZFreezeMembers/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }
    return {
        init: function () {
            $(".date-picker").datepicker({
                autoclose: true,
                format: 'yyyy-mm-dd',
                pickerPosition: 'bottom-left',
                clearBtn: true,
                language: 'cn'
            });
            $('#btnSearch').click(function () {
                searchData();
            });
            searchData();
        },
        searchData: searchData
    }
}();