;
//初始化页面事件
var initEvent = function (liteId) {
    //点击小程序选择
    $("#selectMiniprogram").click(function () {
        if ($("#hidID").val()) {
            App.showTips("编辑小程序信息的时候，不能修改绑定的小程序");
            return false;
        }

        $("#divLiteApp").modal("show");
        $("#btnSearchLiteapp").click();

    });

    //查询小程序列表
    $("#btnSearchLiteapp").click(function () {
        var mallid = $("#mallid").val();
        getMiniprogramList(mallid, 1);
    });

    //只能选择一个checkbox
    $(".cbopLiteappTemplate").live("click", function () {
        $(this).parent().parent().parent().find(".cbopLiteappTemplate").not($(this)).each(function (i, item) {
            console.log(item);
            $(item).removeAttr("checked")
        })
    });
    $("#cbIsAutoUpgrade").change(function () {
        if (this.checked) {
            $(".selMiniAppBatch").show();
            $('.selMiniAppBatch').val("");
            $("#selMiniAppBatch").trigger("change");
        }
        else {
            $(".selMiniAppBatch").hide();
            $('.selMiniAppBatch').val("");
            $("#selMiniAppBatch").trigger("change");
        }
    });


    //选中小程序
    $("#btnConfirmLiteapp").click(function () {
        if ($(".cbopLiteappTemplate:checked").length < 1) {
            App.showTips("请选择草稿列表");
            return false;
        }
        //设置列表显示内容
        var trSelected = $(".cbopLiteappTemplate:checked").parent().parent();
        $("#selectliteapp_list_ID").text(trSelected.find(".liteapp_list_ID").text());
        $("#selectliteapp_list_Authorizer_Appid").text(trSelected.find(".liteapp_list_Authorizer_Appid").text());
        $("#selectliteapp_list_Authorizer_AppName").text(trSelected.find(".liteapp_list_Authorizer_AppName").text());
        $("#selectliteapp_list_MallIDs").text(trSelected.find(".liteapp_list_MallIDs").text());
        $("#selectliteapp_list_UpdateTime").text(trSelected.find(".liteapp_list_UpdateTime").text());
        $("#selectliteapp_list_Updator").text(trSelected.find(".liteapp_list_Updator").text());

        //设置隐藏域中的值
        $("#hidAppID").val(trSelected.find(".liteapp_list_Authorizer_Appid").text());
        $("#hidName").val(trSelected.find(".liteapp_list_Authorizer_AppName").text());
        $("#hidMallID").val(trSelected.find(".liteapp_list_MallIDs").text());
        $("#hidMallName").val(trSelected.find(".liteapp_list_MallIDs").text());

        //隐藏弹框
        $("#divLiteApp").modal("hide");

        //获取小程序的名称
        getMiniAppName();

        getAppliedPluginList($("#hidAppID").val());
    });

    //
    $("#btnGetLastestName").click(function () {
        //获取小程序的名称
        getMiniAppName();
    });

    //获取小程序的名称
    var getMiniAppName = function () {
        var appId = $("#hidAppID").val();
        var postData = { AppId: appId };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/WxMiniAppApi/GetWxMiniAppBaseInfo",
            success: function (res) {
                if (!res.d.nickname) {
                    App.showTips("小程序昵称没有补充，请先完善小程序的基础信息！");
                    return;
                }
                $("#appName").val(res.d.nickname);
            },
            error: function (res) {
            }
        });
    }

    var getAppliedPluginList = function (appId) {
        var postData = { AppId: appId };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/WxMiniAppApi/GetAppliedPluginList",
            success: function (res) {
                var strHtml = doT.template($("#pluginListTemplate").html())(res.d);
                $('#divPluginList').html(strHtml);
                setIsAppliedLivePlugin(res.d);
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    //点击选择模板
    $("#selectTemplate").click(function () {
        $("#divTemplate").modal("show");
        $("#btnSearchTemplate").click();
    });

    //点击模板查询按钮
    $("#btnSearchTemplate").click(function () {
        getTemplateList(1);
    });

    //只能选择一个checkbox
    $(".cboptemplateTemplate").live("click", function () {
        $(this).parent().parent().parent().find(".cboptemplateTemplate").not($(this)).each(function (i, item) {
            console.log(item);
            $(item).removeAttr("checked")
        })
    });

    //选中模板列表
    $("#btnConfirmTemplate").click(function () {
        if ($(".cboptemplateTemplate:checked").length < 1) {
            App.showTips("请选择模板列表");
            return false;
        }
        //设置列表显示内容
        var trSelected = $(".cboptemplateTemplate:checked").parent().parent();
        $("#selectTemplate_list_ID").text(trSelected.find(".template_list_ID").text());
        $("#selectTemplate_list_Version").text(trSelected.find(".template_list_Version").text());
        $("#selectTemplate_list_Desc").text(trSelected.find(".template_list_Desc").text());
        $("#selectTemplate_list_ConfigID").text(trSelected.find(".template_list_ConfigID").text());
        $("#selectTemplate_list_Op_Template").text(trSelected.find(".template_list_OP_TemplateID").text());

        //设置隐藏域中的值
        $("#hidTemplateID").val(trSelected.find(".template_list_ID").text());
        $("#hidOp_TemplateID").val(trSelected.find(".template_list_OP_TemplateID").text());
        $("#hidConfigID").val(trSelected.find(".template_list_ConfigID").text());
        $("#hidConfigParams").val("");
        $("#hidCurrentVersion").val(trSelected.find(".template_list_Version").text());
        $("#hidIsStandard").val(trSelected.find(".template_list_IsStandard").text());

        $("#divConfigId").text(trSelected.find(".template_list_ConfigID").text());
        analysisConfig(trSelected.find(".template_list_ConfigID").text());
        if ($("#hidIsStandard").val() == "true") {//如果是标准版本，就设置默认值
            $("#divAutoUpgrade").show();
            $('#selMiniAppBatch').val(3);
            $("#selMiniAppBatch").trigger("change");
        }
        else {//不是标准版本,隐藏下拉框

            $("#divAutoUpgrade").hide();
        }
        //隐藏弹框
        $("#divTemplate").modal("hide");
    });

    //提交
    $("#btnSubmitExp").click(function () {
        //检查页面的元素是否填了
        if (!$("#txt_malls").val()) {
            App.showTips("绑定商场没有填写！");
            return false;
        }

        if ($("#selVersionType").val() == 0) {
            App.showTips("是否标准必填！");
            return false;
        }

        if ($("#selReleaseType").val() == 0) {
            App.showTips("是否正式必填！");
            return false;
        }

        if (!($.trim($("#txt_orderCenterPage").val()))) {
            App.showTips("订单中心页面必填！");
            return false;
        }

        var isJoinAutoUpgrade = false;
        var batch = "0";
        if ($("#hidIsStandard").val() == "true") {//如果是标准版直接设置为true
            isJoinAutoUpgrade = true;
            batch = $('#selMiniAppBatch').val();//批次要获取数据
        }

        //获取已排查的插件
        var exceptPluginList = [];
        $(".cbPluginCheck:checked").each(function (index, item) { exceptPluginList.push($(item).attr("data-pluginAppId")) })

        var postData = {
            ID: $("#hidID").val(),
            AppID: $("#hidAppID").val(),
            Name: $("#appName").val(),
            MallID: $("#hidMallID").val(),
            MallName: $("#hidMallName").val(),
            TemplateID: $("#hidTemplateID").val(),
            Op_TemplateID: $("#hidOp_TemplateID").val(),
            ConfigID: $("#hidConfigID").val(),
            ConfigParams: getExtData(),
            CurrentVersion: $("#hidCurrentVersion").val(),
            MallIs: getFormatedMalls($("#txt_malls").val()),
            IsJoinAutoUpgrade: isJoinAutoUpgrade,
            AutoUpgradeBatch: batch,
            VersionType: $("#selVersionType").val(),
            ReleaseType: $("#selReleaseType").val(),
            IsAppliedLivePlugin: $("#hidIsAppliedLivePlugin").val() == "1" ? true : false,
            OrderCenterPage: $.trim($("#txt_orderCenterPage").val()) || "pages/order/order",
            ExceptPlugins: exceptPluginList
        };

        if (!postData.Name) {
            App.showTips("小程序昵称不能为空，请先完善小程序基础信息！");
            return;
        }
        var pageContent = $('#configtable');
        var url = "/api/WxMiniAppApi/AddLiteApp";
        if ($("#hidID").val()) {
            url = "/api/WxMiniAppApi/UpdateMiniApp";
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
                        window.close();
                        //location.href = "/WxLiteApp/List";
                    });
                }
                else {
                    if ($("#hidID").val()) {
                        App.showTips(res.e);
                    }
                    else {
                        App.showTips("保存失败！");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });

}

var setIsAppliedLivePlugin = function (pluginList) {
    if (pluginList) {
        var plugData = pluginList.filter(item => item.PluginAppId == "wx2b03c6e691cd7370");
        if (plugData) {
            $("#hidIsAppliedLivePlugin").val("1");
        }
        else {
            $("#hidIsAppliedLivePlugin").val("0");
        }
    }
    else {
        $("#hidIsAppliedLivePlugin").val("0");
    }
};

var getFormatedMalls = function (selectedMallsArray) {
    var mallsArray = [];
    $.each(selectedMallsArray, function (index, item) {
        var itemArray = item.split("|");
        mallsArray.push({ "MallId": itemArray[0], "MallName": itemArray[1] });
    });
    return mallsArray;
}

var getExtData = function () {
    var data = [];
    $("#divSettings input").each(function (i, item) {
        if ($(item).attr("type") == "text") {
            if ($(item).val()) {
                data.push({ Key: $(item).attr("data-name"), Value: $(item).val() });
            }
        } else if ($(item).attr("type") == "checkbox") {
            data.push({ Key: $(item).attr("data-name"), Value: ($(item).attr("checked") ? "true" : "false") })
        }
    })
    return data;
};

//执行查询配置，分析配置的功能
var analysisConfig = function (configId) {
    var postData = {
        ConfigID: configId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/ConfigApi/AnalysisConfig",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#settingTemplate").html())(res.d.Params);;
            $('#divSettings').html(strHtml);

            //加载配置文件
            if (configDataParams != null) {
                for (var key in configDataParams) {
                    if ($("#divSettings input[data-name='" + key + "']").attr("type") == "text") {
                        $("#divSettings input[data-name='" + key + "']").val(configDataParams[key]);
                    }
                    else if ($("#divSettings input[data-name='" + key + "']").attr("type") == "checkbox") {
                        $("#divSettings input[data-name='" + key + "']").attr("checked", configDataParams[key] == "false" ? false : true);
                    }
                }
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

//获取小程序列表
var getMiniprogramList = function (mallid, pageIndex) {
    var postData = {
        MallId: mallid,
        PageIndex: pageIndex,
        PageSize: 10
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppApi/Op_LiteAppList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#op_liteappTemplate").html())(res.d.Op_LiteAppList);
            $('#divOpLiteappList').html(strHtml);
            $("#opLiteappPager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.TotalCount,
                ajaxProviderFormat: "Add.getMiniprogramList('" + mallid + "',{0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//获取模板列表列表
var getTemplateList = function (pageIndex) {
    var postData = {
        PageIndex: pageIndex,
        IsStanded: $('#standtedBox').is(':checked'),
        Version: $.trim($("#versionInput").val()),
        MiniAppType: 1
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
            var strHtml = doT.template($("#templateTemplate").html())(res.d);;
            $('#divTemplateList').html(strHtml);
            $("#templatePager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "Add.getTemplateList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var formatMallsSelectData = function (allMalls, malls) {
    var mallsArray = [];
    if (malls) {
        $.each(malls, function (index, item) {
            var selectMall = allMalls.filter(function (mallItem) { return mallItem.MallID == item.MallId; });
            if (selectMall.length > 0) {
                mallsArray.push(item.MallId + "|" + selectMall[0].MallName);
            }
        });
    }
    return mallsArray;
}

var initAddEvent = function (miniAppId) {
    //填充小程序的数据
    getMiniApp(miniAppId, function (miniApp) {
        if (!miniApp) {
            return false;
        }
        $("#appName").val(miniApp.Name);
        $("#hidAppID").val(miniApp.AppID);
        //编辑的是是否不支持重新选择小程序
        $("#selectliteapp_list_Authorizer_Appid").text(miniApp.AppID);
        $("#selectliteapp_list_MallIDs").text(miniApp.MallID);
        $("#selectliteapp_list_UpdateTime").text(new Date(miniApp.LastUpdateTime).Format("yyyy-MM-dd hh:mm:ss"));
        //$("#txt_malls").val(formatMallsSelectData(miniApp.Malls)).trigger("change");

        Add.mallId = miniApp.MallID
        if (miniApp.ConfigID > 0) {
            configDataParams = miniApp.ConfigParams;
            analysisConfig(miniApp.ConfigID);
        }

        //模板信息
        $("#selectTemplate_list_ID").text(miniApp.TemplateID);
        $("#selectTemplate_list_Version").text(miniApp.CurrentVersion);
        $("#selectTemplate_list_ConfigID").text(miniApp.ConfigID);
        $("#selectTemplate_list_Op_Template").text(miniApp.Op_TemplateID);

        //设置隐藏域中的值
        $("#hidTemplateID").val(miniApp.TemplateID);
        $("#hidOp_TemplateID").val(miniApp.Op_TemplateID);
        $("#hidConfigID").val(miniApp.ConfigID);
        $("#hidCurrentVersion").val(miniApp.CurrentVersion);
        $("#divConfigId").text(miniApp.ConfigID);
        $("#txt_orderCenterPage").val(miniApp.OrderCenterPage);
        if (miniApp.IsStandardTemplate) {
            //修改时候，标准版，显示下拉框
            $("#divAutoUpgrade").show();
            if (miniApp.AutoUpgradeBatch == 0) {
                $('#selMiniAppBatch').val(3);//没有就用默认的第3个
            }
            else {
                $('#selMiniAppBatch').val(miniApp.AutoUpgradeBatch);
            }
            $("#selMiniAppBatch").trigger("change");
            $("#hidIsStandard").val("true");//设置隐藏域，保存时候判断是否是标准版
        }
        else {//非标准版就要隐藏整个输入项
            $("#hidIsStandard").val("false");
            $("#divAutoUpgrade").hide();
        }
        $("#selVersionType").val(miniApp.VersionType);
        $("#selVersionType").trigger("change");
        $("#selReleaseType").val(miniApp.ReleaseType);
        $("#selReleaseType").trigger("change");
        //这边对PluginList进行筛选
        for (var i = 0; i < miniApp.PluginList.length; i++) {
            if (miniApp.ExceptPluginList.indexOf(miniApp.PluginList[i].PluginAppId) > -1) {
                miniApp.PluginList[i].IsExcept = true;
            }
        }
        var strHtml = doT.template($("#pluginListTemplate").html())(miniApp.PluginList);
        $('#divPluginList').html(strHtml);
        setIsAppliedLivePlugin(miniApp.PluginList);
        getLiteAppMalls(miniApp.ID, miniApp.Malls);
    });
}

//获取小程序的信息
var getMiniApp = function (miniAppId, callback) {
    var postData = {
        MiniAppId: miniAppId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppApi/GetWxMiniApp",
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

var getLiteAppMalls = function (miniAppId, malls) {
    var pageContent = $("div[name='formInfo']");
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        url: "/api/WxMiniAppApi/GetMallList",
        success: function (res) {
            console.log(res);
            var strHtml = doT.template($("#MallsTemplate").html())(res.d);
            //strHtml = '<option value="0">全部</option>' + strHtml;
            $('#txt_malls').html(strHtml);
            if (miniAppId > 0) {
                $("#hidID").val(miniAppId);
                $("#txt_malls").val(formatMallsSelectData(res.d, malls)).trigger("change");
            }
            App.unblockUI(pageContent);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}
var configDataParams = [];

var Add = {
    miniAppId: 0,//小程序ID
    //初始化页面
    init: function (miniAppId) {
        this.miniAppId = miniAppId;
        $("#txt_orderCenterPage").val("pages/order/order");
        this.pluginList = null;
        if (miniAppId > 0) {
            initAddEvent(miniAppId);
        }
        else {
            getLiteAppMalls(0);
        }


        //if (miniAppId > 0) {
        //    $("#hidID").val(miniAppId);
        //    initAddEvent(miniAppId);
        //}
        initEvent();

    },
    getMiniprogramList: getMiniprogramList,
    getTemplateList: getTemplateList
};