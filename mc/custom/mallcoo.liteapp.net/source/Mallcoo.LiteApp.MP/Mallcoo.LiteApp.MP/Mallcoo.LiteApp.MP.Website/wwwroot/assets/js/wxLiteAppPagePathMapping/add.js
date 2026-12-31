;
//初始化页面事件
var initEvent = function (liteId) {
    //提交
    $("#btnSubmitExp").click(function () {
        var pagePath = $("#pagePath").val();
        if (pagePath == "") {
            alert("请输入小程序路径");
            return;
        }

        var businessName = $("#businessName").val();
        if (businessName == "") {
            alert("请输入业务名称");
            return;
        }
        var postData = {
            ID: $("#hidID").val(),
            PagePath: pagePath,
            BusinessName: businessName,
        };
        var pageContent = $('#configtable');
        var url = "/api/WxMiniAppPagePathMappingApi/AddLiteAppPathMapping";
        if ($("#hidID").val()) {
            url = "/api/WxMiniAppPagePathMappingApi/UpdateMiniAppPathMapping";
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("保存成功！", 1500, function () {
                        location.href = "/WxLiteAppPagePathMapping/List";
                    });
                }
                else {
                    App.showTips("保存失败！");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });

}

var initAddEvent = function (pagePathMappingId) {
    getMiniAppPagePathMapping(pagePathMappingId, function (pagePathMapping) {
        if (!pagePathMapping) {
            return false;
        }
        $("#pagePath").val(pagePathMapping.PagePath);
        $("#businessName").val(pagePathMapping.BusinessName);
    });
}

var getMiniAppPagePathMapping = function (pagePathMappingId, callback) {
    var postData = {
        PagePathMappingId: pagePathMappingId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppPagePathMappingApi/GetWxMiniAppPagePathing",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m != 1) {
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

var Add = {
    pagePathMappingId: 0,
    //初始化页面
    init: function (pagePathMappingId) {
        this.pagePathMappingId = pagePathMappingId;
        if (pagePathMappingId > 0) {
            $("#hidID").val(pagePathMappingId);
            initAddEvent(pagePathMappingId);
        }
        initEvent();
    }
};