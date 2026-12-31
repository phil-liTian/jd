;

var currentPageData = {
    TemplateId: 0
};
//初始化事件
var initEvent = function () {
    //绑定草稿列表查询事件
    $("#btnSearchDraft").click(function () {
        getDraftList(1);
    });

    $(".cbdraftTemplate").live("click", function () {
        $(this).parent().parent().parent().find(".cbdraftTemplate").not($(this)).each(function (i, item) {
            console.log(item);
            $(item).removeAttr("checked")
        })
    });

    //保存草稿列表选择
    $("#btnConfirmTemplate").click(function () {
        if ($(".cboptemplateTemplate:checked").length < 1) {
            App.showTips("请选择草稿列表");
            return false;
        }
        //设置列表显示内容
        var trSelected = $(".cboptemplateTemplate:checked").parent().parent();
        $("#templateSelect_template_id").text(trSelected.find(".template_list_template_id").text());
        $("#templateSelect_user_version").text(trSelected.find(".template_list_user_version").text());
        $("#templateSelect_user_desc").text(trSelected.find(".template_list_user_desc").text());
        $("#templateSelect_create_time").text(trSelected.find(".template_list_create_time").text());
        $("#templateSelect_source_miniprogram").text(trSelected.find(".template_list_source_miniprogram").text());
        $("#templateSelect_source_miniprogram_appid").text(trSelected.find(".template_list_source_miniprogram_appid").text());
        $("#templateSelect_developer").text(trSelected.find(".template_list_developer").text());

        //设置隐藏域中的值
        $("#currentAppId").val(trSelected.find(".template_list_source_miniprogram_appid").text());
        $("#CurrentVersion").val(trSelected.find(".template_list_user_version").text());
        $("#CurrentOpTemplateId").val(trSelected.find(".template_list_template_id").text());

        //隐藏弹框
        $("#divOpTemplate").modal("hide");
    });

    //模板列表查询 
    $(".cboptemplateTemplate").live("click", function () {
        $(this).parent().parent().parent().find(".cboptemplateTemplate").not($(this)).each(function (i, item) {
            console.log(item);
            $(item).removeAttr("checked")
        })
    });

    $(".cbconfigTemplate").live("click", function () {
        $(this).parent().parent().parent().find(".cbconfigTemplate").not($(this)).each(function (i, item) {
            console.log(item);
            $(item).removeAttr("checked")
        })
    });

    //保存配置列表选择
    $("#btnConfirmConfig").click(function () {
        if ($(".cbconfigTemplate:checked").length < 1) {
            App.showTips("请选择草稿列表");
            return false;
        }
        //设置列表显示内容
        var trSelected = $(".cbconfigTemplate:checked").parent().parent();
        $("#configSelect_config_id").text(trSelected.find(".selectConfig_id").text());
        $("#configSelect_desc").text(trSelected.find(".selectConfig_desc").text());
        $("#configSelect_extJson a").text(trSelected.find(".selectConfig_extJson a").text());
        $("#configSelect_extJson a").attr("title", trSelected.find(".selectConfig_extJson a").attr("title"));
        //$("#configSelect_extJson").text(trSelected.find(".selectConfig_extJson").text());
        $("#configSelect_params").text(trSelected.find(".selectConfig_params").text());
        $("#configSelect_lastUpdateTime").text(trSelected.find(".selectConfig_lastUpdateTime").text());

        //赋值隐藏域中的值
        $("#CurrentConfigId").val(trSelected.find(".selectConfig_id").text());

        //隐藏弹框
        $("#divConfig").modal("hide");
    });

    //保存模板配置
    $("#btnSave").click(function () {
        if ($.trim($("#introduce").val()).length < 30 || $.trim($("#introduce").val()).length > 500) {
            App.showTips("小程序版本描述为30到500个字符！");
            return;
        }

        var postData = {
            ID: currentPageData.TemplateId,
            AppId: $("#currentAppId").val(),
            Version: $("#CurrentVersion").val(),
            Desc: $("#desc").val(),
            ConfigID: $("#CurrentConfigId").val(),
            OP_TemplateID: $("#CurrentOpTemplateId").val(),
            Introduce: $.trim($("#introduce").val()),
            MiniAppType: 2,
            VersionType: $("#selVersionType").val(),
            IsTrial: $("#IsTrial").val()
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/TemplateApi/AddOrUpdateTemplate",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 0) {
                    App.showTips("数据保存成功！", 1000, function () {
                        location.href = "/Template/List";
                    });
                }
                else {
                    App.showTips("数据保存失败！");
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });
}

//查询模板详情
var getTemplate = function (tempateId) {
    currentPageData.TemplateId = tempateId;
    var postData = {
        ID: tempateId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/GetTemplate",
        success: function (res) {
            if (res.m == 1) {
                App.unblockUI(pageContent);
                $("#desc").val(res.d.Desc);
                $("#templateSelect_template_id").text(res.d.OP_TemplateID);
                $("#templateSelect_user_version").text(res.d.Version);
                $("#selVersionType").val(res.d.VersionType);
                $("#selVersionType").trigger("change");
                $("#IsTrial").val(res.d.IsTrial?.toString() ?? "false");
                $("#IsTrial").trigger("change");
                $("#introduce").text(res.d.Introduce);
                if (res.d.ConfigID > 0) {
                    getConfigDetail(res.d.ConfigID);
                }

            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//查询
var getDraftList = function (pageIndex) {
    var postData = { PageIndex: pageIndex };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/GetDraftList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#draftTemplate").html())(res.d);;
            $('#divDraftList').html(strHtml);
            $("#draftpager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "Add.getDraftList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//查询开放平台模板列表
var getTemplateList = function (pageIndex) {
    var version = $.trim($("#opVersion").val());
    var desc = $.trim($("#opDesc").val());
    var postData = { PageIndex: pageIndex };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/GetAliOpTemplateList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var data = [];
            res.d.forEach(function (item) {
                if (item.app_version) {
                    if (item.app_version.indexOf(version) > -1) {
                        data.push(item);
                    }
                }
            })
            var arrayLength = data.length;
            data = data.slice((pageIndex - 1) * 10, pageIndex * 10);

            var strHtml = doT.template($("#op_templateTemplate").html())(data);
            $('#divop_templateList').html(strHtml);
            $("#op_templatepager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: arrayLength,
                ajaxProviderFormat: "Add.getTemplateList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//获取单个配置文件详情
var getConfigDetail = function (configID) {
    var postData = {
        ID: configID
    };

    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/GetConfig",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);

            $("#configSelect_config_id").text(res.d.ID);
            $("#configSelect_desc").text(res.d.Desc);
            $("#configSelect_extJson a").text(res.d.ExtJson.substr(0, 40));
            $("#configSelect_extJson a").attr("title", res.d.ExtJson);
            $("#configSelect_params").text(res.d.Params);
            if (res.d.LastUpdateTime != null) {
                var updateTime = new Date(res.d.LastUpdateTime);
                var timestr = updateTime.getFullYear() + "-" + (updateTime.getMonth() + 1) + "-" + updateTime.getDate() + " " + updateTime.getHours() + ":"
                    + updateTime.getMinutes() + ":" + updateTime.getSeconds();
                $("#configSelect_lastUpdateTime").text(timestr);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//查询
var getConfigList = function (pageIndex) {
    var postData = { PageIndex: pageIndex };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/GetConfigList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#configTemplate").html())(res.d);;
            $('#divConfigList').html(strHtml);
            $("#configpager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "Add.getConfigList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//移除开放平台模板
var removeOpTemplate = function (templateId) {
    if (!confirm("删除之后使用此开放平台模板的模板不再能使用，确认删除吗？")) {
        return false;
    }
    var postData = {
        templateId: templateId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/DeleteOPTemplate",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("移除成功", 1000, function () {
                    getTemplateList(1);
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


//初始化新增事件
var initAddEvent = function () {
    //选择草稿
    $("#btnSelectOpTemplate").click(function () {
        $("#divOpTemplate").modal("show");
        $("#btnSearchOpTemplate").click();
    });

    $("#btnSelectConfig").click(function () {
        $("#divConfig").modal("show");
        getConfigList(1);

    });

    $("#btnSearchOpTemplate").click(function () {
        getTemplateList(1);
    });
}

var Add = {
    init: function (templateid) {
        $("[data-toggle='popover']").popover();
        initEvent();
        initAddEvent();

        if (templateid != 0) {
            getTemplate(templateid);
        }
    },
    getConfigList: function (pageIndex) {
        getConfigList(pageIndex);
    },
    getTemplateList: function (pageIndex) {
        getTemplateList(pageIndex);
    },
    getDraftList: function (pageIndex) {
        getDraftList(pageIndex);
    },
    remove: removeOpTemplate,

};