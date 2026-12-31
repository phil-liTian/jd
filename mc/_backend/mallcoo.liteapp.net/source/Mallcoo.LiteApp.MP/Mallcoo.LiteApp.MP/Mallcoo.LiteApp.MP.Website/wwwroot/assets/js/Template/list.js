;
var initEvent = function () {
    //新增按钮
    $("#btnAddWx").click(function () {
        window.open("/Template/Add", "_self");
    });

    $("#btnAddAli").click(function () {
        window.open("/Template/AddAli", "_self");
    });

    //草稿管理
    $("#btnDraft").click(function () {
        window.open("/Template/Draft");
    });
    //点击查询
    $("#btnSearch").click(function () {
        GetTemplateList(1);
    });

    //设置AES
    $("#btnSetAes").click(function () {
        SetAesForAli();
    });
}

//设置AES
var SetAesForAli = function () {
    var postData = {

    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/SetAesKey",
        success: function (res) {
            if (res.m == 1) {
                App.showTips("设置成功", 1000, function () {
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

var GetTemplateList = function (pageIndex) {
    var postData = {
        PageIndex: pageIndex,
        Desc: $.trim($("#keyword").val()),
        Version: $.trim($("#version").val()),
        MiniAppType:$("#sel_MiniAppType").val()
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/GetTemplateList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#templateTemplate").html())(res.d);
            $('#divTemplateList').html(strHtml);

            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "List.GetTemplateList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var removeItem = function (templateId) {
    if (!confirm("确定要删除吗?")) {
        return false;
    }

    var postData = {
        ID: templateId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/DeleteTemplate",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            App.showTips("删除成功", 1000, function () {
                location.reload();
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};


//修改模板稳定性
var updateTemplateStability = function (templateId) {
    if (!confirm("确定要修改当前模板稳定性吗？")) {
        return false;
    }
    var postData = {
        ID: templateId,
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/UpdateStabiityAttribute",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("修改成功", 1000, function () {
                    GetTemplateList(1);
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

var List = {
    //初始化
    init: function (template) {
        initEvent();
        $("#btnSearch").click();
    },
    GetTemplateList: function (pageIndex, desc) {
        GetTemplateList(pageIndex, desc);
    }
    ,
    //删除元素
    remove: function (templateId) {
        removeItem(templateId);
    },

    updateStability: updateTemplateStability,


};