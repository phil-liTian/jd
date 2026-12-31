;
//初始化页面的点击事件
var initEvent = function () {
    //点击查询
    $("#btnSearch").click(function () {
        getWxMiniAppLogList(1);
    });
    //获取商场id和小程序昵称下拉框
    getLiteAppMalls();
}
var getLiteAppMalls = function () {
    $.ajax({
        type: "POST",
        url: "/api/WxMiniAppApi/GetLiteAppMalls?mallId=",
        success: function (res) {
            debugger;
            console.log(res);
            var strHtml = doT.template($("#mallsTemplate").html())(res.d);
            strHtml = '<option value="0">全部</option>' + strHtml;
            $('#txt_liteappID').html(strHtml);
        },
        error: function (res) {
        }
    });
}


//获取配置的小程序打包列表
var getWxMiniAppLogList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }

    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        UUID: $("#txt_UUID").val(),
        MallID: $("#txt_liteappID").val()
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppLogApi/GetWxMiniAppLogs",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#liteLogTemplate").html())(res.d.MiniAppLogs.Data);
            $('#tbWxMiniLogList').html(strHtml);
            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.MiniAppLogs.TotalCount,
                ajaxProviderFormat: "List.getWxMiniAppLogList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//操作历史
var getBehavierList = function (pageIndex) {
    var postData = {
        UUID: List.currentUUID,
        PageIndex: pageIndex,
        PageSize: 10
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppLogApi/WxMiniAppBehaviers",
        success: function (res) {
            var strHtml = doT.template($("#behavierTemplate").html())(res.d.MiniAppBehaviers.Data);
            $('#divBehavierList').html(strHtml);
            $("#behavierPager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.MiniAppBehaviers.TotalCount,
                ajaxProviderFormat: "List.getBehavierList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

var openBehavierList = function (uuid) {
    $("#divBehavier").modal("show");
    List.currentUUID = uuid;
    getBehavierList(1);
};
var List = {
    currentPageIndex: 1, //当前页面
    currentUUID: null,
    init: function () {
        $("[data-toggle='popover']").popover();
        initEvent();
        $("#btnSearch").click();
    },

    getWxMiniAppLogList: getWxMiniAppLogList,
    openBehavierList: openBehavierList
};