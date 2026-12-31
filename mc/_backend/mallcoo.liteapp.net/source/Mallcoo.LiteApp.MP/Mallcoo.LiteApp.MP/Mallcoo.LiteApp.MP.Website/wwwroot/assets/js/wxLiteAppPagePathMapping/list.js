;
//初始化页面的点击事件
var initEvent = function () {
    //点击新增
    $("#btnAdd").click(function () {
        window.open("/WxLiteAppPagePathMapping/Add", "_self");
    });

    //点击查询
    $("#btnSearch").click(function () {
        getWxMiniAppPathMappingList(1);
    });
}

//编辑
var editMiniAppPathMapping = function (mappingId) {
    location.href = "/WxLiteAppPagePathMapping/Add?pathMappingId=" + mappingId;
}

//移除
var removeMiniAppPathMapping = function (mappingId) {
    if (!confirm("确定要移除当前的映射吗？")) {
        return false;
    }
    var postData = {
        MappingId: mappingId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppPagePathMappingApi/DeleteMiniAppPathMapping",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("移除成功", 1000, function () {
                    getWxMiniAppPathMappingList();
                });
            }
            else {
                App.showTips(res.e);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var getWxMiniAppPathMappingList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }

    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        BusinessName: $("#txt_BusinessName").val()
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppPagePathMappingApi/GetWxMiniAppPathMappings",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#liteMappingTemplate").html())(res.d.MiniAppPathMappings.Data);
            $('#tbWxMiniMappingList').html(strHtml);
            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.MiniAppPathMappings.TotalCount,
                ajaxProviderFormat: "List.getWxMiniAppPathMappingList({0})"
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
        $("[data-toggle='popover']").popover();
        initEvent();
        $("#btnSearch").click();
    },

    getWxMiniAppPathMappingList: getWxMiniAppPathMappingList,
    remove: removeMiniAppPathMapping,
    edit: editMiniAppPathMapping
};