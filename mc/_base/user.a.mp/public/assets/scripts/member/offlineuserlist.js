var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "userName=" + $('#formInfo #UserName').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&cardno=" + $('#CardNO').val().trim();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/OffLineUserListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "nickName=" + $('#formInfo #NickName').val().trim();
        rqData += "&status=" + $('#status').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&mallid=" + $('#Mall_ID').val();

        window.open("/Member/ExportUserByCondition?" + rqData);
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
            window.searchData = searchData;
            //window.showExport = showExport;
        }
    };
}();