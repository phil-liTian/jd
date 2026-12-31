var List = function () {

    initContorll = function () {

        $(".searchButton").click(function () {
            loadList()
        });
    }
    function loadList(pageIndex) {

        pageIndex = pageIndex || 1;

        var rqData = "&CardNo=" + $('#CardNo').val().trim();

        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&BFCCustomMemberRightId=" + $('#BFCCustomMemberRightId').val();
        rqData += "&ZhiFuBaoLevel=" + $('#ZhiFuBaoLevel').val();
        rqData += "&userName=" + $('#UserName').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=List.loadList";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/BCCustomMenberRights/ReceiveListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);

                    $(".changeStatus").click(function () {
                        changeStatus({ id: $(this).data("id"), status: $(this).data("status") })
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

    return {
        init: function () {
            initContorll();
            loadList()
        },
        loadList: loadList
    }
}();