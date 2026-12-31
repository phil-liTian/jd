var List = (function () {
    var currentIndex = 1;

    var initEvent = function () {
        $(document).on("click", "#btnSearch", function () {
            searchList();
        });

        $(document).on("click", "#btnAdd", function () {
            location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/AddChannelInfo");
        });

        $(document).on("click", ".btnEditChannel", function () {
            location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/AddChannelInfo?id=" + $(this).data("id"));
        });

        $(document).on("click", ".btnEditUrlRoute", function () {
            location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/UrlRoute?id=" + $(this).data("id"));
        });

        $(document).on("click", ".btnEditParams", function () {
            location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/Params?id=" + $(this).data("id"));
        });

        $(document).on("click", "label[name=goChannelGroup]", function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/AddChannelGroup?id=" + id);
        });
    };

    var searchList = function (index) {
        currentIndex = index || 1;
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: {
                pageIndex: currentIndex,
                pageSize: 10
            },
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/PayChannelApi/GetChannelInfoList"),
            success: function (res) {
                if (res.Code == 1) {
                    var channelList = res.Data.Data || [];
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
                App.showTips(res.Message);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    return {
        init: function () {
            initEvent();
            searchList();
        },
        searchList: searchList
    };
}());
