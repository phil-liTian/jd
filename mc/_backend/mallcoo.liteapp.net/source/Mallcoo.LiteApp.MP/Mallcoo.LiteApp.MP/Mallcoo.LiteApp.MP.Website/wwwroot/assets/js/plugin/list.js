;
//初始化页面的点击事件
var initEvent = function () {

    $("#btnAddPlugin").click(function () {
        $("#operateTypeTitle").html("添加");
        $("#divAdd").modal("show");
        clearFormContent();
    });


    $("#btnConfirm").click(function () {
        var pluginName = $("#pluginName").val();
        if (!pluginName) {
            App.showTips("插件名称不能为空！");
            return false;
        }
        var tag = $("#tag").val();
        if (!tag) {
            App.showTips("插件标记不能为空！");
            return false;
        }
        var pluginAppId = $("#pluginAppId").val();
        if (!pluginAppId) {
            App.showTips("插件appid不能为空！");
            return false;
        }
        var version = $("#version").val();
        if (!version) {
            App.showTips("插件版本不能为空！");
            return false;
        }
        var pluginState = $("#selPluginState").val();
        var pluginId = $("#hiddenPluginId").val();
        var exportStr = $("#export").val();
        var url = "/api/PluginApi/AddPlugin";
        if (pluginId) {
            url = "/api/PluginApi/UpdatePlugin";
        }
        var postData = {
            ID: pluginId,
            PluginName: pluginName,
            Tag: tag,
            PluginAppId: pluginAppId,
            Version: version,
            IsInternal: $("#selIsInternal").val() == "1" ? true:false,
            PluginState: pluginState,
            Export: exportStr
        };

        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                console.log(res);
                if (res.m == 1) {
                    App.showTips("保存成功", 1000, function () {
                        $("#divAdd").modal("hide");
                        getPluginList(1);
                    });
                } else {
                    App.showTips(res.e);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    });
}

var clearFormContent = function() {
    $("#pluginName").val("");
    $("#tag").val("");
    $("#pluginAppId").val("");
    $("#version").val("");
    $("#selPluginState").val("1");
    $("#selIsInternal").val("0");
    $("#hiddenPluginId").val("");
    $("#export").val("");
};
var getPluginList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }
    var postData = {
        PageIndex: pageIndex,
        PageSize: 10
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PluginApi/GetPlugines",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                var strHtml = doT.template($("#pluginTemplate").html())(res.d.Plugines.Data);
                $('#tbPluginList').html(strHtml);
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.d.Plugines.TotalCount,
                    ajaxProviderFormat: "List.getPluginList({0})"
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

var getPlugin = function (pluginId, callback) {
    var postData = {
        PluginId: pluginId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PluginApi/GetPlugin",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m !=1) {
                App.showTips("加载数据失败，请稍后再试！");
                return false;
            }
            //填充页面的基本数据
            return callback(res.d);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var updatePlugin = function (id) {
    getPlugin(id, function (plugin) {
        if (!plugin) {
            return false;
        }
        clearFormContent();
        $("#hiddenPluginId").val(id);
        $("#pluginName").val(plugin.PluginName);
        $("#tag").val(plugin.Tag);
        $("#pluginAppId").val(plugin.PluginAppId);
        $("#version").val(plugin.Version);
        $("#export").val(plugin.Export);
        $("#selIsInternal").val(plugin.IsInternal == true ? "1":"0");
        $("#selPluginState").val(plugin.PluginStateValue);
    });
    $("#hiddenPluginId").val(id);
    $("#divAdd").modal("show");
}

var initData = function () {
    getPluginList(1);
};

var List = {
    currentPageIndex: 1, //当前页面
    init: function () {
        initEvent();
        initData();
    },
    getPluginList: getPluginList,
    update: updatePlugin
};