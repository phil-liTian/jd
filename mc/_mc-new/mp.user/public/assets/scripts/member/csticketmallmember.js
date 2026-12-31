var List = function () {

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($("#Mobile").val().trim()));
        rqData += "&cardNo=" + $("#CardNo").val().trim();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/CsTicketMallMemberView?groupID=" + App.getQueryStringByName('groupID')),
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

    var tabsClick = function (obj) {
        var index = $(obj).attr("data-index");
        $("li[name='liTab']").removeClass("active");
        $(obj).addClass("active");
        $("div[name='divContent']").hide();
        $("#divContent" + index).show();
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
            window.tabsClick = tabsClick;
        }
    };
}();