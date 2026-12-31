

var List = {

    data: {},
    //初始化页面数据
    init: function () {
        this._initEvent();
        this.getListData(1);
    },
    _initEvent: function () {
        //新增按钮事件
        $("#btnAdd").click(addConfig);
        //搜索按钮事件
        $("#btnSearch").click(function () {
            _getListData(1);
        });
        
    },

    getListData: function (pageIndex) {
        _getListData(pageIndex);
    },

    remove: function (configId) {
        removeItem(configId);
    }
}
// 删除
var removeItem = function (configId) {
    if (!confirm("确定要删除吗?")) {
        return false;
    }

    var postData = {
        ID: configId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/DeleteConfig",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            App.showTips("删除成功", 1000, function () {
                location.reload();
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

//获取页面数据
var _getListData = function (pageIndex, successCallback) {
    var postData = {
        PageIndex: pageIndex,
        CreateTime: $("#beginTime").val(),
        LastUpdateTime: $("#showBeginTime").val(),
        Desc: $("#keyword").val(),
       
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/GetConfigList",
        success: function (res) {
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#ConfigTemplate").html())(res.d);;
            $('#divList').html(strHtml);
            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "List.getListData({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

//添加小程序配置文件
var addConfig = function () {
    window.open("/Config/AddConfig", "_self");
};

