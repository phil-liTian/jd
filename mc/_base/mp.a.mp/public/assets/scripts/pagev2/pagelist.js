var PageList = function () {
    var currentPageIndex = 1;
    // 字典数据：由 loadPageInitData 在初始化时填充
    var pageTypeDict = [];
    var platFormDict = [];
    // 其他页面已绑定的集合 2020-07-15 去除
    //var otherBinding = [];
    // 列表 item 字段补全（计算前端模板需要的派生字段）
    var fillPageListItemFields = function (item) {
        // 页面位置名称：优先用 pageTypeDict 按 PageType 匹配，匹配不到再用接口 PageTypeDesc，最后用数字
        var pageTypeName = '';
        if (item.PageType != null && pageTypeDict && pageTypeDict.length > 0) {
            for (var idx = 0; idx < pageTypeDict.length; idx++) {
                // 字典 key 可能是数字或字符串，做宽松比较
                if (pageTypeDict[idx].key == item.PageType) {
                    pageTypeName = pageTypeDict[idx].value;
                    break;
                }
            }
        }
        if (!pageTypeName) {
            pageTypeName = item.PageTypeDesc || (item.PageType == null ? '' : String(item.PageType));
        }
        item.PageTypeName = pageTypeName;

        // 绑定的应用 HTML 与 title
        var applyHtml = '';
        var applyTitle = '';
        var appendApply = function (list) {
            if (list && list.length > 0) {
                $.each(list, function (i, v) {
                    if (v == null || v === '') return;
                    applyHtml = applyHtml === '' ? v : (applyHtml + '<br/>' + v);
                    applyTitle = applyTitle === '' ? v : (applyTitle + ',' + v);
                });
            }
        };
        appendApply(item.ApplyToPublish);
        appendApply(item.ApplyToNotPublish);
        item.ApplyDataHtml = applyHtml;
        item.ApplyDataTitle = applyTitle;

        // 发布状态文案与是否发布成功标识
        // PageType: 0=None, 1=IndexPage, 2=UCPage, 4=Custom, 5=ShoppingIndex, 6=VipMember, 7=MemberEquity
        var pageType = Number(item.PageType);
        var publishStatusStr = '未发布';
        var isPublishSuccess = 0;
        if (pageType === 4 || pageType === 0) {
            publishStatusStr = '';
        } else if (pageType === 5 || pageType === 6 || pageType === 7) {
            publishStatusStr = item.PublishState === 1 ? '已发布' : '';
            isPublishSuccess = item.PublishState === 1 ? 1 : 0;
        } else {
            if (!applyHtml) {
                publishStatusStr = '';
            } else {
                publishStatusStr = item.PublishState === 1 ? '已发布' : '未发布';
                isPublishSuccess = item.PublishState === 1 ? 1 : 0;
            }
        }
        item.PublishStatusStr = publishStatusStr;
        item.IsPublishSuccess = isPublishSuccess;

        // 是否有 PageJsonDraft（用于显示"复制地址"按钮）：用 PageApplyPlatformList 是否非空近似判定
        item.HasJsonDraft = !!(item.PageApplyPlatformList && item.PageApplyPlatformList.length > 0);

        // 模板里的整数化字段（onclick 拼接需要）
        item.PageTypeInt = pageType;

        // 是否可发布：有绑定应用且未发布
        item.CanPublish = !!(applyHtml && item.PublishState === 0);
        // 是否可删除：未发布且不是当前激活配置
        item.CanDelete = item.PublishState !== 1 && item.IsActive === false;
    };

    //获取列表数据,查询集合
    var getPageList = function (pageIndex) {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#hidMallID").val(),
            key: $("#txtKey").val(),
            jsFunc: "PageList.getPageList",
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: 10
        };
        // 当 platForm / pageType 为 0（请选择）时不传该参数
        var platFormVal = $("#selPlatForm").val();
        if (platFormVal && platFormVal != "0") {
            postData.platForm = platFormVal;
        }
        var pageTypeVal = $("#selPageType").val();
        if (pageTypeVal && pageTypeVal != "0") {
            postData.pageType = pageTypeVal;
        }
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/PageV2/PageListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // 对列表 item 进行字段补全
                        $.each(res.d.data, function (i, item) {
                            fillPageListItemFields(item);
                        });
                        var template = $('#PageListTemplate').html();
                        console.log('res.d', res.d);
                        
                        var strHtml = nunjucks.renderString(template, res.d);
                        setTimeout(() => {
                            $('#divList').html(strHtml);
                            currentPageIndex = postData.pageIndex;
                            $("#pageContainer").mcPager({
                                pageIndex: res.d.pageIndex,
                                pageSize: res.d.pageSize,
                                className: "pagination",
                                totalPageCount: res.d.totalCount,
                                ajaxProviderFormat: "PageList.getPageList({0})"
                            });
                            fixedTableColumn();
                        }, 300)
                        
                    } else if (typeof res === 'string') {
                        setTimeout(() => {
                            $('#divList').html(res);
                            currentPageIndex = postData.pageIndex;
                            fixedTableColumn();
                        }, 300)
                    }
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
    var openPageSetting = function (id) {
        clearPageSettingData();
        getPageSettingData(id);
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
            url: "/api/mp/PageV2/GetPageSettingResult",
            success: function (res) {
                $("#divcustomerShow").hide();
                $("#hidApplyToPageID").val(res.d.PageID);
                $("#txtPageSettingName").val(res.d.PageName);
                $("#txtPageSettingDesc").val(res.d.PageDesc);
                $("#selApplyToPlatForm").val(res.d.PageType);
                //otherBinding = res.d.BindingKeyList;
                // 赋值需要绑定的应用
                $("input:checkbox[name='BandingApply']").each(function (i) {
                    $(this).parent().parent().parent().show();
                    if (res.d.ApplyKeyList != null && res.d.ApplyKeyList.length > 0) {
                        if ($.inArray($(this).val(), res.d.ApplyKeyList) > -1) {
                            $(this).click();
                        }
                        if (res.d.PageType == 2 && $(this).val() == "11|") {
                            $(this).parent().parent().parent().hide();
                        }
                        if (res.d.PageType == 4 || res.d.PageType == 5 || res.d.PageType == 6 || res.d.PageType == 7) {
                            $(this).attr("disabled", true);
                        } else {
                            $(this).attr("disabled", false);
                        }
                    } else {
                        if (res.d.PageType == 4 || res.d.PageType == 5 || res.d.PageType == 6 || res.d.PageType == 7) {
                            $(this).attr("disabled", true);
                        } else {
                            $(this).attr("disabled", false);
                        }
                    }
                });
                if (res.d.PageType == 4 || res.d.PageType == 5 || res.d.PageType == 6 || res.d.PageType == 7) {
                    // 如果等于自定义 则显示提示
                    $("#tip_div").html("自定义页面无需绑定应用，且不用发布，保存即可");
                    if (res.d.PageType == 5) {
                        $("#tip_div").html("电商已默认关联了应用,发布时无需绑定<br/>注：电商有固定发布的页面");
                    } else if (res.d.PageType == 6) {
                        $("#tip_div").html("付费会员已默认关联了应用,发布时无需绑定<br/>注：付费会员有固定发布的页面");
                    } else if (res.d.PageType == 7) {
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
    var savePageSetting = function () {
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
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/PageV2/PageSettingSave",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m == 1) {
                    $("#ApplySetting").modal('hide');
                    App.showTips('页面设置成功!');
                    getPageList(currentPageIndex);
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
            type: "GET",
            data: postData,
            url: "/api/mp/Service/GetQrCodeBase64",
            success: function (res) {
                if (res.m === 1 && res.d) {
                    var url = Menu.site_AppletsUrl.replace("{0}", $("#hidMallID").val()).replace("{1}", id);
                    $("#imgAppletCode").attr("src", res.d);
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
        if (isPublish == 1 && isContaintH5 == 1) {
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
            if (isPublish == 1) {
                $("#sp_h5_tips_div").html("当前页面未绑定H5");
            }
            if (isContaintH5 == 1) {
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
        //            res.d.forEach(function (item) {
        //                debugger;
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
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/PageV2/DoCopy",
            success: function (res) {
                if (res.m == 1) {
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
            type: "GET",
            async: false,
            data: postData,
            url: "/api/mp/PageV2/ExistsPageSettingNames",
            success: function (res) {
                flag = res.d.exists;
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
                url: "/api/mp/PageV2/PageDoDelete",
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
            url: "/api/mp/PageV2/GetPageDraftData",
            success: function (res) {
                modelString = res.d;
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
    var applyPublish = function () {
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
            contentType: "application/json",
            data: JSON.stringify(postData),
                url: "/api/mp/PageV2/PageDoPublish",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#btnPublishSure").attr("disabled", false);
                    if (res?.d) {
                        if (res.d.success) {
                            clearPublishTips();
                            App.showTips("发布成功", 2000);
                            $("#divConfirm_Publish").modal('hide')
                            getPageList(currentPageIndex);
                        }
                        else {
                            App.showTips(res.d.err, 5000);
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
    var publishClick = function (pageId) {
        clearPublishTips();
        var postData = {
            pageId: pageId
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/PageV2/GetPageSettingResult",
            success: function (res) {
                $("#hidPublishPageID").val(res.d.PageID);
                $("#hidPublishPageType").val(res.d.PageType);
                var typeName = "";
                if (res.d.PageType == 1) {
                    typeName = "首页";
                } else if (res.d.PageType == 2) {
                    typeName = "个人中心";
                }
                $("#spPublishPageType").html(typeName);
                $("#spPublishPageName").html(res.d.PageName);
                // 赋值需要绑定的应用
                $("input:checkbox[name='PublishBandingApply']").each(function (i) {
                    if (res.d.ApplyKeyList != null && res.d.ApplyKeyList.length > 0) {
                        if ($.inArray($(this).val(), res.d.ApplyKeyList) > -1) {
                            $(this).click();
                        }
                    }
                });
                $("#divConfirm_Publish").modal('show')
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
            pageID: id
        }
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/PageV2/GetAppletAppIDListByPageID",
            success: function (res) {
                if (res.data && res.data.length > 0) {
                    debugger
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
            savePageSetting();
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
    var getPlatFormList = function () {
        return new Promise(function (resolve, reject) {
            $.ajax({
                type: 'GET',
                url: '/api/mp/Page/PlatFormList' + window.location.search,
                success: function (res) {
                    if (res && res.m === 1 && res.d) {
                        var d = res.d;
                        // 将 Code 为 0 的 Name 改为 "请选择"
                        $.each(d, function (i, item) {
                            if (item.Code === 0) {
                                item.Name = '请选择';
                            }
                        });
                        resolve(d)
                    } else {
                        reject('error')
                    }
                },
                error: function (e) {
                    reject(e)
                }
            });
        })

    }
    var getPageTypeList = function () {
        return new Promise(function (resolve, reject) {
            $.ajax({
                type: 'GET',
                url: '/api/mp/Page/PageTypeList' + window.location.search,
                success: function (res) {
                    if (res && res.m === 1 && res.d) {
                        var d = res.d;
                        // 将 Code 为 0 的 Name 改为 "请选择"
                        $.each(d, function (i, item) {
                            if (item.Code === 0) {
                                item.Name = '请选择';
                            }
                        });
                        resolve(d)
                    } else {
                        reject('error')
                    }
                },
                error: function (e) {
                    reject(e)
                }
            });
        })

    }

    // 加载初始化字典数据（PageTypeDict / PlatFormDict / ApplyList）
    var loadPageInitData = function (callback) {
        // 清空并复用模块级字典
        pageTypeDict.length = 0;
        platFormDict.length = 0;

        // 获取 PageList（应用列表 + 域名等初始化数据）
        var getPageListInitData = function () {
            return new Promise(function (resolve, reject) {
                $.ajax({
                    type: 'GET',
                    url: '/api/mp/PageV2/PageList' + window.location.search,
                    success: function (res) {
                        if (res && res.m === 1 && res.d) {
                            resolve(res.d);
                        } else {
                            reject('error');
                        }
                    },
                    error: function (e) {
                        reject(e);
                    }
                });
            });
        };

        Promise.all([getPlatFormList(), getPageTypeList(), getPageListInitData()]).then(function (results) {
            var platFormList = results[0];
            var pageTypeList = results[1];
            var d = results[2];

            // 填充 platFormDict / pageTypeDict
            $.each(platFormList, function (i, item) {
                platFormDict.push({ key: item.Code, value: item.Name });
            });
            $.each(pageTypeList, function (i, item) {
                pageTypeDict.push({ key: item.Code, value: item.Name });
            });

            // 填充 CodeIDs（PageAsse→CodeID 映射，发布时 PageBuild 使用）
            $('#CodeIDs').val(PageViewHelper.getPageItemCodeIDJson());
            // 填充 UcSiteDomain（个人中心 H5 域名，发布时 getCenterUrl 使用）
            if (d.ucSiteDomain) {
                $('#UcSiteDomain').val(d.ucSiteDomain);
            }
            // 页面位置在模板中按 C# DataDict.PageTypeDict 固定展示，避免混入其他页面类型。
            // 填充 selPlatForm（绑定的应用）
            var $selPlatForm = $('#selPlatForm');
            $.each(platFormDict, function (i, item) {
                $selPlatForm.append('<option value="' + item.key + '">' + item.value + '</option>');
            });
            // 填充 selApplyToPlatForm（选择发布的页面）
            var $selApplyToPlatForm = $('#selApplyToPlatForm');
            $.each(pageTypeDict, function (i, item) {
                $selApplyToPlatForm.append('<option value="' + item.key + '">' + item.value + '</option>');
            });
            // 填充 divBandingApply 和 divPublishBandingApply checkbox
            var checkboxHtml = '';
            var publishCheckboxHtml = '';
            $.each(d.ApplyList, function (i, item) {
                checkboxHtml += '<label><input type="checkbox" name="BandingApply" value="' + item.ID + '" />' + item.Name + '</label>';
                publishCheckboxHtml += '<label><input type="checkbox" name="PublishBandingApply" value="' + item.ID + '" />' + item.Name + '</label>';
            });
            $('#divBandingApply').html(checkboxHtml);
            $('#divPublishBandingApply').html(publishCheckboxHtml);

            if (typeof callback === 'function') callback();
        }).catch(function (e) {
            console.log(e);
            if (typeof callback === 'function') callback();
        });
    };

    // 加载 dot/ejs 模板
    var loadDotEjs = function () {
        for (var i = 0; i < PageViewHelper.getPageItemUrls().length; i++) {
            var $div = $('<div></div>');
            $('#divDots').append($div);
            $div.load(PageViewHelper.getPageItemUrls()[i]);
        }
        for (var i = 0; i < PageViewHelper.getPageItemUrlsEjs().length; i++) {
            var $div = $('<div></div>');
            $('#divEjs').append($div);
            $div.load(PageViewHelper.getPageItemUrlsEjs()[i]);
        }
        $("#divEjsEx div:eq(0)").load("/a/mp/htmlV2/PageEjs/FuncItemTREjs.html");
        $("#divEjsEx div:eq(1)").load("/a/mp/htmlV2/PageEjs/NaviFloatBarEjs.html");
        $("#divEjsEx div:eq(2)").load("/a/mp/htmlV2/PageEjs/SideBarEjs.html");
    };

    return {
        init: function () {
            loadPageInitData(function () {
                loadDotEjs();
                handForm();
            });
        },
        appletIDSelectChange: appletIDSelectChange, //复制地址小程序appID变更时
        getPageList: getPageList,         // 获取页面列表
        openPageSetting: openPageSetting, // 打开页面设置
        showPageCopy: showPageCopy,       // 显示复制页面地址
        beginCopy: beginCopy,             // 复制页面
        copyIndexPage: copyIndexPage,     // 确认复制页面
        delIndexPage: delIndexPage,       // 删除页面
        publishClick: publishClick        // 发布提示
    }
}();
