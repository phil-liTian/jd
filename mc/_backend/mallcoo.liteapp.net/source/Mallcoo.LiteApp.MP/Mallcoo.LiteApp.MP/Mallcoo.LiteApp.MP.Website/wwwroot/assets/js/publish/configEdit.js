;
var initEvent = function () {
    $("#btnSave").click(function () {
        var testContent = $("#txtTestContent").val();
        if (!testContent) {
            alert("测试内容不能为空");
            return;
        }
        var productContent = $("#txtProductContent").val();
        if (!productContent) {
            alert("生产内容不能为空");
            return;
        }
        var postData = {
            ConfigFileName: $("#hiddenConfigFileName").val(),
            TestContent: testContent,
            ProductContent: productContent
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/PublishApi/UpdateConfigContent",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("操作成功！");
                }
                else {
                    App.showTips(res.e);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });
};

var getConfigFileName = function (configFileNameType) {
    return configFileNameType == 1 ? "ext.json" : "project.config.json";
};

var initData = function (configFileNameType) {
    var configFileName = getConfigFileName(configFileNameType);
    $("#hiddenConfigFileName").val(configFileName);
    $("#spanConfigFileName").html(configFileName);
    showFileContent();
};

var showFileContent = function () {
    var postData = {
        ConfigFileName: $("#hiddenConfigFileName").val()
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/GetConfigContent",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                if (res.d) {
                    $("#txtTestContent").html(res.d.TestContent);
                    $("#txtProductContent").html(res.d.ProductContent);
                }
            }
            else {
                App.showTips(res.e);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

var ConfigEdit = {
    init: function (configFileNameType) {
        initEvent();
        initData(configFileNameType);
    }
};
