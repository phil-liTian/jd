//commonCode并不直接对外提供方法
var commonCode = {
    getCurrentData: function () {
        return {
            MiniId: $("#sel_AppId option:selected").val(),
            AppId: $("#sel_AppId option:selected").attr("data-AppId")
        };
    }
};

// 获取业务数据
var getBusinessMiniAppData = function () {
    var postData = {
        MallId: liteappCommonCodeData.mallId,
        CommonCodeBussiness: liteappCommonCodeData.business,
        NeedPublished: true
    };
    $.ajax({
        type: "POST",
        url: "/api/liteapp/ComponentApi/GetBusinessMiniAppData",
        contentType: "application/json",
        data: JSON.stringify(postData),
        success: function (res) {
            for (var i = 0; i < res.d.Business.length; i++) {
                if (res.d.Business[i].BusinessKey == liteappCommonCodeData.business) {
                    $("#txt_Business").val(res.d.Business[i].BusinessValue);
                }
            }
            $("#sel_Environment").val(res.d.SelectedEnvironment).trigger("change");
            getLiteApps(res.d.SelectedMiniId);
        },
        error: function (res) {
        }
    });
}

//交互设计
$("#sel_Environment").change(function () {
    if ($(this).val() == 1) {
        $("#div_miniIdSelect").hide();
    } else {
        $("#div_miniIdSelect").show();
    }
});

// 获取项目小程序
var getLiteApps = function (miniId) {
    $.ajax({
        type: "POST",
        url: "/api/liteapp/WxMiniAppApi/GetLiteAppMalls",
        contentType: "application/json",
        data: JSON.stringify({ mallId: liteappCommonCodeData.mallId }),
        success: function (res) {
            res.d = res.d || [];
            var strHtml = doT.template($("#AppsTemplate").html())(res.d);
            $('#sel_AppId').html(strHtml);
            if (miniId) {
                $("#sel_AppId").val(miniId).trigger("change");
            } else if (res.d.length > 0) {
                $("#sel_AppId").val(res.d[0].ID).trigger("change");
            }
        },
        error: function (res) {
        }
    });
}

//保存通用码设置
var saveCommonCodeSet = function (callback) {
    $.ajax({
        type: "POST",
        url: "/api/liteapp/ComponentApi/SaveBusinessMiniAppData",
        contentType: "application/json",
        data: JSON.stringify({
            MallId: liteappCommonCodeData.mallId,
            UseEnvironmentType: $("#sel_Environment").val(),
            CommonCodeBussiness: liteappCommonCodeData.business,
            MiniId: $("#sel_AppId").val()
        }),
        success: function (res) {
            callback(true);
        },
        error: function (res) {
            callback(false, res);
        }
    });
}

//这个方法暴露出去可以使用的方法
liteAppCommonCode = {
    getBusinessMiniAppData: getBusinessMiniAppData,
    getCurrentData: commonCode.getCurrentData,
    saveCommonCodeSet: saveCommonCodeSet
};
