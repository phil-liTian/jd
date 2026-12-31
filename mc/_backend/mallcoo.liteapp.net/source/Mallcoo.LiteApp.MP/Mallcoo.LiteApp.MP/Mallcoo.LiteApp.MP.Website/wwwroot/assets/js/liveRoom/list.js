var initEvent = function () {
    //点击查询
    $("#btnSearch").click(function () {
        getLiveRoomList(1);
    });

    //点击新增
    $("#btnAdd").click(function () {
        window.open("/LiveRoom/Add?mallID=" + List.mallId + "&appId=" + $("#sel_AppId").val() +"&groupID=1", "_self");
    });

    //点击获取体验码
    $(".btnshare").live("click", function () {

        var appId = $(this).attr("data-appId");
        var mallId = $(this).attr("data-mallId");
        var roomId = $(this).attr("data-roomId");

        $.ajax({
            type: "POST",
            url: '/api/WxMiniAppCodeApi/GetCode',
            data: { MiniAppId: appId, Path: 'https://m.mallcoo.cn/a/liteapp/' + mallId + '/live?roomId=' + roomId },
            success: function (res) {
                var data = 'data:image/png;base64,' + res.d;
                $("#imgShare").attr("src", data);
                $("#divShare").modal("show");
            },
            error: function (res) {
            }
        });


    });



    // 加载小程序下拉框
    getLiteApps();
}
// 获取商场小程序
var getLiteApps = function () {
    $.ajax({
        type: "POST",
        url: "/api/WxMiniAppApi/GetLiteAppMalls?mallId=" + List.mallId,
        success: function (res) {
            res.d = res.d || [];
            var strHtml = doT.template($("#AppsTemplate").html())(res.d);
            $('#sel_AppId').html(strHtml);
            if (res.d.length > 0) {
                var appid = res.d[0].AppID;
                $("#sel_AppId").val(appid).trigger("change");
                $("#btnSearch").click();
            }
        },
        error: function (res) {
        }
    });
}
// 分页
var getLiveRoomList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }
    //自动去掉页面选中
    if ($("#selectAll").attr("checked")) {
        $("#selectAll").click();//暂时没有其他的解决方案
    }


    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        AppId: $("#sel_AppId").val(),//小程序ID
        RoomId: $("#txt_RoomId").val(),//房间号
        RoomName: $("#txt_RoomName").val(),//直播间名称
        AnchorName: $("#txt_AnchorName").val(),//主播昵称
        AnchorWechat: $("#txt_AnchorWechat").val(),//主播微信号
        LiveStatus: $("#sel_LiveStatus").val(),//直播状态
        MallId: List.mallId,//商场Id
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/LiveRoomApi/PageList",
        success: function (res) {
            res.d.Data = res.d.Data.map(function (x) {
                var style = '';
                switch (x.LiveStatus) {
                    case 101://直播中
                        style = 'text-danger';
                        break;
                    case 102://未开始
                        style = 'text-success';
                        break;
                    case 103://已结束
                    case 104://禁播
                    case 107://过期
                        style = 'text-muted';
                        break;
                    case 105://暂停中
                    case 106://异常
                        style = 'text-warning';
                        break;
                    default:
                        break;
                }
                x.style = style;
                return x;
            })
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#tbRoomTemplate").html())(res.d.Data);

            $('#tbLiveRoomList').html(strHtml);

            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.TotalCount,
                ajaxProviderFormat: "getLiveRoomList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}


var List = {
    currentPageIndex: 1, //当前页面
    init: function () {
        initEvent();
    }
};