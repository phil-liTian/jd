var List = function () {

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&openID=" + $("#OpenID").val().trim();
        rqData += "&miniOpenID=" + $("#MiniOpenID").val().trim();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/CsTicketMallUserView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#list').html(res);
                    const { OpenIDList, MemberCardConfigList } = res.Data
                    const _data = {
                        openIDList: OpenIDList,
                        memberCardConfigList: MemberCardConfigList,
                        groupID,
                        mallID,
                    }
                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: _data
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
            // window.tabsClick = tabsClick;
        },
        tabsClick: tabsClick
    };
}();