;
var initPublishData = function () {
    if (ProcessList.IsFinished) {
        return;
    }
    var postData = {
        PublishId: ProcessList.PublishId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/GetPublish",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                bindPublishInfo(res.d);
                bindProcessInfo(res.d.Record);
                ProcessList.IsFinished = res.d.IsFinished;
                if (ProcessList.IsFinished) {
                    return;
                }
                setTimeout("initPublishData()", 3000);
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

var bindPublishInfo = function (publishInfo) {
    $("#spanBranch").html(publishInfo.BranchName);
    $("#spanVersion").html(publishInfo.Version);
    $("#spanDesc").html(publishInfo.Desc);
    $("#spanCreator").html(publishInfo.Creator);
    $("#spanCreateTime").html(publishInfo.CreateTimeText);
};

var bindProcessInfo = function (processInfo) {
    var strHtml = doT.template($("#processListTemplate").html())(processInfo);
    $('#divProcessList').html(strHtml);
};

var login = function () {
    var postData = {
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/LoginWechatDevTool",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                $("#imgQrLiteapp").attr("src", res.d.Base64LoginCode);
                $("#hidDevToolPort").val(res.d.LoginDevToolPort);
                $("#divLiteapp").modal("show");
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

var loginSure = function () {
    var postData = {
        LoginDevToolPort: $("#hidDevToolPort").val(),
        PublishId: ProcessList.PublishId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/SureLoginWechatDevTool",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                $("#divLiteapp").modal("hide");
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

//发布 先要登录
var loginWechatDevTool = function () {
    var postData = {
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/LoginWechatDevTool",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                $("#imgQrLiteapp").attr("src", res.d.Base64LoginCode);
                $("#hidDevToolPort").val(res.d.LoginDevToolPort);
                $("#divLiteapp").modal("show");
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
var ProcessList = {
    IsFinished: false,
    PublishId: 0,
    init: function (publishId) {
        this.PublishId = publishId;
        initPublishData();
    },
    login: login,
    loginSure: loginSure
};
