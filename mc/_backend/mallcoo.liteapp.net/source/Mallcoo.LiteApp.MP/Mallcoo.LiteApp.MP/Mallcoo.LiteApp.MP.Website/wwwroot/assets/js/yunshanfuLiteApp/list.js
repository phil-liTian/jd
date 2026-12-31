;
//初始化页面的点击事件
var initEvent = function () {
    //点击新增
    $("#btnAdd").click(function () {
        window.open("/YunshanfuLiteApp/Add", "_href");
    });

    //点击查询
    $("#btnSearch").click(function () {
        getYunshanfuMiniAppList(1);
    });

    $("#btnConfirmUpgrade").click(function () {
        upgradePluginSure();
    });


    $("#btnExport").click(function () {
        exportYunshanfuMiniAppList();
    });

    $("#btnDomainManage").click(function () {
        window.open("/YunshanfuMiniAppCommonDomain/List", "_self");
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

    //打开设置二维码展示页面
    $("#btnSetQRCode").live("click", function () {


        var selectedAppIdData = [];
        if ($(".cbSelectApp:checked").length != 1) {
            App.showTips("需要只能选择一个小程序！");
            return false;
        }

        var postData = {
            MiniAppId: $(".cbSelectApp:checked").data("id")
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/QRCodeConfigApi/GetQrCode2ConfigList",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {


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
            url: "/api/YunshanfuMiniAppApi/SetQrCode",
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    $("#btnConfirmQRCode").attr('disabled', false);
                    //隐藏弹框
                    $('.qrSelectCode').attr("checked", false);
                    $("#divSetQrCode").modal("hide");

                    App.showTips("设置普通二维码成功!", 1000, function () {
                        getYunshanfuMiniAppList();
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
                var strHtml = doT.template($("#RelatedWxAppListTemplate").html())({ YunshanfuMiniAppId: singelAppId, wxAppList: canSelectWxApp });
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
        url: "/api/QRCodeConfigApi/SetYunshanfuCommonCode",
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
        url: "/api/YunshanfuMiniAppApi/GetLiteAppMalls",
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

var exportYunshanfuMiniAppList = function () {
    var postData = {
        Name: $("#txt_Name").val(),
        //MallID: $("#txt_MallId").val(),
        ID: $("#txt_liteappID").val(),
        Version: $("#txt_Version").val(),
        CurrentVersion: $.trim($("#txt_CurrentVersion").val()),
        CurrentState: $("#sel_CurrentState").val(),
        VersionType: $("#sel_VersionType").val(),
        ReleaseType: $("#sel_ReleaseType").val(),

    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/YunshanfuMiniAppApi/ExportYunshanfuMiniApps",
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
var getYunshanfuMiniAppList = function (pageIndex) {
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
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/YunshanfuMiniAppApi/GetYunshanfuMiniApps",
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
                ajaxProviderFormat: "List.getYunshanfuMiniAppList({0})"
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
        url: "/api/YunshanfuMiniAppApi/UpdateMiniAppVisibility",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("修改成功", 1000, function () {
                    getYunshanfuMiniAppList();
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
        url: "/api/YunshanfuMiniAppApi/Revert",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("回退成功", 1000, function () {
                    getYunshanfuMiniAppList();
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
        url: "/api/YunshanfuMiniAppApi/DeleteMiniApp",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("移除成功", 1000, function () {
                    getYunshanfuMiniAppList();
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
    window.open("/YunshanfuLiteApp/Add?miniAppId=" + miniAppId, "_href");
}

//获取二维码配置列表
var getQRCodeConfigList = function (formattedAppArray) {
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/QRCodeConfigApi/GetQrCode2ConfigList",
        success: function (res) {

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
        url: "/api/YunshanfuMiniAppApi/OperatingHistory",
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

//上下线切换
var lineSwitch = function (miniAppId, currentState) {
    if (!confirm("需要修改当前小程序的上下线状态吗？")) {
        return;
    }
    var postData = {
        miniAppId: miniAppId,
        oldState: currentState
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/YunshanfuMiniAppApi/UpdateMiniAppState",
        success: function (res) {
            App.unblockUI(pageContent);
            getYunshanfuMiniAppList();
        },
        error: function (res) {

        }
    });

}

var openMalls = function (mallsValue) {
    $("#divMalls").modal("show");
    var strHtml = doT.template($("#mallsTemplate").html())(mallsValue);
    $('#divMallsList').html(strHtml);
}

var getPluginList = function (appId) {
    var postData = {
        AppID: appId,
        YunshanfuMiniAppId: List.currentMiniAppId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/YunshanfuMiniAppApi/PluginList",
        success: function (res) {
            var strHtml = doT.template($("#pluginesTemplate").html())(res.d);
            $('#divPluginList').html(strHtml);
            getYunshanfuMiniAppList();//刷新列表，是否开通直播状态要刷新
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
        url: "/api/YunshanfuMiniAppApi/ApplyPlugin",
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
        url: "/api/YunshanfuMiniAppApi/UpgradePlugin",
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
        url: "/api/YunshanfuMiniAppApi/UpdateJumpAttribute",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("修改成功", 1000, function () {
                    getYunshanfuMiniAppList();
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
        url: "/api/YunshanfuMiniAppApi/GetYunshanfuAppVersionList",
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
        url: "/api/YunshanfuMiniAppApi/AuditedCancel",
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
    getYunshanfuMiniAppList: getYunshanfuMiniAppList,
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
    lineSwitch: lineSwitch
};