;

//获取数据
var getData = function (configId) {
    var postData = { ID: configId };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);

    window.QRCodeConfigApi.getQRCodeConfig(postData)
        .then(function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            $("#businessName").val(res.d.Name);
            $("#businessUrlParam").val(res.d.UrlParam);

        })
        .catch(function (res) {
            App.unblockUI(pageContent);
        });

}

//保存数据
var saveData = function () {
    var postData = {
        Name: $.trim($("#businessName").val()),
        UrlParam: $.trim($("#businessUrlParam").val()),
        ID: $("#ConfigId").val() || "",
        IsAppLevel: !!$("#IsAppLevel").attr("checked")
    };
    var pageContent = $('#divContent');
    App.blockUI(pageContent, false);
    window.QRCodeConfigApi.addOrUpdateQRCodeConfig(postData)
        .then(function (res) {
            console.log(res);
            if (res.m == 1) {
                App.showTips("保存成功！", 1000, function () {
                    var publicPath = window.publicPath || '';
                    location.href = publicPath + "QRCodeConfig/List";
                });
            }
            else {
                App.showTips("保存失败!");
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
        $("#configId").val(configId);
        if (configId != "" && configId != null) {
            getData(configId);
        }
        this._initEvent();
    },
    _initEvent: function () {
        $("#btnSaveConfig").click(saveData);
    }
};