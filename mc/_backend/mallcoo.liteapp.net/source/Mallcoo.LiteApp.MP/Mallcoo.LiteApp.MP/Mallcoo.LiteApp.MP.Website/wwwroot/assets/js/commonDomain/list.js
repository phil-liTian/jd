;
//初始化页面的点击事件
var initEvent = function () {

    $("#btnAddRequest").click(function () {
        clickAddCommon(1);
    });

    $("#btnAddSocket").click(function () {
        clickAddCommon(2);
    });

    $("#btnAddUploadFile").click(function () {
        clickAddCommon(3);
    });

    $("#btnAddDownload").click(function () {
        clickAddCommon(4);
    });

    $("#btnAddBusiness").click(function () {
        clickAddCommon(5);
    });

    $("#btnConfirm").click(function () {
        var domainName = $.trim($("#domainName").val());
        if (!domainName) {
            App.showTips("域名不能为空！");
            return false;
        }
        var postData = {
            DomainType: $("#hiddenDomainType").val(),
            DomainName: domainName
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/WxMiniAppCommonDomainApi/AddCommonDomain",
            success: function (res) {
                console.log(res);
                if (res.m == 1) {
                    App.showTips("保存成功", 1000, function () {
                        getWxMiniAppCommonDomainList();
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

var clickAddCommon = function (domainType) {
    $("#hiddenDomainType").val(domainType);
    var title = getTitle(domainType);
    $("#domainTypeTitle").html(title);
    $("#domainName").val("");
    $("#divAdd").modal("show");
};

var getTitle = function (domainType) {
    switch (domainType) {
        case 1:
            return "Request域名";
        case 2:
            return "Socket域名";
        case 3:
            return "UploadFile域名";
        case 4:
            return "DownloadFile域名";
        case 5:
            return "业务域名";
    };
};

var getWxMiniAppCommonDomainList = function () {
    var postData = {
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppCommonDomainApi/GetCommonDomaines",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                var strHtml = doT.template($("#domainTemplate").html())(res.d.RequestDomaines);
                $('#tbRequestList').html(strHtml);
                strHtml = doT.template($("#domainTemplate").html())(res.d.WsRequestDomaines);
                $('#tbSocketList').html(strHtml);
                strHtml = doT.template($("#domainTemplate").html())(res.d.UploadDomaines);
                $('#tbUploadFileList').html(strHtml);
                strHtml = doT.template($("#domainTemplate").html())(res.d.DownloadDomains);
                $('#tbDownloadList').html(strHtml);
                strHtml = doT.template($("#domainTemplate").html())(res.d.WebviewDomaines);
                $('#tbBusinessList').html(strHtml);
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

var removeDomain = function (id) {
    if (!confirm("确定要移除当前域名吗？")) {
        return false;
    }
    var postData = {
        CommonDomainId: id
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppCommonDomainApi/DeleteCommonDomain",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("删除成功", 1000, function () {
                    getWxMiniAppCommonDomainList();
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


var initData = function () {
    getWxMiniAppCommonDomainList();
};

var List = {
    init: function () {
        initEvent();
        initData();
    },
    remove: removeDomain
};