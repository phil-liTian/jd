;
//初始化页面的点击事件
var initEvent = function () {

    //点击查询
    $("#btnSearch").click(function () {
        getPublishList(1);
    });

    $("#btnEditConfig").click(function () {
        $("#divConfigEdit").modal("show");
    });

    $("#btnEditExtJson").click(function () {
        window.open("/Publish/ConfigEdit?configFileNameType=1", "_self");
    });

    $("#btnProjectConfigJson").click(function () {
        window.open("/Publish/ConfigEdit?configFileNameType=2", "_self");
    });

    $("#btnRelease").click(function () {
        var postData = {
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/PublishApi/GetIsCanRelease",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    if (res.d.CanRelease) {
                        loginWechatDevTool();
                    }
                    else {
                        App.showTips("当前有小程序未完成发布！");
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
    });


    //发布登录确认 去拉取分支列表
    $("#btnSureLogin").click(function () {
        var postData = {

        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/PublishApi/GetReleaseInfo",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1 && res.d) {
                    $("#spanLastSubmitVersion").html(res.d.LastSubmitVersion);
                    var strHtml = doT.template($("#StandardBranchTemplate").html())(res.d.Branches);
                    strHtml = '<option value="">请选择</option>' + strHtml;
                    $('#selStandardBranch').html(strHtml);

                    //var strHtmlCustom = doT.template($("#CustomBranchTemplate").html())(res.d.CustomBranches);
                    //strHtmlCustom = '<option value="">请选择</option>' + strHtmlCustom;
                    //$('#selCustomBranch').html(strHtmlCustom);

                    $("#divLiteapp").modal("hide");
                    $("#divReleaseLiteapp").modal("show");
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

    //开始发布
    $("#btnSureRelease").click(function () {
        var version = $("#txtSubmitVersion").val();
        if (!version) {
            alert("请输入版本号");
            return;
        }

        var standardBranch = $("#selStandardBranch").val();
        if (!standardBranch) {
            alert("请选择分支！");
            return;
        }

        var releaseType = $("#selReleaseType").val();
        if (!releaseType) {
            alert("请选择发布版本");
            return;
        }

        //var customeBranch = $("#selCustomBranch").val();
        //if (!customeBranch) {
        //    alert("请选择定制版分支！");
        //    return;
        //}

        var plugins = [];
        $('input[name="ckbPlugins"]:checked').each(function (i) {
            plugins.push($(this).val());
        });
        var postData = {
            StandardBranch: standardBranch,
            Version: version,
            Desc: $("#txtDesc").val(),
            ReleaseType: releaseType,
            //CustomeBranch: customeBranch,
            DevToolPort: $("#hidDevToolPort").val(),
            Plugins: plugins
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/PublishApi/SureRelease",
            success: function (res) {
                console.log(res);
                if (res.m == 1) {
                    App.showTips("操作成功！");
                    $("#divReleaseLiteapp").modal("hide");
                    window.open("/Publish/ProcessList?publishId=" + res.d, "_self");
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

var getPublishList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }
    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        PublishState: $("#sel_publishState").val(),
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/GetPublishList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                var resultData = res.d.PublishList.Data;
                var strHtml = doT.template($("#publishListTemplate").html())(resultData);
                $('#tbPublishList').html(strHtml);
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.d.PublishList.TotalCount,
                    ajaxProviderFormat: "List.getPublishList({0})"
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

var uploadCode = function (id) {
    if (!confirm("确定要上传代码吗？")) {
        return false;
    }
    var postData = {
        PublishId: id
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/PublishApi/UploadCode",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("操作成功，代码上传中!", 1000, function () {
                    getPublishList();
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
                $("#imgQrLiteapp").attr("src", JSON.parse(res.d.Base64LoginCode).qrcode);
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
};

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
                $("#imgQrLiteapp").attr("src", JSON.parse(res.d.Base64LoginCode).qrcode);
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

var watchDetail = function (publishId) {
    window.open("/Publish/ProcessList?publishId=" + publishId, "_self");
};

var List = {
    currentPageIndex: 1, //当前页面
    init: function () {

        $("[data-toggle='popover']").popover();
        initEvent();
        $("#btnSearch").click();

    },

    getPublishList: getPublishList,
    uploadCode: uploadCode,
    login: login,
    loginSure: loginSure,
    watchDetail: watchDetail

};
