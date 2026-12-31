;

//获取数据
var getData = function (configId) {
    var postData = { ID: configId };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);

    window.AuthFileApi.getAuthFile(postData)
        .then(function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            $("#mallId").val(res.d.MallID);
            $("#appId").val(res.d.AppID);
            $("#authcontent").val(res.d.AuthContent);
            $("#name").val(res.d.Name);
        })
        .catch(function (res) {
            App.unblockUI(pageContent);
        });

}

//保存数据
var saveData = function () {
    var postData = {
        ID: $("#ConfigId").val(),
        MallID: $("#mallId").val(),
        AppID: $("#appId").val(),
        AuthContent: $("#authcontent").val(),
        Name: $("#name").val()
    };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);
    window.AuthFileApi.addOrUpdateAuthFile(postData)
        .then(function (res) {
            console.log(res);
            if (res.m == 1) {
                App.showTips("保存成功！", 1000, function () {
                    var publicPath = window.publicPath || '';
                    location.href = publicPath + "AuthFile/List";
                });
            }
            else {
                App.showTips("保存失败！");
            }
            App.unblockUI(pageContent);

        })
        .catch(function (res) {
            App.unblockUI(pageContent);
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