;

//获取数据
var getData = function (configId) {
    var postData = { ID: configId };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);

    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/JdMiniAppConfigApi/GetJdMiniAppConfig",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            $("#mallId").val(res.d.MallID);
            $("#appId").val(res.d.AppID);
            $("#appsecret").val(res.d.AppSecrect);
            $("#selOpenGetToken").val(res.d.IsOpenGetToken == true ? "1" :"0");
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });

}

//保存数据
var saveData = function () {
    var postData = {
        ID: $("#ConfigId").val(),
        MallID: $.trim($("#mallId").val()),
        AppID: $.trim($("#appId").val()),
        AppSecrect: $.trim($("#appsecret").val()),
        IsOpenGetToken: $("#selOpenGetToken").val() == "1"?true: false
    };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/JdMiniAppConfigApi/AddOrUpdateJdMiniAppConfig",
        success: function (res) {
            console.log(res);
            if (res.m == 1) {
                var msg = "保存成功";
                App.showTips(msg, 1000, function () {
                    location.href = "/JdMiniAppConfig/List";
                });
            }
            else {
                App.showTips("保存失败!");
            }
            App.unblockUI(pageContent);

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });

}


var Add = {
    //初始化数据
    init: function (configId) {
        if (configId >= 1) {
            getData(configId);
        }
        this._initEvent();
    },
    _initEvent: function () {
        $("#btnSave").click(saveData);
    }
};