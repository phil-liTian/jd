
var UC = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

    //查找列表
    var getList = function (pageIndex) {

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {};
        postData.mallId = Tools.GetParam("mallid") || Tools.GetParam("mallID") || Tools.GetParam("mallId") || "";
        postData.uc = {};
        postData.uc.Name = $("#txt_Name").val();//渠道名称
        postData.pageIndex = pageIndex || 1;
        postData.pageSize = PageSize;
        postData.responseType = "json";

        $.ajax({
            type: "Get",
            data: postData,
            url: "/api/coupon/Channel/UseChannelListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.code == 1 && res.data) {
                    var html = UCListView.getListView(res.data);
                    $("#list").html(html);
                } else if (typeof res === "string") {
                    // 兼容旧接口返回 HTML 的场景
                    $("#list").html(res);
                } else {
                    $("#list").html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                $("#list").html("加载失败，请重试");
            }
        });
    }

    var handleForm = function () {

        $("#btnSearch").click(function () {
            PageIndex = 1;
            getList(PageIndex);
        });

    }

    //初始化
    return {
        init: function () {
            handleForm();
            getList(PageIndex);
            window.getList = getList;
        },
        getList: getList,
    };
}();