var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        var rqData = "mallId=" + $('#Mall_ID').val();
        rqData += "&keyword=" + $('#keyword').val();
        rqData += "&tagType=3";
        rqData += "&businessType=1";
        rqData += "&hasCommon=true";
        rqData += "&pageIndex=" + pageIndex || 1;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Mall/MallTagListView",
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
            searchData();
        }
    };
}();