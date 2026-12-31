
// 返回选择的商家ID
var seller_shopIdList = [];
// 控件不显示的商家ID
var seller_not_shopIdList = [];

// 因为 seller_shopIdList 和 busine_lastEditData 是控件定义好的变量，该页面有多个相同控件，所以需要数组来暂存这两个值。
var seller_shopIdListArray = [[]];

(function () {
    //首页商户板块标题 正则验证
    var showShopTitleRegExp = new RegExp("^[a-zA-Z0-9\u4e00-\u9fa5]+$");
    var _pageIndex = 1;
    var _pageSize = 20;
    var selectShopIDs = []; //批量选中的商户
    function init() {
        getShowShopList();
        getFloors();
        //绑定查询按钮点击事件
        $(document).delegate("#btnSearch", "click", function () {
            getShowShopList();
        });

        //开关切换
        $('#ckbIsShowShopList').on('switchChange.bootstrapSwitch', function (event, state) {
            if ($("#ckbIsShowShopList").is(':checked') == true) {
                $("#IsShowShopList").val("true");
            } else {
                $("#IsShowShopList").val("false");
            }
        });

        //分账功能开关切换
        $('#ckbIsOpenRebate').on('switchChange.bootstrapSwitch', function (event, state) {
            if ($("#ckbIsOpenRebate").is(':checked') == true) {
                $('#JDSendPostFeeAccountRow').show();
                $('#PlatformAccountRow').show();

                $("#IsOpenRebate").val("true");
            } else {
                $('#JDSendPostFeeAccountRow').hide();
                $('#PlatformAccountRow').hide();

                $("#IsOpenRebate").val("false");
            }
        });

        //支持商场抽佣 开关切换
        $('#ckbSupportMallBrokerage').on('switchChange.bootstrapSwitch', function (event, state) {
            if ($("#ckbSupportMallBrokerage").is(':checked') == true) {
                $('#MallBrokerageContent').show();

                $("#SupportMallBrokerage").val("true");
            } else {
                $('#MallBrokerageContent').hide();

                $("#SupportMallBrokerage").val("false");
            }
        });

        //绑定 配置 按钮点击事件，唤起配置弹窗
        $(document).delegate("#a_settingModel", "click", function () {
            $("#div_ShowShopPlate").modal("show");
        });

        //绑定 配置确定 按钮点击事件，保存配置
        $(document).delegate("#btn_settingOK", "click", function () {
            var postData = {
                MallID: $("#MallID").val(),
                IsShowShopList: $("#IsShowShopList").val(),
                ShowShopTitle: $("#ShowShopTitle").val(),
                CanConfigRebate: $("#CanConfigRebate").val() == 1 ? true : false,//可否更新合单分账配置
                IsOpenRebate: $("#IsOpenRebate").val(),
                MallMainAccount: $("#MallMainAccount").val(),
                PlatformAccount: $("#PlatformAccount").val(),
                JDSendPostFeeAccount: $("#JDSendPostFeeAccount").val(),
                SupportMallBrokerage: $("#SupportMallBrokerage").val(),
                MallBrokerageAccount: $("#MallBrokerageAccount").val(),
                MallBrokerageScale: $("#MallBrokerageScale").val()
            }
            //商场自定义名称验证
            if (postData.ShowShopTitle != null && postData.ShowShopTitle != "") {
                if (!showShopTitleRegExp.test(postData.ShowShopTitle)) {
                    App.showTips("首页商户板块标题仅支持输入中文、英文及数字", 2500);
                    return;
                }
            }

            //开启分账功能时的验证
            if (postData.IsOpenRebate == 'true') {
                var jDSendPostFeeAccount = parseInt($("#JDSendPostFeeAccount").val());
                var platformAccount = parseInt($("#PlatformAccount").val());
                //var mallMainAccount = parseInt($("#MallMainAccount").val());
                //注：有许多商场只打开开关，没有账号，经确认后将此两列设置为非必填
                //if (isNaN(platformAccount) || platformAccount <= 0) {
                //    App.showTips("开启分账时，请完成平台账号配置", 2500);
                //    return;
                //}
                //if (isNaN(jDSendPostFeeAccount) || jDSendPostFeeAccount <= 0) {
                //    App.showTips("开启分账时，请完成公共库收款配置", 2500);
                //    return;
                //}
            }

            if (postData.SupportMallBrokerage == 'true') {
                //商场统一抽佣比例必须是大于或等于0的整数
                if (isNaN(postData.MallBrokerageScale) ||
                    postData.MallBrokerageScale < 0 ||
                    postData.MallBrokerageScale > 30 ||
                    Math.floor(postData.MallBrokerageScale*1000) != postData.MallBrokerageScale*1000) {
                    App.showTips("商场统一抽佣比例必须是0到30的数,仅保留两位小数", 2500);
                    return;
                }
            }

            $.ajax({
                type: "post",
                url: "/ShopConfig/UpdateShopShowSetting",
                data: postData,
                traditional: true,
                success: function (result) {
                    if (result.Code != 1) {
                        App.showTips(result.Message, 2500);
                    }
                    else {
                        App.showTips("保存成功", 2500);
                        $("#div_ShowShopPlate").modal("hide");

                        location.reload();
                    }
                }
            });
        });

        $("#shopSelect").click(function () {
            // 弹出选择商户控件
            initSelShopList();
        });
        getShops();
    }


    var getShowShopList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageSize = _pageSize;
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        _pageIndex = postData.PageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShopConfig/ShopListPage",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    //每页显示条数变更事件
    var listPageChange = function (e) {
        _pageSize = $(e).val();
        getShowShopList(1);
    }

    //全部-勾选商品
    var checkboxAll = function (e) {
        var a = "";
        $.each($("#table_ShopList tbody input[type='checkbox']:not(:disabled)"), function (index, item) {
            $(item).prop("checked", $(e).prop("checked"));
        });
    }

    //单个-勾选商品
    var checkboxOne = function (elem) {
        var isChecked = $(elem).is(':checked');
        var pageActualCount = $("#table_ShopList tbody input[type='checkbox']:not(:disabled)").length;

        if (isChecked) {
            var checkedLength = $("#table_ShopList tbody input[type='checkbox']:checked:not(:disabled)").length;
            if (checkedLength == pageActualCount) {
                $("#batchShopListDiv input[type='checkbox']").prop("checked", true);
            }
        }
        else {
            if ($("#batchShopListDiv input[type='checkbox']").is(':checked')) {
                $("#batchShopListDiv input[type='checkbox']").prop("checked", false);
            }
        }
    }

    //批量设置
    var batchSettings = function () {
        getSelectedShops();
        if (selectShopIDs.length == 0) {
            App.showTips("请先选择商户", 5000);
            return;
        }

        //将批量设置选择项初始化
        $('input[name="radio_Status"]').prop('checked', false);
        $('input[name="radio_ConsumeBonus"]').prop('checked', false);
        $('input[name="radio_AuditRefund"]').prop('checked', false);
        $('input[name="radio_Self"]').prop('checked', false);
        $('input[name="radio_PutawayAutid"]').prop('checked', false);
        $.uniform.update();

        $('#div_batchSettinsModal').modal('show');
    }

    //批量确认修改
    var batchUpdate = function () {
        //状态
        var status = $("input[name='radio_Status']:checked").val();
        //用户消费积分
        var consumeBonus = $("input[name='radio_ConsumeBonus']:checked").val();
        //商场审核退款
        var auditRefund = $("input[name='radio_AuditRefund']:checked").val();
        //商场自营商户
        var self = $("input[name='radio_Self']:checked").val();
        //商品上架审核
        var putawayAutid = $("input[name='radio_PutawayAutid']:checked").val();

        if (!status && !consumeBonus && !auditRefund && !self && !putawayAutid) {
            App.showTips("未选择任何设置", 5000);
            return;
        }

        var pageContent = $('#div_batchSettinsModal');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            ShopIDList: selectShopIDs,
            Status: status,
            ConsumeBonus: consumeBonus,
            AuditRefund: auditRefund,
            Self: self,
            PutawayAutid: putawayAutid
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShopConfig/BatchUpdateSettings",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    App.showTips("操作成功");
                    getShowShopList(_pageIndex);
                    $('#div_batchSettinsModal').modal('hide');
                } else {
                    App.showTips("操作失败:" + res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //获取所有选择的商户
    var getSelectedShops = function () {
        selectShopIDs = [];//清空

        $.each($("#table_ShopList tbody input[type='checkbox']:checked"), function (index, item) {
            selectShopIDs.push($(item).data("id"));//批量操作
        });
    }

    var handling = false
    var excelData = function () {

        //获取搜索条件
        var rqData = $("#form1").serialize();
        if (handling) {
            App.showTips("操作处理中，请稍等！");
            return false;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        handling = true;
        $.ajax({
            type: "POST",
            timeout: 2000,
            data: rqData,
            url: "/ShopConfig/ExportShopList",
            success: function (res) {

            },
            error: function (res) {
                App.showTips("操作失败");
            },
            complete: function (xhr, ts) {
                handling = false;
                App.unblockUI(pageContent);
                App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载", 5000);
            }
        });

        return false;
    }

    //保存
    function save(postData, reload) {
        $.ajax({
            type: "post",
            url: "/ShopConfig/UpdateShopShow",
            data: postData,
            traditional: true,
            success: function (result) {
                if (reload) {
                    getShowShopList(_pageIndex);
                }
                if (result.AlertMessage) {
                    App.showTips(result.AlertMessage, 2500);
                }
            }
        });
    }

    //状态变更
    var statusChange = function (e, sslID, shopID, status) {
        var postData = {
            SSLID: sslID,
            MallID: $("#MallID").val(),
            ShopID: shopID,
            IsConsume: $(e).parent().parent().parent().parent().parent().find("input[name='IsConsume']").val() == 1 ? true : false,
            CanApproveReturn: $(e).parent().parent().parent().parent().parent().find("input[name='CanApproveReturn']").val() == 1 ? true : false,
            ContractNo: $(e).parent().parent().parent().parent().parent().find("input[name='ContractNo']").val(),
            Status: status,
            ShowOnShopListSortNum: $(e).parent().parent().parent().parent().parent().find("input[name='ShowOnShopListSortNum']").val(),
            IsMallShop: $(e).parent().parent().parent().parent().parent().find("input[name='IsMallShop']").val() == 1 ? true : false
        };
        //记录当前选择的状态
        $(e).parent().parent().parent().parent().find("input[name='status']").val(status);

        save(postData, true);
    }
    //合同号变更
    var contractNoChange = function (e, sslID, shopID) {

        var postData = {
            SSLID: sslID,
            MallID: $("#MallID").val(),
            ShopID: shopID,
            ContractNo: $(e).val(),
            CanApproveReturn: $(e).parent().parent().find("input[name='CanApproveReturn']").val() == 1 ? true : false,
            IsConsume: $(e).parent().parent().find("input[name='IsConsume']").val() == 1 ? true : false,
            Status: $(e).parent().parent().find("input[name='status']").val(),
            ShowOnShopListSortNum: $(e).parent().parent().find("input[name='ShowOnShopListSortNum']").val(),
            IsMallShop: $(e).parent().parent().find("input[name='IsMallShop']").val() == 1 ? true : false
        };
        //记录当前选择的状态
        $(e).parent().parent().find("input[name='ContractNo']").val($(e).val());

        save(postData, true);
    }

    //消费积分状态变更
    var isConsumeChange = function (e, sslID, shopID, isConsumeStatus) {
        var postData = {
            SSLID: sslID,
            MallID: $("#MallID").val(),
            ShopID: shopID,
            IsConsume: isConsumeStatus == 1 ? true : false,
            ContractNo: $(e).parent().parent().parent().parent().parent().find("input[name='ContractNo']").val(),
            CanApproveReturn: $(e).parent().parent().parent().parent().parent().find("input[name='CanApproveReturn']").val() == 1 ? true : false,
            Status: $(e).parent().parent().parent().parent().parent().find("input[name='status']").val(),
            ShowOnShopListSortNum: $(e).parent().parent().parent().parent().parent().find("input[name='ShowOnShopListSortNum']").val(),
            IsMallShop: $(e).parent().parent().parent().parent().parent().find("input[name='IsMallShop']").val() == 1 ? true : false
        };
        //记录当前选择的状态
        $(e).parent().parent().parent().parent().find("input[name='IsConsume']").val(isConsumeStatus);

        save(postData, true);
    }
    //商场审核退款状态变更
    var canApproveReturnChange = function (e, sslID, shopID, canApproveReturn) {
        var postData = {
            SSLID: sslID,
            MallID: $("#MallID").val(),
            ShopID: shopID,
            IsConsume: $(e).parent().parent().parent().parent().parent().find("input[name='IsConsume']").val() == 1 ? true : false,
            ContractNo: $(e).parent().parent().parent().parent().parent().find("input[name='ContractNo']").val(),
            CanApproveReturn: canApproveReturn == 1 ? true : false,
            Status: $(e).parent().parent().parent().parent().parent().find("input[name='status']").val(),
            ShowOnShopListSortNum: $(e).parent().parent().parent().parent().parent().find("input[name='ShowOnShopListSortNum']").val(),
            IsMallShop: $(e).parent().parent().parent().parent().parent().find("input[name='IsMallShop']").val() == 1 ? true : false
        };
        //记录当前选择的状态
        $(e).parent().parent().parent().parent().find("input[name='CanApproveReturn']").val(canApproveReturn);

        save(postData, true);
    }

    //商场自营商户状态变更
    var isMallShopChange = function (e, sslID, shopID, isMallShop) {

        if (isMallShop == 0 || (isMallShop == 1 && confirm("确定设置该商户为商场自营商户？"))) {
            var postData = {
                SSLID: sslID,
                MallID: $("#MallID").val(),
                ShopID: shopID,
                IsConsume: $(e).parent().parent().parent().parent().parent().find("input[name='IsConsume']").val() == 1 ? true : false,
                ContractNo: $(e).parent().parent().parent().parent().parent().find("input[name='ContractNo']").val(),
                CanApproveReturn: $(e).parent().parent().parent().parent().parent().find("input[name='CanApproveReturn']").val() == 1 ? true : false,
                Status: $(e).parent().parent().parent().parent().parent().find("input[name='status']").val(),
                ShowOnShopListSortNum: $(e).parent().parent().parent().parent().parent().find("input[name='ShowOnShopListSortNum']").val(),
                IsMallShop: isMallShop == 1 ? true : false
            };
            //记录当前选择的状态
            $(e).parent().parent().parent().parent().find("input[name='IsMallShop']").val(isMallShop);

            save(postData, true);
        }
    }

    //排序值变更
    var sortNumChange = function (e, sslID, shopID) {
        var postData = {
            SSLID: sslID,
            MallID: $("#MallID").val(),
            ShopID: shopID,
            ContractNo: $(e).parent().parent().find("input[name='ContractNo']").val(),
            CanApproveReturn: $(e).parent().parent().find("input[name='CanApproveReturn']").val() == 1 ? true : false,
            IsConsume: $(e).parent().parent().find("input[name='IsConsume']").val() == 1 ? true : false,
            Status: $(e).parent().parent().find("input[name='status']").val(),
            ShowOnShopListSortNum: $(e).val(),
            IsMallShop: $(e).parent().parent().find("input[name='IsMallShop']").val() == 1 ? true : false,
        };

        save(postData, false);
    }

    // 弹出选择商户控件
    var initSelShopList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_MP + "SelBusiness/Index?mallId=" + $('#MallID').val(),
            success: function (res) {
                $("#seller_Content").html(res);
                $("#btnConfirmSeller").html("确认入驻");
                $("#btnConfirmSeller").attr("data-dismiss", "");
                App.unblockUI(pageContent);
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    // 弹框选择商户控件确认按钮
    $(document).delegate("#btnConfirmSeller", "click", function () {
        if (seller_shopIdList.length === 0) {
            App.showTips("请选择商户");
            return;
        }
        App.showConfirm({
            msg: "确定为选中的商家开通电商功能？开通前请确保相关协议和进件流程已完成；", yesBtnShow: true,
            yesBtnCallback: function () {
                shopSettleIn();
            },
            cancelBtnShow: true,
            cancelBtnCallback: function () {
            }
        })

    })
    //入驻
    var shopSettleIn = function () {
        var postData = {
            MallId: $('#MallID').val(),
            ShopIds: seller_shopIdList
        };
        $.post("/MallShop/ShopSettleIn", postData, function (res) {
            if (res.Code === 1) {
                App.showTips("入驻成功");
                $.each(seller_shopIdList, function (index, e) {
                    seller_not_shopIdList.push(parseInt(e));
                })
                seller_shopIdList = [];
                getShowShopList(1);
                $('#seller_Modal').modal('hide');
            } else {
                App.showTips("入驻失败:" + res.Message);
            }
        });
    }

    //获取已经存在的shop 
    var getShops = function () {
        $.post("/MallShop/GetECShops?MallId=" + $("#MallID").val(), null, function (res) {
            if (!!res.model) {
                $.each(res.model, function (index, e) {
                    seller_not_shopIdList.push(e.ShopID)
                })
            }
        });
    }

    //商场统一抽佣比例输入框值变化时
    var mallBrokerageScaleInputChange = function (val) {
        var oldVal = $("#OldMallBrokerageScale").val();
        if (oldVal != val) {
            //这里不用$("#MallBrokerageTip").modal('show');是因为该方法会默认加上padding样式
            $("#MallBrokerageTip").attr("style", "display:block;");
        } else {
            $("#MallBrokerageTip").attr("style", "display:none;");
        }
    }

    var setModalValue = function (shopID, mallBrokerageScale) {
        $("#brokerageScale").val(mallBrokerageScale);
        $("#ShopID").val(shopID);
    }

    //修改商场抽佣比例
    var brokerageScaleClick = function () {
        var postData = {
            MallID: $('#MallID').val(),
            ShopID: $("#ShopID").val(),
            MallBrokerageScale: $("#brokerageScale").val()
        };

        //商场统一抽佣比例必须是0到30的整数
        if (isNaN(postData.MallBrokerageScale) ||
            postData.MallBrokerageScale < 0 ||
            postData.MallBrokerageScale > 30 || 
            Math.floor(postData.MallBrokerageScale * 1000) != postData.MallBrokerageScale * 1000) {
            App.showTips("抽佣比例必须是0到30的数，仅保留两位小数", 2500);
            return;
        }

        $.post("/ShopConfig/UpdateMallBrokerageScale", postData, function (res) {
            if (res.Code === 1) {
                App.showTips("修改成功");
                getShowShopList(1);
                $('#updateScale').modal('hide');
            } else {
                App.showTips("修改失败:" + res.Message);
            }
        });
    }

    var updProductChangeOnSale = function (mallid, shopid, isProductChangeOnSale) {
        var postData = {
            MallId: mallid,
            ShopId: shopid,
            isProductChangeOnSale
        };
        $.post("/ShopConfig/UpdProductChangeOnSale", postData, function (res) {
            if (res.Code === 1) {
                App.showTips("操作成功");
                getShowShopList(_pageIndex);
            } else {
                App.showTips("操作失败:" + res.Message);
            }
        });
    }

    var _shopId = 0;
    var selctQwKf = function (mallId, shopId, kfId) {
        if (!kfId) { kfId = 0; }
        _shopId = shopId;
        initQyKfWxUtil(mallId, shopId, kfId, function (id) {
            updQwKf(mallId, _shopId, id)
        })
    }

    //更新企微客服开启状态
    var updKfStatus = function (mallid, shopid, isOpen) {
        var postData = {
            MallId: mallid,
            ShopId: shopid,
            IsOpen: isOpen
        };
        $.post("/ShopConfig/UpdQwKfStatus", postData, function (res) {
            if (res.Code === 1) {
                App.showTips("操作成功");
                getShowShopList(_pageIndex);
            } else {
                App.showTips("操作失败:" + res.Message);
            }
        });
    }
    //更新企微客服
    var updQwKf = function (mallid, shopid, qwkfid) {
        var postData = {
            MallId: mallid,
            ShopId: shopid,
            QwKfID: qwkfid
        };
        $.post("/ShopConfig/UpdQwKfID", postData, function (res) {
            if (res.Code === 1) {
                App.showTips("操作成功");
                getShowShopList(_pageIndex);
            } else {
                App.showTips("操作失败:" + res.Message);
            }
        });
    }

    var getFloors = function () {
        $.ajax({
            type: "POST",
            url: "/MallConfig/GetMallFloors?mallID=" + Menu.mallID,
            data: {},
            success: function (res) {
                for (var i = 0; i < res.Data.length; i++) {
                    var floor = res.Data[i];
                    $("#floor").append('<option value="' + floor + '">' + floor + '</option>');
                }
            },
            error: function (res) {
            }
        });
    }



    /** 微信物流助手 */
    var configExpressData = {
        mallId: 0,
        shopId: 0,
        wxExpressType: 1,
        deliveryIdList: [],
    };
    var configExpress = function (mallid, shopid, type, deliveryIdList) {
        configExpressData.mallId = mallid;
        configExpressData.shopId = shopid;
        configExpressData.wxExpressType = type == 0 ? 1 : type;
        $("input[type='radio'][name='WxExpressType'][value='" + configExpressData.wxExpressType + "']").attr("checked", true);
        configExpressData.deliveryIdList = deliveryIdList || [];
        getExpressCompany();
        $("#wxExpressID").modal("show");

    }
    var expressList = [];
    var getExpressHtml = function (type) {
        if (type == 1) {
            var str = "";
            for (var i = 0; i < expressList.length; i++) {
                var checked = "";
                if (configExpressData.deliveryIdList.indexOf(expressList[i].DeliveryID) > -1) {
                    checked = "checked"
                }
                str += " <label class=\"checkbox - inline\"><input " + checked + " type=\"checkbox\" name=\"deliveryId\"  value=\"" + expressList[i].DeliveryID + "\" autocomplete=\"off\">" + expressList[i].DeliveryName + " </label>";
            }
            $("#select_Delivery .checkbox-list").html(str);
        } else {
            $("#select_Delivery .checkbox-list").html("<span style=\"margin: 10px; color: #888;\">由商户单独签约物流公司，商场无需跟商户单独结算</span>");
        }
    }
    var selectWxExpressType = function (type) {
        configExpressData.wxExpressType = type;
        getExpressHtml(configExpressData.wxExpressType);
    }
    var getExpressCompany = function () {
        $.post("/WxMiniExpressConfig/GetList",
            {
                mallId: configExpressData.mallId,
                shopId: 0,
                pageIndex: 1,
                pageSize: 100,
            }
            , function (res) {
                if (res.Code == 1) {
                    expressList = res.Data;
                    getExpressHtml(configExpressData.wxExpressType);
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
            })
    }


    var updExpressStatus = function (mallid, shopid, isOpen) {
        var postData = {
            MallId: mallid,
            ShopId: shopid,
            IsOpen: isOpen
        };
        $.post("/ShopConfig/UpdWxExpressStatus", postData, function (res) {
            if (res.Code === 1) {
                App.showTips("操作成功");
                getShowShopList(_pageIndex);
            } else {
                App.showTips("操作失败:" + res.Message);
            }
        });
    }

    var updWxExpressConfig = function () {
        configExpressData.deliveryIdList = $("input[type='checkbox'][name='deliveryId']:checked").val();
        $.post("/ShopConfig/UpdWxExpressConfig", configExpressData, function (res) {
            if (res.Code === 1) {
                App.showTips("操作成功");
                getShowShopList(_pageIndex);
            } else {
                App.showTips("操作失败:" + res.Message);
            }
        });
    }

    /** 微信物流助手 */

    var shoplist = {
        save: save,
        init: init,
        getShowShopList: getShowShopList,
        listPageChange: listPageChange,
        statusChange: statusChange,
        sortNumChange: sortNumChange,
        isConsumeChange: isConsumeChange,
        canApproveReturnChange: canApproveReturnChange,
        contractNoChange: contractNoChange,
        isMallShopChange: isMallShopChange,
        excelData: excelData,
        mallBrokerageScaleInputChange: mallBrokerageScaleInputChange,
        brokerageScaleClick: brokerageScaleClick,
        setModalValue: setModalValue,
        updProductChangeOnSale: updProductChangeOnSale,
        selctQwKf: selctQwKf,
        updKfStatus: updKfStatus,
        configExpress: configExpress,
        updExpressStatus: updExpressStatus,
        updWxExpressConfig: updWxExpressConfig,
        selectWxExpressType: selectWxExpressType,

        checkboxAll: checkboxAll,
        checkboxOne: checkboxOne,

        batchSettings: batchSettings,
        batchUpdate: batchUpdate
    };

    window.shoplist = shoplist;
})();