var Index = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //分页数据
    PageData: [],

    //初始化
    Init: function () {
        Index.PageSelect(1);
    },

    /**
     * 分页查询
     * @param pageIndex 页数
     */
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.MallID = Tools.GetParam("mallID");;
        postData.Name = $("#txt_AppName").val();
        postData.pageIndex = pageIndex;
        postData.pageSize = Index.PageSize;

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/ThirdPartyPutIn/ThirdPartyAppInPage",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    $("#tbody_Data").html(new EJS({ element: "IndexTemplate" }).render(res));
                    if (res.Data.ThirdPartyAPP.length == 0) {
                        $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>")
                    }
                    //加载分页
                    $("#div_Page").html(res.Page);

                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },

    //编辑开发者应用
    EditApp: function (devId, appId) {
        //跳转链接
        location.href = "/ThirdPartyPutIn/Edit?DevId=" + devId + "&AppId=" + appId + "&MallID=" + Tools.GetParam("mallID") + "&groupID=1";
    },
};