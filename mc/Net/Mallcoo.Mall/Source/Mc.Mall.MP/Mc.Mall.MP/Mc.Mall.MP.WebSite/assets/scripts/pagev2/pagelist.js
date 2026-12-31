var PageList = function () {
    var currentPageIndex = 1;
    var savePublish = 0;//无须发布
    // 其他页面已绑定的集合 2020-07-15 去除
    //var otherBinding = [];
    //获取列表数据,查询集合
    var getPageList = function (pageIndex) {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#hidMallID").val(),
            platForm: $("#selPlatForm").val(),
            pageType: $("#selPageType").val(),
            key: $("#txtKey").val(),
            jsFunc: "PageList.getPageList",
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: 10
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/PageListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                    currentPageIndex = postData.pageIndex;
                    fixedTableColumn();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    // 打开页面设置
    var openPageSetting = function (id,isNeedPublish) {
        clearPageSettingData();
        getPageSettingData(id);
        if (isNeedPublish == "1") {
            savePublish = id;
        } else {
            savePublish = 0;
        }
    };

    // 清空页面设置数据
    var clearPageSettingData = function () {
        otherBinding = [];
        $("#hidApplyToPageID").val(0);
        $("#txtPageSettingName").val("");
        $("#txtPageSettingDesc").val("");
        $("#selApplyToPlatForm").val(0);
        $("input:checkbox[name='BandingApply']").each(function (i) {
            if ($(this).is(":checked")) { $(this).click(); }
        });
    };

    // 获取页面设置数据
    var getPageSettingData = function (id) {
        var postData = {
            pageId: id
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/GetPageSettingResult",
            success: function (res) {
                $("#divcustomerShow").hide();
                $("#hidApplyToPageID").val(res.data.PageID);
                $("#txtPageSettingName").val(res.data.PageName);
                $("#txtPageSettingDesc").val(res.data.PageDesc);
                $("#selApplyToPlatForm").val(res.data.PageType);
                //otherBinding = res.data.BindingKeyList;
                // 赋值需要绑定的应用
                $("input:checkbox[name='BandingApply']").each(function (i) {
                    $(this).parent().parent().parent().show();
                    if (res.data.ApplyKeyList != null && res.data.ApplyKeyList.length > 0) {
                        if ($.inArray($(this).val(), res.data.ApplyKeyList) > -1) {
                            $(this).click();
                        }
                        if (res.data.PageType == 2 && $(this).val() == "11|") {
                            $(this).parent().parent().parent().hide();
                        }
                        if (res.data.PageType == 4 || res.data.PageType == 5 || res.data.PageType == 6 || res.data.PageType == 7) {
                            $(this).attr("disabled", true);
                        } else {
                            $(this).attr("disabled", false);
                        }
                    } else {
                        if (res.data.PageType == 4 || res.data.PageType == 5 || res.data.PageType == 6 || res.data.PageType == 7) {
                            $(this).attr("disabled", true);
                        } else {
                            $(this).attr("disabled", false);
                        }
                    }
                });
                if (res.data.PageType == 4 || res.data.PageType == 5 || res.data.PageType == 6 || res.data.PageType == 7) {
                    // 如果等于自定义 则显示提示
                    $("#tip_div").html("自定义页面无需绑定应用，且不用发布，保存即可");
                    if (res.data.PageType == 5) {
                        $("#tip_div").html("电商已默认关联了应用,发布时无需绑定<br/>注：电商有固定发布的页面");
                    }else if (res.data.PageType == 6) {
                        $("#tip_div").html("付费会员已默认关联了应用,发布时无需绑定<br/>注：付费会员有固定发布的页面");
                    } else if (res.data.PageType == 7) {
                        $("#tip_div").html("会员权益已默认关联了应用,发布时无需绑定<br/>注：会员权益有固定发布的页面");
                    } 
                    $("#divcustomerShow").show();
                }

                $("#ApplySetting").modal('show');
            },
            error: function (res) {
                $('#modal_tip_body').html("页面设置数据失败，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    // 保存页面设置的数据
    var savePageSetting = function (ind) {
        var pageContent = $("#btnPageSettingSure");
        App.blockUI(pageContent, false);

        if ($("#selApplyToPlatForm").val() == "0") {
            App.unblockUI(pageContent);
            App.showTips("请选择发布的页面！");
            return;
        }

        // 获取绑定的应用数据
        var applyBinding = [];
        $("input:checkbox[name='BandingApply']").each(function (i) {
            if ($(this).is(":checked")) { applyBinding.push($(this).val()); }
        });
        // 获取设置设置的数据
        var postData = {
            PageID: $("#hidApplyToPageID").val(),
            MallID: $("#hidMallID").val(),
            PageName: $("#txtPageSettingName").val(),
            PageDesc: $("#txtPageSettingDesc").val(),
            PageType: $("#selApplyToPlatForm").val(),
            BindingApplication: applyBinding
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/PageSettingSave",
            success: function (res) {
                if (ind == 0) {
                    App.unblockUI(pageContent);
                }
                if (res.success) {
                    
                    $("#ApplySetting").modal('hide');
                    if (ind == 0) {
                        App.showTips('页面设置成功!');
                        getPageList(currentPageIndex);
                    } else {
                        App.showTips('页面设置成功,发布中，请稍后');
                        PageList.publishClick(savePublish, false);
                    }
                } else {
                    App.showTips(res.mess);
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("保存页面设置的数据失败，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    // 显示小程序二维码
    var showAppletQrCode = function (id) {
        // 获取下拉appId
        if ($("#selAppletID").val() == null || $("#selAppletID").val() == "") {
            return;
        }
        var postData = {
            appId: $("#selAppletID").val(),
            mallId: $("#hidMallID").val(),
            pageId: id
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Service/GetQrCodeBase64",
            success: function (res) {
                if (res.success) {
                    var url = Menu.site_AppletsUrl.replace("{0}", $("#hidMallID").val()).replace("{1}", id);
                    $("#imgAppletCode").attr("src", res.base64String);
                    $("#lblAppletsUrl").val(url);
                    $("#imgAppletCode").show();
                } else {
                    App.showTips("获取小程序二维码失败");
                }
            },
            error: function (res) {
                App.showTips("获取小程序二维码失败了");
            }
        });
    };

    // 显示复制页面地址
    var showPageCopy = function (id, isPublish, isContaintH5, isIndexPage) {
        $("#hidCopyUrlPageID").val(id);
        // 调用接口获取二维码
        var url = Menu.site_AppletsUrl.replace("{0}", $("#hidMallID").val()).replace("{1}", id);
        //$("#imgAppletCode").attr("src", "/service/QrCode?qr=" + url + "&w=150&h=150");
        $("#lblAppletsUrl").val(url);

        // 调用接口获取H5的二维码 第一步判断 是否已发布 第二步判断 是否包含H5或口碑H5  第三步 判断是首页还是个人中心
        var h5Url = "";
        if (isPublish==1 && isContaintH5==1) {
            if (isIndexPage == 1) {
                // 首页
                h5Url = Menu.site_HomeUrl + $("#hidMallID").val();
                $("#imgH5Code").attr("src", "/service/QrCode?qr=" + h5Url + "&w=150&h=150");
                $("#lblH5Url").val(h5Url);
                $("#div_h5_tips_div").hide();
                $("#imgH5Code").show();
                $("#lblH5Url").show();
                $("#btnCopyH5Url").show();
            } else if (isIndexPage == 2) {
                // 个人中心
                h5Url = Menu.site_UserCenterUrl + $("#hidMallID").val() + "/center";
                $("#imgH5Code").attr("src", "/service/QrCode?qr=" + h5Url + "&w=150&h=150");
                $("#lblH5Url").val(h5Url);
                $("#div_h5_tips_div").hide();
                $("#imgH5Code").show();
                $("#lblH5Url").show();
                $("#btnCopyH5Url").show();
            } else {
                $("#sp_h5_tips_div").html("当前页面不支持");
                $("#imgH5Code").hide();
                $("#lblH5Url").hide();
                $("#btnCopyH5Url").hide();
                $("#div_h5_tips_div").show();
            }
           
        } else {
            if (isPublish==1) {
                $("#sp_h5_tips_div").html("当前页面未绑定H5");
            }
            if (isContaintH5==1) {
                $("#sp_h5_tips_div").html("当前页面不支持");
            }
            $("#imgH5Code").hide();
            $("#lblH5Url").hide();
            $("#btnCopyH5Url").hide();
            $("#div_h5_tips_div").show();
        }
        // 获取appid的二维码
        getBindingAppletID(id);

        $("#divCopyPageUrl").modal('show');
    };

    // 复制页面配置
    var beginCopy = function (id) {
        if (!id) {
            App.showTips("id参数有误！");
            return;
        }
        //$("#btnCopyIndexPage").attr("disabled", false);

        $("#OrginID").val(id);

        $("#divConfirm_Copy").modal("show");

        //var postData = {
        //    pageId: id,
        //    mallId: $("#hidMallID").val()
        //};
        //$.ajax({
        //    type: "POST",
        //    data: postData,
        //    url: "/Pages/GetPageApplyFormList",
        //    success: function (res) {
        //        if (res.success == 1) {
        //            var strHtml = "";
        //            res.data.forEach(function (item) {
        //                ;
        //                var descriptionStr = "";
        //                if (item.PageType == 1 && (item.PlatForm == 1 || item.PlatForm == 2)) {
        //                    //H5首页与口碑首页不能配置AppID
        //                    descriptionStr = platFormArr[item.PlatForm] + "-" + pagePlatArr[item.PageType];
        //                } else {
        //                    if (item.AppID == "") {
        //                        descriptionStr = platFormArr[item.PlatForm] + "-" + pagePlatArr[item.PageType];
        //                    } else {
        //                        descriptionStr = platFormArr[item.PlatForm] + "(" + item.AppID + ")-" + pagePlatArr[item.PageType];
        //                    }
        //                }
        //                strHtml += '<label class="checkbox-inline"><input type="checkbox" name="CopyToPlatForms" value="' + item.GUID + '"/>' + descriptionStr + '</label><br/>';
        //            });
        //            $("#divCopyToPagesForms").html(strHtml);
        //            $("#divCopyPagesForm").show();
        //        } else {
        //            $("#divCopyPagesForm").hide();
        //        }
        //        var strHtml = '<label class="checkbox-inline"><input type="checkbox" name="CopyToPlatForms" value=""/>首页配置</label>';
        //        $("#CopyPageSettingName").val("");
        //        $("#divConfirm_Copy").modal("show");
        //    },
        //    error: function (res) {
        //        App.showTips('查询失败，请重试!');
        //    }
        //});
    };

    // 复制页面配置保存
    var copyIndexPage = function () {
        $("#btnCopyIndexPage").attr("disabled", true);
        var settingName = $("#CopyPageSettingName").val().trim();
        if (settingName == "") {
            alert("请输入配置页面名称");
            $("#btnCopyIndexPage").attr("disabled", false);
            return;
        }
        // 检查是否重名
        var isExists = existsNames(0, settingName);
        if (isExists) {
            $("#CopyPageSettingName").closest('.form-group').addClass('has-error');
            $("#CopyPageSettingName").closest('.form-group').find(".help-block").show();
            $("#btnCopyIndexPage").attr("disabled", false);
            return;
        } else {
            $("#CopyPageSettingName").closest('.form-group').removeClass('has-error');
        }

        // 获取复制需要拷贝的应用到配置
        var guidArr = [];
        ///// 已去掉应用到的复制
        ////$("#divCopyToPagesForms [name=CopyToPlatForms]:checked").each(function () {
        ////    var val = $(this).val();
        ////    if (val) {
        ////        guidArr.push(val);
        ////    }
        ////});

        //提交复制
        var postData = {
            MallID: $("#hidMallID").val(),
            PageID: $("#OrginID").val(),
            SettingName: settingName,
            ApplyGUIDList: guidArr
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/DoCopy",
            success: function (res) {
                if (res.success) {
                    App.showTips('复制成功！', 2000, function () {
                        $("#OrginID").val(0);
                        $("#CopyPageSettingName").val("");
                        $("#divConfirm_Copy").modal("hide");
                        $("#btnCopyIndexPage").attr("disabled", false);
                        getPageList(1);
                    });
                }
                else {
                    App.showTips('复制失败，请稍后重试！');
                    $("#btnCopyIndexPage").attr("disabled", false);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
                $("#btnCopyIndexPage").attr("disabled", false);
            },
        });
    }

    //检查配置名称在指定平台中是否已存在，不检查指定id的配置名称
    var existsNames = function (id, settingName) {
        var postData = {
            mallID: $("#hidMallID").val(),
            pageID: id,
            name: settingName,
        };
        var flag = false;
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/PageV2/ExistsPageSettingNames",
            success: function (res) {
                flag = res.data;
            },
            error: function (res) {
            }
        });
        return flag;
    }

    // 删除页面
    var delIndexPage = function (pageId, mallId) {
        $('#divPageDelConfirm').modal('show');
        $("#btnConfirm_Delete").focus();
        $("#btnConfirm_Delete").click(function () {
            var postData = {
                pageId: pageId,
                mallId: mallId
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/PageV2/PageDoDelete",
                success: function (res) {
                    currentPageIndex = 1;
                    getPageList(currentPageIndex);
                    App.showTips('删除成功!');
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        });
    };

    //获取发布页面的数据
    var getIndexPageData = function (pid) {
        var modelString;
        $.ajax({
            type: "POST",
            async: false,
            data: "mallID=" + $("#hidMallID").val() + "&ID=" + pid,
            url: "/PageV2/GetPageDraftData",
            success: function (res) {
                modelString = res.data;
            },
            err: function (res) { },
        });

        var vPage = modelString ? JSON.parse(modelString) : null;
        if (!vPage) {
            return null;
        }
        var aModel = vPage;
        aModel.IndexPage = aModel.Page;
        aModel.PageItemList = aModel.ExItemList;

        return aModel;
    };

    // 获取Url
    var getCenterUrl = function (mallID) {
        return $("#UcSiteDomain").val() + mallID + "/center";
    };

    // 最外层发布页面
    var applyPublish = function (ishide) {
        $("#btnPublishSure").attr("disabled", true);
        // 获取选中的发布应用
        var applyBinding = [];
        $("#divConfirm_Publish input:checkbox[name='PublishBandingApply']").each(function (i) {
            if ($(this).is(":checked")) { applyBinding.push($(this).val()); }
        });
        if (applyBinding.length < 1) {
            $("#btnPublishSure").attr("disabled", false);
            App.showTips("请选中需要发布的应用！");
        }
        var pageContent = $('#divPublishBandingApply');
        App.blockUI(pageContent, false);
        var pageId = $("#hidPublishPageID").val();
        var aModel = getIndexPageData(pageId);
        var mallID = $("#hidMallID").val();
        var pageItemList = aModel ? aModel.PageItemList : [];
        var bottomMenu = aModel && aModel.IndexPage ? aModel.IndexPage.BottomMenu : null;
        var ucCenterUrl = getCenterUrl(mallID);
        var htmlListData = PageBuild.buildPageItemHtmls(Number($("#hidPublishPageType").val()), mallID, pageItemList, bottomMenu, 1, true, ucCenterUrl, JSON.parse($("#CodeIDs").val()));
        var postData = {
            MallID: mallID,
            PageID: pageId,
            HtmlListData: htmlListData,
            PublishApplication: applyBinding
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/PageDoPublish",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#btnPublishSure").attr("disabled", false);
                if (res) {
                    if (res.success) {
                        App.unblockUI($("#btnPageSettingSure"));
                        clearPublishTips();
                        App.showTips("发布成功", 2000);
                        $("#divConfirm_Publish").modal('hide')
                        getPageList(currentPageIndex);
                    }
                    else {
                        App.showTips(res.mess, 5000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $("#btnPublishSure").attr("disabled", false);
            }
        });
    };

    // 清空确认发布的数据信息
    var clearPublishTips = function () {
        $("#hidPublishPageID").val(0);
        $("#hidPublishPageType").val(0);
        $("#spPublishPageName").html("");
        $("input:checkbox[name='PublishBandingApply']").each(function (i) {
            if ($(this).is(":checked")) { $(this).click(); }
        });
    };

    // 点击发布按钮提示数据信息
    var publishClick = function (pageId,isshow) {
        clearPublishTips();
        var postData = {
            pageId: pageId
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/GetPageSettingResult",
            success: function (res) {
                $("#hidPublishPageID").val(res.data.PageID);
                $("#hidPublishPageType").val(res.data.PageType);
                var typeName = "";
                if (res.data.PageType == 1) {
                    typeName = "首页";
                } else if (res.data.PageType == 2) {
                    typeName = "个人中心";
                }
                $("#spPublishPageType").html(typeName);
                $("#spPublishPageName").html(res.data.PageName);
                // 赋值需要绑定的应用
                $("input:checkbox[name='PublishBandingApply']").each(function (i) {
                    if (res.data.ApplyKeyList != null && res.data.ApplyKeyList.length > 0) {
                        if ($.inArray($(this).val(), res.data.ApplyKeyList) > -1) {
                            $(this).click();
                        }
                    }
                });
                if (isshow == undefined || isshow) {
                    $("#divConfirm_Publish").modal('show')
                } else {
                    savePublish = 0;
                    PageList.applyPublish();
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("页面设置数据失败，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    };

    var appletIDSelectChange = function () {
        // 设置二维码
        showAppletQrCode($("#hidCopyUrlPageID").val());
        
    };

    // 查询绑定的appID列表
    var getBindingAppletID = function (id) {
        var postData = {
            pageID:id
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/GetAppletAppIDListByPageID",
            success: function (res) {
                if (res.success) {
                    $("#selAppletID").html("");
                    res.data.forEach(function (item) {
                        $("#selAppletID").append("<option value='" + item.AppID + "'>" + item.Name + "</option>");
                    });
                    $("#imgAppletCode").hide();
                    $("#sp_qrcode_tips").show();
                    $("#selAppletID").show();
                    $("#lblAppletsUrl").show();
                    $("#btnCopyAppletUrl").show();
                    $("#sp_Applet_tips_div").hide();
                    appletIDSelectChange();
                } else {
                    // 图片不存在
                    $("#imgAppletCode").hide();
                    $("#sp_qrcode_tips").hide();
                    $("#selAppletID").hide();
                    $("#lblAppletsUrl").hide();
                    $("#btnCopyAppletUrl").hide();
                    $("#sp_Applet_tips_div").show();
                    console.log("二维码不存在");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("查询绑定的appID列表失败，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    };

    // 初始化
    var handForm = function () {
        // 点击查询
        $("#btnSearch").click(function () {
            currentPageIndex = 1;
            getPageList(1);
        });
        // 页面设置保存
        $("#btnPageSettingSure").click(function () {
            if (Number(savePublish) > 0) {
                savePageSetting(1);
                
            } else {
                savePageSetting(0);
            }
        });

        // 选中的发布页面变更时
        $("#selApplyToPlatForm").change(function () {
            $("input:checkbox[name='BandingApply']").each(function (i) {
                if ($(this).is(":checked")) { $(this).click(); }
                if ($("#selApplyToPlatForm").val() == "2" && $(this).val() == "11|") {
                    $(this).parent().parent().parent().hide();
                } else {
                    $(this).parent().parent().parent().show();
                }
                if ($("#selApplyToPlatForm").val() == "4" || $("#selApplyToPlatForm").val() == "5" || $("#selApplyToPlatForm").val() == "6" || $("#selApplyToPlatForm").val() == "7") {
                    $(this).attr("disabled", true);
                } else {
                    $(this).attr("disabled", false);
                }
            });
            if ($("#selApplyToPlatForm").val() == "4" || $("#selApplyToPlatForm").val() == "5" || $("#selApplyToPlatForm").val() == "6" || $("#selApplyToPlatForm").val() == "7") {
                $("#tip_div").html("自定义页面无需绑定应用，且不用发布，保存即可");
                if ($("#selApplyToPlatForm").val() == "5") {
                    $("#tip_div").html("电商已默认关联了应用,发布时无需绑定<br/>注：电商有固定发布的页面");
                }
                if ($("#selApplyToPlatForm").val() == "6") {
                    $("#tip_div").html("付费会员已默认关联了应用,发布时无需绑定<br/>注：付费会员有固定发布的页面");
                }
                if ($("#selApplyToPlatForm").val() == "7") {
                    $("#tip_div").html("会员权益已默认关联了应用,发布时无需绑定<br/>注：会员权益有固定发布的页面");
                }
                $("#divcustomerShow").show();
            } else {
                $("#divcustomerShow").hide();
            }
        });

        // 确认发布
        $("#btnPublishSure").click(function () {
            applyPublish();
        });

        // 复制小程序地址
        $("#btnCopyAppletUrl").click(function () {
            $("#lblAppletsUrl").select();
            if (document.execCommand("Copy")) {
                App.showTips('复制成功!');
            }
        });
        // 复制H5地址
        $("#btnCopyH5Url").click(function () {
            $("#lblH5Url").select();
            if (document.execCommand("Copy")) {
                App.showTips('复制成功!');
            }
        });

        $("#selAppletID").change(function () {
            appletIDSelectChange();
        });

        // enter 键
        $(this).keydown(function (e) {
            var key = window.event ? e.keyCode : e.which;
            if (key.toString() == "13" && $("#txtKey").is(":focus")) {
                getPageList(1);
                return false;
            }
        });
        getPageList(1);
    }

    return {
        init: function () {
            handForm();
        },
        appletIDSelectChange: appletIDSelectChange, //复制地址小程序appID变更时
        getPageList: getPageList,         // 获取页面列表
        openPageSetting: openPageSetting, // 打开页面设置
        showPageCopy: showPageCopy,       // 显示复制页面地址
        beginCopy: beginCopy,             // 复制页面
        copyIndexPage: copyIndexPage,     // 确认复制页面
        delIndexPage: delIndexPage,       // 删除页面
        publishClick: publishClick,       // 发布提示
        applyPublish: applyPublish
    }
}();