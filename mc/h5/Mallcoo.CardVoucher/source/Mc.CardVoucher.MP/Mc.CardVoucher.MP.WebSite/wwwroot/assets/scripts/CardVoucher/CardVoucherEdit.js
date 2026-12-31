
//最终返回的商家ID（核销商户控件）
var seller_shopIdList = [];
//最终返回的核销商户对象（核销商户控件）
var seller_mallShopList = [];
//最终返回的商场ID（适用商场控件）
var seller_mallIdList = [];

var CVE = {
    //券模板 新增/修改 确认模板
    verifyEditTemp: null,
    //券模板 新增/修改 信息
    postData: null,
    //当前是否正在保存数据（true：正在保存中）
    isSaveing: false,
    //是否已经初始化啦富文本框
    isInitEditor: false,
    //初始化
    init: function () {

        //初始化背景颜色选择
        $("#lbl_Color").click(function () {
            $("#div_ShowColor").show();
        });
        //初始化图文介绍保存按钮
        $("#btn_GraphicDescSave").click(function () {
            CVE.GraphicDescAdd(null);
        });
        //初始化图文介绍取消按钮
        $("#btn_GraphicDescCancel").click(function () {
            CVE.HideGraphicDescAdd();
        });
        //初始化修改上传图片取消按钮
        $("#div_GDA_Img").find('button').click(function () {
            CVE.GraphicDescUploadCancel();
        });

        $("#div_EntrancePage").on('show.bs.modal', function (e) {
            if (CVE.IsEntranceAdd) {
                $("#btn_EntranceSave").unbind();
                //初始化自定义入口新增按钮
                $("#btn_EntranceSave").click(function () {
                    CVE.EntranceSave(null);
                });
            } else {
                $("#btn_EntranceSave").unbind();
                //初始化自定义入口新增按钮
                $("#btn_EntranceSave").click(function () {
                    CVE.EntranceUpdate();
                });
            }
        });
        //关闭自定义入口弹出层时触发的事件
        $("#div_EntrancePage").on('hide.bs.modal', function (e) {
            $("#label_ID").text("");
            $("#txt_EntranceName").val(null);
            $("#txt_EntranceGuide").val(null);
            $("#txt_EntranceUrl").val('http://');
        });
        $("#lbl_EntranceNumber").text(CVE.EntranceNumber);

        //初始化【日期控件】
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn',
            startDate: new Date().Format("yyyy-MM-dd")
        });

        //选择商户数据
        $("#seller_Choose").click(function () {
            CVE.InitSelShopList();
        });

        //选择适用商场数据
        $("#seller_Mall_Choose").click(function () {
            CVE.InitSelMallList();
        });

        //初始化时分秒输入框
        CVE.initInputMast();

        //初始化【时间选择控件】
        $('.timepicker-24').timepicker({
            autoclose: true,
            minuteStep: 1,
            showSeconds: true,
            secondStep: 1,
            showMeridian: false,
            defaultTime: false
        });

        CVE.initImages();

        //初始化控件
        $('#div_yxq input, select').uniform();
        //初始化可用时段选择
        $("#div_khsd input[name='IsAllTime']").click(function (e) {
            if ($("#div_khsd input[name='IsAllTime']:checked").val() == 'true') {
                CVE.PartTimeControl(1);
            } else {
                CVE.PartTimeControl(2);
            }
        });

        //初始化商户验证
        $("#div_fff input[name='Verification']").click(function (e) {
            if ($("#div_fff input[name='Verification']:checked").val() == '2') {
                $("#div_Shop").hide();
                $("#seller_Shop_DivModal").hide();
                cveCompensation.div_CompenScaleShow(false);
                if (CVE.KLHX == 'False') {
                    $("div[name='div_klhx']").hide();
                }
            } else {
                $("#div_Shop").hide();
                $("#seller_Shop_DivModal").show();
                cveCompensation.div_CompenScaleShow(true);
                if (CVE.KLHX == 'False') {
                    $("div[name='div_klhx']").hide();
                }
                else {
                    $("div[name='div_klhx']").show();
                }
            }
        });
        if (Tools.GetParam("cvrid") == null || Tools.GetParam("cvrid") == "0") {
            //初始化商户控件
            $(".has-Business-Select-Num").html(0);
            //初始化商场控件
            $(".has-Mall-Business-Select-Num").html(0);
        }
        //初始化提交按钮
        $("#btn_Save").click(function () {
            CVE.DataExtraction();
        });
        //初始化确认提交按钮
        $(document).delegate("#btn_VerifyEditOK", "click", function () {
            $("#div_VerifyEditModel").modal("hide");
            CVE.Save();
        });

        $("#div_sysj").hide();

        CVE.typeSwitch();

        //初始化优惠内容 
        $("#div_yhnr input[name='dx']").click(function (e) {
            if ($("#div_yhnr input[name='dx']:checked").val() == 'money') {
                $("#div_sysj").hide();
                $("#txt_InsteadTime").attr('readonly', true);
                $("#txt_InsteadMoney").removeAttr('readonly');
            } else {
                $("#div_sysj").show();
                $("#txt_InsteadMoney").attr('readonly', true);
                $("#txt_InsteadTime").removeAttr('readonly');
            }
        });
        //第三方券开关事件绑定
        $("#cb_ThirdVCode").change(function () {
            //使用第三方券码
            if ($("#cb_ThirdVCode").prop("checked")) {
                $("#txt_StoreCount").attr("readonly", true);
                $("#txt_StoreCount").val(0);
                $("#span_storeDesc").html("已启用自定义券码，库存设置已禁用，请在下方高级设置中进行变更");

                //展示核销平台配置，并默认选中
                $("#div_ThirdUsePlatform").show();
                if (!$("#cb_IsThirdUsePlatform").prop("checked")) {
                    CVE.doChecked("cb_IsThirdUsePlatform", true);
                }
            }
            else {
                $("#rb_QRCode").click();
                $("#txt_StoreCount").attr("readonly", false);
                $("#span_storeDesc").html("如需导入第三方券码控制库存，请在下方高级设置中勾选");
                //隐藏核销平台配置，并且取消选中
                $("#div_ThirdUsePlatform").hide();
                if ($("#cb_IsThirdUsePlatform").prop("checked")) {
                    CVE.doChecked("cb_IsThirdUsePlatform", false);
                }
                App.init();
            }
        });

        //使用第三方设备或平台进行核销开关事件绑定
        $(document).delegate("#cb_IsThirdUsePlatform", "click", CVE.thirdUsePlatformChange);

        //初始化设置券支持全部核销渠道点击事件
        //$("#div_syyw").delegate("#cb_IsAllApplyBusiness", "click", function () {
        //    var isAllApplyBusiness = $("#cb_IsAllApplyBusiness").prop("checked");
        //    if (isAllApplyBusiness) {
        //        CVE.ApplyChannelChecked(isAllApplyBusiness);
        //        $("input[name='ApplyChannel']").attr("disabled", true);
        //        $("label[name='label_ApplyChannel']").addClass("lbl-light-grey");
        //    } else {
        //        $("input[name='ApplyChannel']").removeAttr("disabled");
        //        $("input[name='ApplyChannel']").parent().parent().removeClass("disabled");
        //        $("label[name='label_ApplyChannel']").removeClass("lbl-light-grey");
        //        CVE.ApplyChannelChecked(isAllApplyBusiness);
        //    }
        //});
        //初始化券使用业务 子渠道 点击事件
        //$("#div_ApplyChannelList").delegate("input[name='ApplyChannel']", "click", function () {
        //    var allApplyChannel = true;
        //    $("#div_ApplyChannelList input[name='ApplyChannel']").each(function (index, item) {
        //        if (!$(item).prop("checked")) {
        //            allApplyChannel = false;
        //            return false;
        //        }
        //    });
        //    if (allApplyChannel && !$("#cb_IsAllApplyBusiness").prop("checked")) {
        //        $("#cb_IsAllApplyBusiness").click();
        //    }
        //});

        //初始化温馨提示的关闭事件
        $(".closebtn").click(function () {
            $(".promptbar").hide();
        })

        //初始化 高级设置 展开 点击事件
        $(document).delegate("#btn_AdvancedSetup_Unfold", "click", function () {
            $("#div_AdvancedSetup_Unfold").hide();
            $("#div_AdvancedSetupPanel").show();
        });
        //初始化 高级设置 收起 点击事件
        $(document).delegate("#btn_AdvancedSetup_Packup", "click", function () {
            $("#div_AdvancedSetupPanel").hide();
            $("#div_AdvancedSetup_Unfold").show();
        });
        //选择适用商场 确定按钮 点击事件
        $(document).delegate("#btnConfirmSeller", "click", CVE.btnConfirmSellerClick);

        //券补差初始化
        cveCompensation.init();

        //判断是否启用啦微信券体系
        if (!App.HasWXCoupon) {
            $("#div_Desc").hide();
            $("#div_CoverImage").hide();
            $("#div_GraphicDesc").hide();

            switch (Number(Tools.GetParam("cvTypeID"))) {
                case 1:
                case 2:
                case 5:
                    $("#div_Title_WXCouponDetails").hide();
                    $("#div_Content_WXCouponDetails").hide();
                    break;
            }
            $("#wxColor").hide();
            $("#div_Title_WXEntrance").hide();
            $("#div_Content_WXEntrance").hide();
        }

        //商场券进入时，一些特殊字段赋值
        if (!CVE.IsGroup) {
            seller_mallIdList = [Number($("input[name='MallID']").val())];
        }

        //券转赠开关 变更事件
        $(document).delegate("#cb_IsDonation", "change", CVE.IsDonationChanged);

        //券使用范围设置开关 变更事件
        //$(document).delegate("#cb_IsUseDist", "change", CVE.isUseDictChange);
        //配置商场坐标标签 点击事件
        $(document).delegate("#a_mall_config", "click", CVE.toMallConfig);

        //券消息提醒设置开关 变更事件
        $(document).delegate("#cb_IsSettingMsg", "change", CVE.isSettingsMsg);

        //不展示券码 点击事件
        $(document).delegate("input[name='ShowType']", "click", CVE.doNotShowCodeClick);

        //跳转按钮 相关配置初始化
        jumpButtonEdit.init();
    },
    //修改ID
    CVEID: 0,
    //商务服务集合
    BSList: {},
    //图文介绍图片地址临时存放
    GraphicDescImgUrl: null,
    //临时存储图文介绍集合
    GraphicDescList: [],
    //临时存储需修改的图文介绍详情
    GraphicDesc: {},
    //图文介绍ID
    GraphicDescListID: 'div_GraphicDescList_',
    //图文介绍数量
    GraphicDescNumber: 10,
    //临时存储自定义入口集合
    EntranceList: [],
    //是否为新增
    IsEntranceAdd: true,
    //自定义入口数量
    EntranceNumber: 1,
    //商场相关数据集合
    MallList: {},
    //商户相关数据集合
    ShopList: {},
    //已选择商户ID集合
    ShopIDList: "",
    //待修改数据
    UpdateData: {},
    //当前时刻是否已经进行投放
    IsPutIn: "",
    IsGroup: false,
    //券转赠开关 变更事件
    IsDonationChanged: function () {
        var isDonation = $("#cb_IsDonation").prop("checked");
        if (isDonation) {
            $("#div_DonationCount").show();
        } else {
            $("#div_DonationCount").hide();
        }

    },
    //全部业务
    ApplyChannelChecked: function (checked) {
        // 选中/取消选中 券适用业务
        $("input[name='ApplyChannel']").each(function (index, item) {
            CVE.doChecked($(item).attr("id"), checked);
        });
    },
    //初始化图片上传控件
    initImages: function () {
        //初始化券icon图片上传
        $("#imgIconPhoto").attr("defaultsrc", App.ImgBaseURL + App.DefaultSrc).attr("src", App.ImgBaseURL + App.DefaultSrc);

        //if (typeof $.fn.cropper === 'function') {
        //    console.log('cropper 方法已加载，可以调用');
        //} else {
        //    console.log('cropper 方法未定义，相关 JS 未加载');
        //}

        //不知道为什么，直接加载不了，必须要延时一点加载
        setTimeout(function () {
            $('.up_IconUploadifyRef').cropper({
                message: {
                    'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                },
                settings: {
                    'buttonClass': 'button-size',//自定义样式
                },
                option: {
                    'uploadType': 'original',
                    'fixed': true,
                    'maxSize': 4,
                    'fixedNumber': [1, 1],
                    'autoCropWidth': 400,
                    'autoCropHeight': 400,
                    'fixedBox': false,
                    'canMoveBox': true,
                    "canMove": false,
                    'centerBox': true
                },
                callback: function (data) {
                    if (data.resJSON && data.key == "up_IconUploadifyRef") {
                        var resJSON = data.resJSON;
                        $("#imgIconPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 400, 1));
                        $("#hidden_Icon").val(App.img_folder + "/" + resJSON.filePath);
                    }
                }
            });
        }, 1000); // 1000 毫秒即1秒

        //App.uploadifive("file_Icon", "上传", 56, 25, "div_Icon", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                //if (pw != 850 || ph != 350) {
        //                //    ShowError("请上传850像素*350像素的图片");
        //                //    return false;
        //                //}
        //                var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 140, 1);
        //                $("#imgIconPhoto").attr("src", src);
        //                $("#hidden_Icon").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            ShowError(resJSON.err);
        //        }
        //    }
        //});
        //删除券Icon图片
        $('#btnRemoveIcon').click(function () {
            $("#imgIconPhoto").attr("src", App.ImgBaseURL + App.DefaultSrc);
            $("#hidden_Icon").val('');
        });


        //初始化封面图片上传
        App.uploadifive("file_CoverImage", "上传", 56, 25, "div_CoverImage", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 850 || ph != 350) {
                            ShowError("请上传850像素*350像素的图片");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        $("#imgBGPhoto").attr("src", src);
                        $("#hidden_CoverImage").val(App.img_folder + "/" + resJSON.filePath);
                        //显示左侧预览
                        $("#imgleftBGPhoto").html("");
                        $("#imgleftBGPhoto").empty();
                        var img = $('<img src="' + src + '" style="height:100%;width:100%" />');
                        img.appendTo($("#imgleftBGPhoto"));

                    });
                }
                else {
                    ShowError(resJSON.err);
                }
            }
        });
        //初始化图文介绍图片上传
        App.uploadifive("file_GraphicDescImgUrl", "上传", 56, 25, "div_GraphicDescImgUrl", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 900 || ph != 500) {
                            ShowError("请上传900像素*500像素的图片");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        //显示图片
                        $("#img_GraphicDescImgUrl").attr("src", src).show();
                        //隐藏上传按钮
                        $("#uploadifive-file_GraphicDescImgUrl").hide();
                        CVE.GraphicDescImgUrl = App.img_folder + "/" + resJSON.filePath;
                        //绑定图文上传后修改按钮操作事件
                        $("#div_GDA_Img").find("tt").show().click(function () {
                            CVE.GraphicDescUploadUpdate();
                        });
                        $("#div_GDA_Img").find("button").hide();
                    });
                }
                else {
                    ShowError(resJSON.err);
                }
            }
        });

        $("#uploadifive-file_GraphicDescImgUrl").addClass("cv");
    },
    //弹出选择商户控件
    InitSelShopList: function () {
        //核销商场验证
        if (seller_mallIdList.length == 0) {
            ShowErrMess('请先选择适用项目。', false);
            return;
        }
        seller_mallShopList = shopShow.getChoseResult(CVE.getJoinMallList(), CVE.getJoinShopList());

        var pageContent = $('#seller_Shop_DivModal');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/ShopShow",
            success: function (res) {
                $("#seller_Shop_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Shop_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //弹出选择适用商场控件
    InitSelMallList: function () {
        var pageContent = $('#seller_Mall_DivModal');
        App.blockUI(pageContent, false);
        //获取是否可修改适用商场
        CVE.isJoinMallCanUpdate();
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/MallShow",
            success: function (res) {
                $("#seller_Mall_Content").html(res);
                App.unblockUI(pageContent);

                if (!CVE.IsJoinMallCanUpdate) {
                    $("#btnConfirmSeller").hide();
                }
                $('#seller_Mall_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //适用商场是否可修改（null：还未验证过，true：可以修改，false：不能修改）
    IsJoinMallCanUpdate: null,
    //集团券模板判断是否可变更适用商场
    isJoinMallCanUpdate: function () {
        //如果不是集团层进入，或者不是修改进入、或者没有投放过，则都不用走后面逻辑
        if (!CVE.IsGroup || CVE.CVEID == 0 || !CVE.IsPutIn) {
            CVE.IsJoinMallCanUpdate = true;
            return;
        }
        //已经获取过的，将不会再次获取
        if (CVE.IsJoinMallCanUpdate != null) { return CVE.IsJoinMallCanUpdate; }

        var postData = {
            cvrID: CVE.CVEID,
            mgroupID: $("input[name='GroupID']").val()
        };
        $.ajax({
            type: "Post",
            async: false, //强制同步，需要在弹出适用商场控件前拿到结果
            data: postData,
            url: "/GroupRule/IsJoinMallCanUpdate",
            success: function (res) {
                CVE.IsJoinMallCanUpdate = res.Data.IsCanUpdate;
            }
        });
    },
    //选择适用商场 确定按钮 点击事件
    btnConfirmSellerClick: function () {
        //当一个适用商场都没选择时，也同时将核销商户数据清空
        if (seller_mallIdList.length == 0) {
            seller_shopIdList = [];
            seller_mallShopList = [];
            $(".has-Business-Select-Num").html(0);
            return;
        }

        //剔除选择的属于此商场的核销商户
        for (var i = 0; i < seller_mallShopList.length; i++) {
            var mallID = seller_mallShopList[i].MallID;
            if ($.inArray(mallID, seller_mallIdList) == -1) {
                seller_mallShopList.splice(i, 1);
                i--;
            }
        }
        //组装最终选择的所有核销商户ID数组
        seller_shopIdList = [];
        for (var i = 0; i < seller_mallShopList.length; i++) {
            var shopIDs = seller_mallShopList[i].ShopIDs;
            if (!shopIDs || shopIDs.length == 0) { continue; }

            for (var j = 0; j < shopIDs.length; j++) {
                seller_shopIdList.push(shopIDs[j]);
            }
        }
        $(".has-Business-Select-Num").html(seller_shopIdList.length);
    },
    //初始化商务服务
    initBusineService: function () {
        //循环加载商务服务
        $(CVE.BSList).each(function (index, item) {
            var html = $("#label_BusineServiceTemplate").clone();
            html.attr('id', 'label_BusineService' + item.ID)
            html.removeClass('Hide');
            html.find('input').attr('type', 'checkbox')
            html.find('input').attr('value', item.ID);
            html.find('input').attr('id', 'cb_BusineService' + item.ID);
            html.find('input').attr('name', 'BusineService');
            html.find('tt').text(item.Name);
            //加载到页面
            $("#div_BusineServiceList").append(html);
        });
        $('#div_BusineServiceList input, select').uniform();
    },
    //有效期输入框初始化
    initInputMast: function () {
        //固定日期 开始时间 的时分秒
        $("#txt_FixedDateBegin_HH").val("00:00:00");
        Inputmask("hh:mm:ss").mask($("#txt_FixedDateBegin_HH"));

        //固定日期 结束时间 的时分秒
        $("#txt_FixedDateEnd_HH").val("23:59:59");
        Inputmask("hh:mm:ss").mask($("#txt_FixedDateEnd_HH"));

        //券过期通知时间 的时分秒
        Inputmask("hh:mm").mask($("#txt_ExpireMsgTime_NoticeTime"));

        //领取后多少天生效下拉框
        Window.selecinputboxInit("#div_selecinputbox_DelayEffective");
        //生效后多少天失效下拉框
        Window.selecinputboxInit("#div_selecinputbox_Effective");
        //两个下拉框的默认值初始化
        for (var i = 2; i <= 90; i++) {
            $("#div_selecinputbox_DelayEffective .selelist ul").append('<li data-value="' + (i - 1) + '">第' + i + '天</option>');
            $("#div_selecinputbox_Effective .selelist ul").append('<li data-value="' + i + '">第' + i + '天</option>');
        }

        //领取后多少天生效  的时分秒
        $("#txt_DelayEffectiveTime").val("00:00:00");
        Inputmask("hh:mm:ss").mask($("#txt_DelayEffectiveTime"));

        //生效后多少天失效 的时分秒
        $("#txt_EffectiveTime").val("23:59:59");
        Inputmask("hh:mm:ss").mask($("#txt_EffectiveTime"));
    },
    //有效期相关控件禁用
    disabledInputMast: function () {
        $("input[name='IndateType']").attr('readonly', true);
        $("input[name='IndateType']").attr('disabled', 'disabled');

        $("#txt_FixedDateBegin").attr("disabled", "disabled");
        $("#txt_FixedDateEnd").attr("disabled", "disabled");

        $("#txt_FixedDateBegin_HH").attr("disabled", "disabled");
        $("#txt_FixedDateEnd_HH").attr("disabled", "disabled");

        $("#div_selecinputbox_DelayEffective").css("pointer-events", "none");
        $("#div_selecinputbox_Effective").css("pointer-events", "none");

        $("#txt_DelayEffectiveTime").attr("disabled", "disabled");
        $("#txt_EffectiveTime").attr("disabled", "disabled");

        $("#ddl_DateCycleType").attr("disabled", "disabled");
    },

    //根据券类别 切换展示/隐藏 相关元素
    typeSwitch: function () {
        //判断是否为停车券
        switch (Number(Tools.GetParam("cvTypeID"))) {
            case 1:
                $("div[name='div_yhnr']").hide();
                $("div[name='div_fff']").show();
                $("div[name='div_jmje']").show();
                $("div[name='div_dktj']").show();
                $("div[name='div_zked']").hide();
                $("div[name='div_dhsm']").hide();
                $("div[name='div_yhsm']").hide();
                $("div[name='div_yxq']").show();
                $("div[name='div_khsd']").show();
                $("#cb_DailyPartTime").attr("disabled", false);
                break;
            case 2:
                $("div[name='div_yhnr']").hide();
                $("div[name='div_fff']").show();
                $("div[name='div_jmje']").hide();
                $("div[name='div_dktj']").show();
                $("div[name='div_zked']").show();
                $("div[name='div_dhsm']").hide();
                $("div[name='div_yhsm']").hide();
                $("div[name='div_yxq']").show();
                $("#cb_DailyPartTime").attr("disabled", false);
                $("div[name='div_khsd']").show();
                $("#div_IconForm").show();
                break;
            case 3:
                $("div[name='div_yhnr']").hide();
                $("div[name='div_fff']").show();
                $("div[name='div_jmje']").hide();
                $("div[name='div_dktj']").hide();
                $("div[name='div_zked']").hide();
                $("span[name='spdhsm']").html("兑换说明");
                $("#txt_ExchangeInfo").attr("placeholder", "300个汉字以内");
                $("div[name='div_dhsm']").show();
                $("div[name='div_yhsm']").hide();
                $("div[name='div_yxq']").show();
                $("#cb_DailyPartTime").attr("disabled", false);
                $("div[name='div_khsd']").show();
                $("#div_IconForm").show();
                break;
            case 4:
                $("div[name='div_yhnr']").hide();
                $("div[name='div_fff']").show();
                $("div[name='div_jmje']").hide();
                $("div[name='div_dktj']").hide();
                $("div[name='div_zked']").hide();
                $("div[name='div_dhsm']").hide();
                $("div[name='div_yhsm']").show();
                $("div[name='div_yxq']").show();
                $("#cb_DailyPartTime").attr("disabled", false);
                $("div[name='div_khsd']").show();
                $("#div_IconForm").show();
                break;
            case 5:
                $("div[name='div_yhnr']").show();
                $("div[name='div_fff']").hide();
                $("div[name='div_jmje']").hide();
                $("div[name='div_dktj']").hide();
                $("div[name='div_zked']").hide();
                $("div[name='div_dhsm']").hide();
                $("div[name='div_yhsm']").hide();
                $("div[name='div_yxq']").show();
                $("#cb_DailyPartTime").attr("disabled", false);
                $("div[name='div_khsd']").show();
                //$("div[name='div_syyw']").hide();
                //停车券默认选中全部适用业务
                //$("#cb_IsAllApplyBusiness").prop("checked", true);
                CVE.ApplyChannelChecked(true);
                break;
            case 7://入场券
                $("div[name='div_yhnr']").hide();
                $("div[name='div_fff']").show();
                $("div[name='div_jmje']").hide();
                $("div[name='div_dktj']").hide();
                $("div[name='div_zked']").hide();
                $("span[name='spdhsm']").html("入场说明");
                $("#txt_ExchangeInfo").attr("placeholder", "400个汉字以内");
                $("div[name='div_dhsm']").show();
                $("div[name='div_yhsm']").hide();
                $("div[name='div_yxq']").hide();
                $("div[name='div_khsd']").hide();
                $("#cb_DailyPartTime").attr("disabled", true);
                //取消可用时段下全部选择的星期
                $("input[name='PartTime']:checked").trigger('click');
                $("#div_IconForm").show();
                break;
        }
        if (App.HasPasswordForVerify && CVE.KLHX == "True") {
            $("div[name='div_klhx']").show();
        } else {
            $("div[name='div_klhx']").hide();
        }
    },

    //修改背景颜色
    UpdateBackgroundColor: function (color) {
        $("#lbl_Color").css("background-color", color).attr('value', color);
        $("#div_ShowColor").hide();
    },
    //显示图文介绍新增
    ShowGraphicDescAdd: function () {
        if (CVE.GraphicDescList.length > 10) {
            ShowError("最多只能新增10个图文介绍");
            return;
        }
        $("#div_ShowGraphicDescAdd").hide();
        $("#div_GraphicDescAdd").show();
    },
    //隐藏图文介绍新增
    HideGraphicDescAdd: function () {
        $("#div_ShowGraphicDescAdd").show();
        $("#div_GraphicDescAdd").hide();
        $("#img_GraphicDescImgUrl").attr("src", null).hide();
        //显示上传按钮
        $("#uploadifive-file_GraphicDescImgUrl").show();
        $("#txt_GraphicDescDesc").val(null);
        $("#div_GDA_Img").find("tt").hide();
        CVE.GraphicDescImgUrl = null;
        CVE.GraphicDesc = {};
        //解绑图文介绍保存按钮所有事件
        $("#btn_GraphicDescSave").unbind();
        //初始化图文介绍保存按钮
        $("#btn_GraphicDescSave").click(function () {
            CVE.GraphicDescAdd(null);
        });
    },
    //新增图文介绍
    GraphicDescAdd: function (graphicDesc) {
        if (CVE.GraphicDescNumber == 0) {
            ShowError("最多只能新增10个图文介绍");
            return;
        }
        var GraphicDesc = {};
        if (graphicDesc != null && CVE.CVEID != null) {
            //临时ID
            GraphicDesc._ID = graphicDesc._ID;
            GraphicDesc.ImgUrl = graphicDesc.ImgUrl;
            GraphicDesc._ImgUrl = graphicDesc._ImgUrl;
            GraphicDesc.Desc = graphicDesc.Desc;
        } else {
            if (CVE.GraphicDescImgUrl == null || CVE.GraphicDescImgUrl == "") {
                ShowError("请先上传图片");
                return;
            }
            if ($("#txt_GraphicDescDesc").val().getBytesLength() > 200) {
                ShowError("介绍最多只能输入100个汉字或200个字母");
                return;
            }

            //临时ID
            GraphicDesc._ID = CVE.GraphicDescList.length + 1;
            GraphicDesc.ImgUrl = CVE.GraphicDescImgUrl;
            GraphicDesc._ImgUrl = $("#img_GraphicDescImgUrl").attr('src');
            GraphicDesc.Desc = $("#txt_GraphicDescDesc").val().trim();
        }

        //克隆模板
        var html = $("#div_GraphicDescListTemplate").clone();
        html.attr('id', CVE.GraphicDescListID + GraphicDesc._ID);
        html.removeClass('Hide');
        html.find('img').attr('src', GraphicDesc._ImgUrl);
        html.find('span').text(GraphicDesc.Desc == null ? "" : GraphicDesc.Desc);
        html.find('i').click(function () {
            CVE.GraphicDescDelete(GraphicDesc._ID)
        });
        html.find('tt').click(function () {
            CVE.GraphicDescShowUpdate(GraphicDesc._ID)
        });

        //新增到临时图文介绍集合
        CVE.GraphicDescList.push(GraphicDesc);
        //加载到页面
        $("#div_GraphicDescList").append(html);
        CVE.GraphicDescNumber--;
        CVE.HideGraphicDescAdd();
    },
    //删除图文介绍
    GraphicDescDelete: function (_id) {
        if (_id > 0 && confirm("您确定要删除吗？")) {
            var list = [];
            $(CVE.GraphicDescList).each(function (index, item) {
                if (_id != item._ID) {
                    list.push(item);
                }
            });
            CVE.GraphicDescNumber++;
            CVE.GraphicDescList = list;
            $("#" + CVE.GraphicDescListID + _id).remove();
        }
    },
    //显示修改图文介绍
    GraphicDescShowUpdate: function (_id) {
        if (_id > 0) {
            $(CVE.GraphicDescList).each(function (index, item) {
                if (_id == item._ID) {
                    CVE.GraphicDesc = item;
                }
            });

            CVE.ShowGraphicDescAdd();
            //隐藏上传按钮
            $("#uploadifive-file_GraphicDescImgUrl").hide();
            //加载并显示上传后显示的图片
            $("#img_GraphicDescImgUrl").attr('src', CVE.GraphicDesc._ImgUrl).show();
            //加载图文介绍
            $("#txt_GraphicDescDesc").val(CVE.GraphicDesc.Desc);
            //显示图文上传后修改按钮
            $("#div_GDA_Img").find("tt").show();
            //绑定图文上传后修改按钮操作事件
            $("#div_GDA_Img").find("tt").click(function () {
                CVE.GraphicDescUploadUpdate();
            });

            //解绑图文介绍保存按钮所有事件
            $("#btn_GraphicDescSave").unbind();
            //初始化图文介绍保存按钮
            $("#btn_GraphicDescSave").click(function () {
                CVE.GraphicDescUpdate();
            });
        }
    },
    //时间格式化
    GetTime: function (time) {
        return (time.indexOf('Date') == 1 ? (Tools.DateFormat(time)).substring(0, 10) : time.substring(0, 10))
    },
    //修改图文介绍
    GraphicDescUpdate: function () {
        if (CVE.GraphicDescImgUrl != null && CVE.GraphicDescImgUrl != "") {
            CVE.GraphicDesc.ImgUrl = CVE.GraphicDescImgUrl;
        }
        if ($("#txt_GraphicDescDesc").val().getBytesLength() > 200) {
            ShowError("介绍最多只能输入100个汉字或200个字母");
            return;
        }
        CVE.GraphicDesc._ImgUrl = $("#img_GraphicDescImgUrl").attr('src');
        CVE.GraphicDesc.Desc = $("#txt_GraphicDescDesc").val().trim();
        $("#" + CVE.GraphicDescListID + CVE.GraphicDesc._ID).find('img').attr('src', CVE.GraphicDesc._ImgUrl);
        $("#" + CVE.GraphicDescListID + CVE.GraphicDesc._ID).find('span').text(CVE.GraphicDesc.Desc);
        var list = [];
        $(CVE.GraphicDescList).each(function (index, item) {
            if (CVE.GraphicDesc._ID == item._ID) {
                item = CVE.GraphicDesc;
            }
            list.push(item);
        });
        CVE.GraphicDescList = list;
        CVE.HideGraphicDescAdd();
    },
    //修改时上传取消
    GraphicDescUploadCancel: function () {
        //隐藏上传取消按钮
        $("#div_GDA_Img").find("button").hide();
        //显示上传后图片修改按钮
        $("#div_GDA_Img").find("tt").show();
        //隐藏上传按钮
        $("#uploadifive-file_GraphicDescImgUrl").hide();
        //显示需要修改的图片
        $("#img_GraphicDescImgUrl").show();
    },
    GraphicDescUploadUpdate: function () {
        //显示上传取消按钮
        $("#div_GDA_Img").find("button").show();
        //显示上传按钮
        $("#uploadifive-file_GraphicDescImgUrl").show();
        //隐藏需要修改的图片
        $("#img_GraphicDescImgUrl").hide();
        //隐藏图文上传后修改按钮
        $("#div_GDA_Img").find("tt").hide();
    },
    //存储自定义入口数据验证
    EntranceVerification: function () {
        if ($("#txt_EntranceName").val().trim() == null || $("#txt_EntranceName").val().trim() == "" || $("#txt_EntranceName").val().trim().getBytesLength() > 10) {
            ShowError("入口名称必须为5个汉字以内");
            return false;
        }

        if ($("#txt_EntranceGuide").val().trim() != null && $("#txt_EntranceGuide").val().trim() != "" && $("#txt_EntranceGuide").val().trim().getBytesLength() > 12) {
            ShowError("引导语必须为6个汉字以内");
            return false;
        }

        if ($("#txt_EntranceUrl").val().trim() == null || $("#txt_EntranceUrl").val().trim() == "" || !Tools.isURL($("#txt_EntranceUrl").val().trim())) {
            ShowError("网页链接输入错误");
            return false;
        }

        return true;
    },
    //存储自定义入口集合
    EntranceSave: function (entrance) {
        if (CVE.EntranceList.length == 1) {
            ShowError("目前只能定义一个自定义入口");
            return;
        }

        var Entrance = {};
        if (entrance != null) {
            Entrance.ID = entrance.ID;
            Entrance.Name = entrance.Name;
            Entrance.Guide = entrance.Guide;
            Entrance.url = entrance.url;
        } else {
            //数据验证
            if (!CVE.EntranceVerification()) {
                return;
            }
            Entrance.ID = CVE.EntranceList.length + 1;
            Entrance.Name = $("#txt_EntranceName").val().trim();
            Entrance.Guide = $("#txt_EntranceGuide").val().trim();
            Entrance.url = $("#txt_EntranceUrl").val().trim();
        }

        CVE.EntranceList.push(Entrance);

        var html = $("#tr_EntranceTemplate").clone();
        html.removeClass('Hide');
        html.attr('id', 'tr_Entrance' + Entrance.ID);
        html.find('td:eq(0)').text(Entrance.ID);
        html.find('td:eq(1)').text(Entrance.Name);
        html.find('td:eq(2)').text(Entrance.Guide);
        html.find('td:eq(3)').text(Entrance.url);
        //编辑
        html.find('td:eq(4)').find('a:eq(0)').click(function () {
            CVE.EntranceUpdateShow(Entrance.ID);
        });
        //删除
        html.find('td:eq(4)').find('a:eq(1)').click(function () {
            CVE.EntranceDelete(Entrance.ID);
        });
        //加载到页面
        $("#tbody_EntranceList").append(html);
        //隐藏模态窗体
        $("#div_EntrancePage").modal('hide');
        CVE.EntranceNumber--;
        $("#lbl_EntranceNumber").text(CVE.EntranceNumber);
    },
    //删除自定义入口
    EntranceDelete: function (id) {
        if (id == undefined) {
            return;
        }
        var list = [];
        $(CVE.EntranceList).each(function (index, item) {
            if (id != item.ID) {
                list.push(item);
            }
        });
        CVE.EntranceList = list;
        $("#tr_Entrance" + id).remove();
        CVE.EntranceNumber++;
        $("#lbl_EntranceNumber").text(CVE.EntranceNumber);
    },
    //修改自定义入口
    EntranceUpdateShow: function (id) {
        if (id == undefined) {
            return;
        }

        $("#label_ID").text($("#tr_Entrance" + id).find('td:eq(0)').text());
        $("#txt_EntranceName").val($("#tr_Entrance" + id).find('td:eq(1)').text());
        $("#txt_EntranceGuide").val($("#tr_Entrance" + id).find('td:eq(2)').text());
        $("#txt_EntranceUrl").val($("#tr_Entrance" + id).find('td:eq(3)').text());

        CVE.IsEntranceAdd = false;

        //打开模态窗体
        $("#div_EntrancePage").modal('show');
    },
    //修改自定义入口
    EntranceUpdate: function () {

        if (!CVE.EntranceVerification()) {
            return;
        }
        var list = [];
        $(CVE.EntranceList).each(function (index, item) {
            if ($("#label_ID").text() == item.ID) {
                item.Name = $("#txt_EntranceName").val().trim();
                item.Guide = $("#txt_EntranceGuide").val().trim();
                item.Url = $("#txt_EntranceUrl").val().trim();
            }
            list.push(item);
        });

        $("#tr_Entrance" + $("#label_ID").text()).find('td:eq(1)').text($("#txt_EntranceName").val().trim());
        $("#tr_Entrance" + $("#label_ID").text()).find('td:eq(2)').text($("#txt_EntranceGuide").val().trim());
        $("#tr_Entrance" + $("#label_ID").text()).find('td:eq(3)').text($("#txt_EntranceUrl").val().trim());

        CVE.IsEntranceAdd = true;
        //隐藏模态窗体
        $("#div_EntrancePage").modal('hide');
    },
    ShopVerification: function () {
        //如果关闭啦口令核销，着无需验证
        if (!$("#cb_IsPwdForVerify").is(":checked")) {
            $("#span_Shop").text('');
            return;
        }
        var html = "";

        $(seller_shopIdList).each(function (index, item) {
            $(CVE.ShopList).each(function (index2, item2) {
                //找到被选择的商户，判断商家的口令验证是否开启，
                if (item == item2.ID && (item2.HasPasswordForVerify == false)) {
                    html += item2.Name + '、';
                }
            });
        });

        if (html == "") {
            $("#span_Shop").text(html);
        } else {
            $("#span_Shop").text("以下商户在猫酷系统中尚未开启口令验证请关闭口令验证或者移除以下商户：" + html.substring(0, html.length - 1));
        }
    },
    ShowIframe: function (url, w, h) {
        //添加iframe
        var if_w = w;
        var if_h = h;
        $("<iframe width='" + if_w + "' height='" + if_h + "' id='YuFrame1' name='YuFrame1' style='position:absolute;z-index:4;'  frameborder='no' marginheight='0' marginwidth='0' allowTransparency='true'></iframe>").prependTo('body');
        var st = document.documentElement.scrollTop || document.body.scrollTop;//滚动条距顶部的距离
        var sl = document.documentElement.scrollLeft || document.body.scrollLeft;//滚动条距左边的距离
        var ch = document.documentElement.clientHeight;//屏幕的高度
        var cw = document.documentElement.clientWidth;//屏幕的宽度
        var objH = $("#YuFrame1").height();//浮动对象的高度
        var objW = $("#YuFrame1").width();//浮动对象的宽度
        var objT = Number(st) + (Number(ch) - Number(objH)) / 2;
        var objL = Number(sl) + (Number(cw) - Number(objW)) / 2;
        $("#YuFrame1").css('left', objL);
        $("#YuFrame1").css('top', objT);

        $("#YuFrame1").attr("srcdoc", url)

        //添加背景遮罩
        $("<div id='YuFrame1Bg' style='background-color: Gray;display:block;z-index:3;position:absolute;left:0px;top:0px;filter:Alpha(Opacity=30);/* IE */-moz-opacity:0.4;/* Moz + FF */opacity: 0.4; '/>").prependTo('body');
        var bgWidth = Math.max($("body").width(), cw);
        var bgHeight = Math.max($("body").height(), ch);
        $("#YuFrame1Bg").css({ width: bgWidth, height: bgHeight });

        //点击背景遮罩移除iframe和背景
        $("#YuFrame1Bg").click(function () {
            $("#YuFrame1").remove();
            $("#YuFrame1Bg").remove();
        });
    },
    //验证 有效期 - 固定日期 开始时间与结束时间的范围
    checkEndTime: function () {
        var startTime = $("#txt_FixedDateBegin").val() + " " + $("#txt_FixedDateBegin_HH").val();
        var start = new Date(startTime.replace("-", "/").replace("-", "/"));
        var endTime = $("#txt_FixedDateEnd").val() + " " + $("#txt_FixedDateEnd_HH").val();
        var end = new Date(endTime.replace("-", "/").replace("-", "/"));
        if (end > start) {
            return false;
        }
        return true;
    },
    //和当天时间比较，返回true代表错误
    checkBeginStartTime: function (startID) {
        var startTime = $("#" + startID).val();
        var start = new Date(startTime.replace("-", "/").replace("-", "/"));

        var end = new Date().Format("yyyy-MM-dd");
        end = new Date(end.replace("-", "/").replace("-", "/"));
        if (end > start) {
            return true;
        }
        return false;
    },

    //不展示券码 点击事件
    doNotShowCodeClick: function () {
        if (this.value == 6) {
            jumpButtonEdit.doNotShowCodeToShow();

            //当选择不展示券码时，第三方设备核销选项要取消选中并禁用
            CVE.doChecked('cb_IsThirdUsePlatform', false);
            CVE.doDisable('#cb_IsThirdUsePlatform', true);
        }
        else {
            CVE.doDisable('#cb_IsThirdUsePlatform', false);
        }
    },

    //第三方设备或平台核销change事件
    thirdUsePlatformChange: function () {
        if ($("#cb_IsThirdUsePlatform").prop("checked")) {
            //当需要禁用不展示券码时，则将其选中去掉，改为选中默认的二维码
            if ($("#rb_DoNotShowCode").prop("checked")) {
                CVE.doRadioChecked('rb_QRCode', true);
            }
            //选中第三方设备核销时，禁用 不展示券码
            CVE.doDisable("#rb_DoNotShowCode", true);
        }
        else {
            CVE.doDisable("#rb_DoNotShowCode", false);
        }
    },

    //卡券预览
    TempReview: function (mallID) {
        if ($("#YuFrame1").length > 0) {
            return;
        }

        var postData = {};
        postData.ID = CVE.CVEID;
        postData.TypeID = Number(Tools.GetParam("cvTypeID"));
        postData.Name = $("#txt_Name").val();
        postData.Subtitle = $("#txt_Subtitle").val();
        postData.ValidityPeriod = $("#txt_FixedDateBegin").val();
        postData.OverdueTime = $("#txt_FixedDateEnd").val();

        postData.ReduceMoney = $("#txt_ReduceMoney").val();
        postData.Deductible = $("#txt_Deductible").val();
        postData.DiscountAmount = $("#txt_DiscountAmount").val();
        postData.ExchangeInfo = $("#txt_ExchangeInfo").val();
        postData.YouHuiInfo = $("#txt_YouHuiInfo").val();
        postData.InsteadMoney = $("#txt_InsteadMoney").val();
        postData.InsteadTime = $("#txt_InsteadTime").val();
        postData.PartTimeList = [];
        postData.DPTList = [];
        postData.TimeBegin = [];
        postData.TimeEnd = [];
        postData.Week = [];
        $($("input[name='PartTime']:checked")).each(function (index, item) {
            var week = $(this).val();
            postData.PartTimeList.push(week);

            var weekDPTList = dptTempEdit.getDPTListByWeek(week);
            if (weekDPTList != null && weekDPTList.length > 0) {
                for (var i = 0; i < weekDPTList.length; i++) {
                    postData.DPTList.push(weekDPTList[i]);
                }
            }
        });

        postData.ConsumerHotline = $("#txt_ConsumerHotline").val();
        if (postData.Desc && postData.Desc.length > 0) {
            postData.Desc = encodeURIComponent(postData.Desc);
        }
        postData.UseDesc = encodeURIComponent($("#txt_UseDesc").xheditor().getSource());
        postData.IsPwdForVerify = $("#cb_IsPwdForVerify").is(":checked");
        postData.Verification = Number($("input[name='Verification']:checked").val());
        postData.UseState = "3";
        postData.VCode = "1234567890";
        postData.imgUrl = "";

        //有效期数据提取
        CVE.inDateExtraction(postData);

        $.ajax({
            type: "POST",
            url: "/CardVoucher/CouponPreview/",
            traditional: true,
            data: postData,
            success: function (data) {
                CVE.ShowIframe(data, 360, 640);
            },
        });
    },

    //下一步
    Next: function () {
        if (CVE.Verification(1)) {
            return;
        }

        //$("#div_TitleInfo").removeClass('active');
        $("#div_TitleRule").addClass('active');
        $("#div_Info").addClass('Hide');
        $("#div_Rule").removeClass('Hide');
        if (CVE.isInitEditor == false) {

            CVE.isInitEditor = true;
        }
    },
    //上一步
    Previous: function () {
        $("#div_TitleInfo").addClass('active');
        $("#div_TitleRule").removeClass('active');
        $("#div_Info").removeClass('Hide');
        $("#div_Rule").addClass('Hide');
    },

    //数据验证 0：最终提交验证 1：第一页验证 2：第二页验证 错误返回true
    Verification: function (PageIndex) {
        if (PageIndex == 0 || PageIndex == 1) {
            if ($("#txt_Name").val().trim().getBytesLength() == 0 || $("#txt_Name").val().trim().replace(/([^x00-xff])/g, "$1a").length > 40) {
                ShowErrMess('【券名称（标题）】必须在20个汉字以内', true);
                return true;
            }

            if ($("#txt_Subtitle").val().trim().getBytesLength() > 36) {
                ShowErrMess('【副标题】必须在18个汉字以内', true);
                return true;
            }

            if ($("#txt_SingleCosts").val().trim().getBytesLength() > 0 && !App.isPrice($("#txt_SingleCosts").val().trim())) {
                ShowErrMess('【单张成本】输入错误，最多只能保留两位小数', true);
                return true;
            }

            //当“券优惠金额补差”勾选时，“单张补贴”必填
            //var isCompensation = $("#cb_IsCompensation").prop("checked");
            //if (isCompensation) {
            //    if ($("#txt_Subsidy").val().trim().getBytesLength() == 0) {
            //        ShowErrMess('【单张补贴】未输入，当开启 券优惠金额补差 时，此列必填', true);
            //        return true;
            //    }
            //}

            if ($("#txt_Subsidy").val().trim().getBytesLength() > 0 && !App.isPrice($("#txt_Subsidy").val().trim())) {
                ShowErrMess('【单张补贴】输入错误，最多只能保留两位小数', true);
                return true;
            }
            if (Number(Tools.GetParam("cvTypeID")) == 1) {
                if (!App.isPrice($("#txt_ReduceMoney").val().trim()) || $("#txt_ReduceMoney").val().trim().getBytesLength() == 0 || Number($("#txt_ReduceMoney").val().trim()) == NaN) {
                    ShowErrMess('【减免金额】未输入或输入有误，最多只能保留两位小数', true);
                    return true;
                }

                if (Number($("#txt_ReduceMoney").val().trim()) < 1) {
                    ShowErrMess('【减免金额】不能小于1', true);
                    return true;
                }

                if ($("#txt_Deductible").val().trim().getBytesLength() > 0 && !App.isPrice($("#txt_Deductible").val().trim())) {
                    ShowErrMess('【抵扣条件】输入错误', true);
                    return true;
                }
            }
            //开启转赠时，单张补贴 必须要 小于等于 减免金额
            //if (isCompensation) {
            //    if (Number($("#txt_Subsidy").val()) > $("#txt_ReduceMoney").val()) {
            //        ShowErrMess('【单张补贴】必须要小于等于【减免金额】', true);
            //        return true;
            //    }
            //}
            if (Number(Tools.GetParam("cvTypeID")) == 2) {
                if (!App.isPrice($("#txt_DiscountAmount").val().trim()) || $("#txt_DiscountAmount").val().trim().getBytesLength() == 0 || Number($("#txt_DiscountAmount").val().trim()) == NaN) {
                    ShowErrMess('【折扣额度】未输入或输入有误', true);
                    return true;
                }

                if (Number($("#txt_DiscountAmount").val().trim()) < 1) {
                    ShowErrMess('【折扣额度】必须在1 - 9.9之间', true);
                    return true;
                }

                if (Number($("#txt_DiscountAmount").val().trim()) > 9.9) {
                    ShowErrMess('【折扣额度】必须在1 - 9.9之间', true);
                    return true;
                }

                if ($("#txt_DiscountAmount").val().length > 3) {
                    ShowErrMess('【折扣额度】的小数部分只能有一位', true);
                    return true;
                }
            }

            if (Number(Tools.GetParam("cvTypeID")) == 3) {
                if ($("#txt_ExchangeInfo").val().trim().getBytesLength() < 1 || $("#txt_ExchangeInfo").val().trim().getBytesLength() > 600) {
                    ShowErrMess('【兑换说明】不能为空，且必须在300汉字之内', true);
                    return true;
                }
            }

            if (Number(Tools.GetParam("cvTypeID")) == 4) {
                if ($("#txt_YouHuiInfo").val().trim().getBytesLength() < 1 || $("#txt_YouHuiInfo").val().trim().getBytesLength() > 600) {
                    ShowErrMess('【优惠说明】不能为空，且必须在300汉字之内', true);
                    return true;
                }
            }

            if (Number(Tools.GetParam("cvTypeID")) == 5) {
                if ($("#radio_InsteadMoney").is(":checked")) {
                    if (!App.isPrice($("#txt_InsteadMoney").val().trim()) || $("#txt_InsteadMoney").val().trim().getBytesLength() == 0 || Number($("#txt_InsteadMoney").val().trim()) == NaN) {
                        ShowErrMess('【抵消金额】未输入或输入有误，最多只能保留两位小数', true);
                        return true;
                    }

                    if (Number($("#txt_InsteadMoney").val().trim()) <= 0) {
                        ShowErrMess('抵消的金额必须大于零', true);
                        return true;
                    }
                }

                if ($("#radio_InsteadTime").is(":checked")) {
                    if ($("#txt_InsteadTime").val().trim() == "" || !Tools.isPositiveNum($("#txt_InsteadTime").val())) {
                        ShowErrMess('【抵消的分钟】未输入或输入有误，必须为正整数', true);
                        return true;
                    }

                    if (Number($("#txt_InsteadTime").val().trim()) <= 0) {
                        ShowErrMess('抵消的分钟必须大于零', true);
                        return true;
                    }
                }
            }

            //券转赠验证
            if ($("#cb_IsDonation").prop("checked")) {
                var donationCount = $("#txt_DonationCount").val().trim();
                if (donationCount == "" || Number(donationCount) == NaN || !Tools.isPositiveNum(donationCount) || Number(donationCount) < 1) {
                    ShowErrMess('【可转赠次数】不能为空，且必须是大于0的整数', true);
                    return true;
                }
                if (Number(donationCount) > 99999) {
                    ShowErrMess('【可转赠次数】最大不能超过 99999 次', true);
                    return true;
                }
            }

            if (Number(Tools.GetParam("cvTypeID")) == 7) {
                if ($("#txt_ExchangeInfo").val().trim().getBytesLength() < 1 || $("#txt_ExchangeInfo").val().trim().getBytesLength() > 800) {
                    ShowErrMess('【入场说明】不能为空，且必须在400汉字之内', true);
                    return true;
                }
            }

            if ($("#txt_Desc").val().trim().getBytesLength() > 0 && $("#txt_Desc").val().trim().getBytesLength() > 60) {
                ShowErrMess('【简介】必须在30个汉字之内', true);
                return true;
            }

            if ($("#txt_ConsumerHotline").val().trim().getBytesLength() > 0 && isNaN(Number($("#txt_ConsumerHotline").val().trim()))) {
                ShowErrMess('【客服电话】输入错误', true);
                return true;
            }
        }

        if (PageIndex == 0 || PageIndex == 2) {
            if (!$("#cb_ThirdVCode").prop("checked")) {
                if ($("#txt_StoreCount").val().trim() == "" || Number($("#txt_StoreCount").val().trim()) == NaN) {
                    ShowErrMess('【库存】输入错误', true);
                    return true;
                }
                if (!Tools.isPositiveNum($("#txt_StoreCount").val())) {
                    ShowErrMess('【库存】必须为正整数', true);
                    return true;
                }
                if (Number($("#txt_StoreCount").val().trim()) < 1) {
                    ShowErrMess('【库存】必须大于0', true);
                    return true;
                }
                if ($("#txt_StoreCount").val().trim().length > 9) {
                    ShowErrMess('【库存】库存总量不能超过九位数', true);
                    return true;
                }
            }

            if (Tools.GetParam("cvTypeID") != "7") {
                //有效期为固定日期
                if ($("input[name='IndateType']:checked").val() == 2) {
                    //判断是否选择啦开始时间与结束时间
                    if ($("#txt_FixedDateBegin").val().trim().getBytesLength() == 0 || $("#txt_FixedDateEnd").val().trim().getBytesLength() == 0) {
                        ShowErrMess('请选择【有效期】的[开始时间]与[结束时间]', true);
                        return true;
                    }
                    if (!CVE.verifyInputMaskHMS("#txt_FixedDateBegin_HH") || !CVE.verifyInputMaskHMS("#txt_FixedDateEnd_HH")) {
                        ShowErrMess('请输入正确格式的【有效期】的时、分、秒', true);
                        return true;
                    }
                    if (CVE.CVEID == 0 && CVE.checkBeginStartTime('txt_FixedDateBegin')) {
                        ShowErrMess('【有效期】的[开始时间]必须大于或等于今天', true);
                        return true;
                    }
                    if (CVE.checkEndTime()) {
                        ShowErrMess('【有效期】的[结束时间]不能小于[开始时间]', true);
                        return true;
                    }
                }
                else if ($("input[name='IndateType']:checked").val() == 3) {  //相对日期（天数）
                    if ($("#div_selecinputbox_DelayEffective .showoption").data("value") > 365) {
                        ShowErrMess('【有效期】生效时间不能大于 365 天', true);
                        return true;
                    }
                    if ($("#div_selecinputbox_Effective .showoption").data("value") > 1300) {
                        ShowErrMess('【有效期】失效时间不能大于 1300 天', true);
                        return true;
                    }

                    if (!CVE.verifyInputMaskHMS("#txt_DelayEffectiveTime") || !CVE.verifyInputMaskHMS("#txt_EffectiveTime")) {
                        ShowErrMess('请输入正确格式的【有效期】的时、分、秒', true);
                        return true;
                    }
                    //不管哪天生效、如果是当天过期，则直接比较时分秒
                    if ($("#div_selecinputbox_Effective .showoption").data("value") == 1) {
                        var start = new Date("2018-12-10 " + $("#txt_DelayEffectiveTime").val());
                        var end = new Date("2018-12-10 " + $("#txt_EffectiveTime").val());
                        if (start >= end) {
                            ShowErrMess('【有效期】失效时间不能小于生效时间', true);
                            return true;
                        }
                    }
                }

                if ($("input[name='PartTime']:checked").length == 0) {
                    ShowErrMess('【可用时段】请至少选择一天', true);
                    return true;
                }
            }

            //每日可用时段设置验证
            if (dptTempEdit.verificationDailyPartTime()) {
                return true;
            }

            //核销渠道限制
            //if (!($("#cb_IsAllApplyBusiness").prop("checked"))) {    //当取消选中“全部业务”时，则必须至少要选择一个具体业务
            //    if ($("input[name='ApplyChannel']:checked").length == 0) {
            //        ShowErrMess('【券适用业务】请至少选择一个适用业务', true);
            //        return true;
            //    }
            //}

            if ($("#txt_UseDesc").val().trim().getBytesLength() == 0 || $("#txt_UseDesc").val().trim().getBytesLength() > 8000) {
                ShowErrMess('【使用须知】必须在8000个字符之内', true);
                return true;
            }

            //核销商场验证
            if (seller_mallIdList.length == 0) {
                ShowErrMess('请选择适用项目。', true);
                return true;
            }

            //核销方为“商户核销”的核销商户验证
            if (CVE.getVerification() == 3) {
                if (seller_mallIdList.length != seller_mallShopList.length) {
                    ShowErrMess('核销商户与适用项目对应异常，请重新选择。', false);
                    return true;
                }
                if (!seller_mallShopList || seller_mallShopList.length == 0) {
                    ShowErrMess('您选择了商户核销，但是尚未指定可以核销的商户。', false);
                    return true;
                }
                for (var i = 0; i < seller_mallShopList.length; i++) {
                    var mallShop = seller_mallShopList[i];
                    //核销商户对应的商场必须要跟选择的适用商场完全一致
                    if ($.inArray(mallShop.MallID, seller_mallIdList) == -1) {
                        ShowErrMess('项目：' + mallShop.MallName + ' 未包含在适用商场中，请重新选择', false);
                        return true;
                    }

                    //每一个适用商场下都必须要选择商户
                    if (!mallShop.ShopIDs || mallShop.ShopIDs.length == 0) {
                        ShowErrMess('项目：' + mallShop.MallName + ' 还未设置核销商户，请重新选择', false);
                        return true;
                    }
                }
            }
            CVE.ShopVerification();

            //判断是否启用啦口令核销功能Verification
            if ($("#cb_IsPwdForVerify").is(":checked") && CVE.getVerification() == 3 && $("#span_Shop").text().trim() != '') {
                ShowErrMess('您选择的部分商户不支持【口令核销】功能，请关闭【口令核销】功能或者去掉不支持口令核销的商户。', true);
                return true;
            }

            //券使用范围设置验证
            //if ($("#cb_IsUseDist").prop("checked")) {
            //    var distMeter = $("#txt_DistKM").val();
            //    if (distMeter <= 0 || distMeter > 999999) {
            //        ShowErrMess('您已打开券使用范围设置，请设置一个正确的距离（大于0，小于999999）', true);
            //        return true;
            //    }
            //}

            //券消息提醒设置验证
            if ($("#cb_IsSettingMsg").prop("checked")) {
                if (!($("#cb_IsExpireMsg").prop("checked"))) {
                    ShowErrMess('您已打开券消息提醒设置，请至少在下面勾选一个提醒动作', true);
                    return true;
                }
            }

            //跳转按钮设置验证
            var jumpButtonCheck = jumpButtonEdit.checkData();
            if (!jumpButtonCheck) {
                return true;
            }
            //券过期提醒设置
            if ($("#cb_IsExpireMsg").prop("checked")) {
                var expireMsgTimeAhead = Number($("#txt_ExpireMsgTime_Ahead").val());
                if (!CVE.isInt(expireMsgTimeAhead) || expireMsgTimeAhead < 0) {
                    ShowErrMess('【券过期提醒的提前提醒天数】必须为大于等于0的整数', true);
                    return true;
                }
            }
        }

        return false;
    },
    //是否为整数
    isInt(obj) {
        return obj % 1 === 0;
    },
    //数据提取
    DataExtraction: function () {
        //数据验证
        if (CVE.Verification(0)) {
            return;
        }
        //获取表单中需要提交的数据
        var PostData = jQuery.toObj("#form_CVE :input");
        PostData.MallLogo = $("#hidden_MallLogo").val();
        //name空格
        PostData.Name = PostData.Name.trim();//.replace(/\s/g, "");
        //获取卡券颜色
        PostData.Color = $("#lbl_Color").attr('value');
        //获取图文介绍
        PostData.GraphicDescList = CVE.GraphicDescList;
        //获取用户选择的商务服务
        PostData.BusineServiceList = [];
        $($("input[name='BusineService']:checked")).each(function () {
            PostData.BusineServiceList.push($(this).val());
        });
        //获取部分时段选择数据
        PostData.PartTimeList = [];
        PostData.DPTList = [];
        $($("input[name='PartTime']:checked")).each(function (index, item) {
            var week = $(this).val();
            PostData.PartTimeList.push(week);

            var weekDPTList = dptTempEdit.getDPTListByWeek(week);
            if (weekDPTList != null && weekDPTList.length > 0) {
                for (var i = 0; i < weekDPTList.length; i++) {
                    PostData.DPTList.push(weekDPTList[i]);
                }
            }
        });

        //核销渠道限制
        //PostData.IsAllApplyBusiness = $("#cb_IsAllApplyBusiness").prop("checked");
        PostData.IsAllApplyBusiness = true;
        //if (!PostData.IsAllApplyBusiness) { //当没有选择“全部业务都支持”时，则获取渠道信息
        //    PostData.ApplyChannelList = [];
        //    $("input[name='ApplyChannel']:checked").each(function (index, item) {
        //        PostData.ApplyChannelList.push($(item).val());
        //    });
        //}

        //适用商场
        PostData.JoinMallList = CVE.getJoinMallList();

        PostData.Verification = CVE.getVerification();
        PostData.JoinShopList = cveCompensation.reworkJoinShopList(CVE.getJoinShopList());

        if ($("#radio_InsteadMoney").is(":checked")) {
            PostData.InsteadTime = null;
        } else {
            PostData.InsteadMoney = null;
        }

        //获取自定义入口
        PostData.EntranceList = CVE.EntranceList;
        //口令核销
        PostData.IsPwdForVerify = $("#cb_IsPwdForVerify").is(":checked");
        //是否使用第三方券
        PostData.IsThirdVCode = $("#cb_ThirdVCode").prop("checked");
        ////用户可以分享领券连接
        //PostData.IsShareLQLink = $("#cb_IsShareLQLink").is(":checked");
        ////用户领券后可转赠其他好友
        //PostData.IsDonationUser = $("#cb_IsDonationUser").is(":checked");

        //核销方应用配置
        PostData.IsJoinShopApply = $("#cb_IsJoinShopApply").prop("checked");

        //核销平台处理（勾选了第三方券码，且勾选了第三方平台核销，则券码类型一定是第三方的）
        if (PostData.IsThirdVCode && $("#cb_IsThirdUsePlatform").prop("checked")) {
            if (PostData.ShowType == 1) {
                PostData.ShowType = 4;  //二维码 变更为 第三方二维码
            }
            else if (PostData.ShowType == 2) {
                PostData.ShowType = 3;  //条形码 变更为 第三方条形码
            }
        }

        //有效期数据提取
        CVE.inDateExtraction(PostData);

        //券优惠金额补差
        PostData.IsCompensation = false;
        PostData.IsCompenScale = false;
        //PostData.IsCompensation = $("#cb_IsCompensation").prop("checked");
        //PostData.IsCompenScale = $("#cb_IsCompenScale").prop("checked");

        //券转赠
        PostData.IsDonation = $("#cb_IsDonation").prop("checked");
        PostData.DonationCount = PostData.IsDonation ? $("#txt_DonationCount").val() : 0;

        //券使用范围设置
        PostData.IsUseDist = false;
        //PostData.IsUseDist = $("#cb_IsUseDist").prop("checked");
        //PostData.DistKM = PostData.IsUseDist ? $("#txt_DistKM").val() : 0;

        //券消息提醒设置
        PostData.IsExpireMsg = $("#cb_IsExpireMsg").prop("checked");
        PostData.ExpireMsgTime = {
            Ahead: $("#txt_ExpireMsgTime_Ahead").val(),
            NoticeTime: $("#txt_ExpireMsgTime_NoticeTime").val()
        }

        //跳转按钮
        PostData.JumpButton = jumpButtonEdit.getJumpButton();

        //券Icon图
        PostData.Icon = $("#hidden_Icon").val();

        PostData.Type = Tools.GetParam("cvTypeID");
        PostData.ID = CVE.CVEID;

        if (Tools.GetParam("cvTypeID") == 5) {
            PostData.ReduceMoney = null;
            PostData.Deductible = null;
        } else {
            PostData.InsteadMoney = null;
            PostData.InsteadTime = null;
            PostData.TimeBegin = null;
            PostData.TimeEnd = null;
        }

        CVE.VerifyEdit(PostData);
    },
    //获取选择的适用商场对象集合
    getJoinMallList: function () {
        var joinMallList = [];
        $(seller_mallIdList).each(function (index, item) {
            var joinMall = {};
            joinMall.ID = item;
            $(CVE.MallList).each(function (index1, item0) {
                if (item0.ID == item) {
                    joinMall.Name = item0.Name;
                    joinMall.Logo = item0.Logo;
                }
            });
            joinMallList.push(joinMall);
        });

        return joinMallList;
    },
    //获取选择的核销商户对象集合
    getJoinShopList: function () {
        var joinShopList = [];
        if (CVE.getVerification() == 3 && seller_shopIdList.length > 0) {
            $(seller_shopIdList).each(function (index, item) {
                var JoinShop = {};
                JoinShop.ID = item;
                $(CVE.ShopList).each(function (index1, item0) {
                    if (item0.ID == item) {
                        JoinShop.MallID = item0.MallID + "";
                        JoinShop.Name = item0.Name;
                        JoinShop.Logo = item0.Logo;
                    }
                });
                joinShopList.push(JoinShop);
            });
        }

        return joinShopList;
    },
    //获取当前选择的核销方
    getVerification: function () {
        var verification = $("input[name='Verification']:checked").val();
        return Number(verification);
    },

    //券模板 新增/编辑 前的弹窗确认
    VerifyEdit: function (postData) {
        CVE.postData = postData;
        CVE.postData.UseDesc = window.filterXSSVal(CVE.postData.UseDesc);
        $("#btn_VerifyEditOK").attr("disabled", true).removeClass("btn-primary").addClass("btn-gray");
        $.ajax({
            type: "Post",
            data: CVE.postData,
            url: "/CardVoucher/RuleEditVerifyMapper",
            success: function (res) {
                CVE.VerifyEditSuccess(res);
            }
        });
    },
    //券使用范围设置 打开关闭 变更事件
    //isUseDictChange: function () {
    //    var isUseDist = $("#cb_IsUseDist").prop("checked");
    //    if (isUseDist) {
    //        $("#div_DistMeter").show();
    //    }
    //    else {
    //        $("#div_DistMeter").hide();
    //    }
    //},
    //配置商场坐标
    toMallConfig: function () {
        var mcUrl = Menu.$SiteDomain_MP + "Mall/BasicSetting?mallID=" + Menu.mallID + "&groupID=4";
        window.open(mcUrl);
    },
    //券消息提醒设置 打开关闭 变更事件
    isSettingsMsg: function () {
        var isSettingMsg = $("#cb_IsSettingMsg").prop("checked");
        if (isSettingMsg) {
            $("#div_SettingMsg").show();
        }
        else {
            $("#div_SettingMsg").hide();
            CVE.doChecked("cb_IsExpireMsg", false);

            $("#txt_ExpireMsgTime_Ahead").val(1);
            $("#txt_ExpireMsgTime_NoticeTime").val("10:00");
        }
    },
    //券模板 新增/编辑 前的弹窗确认 回调成功方法
    VerifyEditSuccess: function (res) {
        var htmlVerifyEdit = CVE.verifyEditTemp(res);
        $("#div_VerifyEditHtml").html(htmlVerifyEdit);
        CVE.typeSwitch();
        $("#btn_VerifyEditOK").text("确定（3）");
        $("#div_VerifyEditModel").modal("show");
        //展示按钮下的提示文字
        $(".toppromptbar").show();

        //region 高级设置 显示/隐藏 处理
        var temp_AdvancedSetupShow = false; //是否要展示“高级配置”，默认：false（不展示）
        if (res.IsThirdVCode) {     //非默认值
            temp_AdvancedSetupShow = true;
            $("#div_Temp_IsThirdVCode").show();
        }
        if ($("#cb_IsJoinShopApply").prop("checked")) {      //非默认值
            temp_AdvancedSetupShow = true;
            $("#div_Temp_JoinShopApply").show();
        }
        if (res.IsPwdForVerify) {   //非默认值
            temp_AdvancedSetupShow = true;
            $("#div_Temp_klhx").show();
        }
        if ($("#cb_IsThirdUsePlatform").prop("checked")) {   //非默认值
            temp_AdvancedSetupShow = true;
            $("#div_Temp_ThirdUsePlatform").show();
        }
        //if ($("#cb_IsUseDist").prop("checked")) {   //非默认值
        //    temp_AdvancedSetupShow = true;
        //    $("#div_Temp_syfw").show();
        //}
        if ($("#cb_IsSettingMsg").prop("checked")) {   //非默认值
            temp_AdvancedSetupShow = true;
            $("#div_Temp_xxtx").show();
        }

        //高级设置
        if (temp_AdvancedSetupShow) {
            $("#div_Temp_AdvancedSetup").show();
        }
        //endregion 高级设置 显示/隐藏 处理

        //展示三秒钟后才能确认保存
        var okSeconds = 3;
        var intervalId = setInterval(function () {
            okSeconds -= 1;
            if (okSeconds > 0) {
                $("#btn_VerifyEditOK").text("确定（" + okSeconds + "）");
            }
            else {
                $("#btn_VerifyEditOK").text("确定");
            }
            if (okSeconds <= 0) {
                $("#btn_VerifyEditOK").attr("disabled", false).removeClass("btn-gray").addClass("btn-primary");
                clearInterval(intervalId);
            }
        }, 1000);
    },

    //有效期数据提取
    inDateExtraction: function (data) {
        if (!data) {
            data = {};
        }
        //有效期类别
        data.IndateType = $("input[name=IndateType]:checked").val();
        if (data.IndateType == 2) { //固定日期
            data.FixedDateBegin = $("#txt_FixedDateBegin").val() + " " + $("#txt_FixedDateBegin_HH").val();
            data.FixedDateEnd = $("#txt_FixedDateEnd").val() + " " + $("#txt_FixedDateEnd_HH").val();
        }
        else if (data.IndateType == 3) { //相对日期（天数）
            data.DelayEffectiveDays = $("#div_selecinputbox_DelayEffective .showoption").data("value");
            data.DelayEffectiveTime = $("#txt_DelayEffectiveTime").val();
            data.EffectiveDays = $("#div_selecinputbox_Effective .showoption").data("value");
            data.EffectiveTime = $("#txt_EffectiveTime").val();
        }
        else if (data.IndateType == 4) {  //相对日期（周期）
            data.DateCycleType = $("#ddl_DateCycleType").val();
        }
        return data;
    },
    //保存
    Save: function () {
        if (CVE.isSaveing) {
            ShowError("当前正在保存数据中");
            return;
        }
        CVE.isSaveing = true;

        var hrefIDName = CVE.IsGroup ? "mgroupID" : "mallID";
        var urlStart = CVE.IsGroup ? "/GroupRule/" : "/CardVoucher/";
        var groupIDUrl = CVE.IsGroup ? "" : "&groupID=" + Tools.GetParam('groupID');
        var urlEnd = (CVE.CVEID == "0" ? 'CardVoucherAdd' : 'CardVoucherModify');
        var url = urlStart + urlEnd + "?" + hrefIDName + '=' + Tools.GetParam(hrefIDName);
        $.ajax({
            type: "Post",
            data: { cvr: CVE.postData, isJoinShopApply: CVE.postData.IsJoinShopApply, sysResInfo: sysf.NaviRightSysfunctionRes },
            url: url,
            success: function (res) {
                CVE.isSaveing = false;
                if (res.Code == 1 || res.Code == 100) {
                    $('#modal_tip_body').html("保存成功！");

                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        window.location.href = 'CardVoucherList?' + hrefIDName + '=' + Tools.GetParam(hrefIDName) + groupIDUrl + '&cvTypeID=' + Tools.GetParam('cvTypeID');

                    }, 2000);
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                CVE.isSaveing = false;
                if (a.responseText.indexOf("中检测到有潜在危险的") > 0) {
                    ShowError("提交失败，请勿输入html标签或JS脚本！");
                }
            }
        });
    },
    //初始化修改数据
    initUpdateDataShow: function () {
        if (CVE.UpdateData != "0" && CVE.UpdateData.code == 1) {
            $("#div_Prompt").show();

            var i = 1;
            //加载数据
            $("#form_CVE").form('load', CVE.UpdateData.data);
            $("#lbl_ID").text(CVE.UpdateData.data.RuleNo);
            //加载卡券颜色
            CVE.UpdateBackgroundColor(CVE.UpdateData.data.Color)
            //加载图文介绍
            $(CVE.UpdateData.data.GraphicDescList).each(function (index, item) {
                var graphicDesc = {};
                graphicDesc._ID = i;
                graphicDesc.ImgUrl = item.ImgUrl;
                graphicDesc._ImgUrl = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.ImgUrl, 900, 1);
                graphicDesc.Desc = item.Desc;
                CVE.GraphicDescAdd(graphicDesc);
                i++;
            });
            if (CVE.UpdateData.data.CoverImage != null) {
                //加载封面图片
                $("#imgBGPhoto").attr('src', App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(CVE.UpdateData.data.CoverImage, 850, 1));
            }
            //加载商务服务
            $(CVE.UpdateData.data.BusineServiceList).each(function (index, item) {
                CVE.doChecked('cb_BusineService' + item, true);
            });

            //取消可用时段下全部选择的星期
            $("input[name='PartTime']:checked").trigger('click');
            //加载已经选择的星期
            if (CVE.UpdateData.data.PartTimeList) {
                $(CVE.UpdateData.data.PartTimeList).each(function (index, item) {
                    CVE.doChecked('cb_PartTime' + item, true);
                });
            }

            //设置每日可用时段
            dptTempEdit.initUpdateData(CVE.UpdateData.data.DPTList)

            //加载核销渠道限制
            //if (!CVE.UpdateData.data.IsAllApplyBusiness) {
            //    $(CVE.UpdateData.data.ApplyChannelList).each(function (index, item) {
            //        CVE.doChecked("cb_ApplyChannel_" + item, true);
            //    });
            //}
            //else {
            //    $("#cb_IsAllApplyBusiness").prop("checked", false);  //还原选中状态，重新走点击选中流程
            //    CVE.doChecked("cb_IsAllApplyBusiness", true);
            //}

            //已选择多少适用商场
            $(".has-Mall-Business-Select-Num").html(CVE.UpdateData.data.JoinMallList.length);

            //加载发放方(核销方)
            if (CVE.UpdateData.data.Verification == 2) {
                CVE.doRadioChecked('rbtn_Mall', true);
                ////初始化商户控件
                //CVE.initShop(null);
                $(".has-Business-Select-Num").html(0);
                $("#seller_Shop_DivModal").hide();
            } else if (CVE.UpdateData.data.Verification == 3) {
                CVE.doRadioChecked('rbtn_Shop', true);
                //已选择多少商家
                $(".has-Business-Select-Num").html(CVE.UpdateData.data.JoinShopList.length);
                CVE.ShopIDList = "";
                $(CVE.UpdateData.data.JoinShopList).each(function (index, item) {
                    CVE.ShopIDList += item.ID + ",";
                });
                $("#seller_Shop_DivModal").show();
                $("#div_Shop").removeClass('show');
            }
            //加载自定义入口
            if (CVE.UpdateData.data.EntranceList != null) {
                i = 1;
                $(CVE.UpdateData.data.EntranceList).each(function (index, item) {
                    var entrance = {};
                    entrance.ID = i;
                    entrance.Name = item.Name;
                    entrance.Guide = item.Guide;
                    entrance.url = item.Url;
                    CVE.EntranceSave(entrance);
                    i++;
                });
            }

            //加载口令核销
            CVE.doChecked('cb_IsPwdForVerify', CVE.UpdateData.data.IsPwdForVerify);
            //加载是否使用第三方券
            CVE.doChecked("cb_ThirdVCode", CVE.UpdateData.data.IsThirdVCode);
            $("#cb_ThirdVCode").trigger("change");
            ////用户可以分享领券连接
            //CVE.doChecked('cb_IsShareLQLink', CVE.UpdateData.data.IsShareLQLink);
            ////用户领券后可转赠其他好友
            //CVE.doChecked('cb_IsDonationUser', CVE.UpdateData.data.IsDonationUser);

            //券优惠金额补差
            //CVE.doChecked('cb_IsCompensation', CVE.UpdateData.data.IsCompensation);
            //券转赠
            CVE.doChecked('cb_IsDonation', CVE.UpdateData.data.IsDonation);

            //加载券使用范围设置
            //CVE.doChecked("cb_IsUseDist", CVE.UpdateData.data.IsUseDist);
            //$("#cb_IsUseDist").trigger("change");

            //加载券消息提醒设置
            CVE.doChecked("cb_IsSettingMsg", CVE.isSettingMsg(CVE.UpdateData.data));
            $("#cb_IsSettingMsg").trigger("change");
            CVE.doChecked("cb_IsExpireMsg", CVE.UpdateData.data.IsExpireMsg);
            if (CVE.UpdateData.data.ExpireMsgTime) {
                $("#txt_ExpireMsgTime_Ahead").val(CVE.UpdateData.data.ExpireMsgTime.Ahead);
                $("#txt_ExpireMsgTime_NoticeTime").val(CVE.UpdateData.data.ExpireMsgTime.NoticeTime);
            }

            //券码展示类型选中
            if (CVE.UpdateData.data.ShowType == 1 || CVE.UpdateData.data.ShowType == 4) {
                CVE.doRadioChecked('rb_QRCode', true);
            }
            else if (CVE.UpdateData.data.ShowType == 2 || CVE.UpdateData.data.ShowType == 3) {
                CVE.doRadioChecked('rb_BarCode', true);
            }
            else {
                CVE.doRadioChecked('rb_DoNotShowCode', true);
                //当选择不展示券码时，第三方设备核销选项要取消选中并禁用
                CVE.doChecked('cb_IsThirdUsePlatform', false);
                CVE.doDisable('#cb_IsThirdUsePlatform', true);
            }

            if (CVE.UpdateData.data.InsteadTime == 0) {
                CVE.doRadioChecked("radio_InsteadMoney", true);
            } else {
                CVE.doRadioChecked("radio_InsteadTime", true);
                $("#div_sysj").show();
            }

            //有效期设置
            CVE.InitUpdateIndate();

            if (Number(Tools.GetParam("details")) == 1) {
                $("#btn_Save").hide();
            }

            //如果库存选择的是第三方券，则根据券码类型动态选择核销平台
            if ($("#cb_ThirdVCode").prop("checked")) {
                $("#div_ThirdUsePlatform").show();
                var isThirdUsePlatformCheckd = false;
                if (CVE.UpdateData.data.ShowType == 3 || CVE.UpdateData.data.ShowType == 4) {
                    isThirdUsePlatformCheckd = true;
                }
                CVE.doChecked("cb_IsThirdUsePlatform", isThirdUsePlatformCheckd);
                $("#cb_IsThirdUsePlatform").trigger("change");
            }

            //为了维持操作的一致性和唯一性，库存始终在编辑的时候不可以修改
            $("input[name='IsThirdVCode']").attr('readonly', true);
            $("input[name='IsThirdVCode']").attr('disabled', 'disabled');
            $("#txt_StoreCount").attr('readonly', true);//库存的修改禁用
            //这个地方isputin已经初始化
            if (this.IsPutIn)//如果已经投放，才对下面的一些控件进行禁用
            {
                //已投放的情况下，核销平台不能变更
                $("input[name='IsThirdUsePlatform']").attr('readonly', true);
                $("input[name='IsThirdUsePlatform']").attr('disabled', 'disabled');
                //$("input[name='dx']").attr('readonly', true);
                //$("input[name='dx']").attr('disabled', 'disabled');
                //$("#txt_InsteadMoney").attr('readonly', true);
                //$("#txt_InsteadTime").attr('readonly', true);

                $("input[name='Verification']").attr("disabled", "disabled");//这个禁用逻辑挪到initUpdateDataShow中


                $("#txt_Name").attr('readonly', true);
                //$("#txt_ExchangeInfo").attr('readonly', true);
                //$("#txt_DiscountAmount").attr('readonly', true);
                //$("#txt_YouHuiInfo").attr('readonly', true);
                //$("#txt_ReduceMoney").attr('readonly', true);
                //$("#txt_Subtitle").attr('readonly', true);
                ////有效期相关的禁用
                //CVE.disabledInputMast();
            }

            //修改进入时展示温馨提示
            $("#div_editTitle").show();
            //券编辑弹窗，确定按钮下的提示文字处理
            $(".ruleeditprompttext").html("重要提示：确认后此券模板将以现在确认的内容发券，且发出后券内容不可更改，请谨慎核对后确认");
            //编辑时展示 核销方应用配置（停车券没有核销方，所以不展示此选项）
            if (Number(Tools.GetParam("cvTypeID")) != 5) {
                $("#div_joinShopApply").show();
            }

            //核销商场
            seller_mallIdList = [];
            $(CVE.UpdateData.data.JoinMallList).each(function (index, item) {
                seller_mallIdList.push(item.ID);
            });
            //核销商户
            seller_shopIdList = [];
            $(CVE.UpdateData.data.JoinShopList).each(function (index, item) {
                seller_shopIdList.push(item.ID);
            });
            seller_mallShopList = shopShow.getChoseResult(CVE.getJoinMallList(), CVE.getJoinShopList());

            //券补差相关配置初始化
            cveCompensation.initUpdateData(CVE.UpdateData.data);

            //跳转按钮相关配置初始化
            jumpButtonEdit.loadData();

            //券Icon图
            if (CVE.UpdateData.data.Icon != null) {
                $("#imgIconPhoto").attr('src', App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(CVE.UpdateData.data.Icon, 100, 1));
                $("#hidden_Icon").val(CVE.UpdateData.data.Icon);
            }
        }
    },
    //修改进入 设置有效期值
    InitUpdateIndate: function () {
        //有效期类型选择
        CVE.indateTypeRadioChecked(CVE.UpdateData.data.IndateType);

        $("#txt_FixedDateBegin").val("");
        $("#txt_FixedDateEnd").val("");

        if (CVE.UpdateData.data.IndateType == 2) {  //固定日期
            $("#txt_FixedDateBegin").val(CVE.UpdateData.data.FixedDateBegin.substring(0, 10));
            $("#txt_FixedDateEnd").val(CVE.UpdateData.data.FixedDateEnd.substring(0, 10));
            $("#txt_FixedDateBegin_HH").val(CVE.UpdateData.data.FixedDateBegin.substring(11, 19));
            $("#txt_FixedDateEnd_HH").val(CVE.UpdateData.data.FixedDateEnd.substring(11, 19));
        } else if (CVE.UpdateData.data.IndateType == 3) {    //相对日期（天数）
            //延后生效
            $("#div_selecinputbox_DelayEffective .showoption").data("value", CVE.UpdateData.data.DelayEffectiveDays);
            if (CVE.UpdateData.data.DelayEffectiveDays == 0) {
                $("#div_selecinputbox_DelayEffective .showoption").html("当天");
            }
            else {
                $("#div_selecinputbox_DelayEffective .showoption").html("第" + (CVE.UpdateData.data.DelayEffectiveDays + 1) + "天");
            }
            $("#txt_DelayEffectiveTime").val(CVE.UpdateData.data.DelayEffectiveTime);

            //生效时间
            $("#div_selecinputbox_Effective .showoption").data("value", CVE.UpdateData.data.EffectiveDays);
            if (CVE.UpdateData.data.EffectiveDays == 1) {
                $("#div_selecinputbox_Effective .showoption").html("当天");
            }
            else {
                $("#div_selecinputbox_Effective .showoption").html("第" + CVE.UpdateData.data.EffectiveDays + "天");
            }
            $("#txt_EffectiveTime").val(CVE.UpdateData.data.EffectiveTime);
        } else if (CVE.UpdateData.data.IndateType == 4) {    //相对日期（周期）
            $("#ddl_DateCycleType").val(CVE.UpdateData.data.DateCycleType);
        }

    },
    //是否开启 券消息提醒设置
    isSettingMsg: function (data) {
        if (data.IsExpireMsg) {
            return true;
        }
        return false;
    },
    //操作多选框
    doChecked: function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    },
    //操作单选按钮
    doRadioChecked: function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).attr("checked", true);
        }
        $.uniform.update();
    },
    //元素禁用（disable：true表示禁用，false表示启用）
    doDisable: function (id, disable) {
        $(id).attr("disabled", disable);
        $.uniform.update();
    },
    //选中有效期类别中指定的选项
    indateTypeRadioChecked: function (value) {
        $("input[type=radio][name=IndateType][value=" + value + "]").attr("checked", true);
    },
    //时段显示控制 1：hide 2：show 3：removeClass('Hide')
    PartTimeControl: function (type) {
        switch (type) {
            case 1:
                $("#div_Week").hide();
                $("#div_DailyPartTime").hide();
                $("#div_DailyPartTimeDesc").hide();
                break
            case 2:
                $("#div_Week").show();
                $("#div_DailyPartTime").show();
                $("#div_DailyPartTimeDesc").show();
                break
            case 3:
                $("#div_Week").removeClass('Hide');
                $("#div_DailyPartTime").removeClass('Hide');
                $("#div_DailyPartTimeDesc").removeClass('Hide');
                break;
        }
    },
    //获取 时分秒 的输入
    inputmaskHMS: function (inputID) {
        return $(inputID).val().replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0').trim();
    },
    //时分秒 文本框输入校验
    verifyInputMaskHMS: function (inputID) {
        var str = $(inputID).val();
        if (str.indexOf("h") >= 0 || str.indexOf("m") >= 0 || str.indexOf("s") >= 0) {
            return false;
        }
        return true;
    }
}