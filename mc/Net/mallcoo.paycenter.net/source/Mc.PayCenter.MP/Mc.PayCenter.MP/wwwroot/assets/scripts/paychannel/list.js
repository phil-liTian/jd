; (function () {
    var currentIndex = 1;


    //初始化事件
    function initEvent() {
        //搜索按键点击事件
        $("#btnSearch").click(function () {
            searchList();
        });

        //搜索按键点击事件
        $("#btnAdd").click(function () {
            location.href = "/paychannel/AddChannelInfo";
        });

        $(".btnEditChannel").live("click",function () {
            location.href = "/paychannel/AddChannelInfo?id="+$(this).data("id");
        });

        $(".btnEditUrlRoute").live("click", function () {
            location.href = "/paychannel/UrlRoute?id=" + $(this).data("id");
        });

        $(".btnEditParams").live("click", function () {
            location.href = "/paychannel/Params?id=" + $(this).data("id");
        });
    }

    //支付渠道组页面
    $(document).delegate("label[name=goChannelGroup]", 'click', function () {
        var id = $(this).data("id");
        location.href = "/PayChannel/AddChannelGroup/"+ id;
    });


    //查询方法
    function searchList(index) {
        //设置当前页面地址
        currentIndex = index || 1;
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: {
                pageIndex: index,
                pageSize : 10
            },
            type: "POST",
            url: "/api/PayChannelApi/GetChannelInfoList",
            success: function (res) {
                if (res.Code == 1) {
                    var channelList = res.Data.Data;
                    var strHtml = doT.template($("#ChannelTemplate").html())(channelList);
                    $('#tbChannelList').html(strHtml);
                    $("#pager").mcPager({
                        pageIndex: res.Data.PageIndex,
                        pageSize: 10,
                        className: "pagination",
                        totalPageCount: res.Data.TotalCount,
                        ajaxProviderFormat: "List.searchList({0})"
                    });
                    return false;
                }
                App.showTips(res.Message);
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    window.List = {
        init: function () {
            initEvent();
            $("#btnSearch").click();
        },
        searchList: searchList
    };
}())