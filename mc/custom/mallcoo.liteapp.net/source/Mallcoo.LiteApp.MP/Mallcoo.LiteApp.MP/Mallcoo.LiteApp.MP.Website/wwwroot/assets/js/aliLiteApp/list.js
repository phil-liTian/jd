;
//初始化页面的点击事件
var initEvent = function () {
    //点击新增
    $("#btnAdd").click(function () {
        window.open("/AliLiteApp/Add", "_href");
    });

    //体验者管理
    $("#btnExpManage").click(function () {
        window.open("/Experience/Add");
    });

    //点击查询
    $("#btnSearch").click(function () {
        getAliMiniAppList(1);
    });

    $("#btnConfirmUpgrade").click(function () {
        upgradePluginSure();
    });


    $("#btnExport").click(function () {
        exportAliMiniAppList();
    });

    $("#btnTimeLogList").click(function () {
        var selectedAppIdData = [];
        $(".cbSelectApp:checked").each(function (i, item) {
            selectedAppIdData.push({ Id: $(item).attr("data-id") });
        });
        if (selectedAppIdData.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        else if (selectedAppIdData.length > 1) {
            App.showTips("一次只能选择一个小程序！");
            return false;
        } else if (selectedAppIdData.length == 1) {
            window.open("/TimesLog/List?id=" + selectedAppIdData[0].Id, "_self");
        }
    });

    $("#btnDomainManage").click(function () {
        window.open("/AliMiniAppCommonDomain/List", "_self");
    });

    $("#btnPlugin").click(function () {
        window.open("/Plugin/List", "_self");
    });


    //选择全部
    $("#selectAll").live("click", function () {
        var checked = !!$("#selectAll").attr("checked");
        $(".table_MiniApp .cbSelectApp").each(function (i, item) {
            if (checked) {
                $(item).attr("checked", "checked");
            } else {
                $(item).removeAttr("checked");
            }
        });
    });

    //一键升级列表页展示
    $("#btnOneClickUpgrade").click(function () {
        //if (!confirm("一键升级只支持默认参数配置，不支持自定义参数配置，请谨慎使用！")) {
        //    return false;
        //}       
        arrUpgradeArray = new Array();

        if ($("#hideStability").val() == '') {
            App.showTips("未设置稳定版模板！");
            return false;
        }

        //定制版，标准版正则验证
        var regExp = /^\d+(\.\d+)+$/;
        var isStanded = false;
        $(".cbSelectApp:checked").each(function (i, item) {
            var onlineVersion = $(item).attr("data-version");
            if (!regExp.test(onlineVersion) && onlineVersion != "系统中暂无此版本") {
                isStanded = true;
                return false;
            }
            else {
                arrUpgradeArray.push({
                    MiniAppID: $(item).attr("data-id"),
                    Version: $(item).attr("data-version"),
                    AppId: $(item).attr("data-appId"),
                    MallId: $(item).attr("data-mallId"),
                    StableVersion: $("#hideStability").val()
                });
            }

        });
        if (isStanded) {
            App.showTips("不支持定制版直接升级版本号！");
            return false;
        }

        if (arrUpgradeArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $("#divOneKeyUpgrade").modal("show");
        //展示勾选的小程序
        var strHtml = doT.template($("#upgradeTemplate").html())(arrUpgradeArray);
        $('#divUpgradeTemplateList').html(strHtml);

    });

    //提交构建
    $("#btnSubmitBuild").click(function () {
        if (!confirm("确定要对选中的项提交构建吗？")) {
            return false;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/SubmitBuild",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("提交构建成功!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //提交体验版本
    $("#btnSubmitExp").click(function () {
        if (!confirm("确定要对选中的项提交体验版吗？")) {
            return false;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/SubmitExp",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("提交体验版成功，待审核，请点击【刷新体验版状态】!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //更新体验版本
    $("#btnRefreshExp").click(function () {
        if (!confirm("确定要对选中的项更新体验版状态吗？")) {
            return false;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/RefreshExp",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("提交体验版成功!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //提交审核
    $("#btnSubmitAudit").click(function () {
        if (!confirm("确认要发布选中的小程序吗？")) {
            return;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/SubmitAudit",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("提交正式版成功!", 1000, function () {
                        getAliMiniAppList();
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

    });

    //撤销审核
    $("#btnUndoCodeAudit").click(function () {
        if (!confirm("单个帐号每天审核撤回次数最多不超过1次，一个月不超过10次")) {
            return;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/UndoCodeAudit",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("撤销审核成功!", 1000, function () {
                        getAliMiniAppList();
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

    });

    //更新构建状态
    $("#btnRefreshBuild").click(function () {
        if (!confirm("确认要更新选中的小程序构建状态吗？")) {
            return;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/RefreshBuildState",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("更新成功!", 1000, function () {
                        getAliMiniAppList();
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
    });


    //更新状态
    $("#btnRefreshAduitState").click(function () {
        if (!confirm("确认要更新选中的小程序发布状态吗？")) {
            return;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/RefreshMiniAppAduitState",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("更新成功!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //退回开发状态
    $("#btnAuditedCancel").click(function () {
        if (!confirm("确认要将此小程序退回开发状态？")) {
            return;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/AuditedCancel",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("退回开发成功!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //提交发布
    $("#btnRelease").click(function () {
        if (!confirm("确认要覆盖生产环境的版本吗？")) {
            return;
        }
        var postData = {
            AppArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (postData.AppArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/ReleaseLiteApp",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    App.showTips("提交发布成功!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //点击获取体验码
    $(".btnqr").live("click", function () {
        var link = $(this).attr("data-qr");
        var appId = $(this).attr("data-appId");
        $("#hidAppID").val(appId);
        $("#imgQr").attr("src", link + "&t=" + Date.parse(new Date()));
        $("#divQr").modal("show");
    });

    //体验者管理
    $(".btnAddExperience").click(function () {
        var addExp = $.trim($("#experienceAdd").val());
        if (!addExp) {
            App.showTips("不能都为空！");
            return false;
        }
        var role = $(this).data("exprole");

        var postData = {
            AppId: $("#hidAppID").val(),
            BindAliId: addExp,
            Role: role
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/MemberApi/AliExperienceManage",
            success: function (res) {
                console.log(res);
                if (res.m == 1) {
                    App.showTips("保存成功，请通知对方去支付宝推送消息中确认！");
                } else {
                    App.showTips(res.e);
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    });

    //打开设置二维码展示页面
    $("#btnSetQRCode").live("click", function () {

        var postAppData = {
            AppArray: []
        };
        var selectedAppIdData = [];
        $(".cbSelectApp:checked").each(function (i, item) {
            postAppData.AppArray.push({
                Name: $(item).attr("data-name"),
                AppId: $(item).attr("data-appId"),
                MallId: $(item).attr("data-mallId"),
                Malls: $(item).attr("data-malls"),
                MiniAppId: $(item).attr("data-id")
            });
            selectedAppIdData.push({ AppId: $(item).attr("data-appId"), MiniAppID: $(item).attr("data-id") });
        });
        List.qrCodeRuleData = null;
        List.singelAppId = null;
        List.singelMallId = null;
        List.malls = null;
        if (selectedAppIdData.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        else if (selectedAppIdData.length > 1) {
            App.showTips("一次只能选择一个小程序！");
            return false;
        } else if (selectedAppIdData.length == 1) {
            $("#divSetQrCode").modal("show");
            List.singelAppId = selectedAppIdData[0].AppId;
            List.singelMallId = postAppData.AppArray[0].MallId;
            List.malls = postAppData.AppArray[0].Malls
        }

        var postData = {
            AppArray: selectedAppIdData
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/GetQrCodeRuleList",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {

                    //获取appid已经发布的二维码规则数据
                    List.qrCodeRuleData = res.d;

                    //展示勾选的小程序 postAppData.AppArray为小程序数据，加个发现次数数据，显示在上边部分的列表
                    var formattedAppArray = postAppData.AppArray.map(function (obj, index) {
                        var ruleData = res.d.filter(item => item.AppID == obj.AppId);
                        return obj;
                    });

                    var strHtml = doT.template($("#QrCodeTemplate").html())(formattedAppArray);
                    $('#divliteapp_templateList').html(strHtml);

                    //获取二维码规则配置
                    getQRCodeConfigList(1);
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

    //设置普通二维码规则
    $("#btnConfirmQRCode").click(function () {

        $("#btnConfirmQRCode").attr('disabled', true);

        if (!confirm("确定要对选中的项设置普通二维码吗？")) {
            $("#btnConfirmQRCode").attr('disabled', false);
            return false;
        }
        var postData = {
            AppArray: [],
            CodeArray: []
        };

        $(".cbSelectApp:checked").each(function (i, item) {
            postData.AppArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });

        $(".qrSelectCode:checked").each(function (i, item) {
            postData.CodeArray.push({ UrlParam: $(item).attr("data-urlparam"), BusinessId: $(item).attr("data-businessId"), MallId: $(item).attr("data-mallId") });
        });
        //if (postData.CodeArray.length < 1) {
        //    $("#btnConfirmQRCode").attr('disabled', false);
        //    App.showTips("未选择任何二维码规则！");
        //    return false;
        //}
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/SetQrCode",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    $("#btnConfirmQRCode").attr('disabled', false);
                    //隐藏弹框
                    $('.qrSelectCode').attr("checked", false);
                    $("#divSetQrCode").modal("hide");

                    App.showTips("设置普通二维码成功!", 1000, function () {
                        getAliMiniAppList();
                    });
                }
                else {
                    $("#btnConfirmQRCode").attr('disabled', false);
                    App.showTips(res.e);
                }

            },
            error: function (res) {
                $("#btnConfirmQRCode").attr('disabled', false);
                App.unblockUI(pageContent);
            }
        });
    });

    //获取商场id和小程序昵称下拉框
    getLiteAppMalls();

    //选择全部二维码规则
    $("#selectAllQrCode").click(function () {
        var checked = !!$("#selectAllQrCode").attr("checked");
        $("#divQrCode_templateList .qrSelectCode").each(function (i, item) {
            if (checked) {
                $(item).attr("checked", "checked");
            } else {
                $(item).removeAttr("checked");
            }
        });
    });

    $("#qrcodeDomain").click(function () {
        window.open("/QrCodeConfig/List");
    });



    $("#btnSpeedupAudit").click(function () {
        var appArray = [];
        $(".cbSelectApp:checked").each(function (i, item) {
            appArray.push({ MiniAppID: $(item).attr("data-id"), AppId: $(item).attr("data-appId") });
        });
        if (appArray.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        if (appArray.length > 1) {
            App.showTips("只能选择一个小程序！");
            return false;
        }
        var postData = {
            MiniAppID: appArray[0].MiniAppID, AppId: appArray[0].AppId
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/SpeedupRefreshLastState",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    if (res.d.IsAuditing == true) {
                        if (confirm("小程序还在审核中，是否加急审核？")) {
                            speedupAudit(appArray[0].MiniAppID, appArray[0].AppId, res.d.AuditId);
                        }
                    } else {
                        App.showTips("小程序已经更新审核状态!", 1000, function () {
                            getAliMiniAppList();
                        });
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

    $("#btnWatchCustom").click(function () {

        var selectedAppIdData = [];
        $(".cbSelectApp:checked").each(function (i, item) {
            selectedAppIdData.push({ AppId: $(item).attr("data-appId") });
        });
        List.singelAppId = null;
        if (selectedAppIdData.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        else if (selectedAppIdData.length > 1) {
            App.showTips("一次只能选择一个小程序！");
            return false;
        } else if (selectedAppIdData.length == 1) {
            $("#divCustomList").modal("show");
            List.singelAppId = selectedAppIdData[0].AppId;
        }

        var postData = {
            AppId: List.singelAppId
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/GetLiteAppCustomList",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    var strHtml = doT.template($("#customListTemplate").html())(res.d);
                    $('#divCustomDataList').html(strHtml);
                } else {
                    App.showTips(res.e);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });

    //一键升级确认
    $("#btnOneKeyUpgrade").click(function () {

        $("#btnOneKeyUpgrade").attr('disabled', true);

        if (!confirm("确定要对选中的项一键升级吗？")) {
            $("#btnOneKeyUpgrade").attr('disabled', false);
            return false;
        }

        if (arrUpgradeArray.length < 1) {
            $("#btnOneKeyUpgrade").attr('disabled', false);
            App.showTips("未选择任何小程序！");
            return false;
        }
        var postData = {
            AppArray: arrUpgradeArray,
        };


        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AliMiniAppApi/OneClickUpgradeMiniApp",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    $("#btnOneKeyUpgrade").attr('disabled', false);
                    $("#divOneKeyUpgrade").modal("hide");
                    App.showTips("一键升级成功!", 1000, function () {
                        getAliMiniAppList();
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
    });

    //版本介绍
    $("#btnVersionIntro").click(function () {
        $("#divVersion").modal("show");
        getVersionIntroduceList(1);
    });

    //设置通用码
    $("#btnSetCommonCode").live("click", function () {
        if (!confirm("支付宝设置通用码，请先指定所对应的微信小程序，需要设置通用码吗？")) {
            return false;
        }

        //先取AppID
        var selectedAppIdData = [];
        $(".cbSelectApp:checked").each(function (i, item) {
            selectedAppIdData.push({ MiniAppId: $(item).attr("data-id"), MallId: $(item).attr("data-mallid") });
        });
        var singelAppId = null;
        if (selectedAppIdData.length < 1) {
            App.showTips("未选择任何小程序！");
            return false;
        }
        else if (selectedAppIdData.length > 1) {
            App.showTips("一次只能选择一个小程序！");
            return false;
        }
        singelAppId = selectedAppIdData[0].MiniAppId;
        var currentMallId = selectedAppIdData[0].MallId;
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);

        //取出当前商场可能存在的小程序，需要指定
        $.ajax({
            type: "POST",
            data: {},
            url: "/api/WxMiniAppApi/GetLiteAppMalls",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);

                var canSelectWxApp = [];
                //取出可能是和哪个商场关联
                for (var item in res.d) {
                    if (res.d[item].MallID == currentMallId) {
                        canSelectWxApp.push({
                            miniAppId: res.d[item].ID,
                            appId: res.d[item].AppID,
                            appName: res.d[item].Name
                        });
                        continue;
                    }
                    var malls = res.d[item].Malls;
                    if (malls) {
                        for (var mall in malls) {
                            if (malls[mall].MallId == currentMallId) {
                                canSelectWxApp.push({
                                    miniAppId: res.d[item].ID,
                                    appId: res.d[item].AppID,
                                    appName: res.d[item].Name
                                });
                                break;
                            }
                        }
                    }
                }

                //没有关联小程序，需要先去设置小程序
                if (canSelectWxApp.length == 0) {
                    App.showTips("未找到和当前商场关联微信小程序！如果确认有关联小程序，请联系相关开发人员！");
                    return false;
                }

                if (canSelectWxApp.length == 1) {
                    if (confirm("找到和此商场关联的微信小程序[" + canSelectWxApp[0].appName + "(" + canSelectWxApp[0].appId + ")" + "],确认设置吗？")) {
                        setCommonCodeWithWxMiniAppId(singelAppId, canSelectWxApp[0].miniAppId);
                    }
                    return false;
                }

                //如果有多个，需要有弹框出来选择
                var strHtml = doT.template($("#RelatedWxAppListTemplate").html())({ aliMiniAppId: singelAppId, wxAppList: canSelectWxApp });
                $('#divRelatedWxAppList').html(strHtml);
                $('#divRelatedWxAppListDialog').modal("show");
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });
}

var setCommonCodeWithWxMiniAppId = function (singelAppId, wxMiniAppId) {
    //设备通用码，并且重新更新平台通用码
    $.ajax({
        type: "POST",
        data: { MiniAppId: singelAppId, WxMiniAppId: wxMiniAppId },
        url: "/api/QRCodeConfigApi/SetAliCommonCode",
        success: function (res) {
            console.log(res);
            if (res.m == 1) {
                App.showTips("设置成功", 1000, function () {
                    $("#btnSetQRCode").click();
                    $('#divRelatedWxAppListDialog').modal("hide");
                });
            }
            else {
                App.showTips(res.e);
            }
        },
        error: function (res) {
        }
    });
}


var getLiteAppMalls = function () {
    $.ajax({
        type: "POST",
        url: "/api/AliMiniAppApi/GetLiteAppMalls",
        success: function (res) {
            console.log(res);
            var strHtml = doT.template($("#MallsTemplate").html())(res.d);
            strHtml = '<option value="0">全部</option>' + strHtml;
            $('#txt_liteappID').html(strHtml);
        },
        error: function (res) {
        }
    });
}

//加急审核
var speedupAudit = function (miniAppId, appId, auditId) {
    var postData = {
        MiniAppID: miniAppId, AppId: appId, AuditId: auditId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/SpeedupAudit",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("小程序加急审核成功，请耐心等待!");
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

var exportAliMiniAppList = function () {
    var postData = {
        Name: $("#txt_Name").val(),
        //MallID: $("#txt_MallId").val(),
        ID: $("#txt_liteappID").val(),
        Version: $("#txt_Version").val(),
        CurrentVersion: $.trim($("#txt_CurrentVersion").val()),
        CurrentState: $("#sel_CurrentState").val(),
        VersionType: $("#sel_VersionType").val(),
        ReleaseType: $("#sel_ReleaseType").val(),
        AppId: $("#txt_AppId").val()
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/ExportAliMiniApps",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                window.location.href = res.d.DownloadUrl;
            } else {
                App.showTips(res.e);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//获取配置的小程序打包列表
var getAliMiniAppList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }
    //自动去掉页面选中
    if ($("#selectAll").attr("checked")) {
        $("#selectAll").click();//暂时没有其他的解决方案
    }


    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        Name: $("#txt_Name").val(),
        //MallID: $("#txt_MallId").val(),
        ID: $("#txt_liteappID").val(),
        Version: $.trim($("#txt_Version").val()),
        CurrentVersion: $.trim($("#txt_CurrentVersion").val()),
        CurrentState: $("#sel_CurrentState").val(),
        VersionType: $("#sel_VersionType").val(),
        ReleaseType: $("#sel_ReleaseType").val(),
        AppId: $("#txt_AppId").val()
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/GetAliMiniApps",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#liteAppTemplate").html())(res.d.MiniApps.Data);
            getTipInfoList(res.d.MiniApps.Data);
            $('.divMiniAppTable').html(strHtml);

            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.MiniApps.TotalCount,
                ajaxProviderFormat: "List.getAliMiniAppList({0})"
            });

            fixedTableColumn($('.divMiniAppTable table'), $('.divMiniAppTable'), 1);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}
var getTipInfoList = function (miniapps) {
    List.tipList = [];
    if (miniapps) {
        var filteredData = miniapps.filter(function (x, index) {
            return x.CurrentState == 2 && x.Remark != "";
        });
        $.each(filteredData, function (index, item) {
            List.tipList.push({ Id: item.ID, Remark: item.Remark });
        });
    }
};

var getTipInfo = function (tipList, id) {
    debugger;
    var tipInfo = tipList.filter(function (x, index) {
        return x.Id == id;
    });
    if (tipInfo && tipInfo.length > 0) {
        return tipInfo[0].Remark;
    }
    return "";
};

var updateMiniAppVisibility = function (miniAppId, appId) {
    if (!confirm("确定要修改当前的小程序可见性吗？")) {
        return false;
    }
    var postData = {
        MiniAppId: miniAppId,
        AppID: appId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/UpdateMiniAppVisibility",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("修改成功", 1000, function () {
                    getAliMiniAppList();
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

var revertVersion = function (miniAppId, appId) {
    if (!confirm("确定要回退操作吗？")) {
        return false;
    }
    var postData = {
        MiniAppId: miniAppId,
        AppID: appId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/Revert",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("回退成功", 1000, function () {
                    getAliMiniAppList();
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

//移除小程序
var removeMiniApp = function (miniAppId) {
    if (!confirm("确定要移除当前的小程序吗？")) {
        return false;
    }
    var postData = {
        MiniAppId: miniAppId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/DeleteMiniApp",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("移除成功", 1000, function () {
                    getAliMiniAppList();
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

//编辑小程序信息
var editMiniApp = function (miniAppId) {
    window.open("/AliLiteApp/Add?miniAppId=" + miniAppId, "_href");
}

//获取二维码配置列表
var getQRCodeConfigList = function (pageIndex) {
    var postData = {
        PageIndex: pageIndex,
        PageSize: 20
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/QRCodeConfigApi/GetQrCodeConfigList",
        success: function (res) {
            var formattedMalls = [];
            var count = 0;
            if (List.malls && List.qrCodeRuleData && List.singelAppId) {
                var malls = JSON.parse(List.malls);
                var mallsArr = [];
                for (var i = 0; i < malls.length; i++) {
                    if (malls[i].MallId == 0) {
                        continue;
                    }
                    mallsArr[i] = malls[i];
                }
                count = malls.length;
                //已经配置的二维码数据,从微信那端获取
                var ruleDatas = List.qrCodeRuleData.filter(item => item.AppID == List.singelAppId);
                $(".hasCommonCode").text("未设置").hide();
                $("#btnSetCommonCode").show();
                if (res.d.QRCodeConfigs.Data) {
                    if (ruleDatas && ruleDatas[0] && ruleDatas[0].RuleList) {
                        //是否存在平台功能
                        var appLevelRule = res.d.QRCodeConfigs.Data.filter(item => item.IsAppLevel);
                        if (appLevelRule && appLevelRule.length > 0) {
                            //这边的逻辑是包含/a/code/就认为是配置了通用码
                            var hasPubAppLevel = ruleDatas[0].RuleList.filter(item => item.RouteUrl.indexOf("a/code2/") > 0);
                            if (hasPubAppLevel && hasPubAppLevel.length > 0) {
                                $(".hasCommonCode").text("已设置").show();
                                $("#btnSetCommonCode").hide();
                            }
                        }
                    }

                    //过滤通用码，并设置平台通用码成成功
                    res.d.QRCodeConfigs.Data = res.d.QRCodeConfigs.Data.filter(item => !item.IsAppLevel);
                    //往mall列表添加配置数据
                    formattedMalls = mallsArr.map(function (obj, index) {
                        obj.QrCodeConfigList = [];
                        var qrCodeConfigList = [];
                        $.each(res.d.QRCodeConfigs.Data, function (index, item) {//遍历配置的配置列表，根据mallid检测每个配置，是否在微信上已经设置
                            var configObj = { "MallId": obj.MallId, "Name": item.Name, "UrlParam": item.UrlParam, "BusinessId": item.BusinessId };
                            //构建真实mallId的配置
                            var formmattedUrlParam = item.UrlParam.replace(new RegExp("\\{mallid\\}", "g"), obj.MallId);
                            //从微信已经设置的二维码配置，检测是否已经配置
                            if (ruleDatas && ruleDatas[0] && ruleDatas[0].RuleList) {
                                var ruleData = ruleDatas[0].RuleList.filter(item => item.RouteUrl == formmattedUrlParam);
                                if (ruleData && ruleData.length > 0) {
                                    configObj.isSetted = true; //设置是否选中
                                } else {
                                    configObj.isSetted = false;
                                }
                            } else {
                                configObj.isSetted = false;
                            }

                            //添加到mall的QrCodeConfigList中
                            qrCodeConfigList.push(configObj);
                            obj.QrCodeConfigList = qrCodeConfigList;
                        });
                        return obj;
                    });
                }
            }

            var strHtml = doT.template($("#bussinessTemplate").html())(formattedMalls);
            $('#divQrCode_templateList').html(strHtml);
            $("#qrCode_templatepager").mcPager({
                pageIndex: pageIndex,
                pageSize: 20,
                className: "pagination",
                totalPageCount: count,
                ajaxProviderFormat: "List.getQRCodeConfigList({0})"
            });
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//操作历史
var getOperateHistoryList = function (pageIndex) {

    var postData = {
        MiniAppID: List.currentMiniAppId,
        PageIndex: pageIndex,
        PageSize: 10
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/OperatingHistory",
        success: function (res) {
            var strHtml = doT.template($("#operateHistoryTemplate").html())(res.d.MiniAppHistories.Data);
            $('#divOperateHistoryList').html(strHtml);
            $("#operateHistoryPager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.MiniAppHistories.TotalCount,
                ajaxProviderFormat: "List.getOperateHistoryList({0})"
            });
            addTip();
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

var openOperateHistory = function (miniAppId) {
    $("#divOperateHistory").modal("show");
    List.currentMiniAppId = miniAppId;
    getOperateHistoryList(1);
};

var openMalls = function (mallsValue) {
    $("#divMalls").modal("show");
    var strHtml = doT.template($("#mallsTemplate").html())(mallsValue);
    $('#divMallsList').html(strHtml);
}

var getPluginList = function (appId) {
    var postData = {
        AppID: appId,
        AliMiniAppId: List.currentMiniAppId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/PluginList",
        success: function (res) {
            var strHtml = doT.template($("#pluginesTemplate").html())(res.d);
            $('#divPluginList').html(strHtml);
            getAliMiniAppList();//刷新列表，是否开通直播状态要刷新
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

var openPlugin = function (appId, miniAppId) {
    $("#divPlugines").modal("show");
    $("#hiddenAppId").val(appId);
    List.currentMiniAppId = miniAppId;
    getPluginList(appId);
}

//申请插件
var applyPlugin = function (pluginAppId) {
    var postData = {
        AppId: $("#hiddenAppId").val(),
        PluginAppId: pluginAppId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/ApplyPlugin",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("操作成功", 1000, function () {
                    getPluginList($("#hiddenAppId").val());
                });
            }
            else {
                App.showTips(res.e, 3000);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

//升级插件
var upgradePlugin = function (pluginAppId, userVersion) {
    if (!confirm("升级过程比较慢，差不多为20s左右，确定要升级插件吗？")) {
        return;
    }

    var postData = {
        AppId: $("#hiddenAppId").val(),
        PluginAppId: pluginAppId,
        Version: userVersion
    };
    var pageContent = $('#divPluginList');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/UpgradePlugin",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("操作成功", 1000, function () {
                    getPluginList($("#hiddenAppId").val());
                });
            }
            else {
                App.showTips(res.e, 3000);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });

};

var openRemark = function (id) {
    $("#divRemark").modal("show");
    var remark = getTipInfo(List.tipList, id);
    $('#divRemarkContent').html(remark);
}

//修改模板跳转小程序
var updateTemplateJump = function (miniAppId, appId) {
    if (!confirm("确定要修改当前小程序的模板跳转小程序属性吗？")) {
        return false;
    }
    var postData = {
        MiniAppId: miniAppId,
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AliMiniAppApi/UpdateJumpAttribute",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("修改成功", 1000, function () {
                    getAliMiniAppList();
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
//移除待升级的小程序
var removeWaitUpgradeMiniApp = function (elem) {
    if (!confirm("确定要移除当前的小程序吗？")) {
        return false;
    }

    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);


    var appID = $(elem).parents("tr").find('input[data-name="ID"]').val();

    //数据数据集合中该条数据
    arrUpgradeArray.forEach(function (value, i) {
        if (value.MiniAppID == appID) {
            arrUpgradeArray.splice(i, 1);//
            $(elem).parents("tr").remove();
        }
    });
}


//获取稳定版版本介绍
var getVersionIntroduceList = function (pageIndex) {
    var postData = { PageIndex: pageIndex, IsStanded: true, isStabiity: false, MiniAppType: 2 };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/GetTemplateList",
        success: function (res) {
            var strHtml = doT.template($("#VersionIntroduceTemplate").html())(res.d);
            $('#divVersionList').html(strHtml);
            $("#versionIntroducePager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "List.getVersionIntroduceList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

var addTip = function () {
    var x = 1;
    var y = -240;
    $("a.tooltipclass").mouseover(function (e) {
        this.myTitle = this.title;
        this.title = "";
        var tooltip = "<div id='tooltip'>" + this.myTitle + "</div>"; //创建DIV元素
        $("#divOperateHistoryList").append(tooltip); //追加到文档中
        $("#tooltip").css({
            "top": (e.pageY + y) + "px",
            "left": (e.pageX + x) + "px",
            opacity: "0.9",
            position: "absolute",
            background: "#458bc8",
            color: "#fff",
            padding: "5px"
        }).show(250); //设置X  Y坐标， 并且显示
    }).mouseout(function () {
        this.title = this.myTitle;
        $("#tooltip").remove(); //移除
    }).mousemove(function (e) {
        $("#tooltip").css({
            "top": (e.pageY + y) + "px",
            "left": (e.pageX + x) + "px"
        });
    });
};

//查询小程序各版本状态
var queryMiniList = function (miniAppId, appId) {
    $("#divAppVersionDialog").modal("show");
    $.ajax({
        type: "POST",
        data: { AppId: appId, MiniAppId: miniAppId },
        url: "/api/AliMiniAppApi/GetAliAppVersionList",
        success: function (res) {
            var strHtml = doT.template($("#AppVersionInfoTemplateList").html())(res.d);
            $('#divAppVersionList').html(strHtml);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//将指定版本退回开发
var cancelAuditedVersion = function (miniAppId, appId, currentVersion) {
    $.ajax({
        type: "POST",
        data: { AppArray: [{ MiniAppID: miniAppId, AppId: appId, AppVersion: currentVersion }] },
        url: "/api/AliMiniAppApi/AuditedCancel",
        success: function (res) {
            console.log(res);
            if (res.m == 1) {
                App.showTips("退回开发成功!", 1000, function () {
                    queryMiniList(miniAppId, appId);
                });
            }
            else {
                App.showTips(res.e);
            }

        },
        error: function (res) {
        }
    });
}
//设置发布权限
var openPermission = function (miniAppId) {
    $("#HidReleasePermissionMiniId").val(miniAppId)
    var pageContent = $('#divReleasePermission .modal-content');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: { MiniAppId: miniAppId, MiniAppType: 1 },
        url: "/api/PermissionControlApi/getReleasePermission",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                var html = "";
                if (res.d) {
                    html += "<div class='userPermission-title' style='color:red'>注：设置发布权限以后,除名单以外的用户将不能在发布该小程序,不影响自动升级</div>";
                    html += "<div class='userPermission-inner clearfix'>";
                    $(res.d).each(function (index2, item2) {
                        html += "<div class='userPermission-item'>"
                            + "<i class='userPermission-item-clear icon-remove'  onclick='List.removeReleasePermission(\"" + item2 + "\"" + ")'></i>"
                            + "<span>" + item2 + "</span>" + "</div>";
                    });
                    html += "</div>";
                } else {

                }
                $("#userSelList").html(html);
                $("#divReleasePermission").modal("show")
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

var addReleasePermission = function () {
    var miniAppId = $.trim($("#HidReleasePermissionMiniId").val());
    var userName = $.trim($("#ReleasePermissionUserName").val());
    if (!miniAppId) {
        App.showTips("参数异常");
    }
    if (!userName) {
        App.showTips("请输入添加发布权限人的后台账号");
    }
    var pageContent = $('#divReleasePermission .modal-content');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: { MiniAppId: miniAppId, MiniAppType: 1, UserName: userName },
        url: "/api/PermissionControlApi/addReleasePermissionUser",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m != 1) {
                App.showTips(res.e);
            } else {
                App.showTips("添加成功");
            }
            var html = "";
            if (res.d) {
                html += "<div class='userPermission-title' style='color:red'>注：设置发布权限以后,除名单以外的用户将不能在发布该小程序,不影响自动升级</div>";
                html += "<div class='userPermission-inner clearfix'>";
                $(res.d).each(function (index2, item2) {
                    html += "<div class='userPermission-item'>"
                        + "<i class='userPermission-item-clear icon-remove'  onclick='List.removeReleasePermission(\"" + item2 + "\"" + ")'></i>"
                        + "<span>" + item2 + "</span>" + "</div>";
                });
                html += "</div>";
            } else {

            }
            $("#userSelList").html(html);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var removeReleasePermission = function (userName) {
    var miniAppId = $.trim($("#HidReleasePermissionMiniId").val());
    if (!miniAppId) {
        App.showTips("参数异常");
    }
    var pageContent = $('#divReleasePermission .modal-content');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: { MiniAppId: miniAppId, MiniAppType: 1, UserName: userName },
        url: "/api/PermissionControlApi/removeReleasePermissionUser",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m != 1) {
                App.showTips(res.e);
            } else {
                App.showTips("删除成功");
            }
            var html = "";
            if (res.d) {
                html += "<div class='userPermission-title' style='color:red'>注：设置发布权限以后,除名单以外的用户将不能在发布该小程序,不影响自动升级</div>";
                html += "<div class='userPermission-inner clearfix'>";
                $(res.d).each(function (index2, item2) {
                    html += "<div class='userPermission-item'>"
                        + "<i class='userPermission-item-clear icon-remove'  onclick='List.removeReleasePermission(\"" + item2 + "\"" + ")'></i>"
                        + "<span>" + item2 + "</span>" + "</div>";
                });
                html += "</div>";
            } else {

            }
            $("#userSelList").html(html);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var List = {
    currentPageIndex: 1, //当前页面
    qrCodeRuleData: null,
    singelAppId: null,
    singelMallId: null,
    malls: null,
    currentMiniAppId: null,
    tipList: [],
    init: function () {
        $("[data-toggle='popover']").popover();
        initEvent();
        $("#btnSearch").click();
    },
    //获取配置的小程序打包列表
    getAliMiniAppList: getAliMiniAppList,
    remove: removeMiniApp,
    edit: editMiniApp,
    getQRCodeConfigList: getQRCodeConfigList,
    updateVisibility: updateMiniAppVisibility,
    openOperateHistory: openOperateHistory,
    revertVersion: revertVersion,
    getOperateHistoryList: getOperateHistoryList,
    openMalls: openMalls,
    updateJump: updateTemplateJump,
    delWaitUpgrade: removeWaitUpgradeMiniApp,
    getVersionIntroduceList: getVersionIntroduceList,
    openRemark: openRemark,
    applyPlugin: applyPlugin,
    openPlugin: openPlugin,
    upgradePlugin: upgradePlugin,
    queryMiniList: queryMiniList,
    cancelAuditedVersion: cancelAuditedVersion,
    setCommonCodeWithWxMiniAppId: setCommonCodeWithWxMiniAppId,
    openPermission: openPermission,
    addReleasePermission: addReleasePermission,
    removeReleasePermission: removeReleasePermission
};