;

//获取数据
var getData = function (configId) {
    var postData = { ID: configId };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);

    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/GetConfig",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            $("#Content").val(res.d.Desc);
            $("#extJsonContent").val(res.d.ExtJson);

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });

}

//保存数据
var saveData = function () {
    var postData = {
        Desc: $("#Content").val(),
        ExtJson: $("#extJsonContent").val(),
        ID: $("#configId").val() || 0
    };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/AddOrUpdateConfig",
        success: function (res) {
            console.log(res);
            if (res.m == 1) {
                App.showTips("保存成功！", 1000, function () {
                    location.href = "/Config/List";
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
        $("#configId").val(configId);
        if (configId >= 1) {
            getData(configId);
        }
        this._initEvent();
    },
    _initEvent: function () {
        $("#btnSaveConfig").click(saveData);
    }
};