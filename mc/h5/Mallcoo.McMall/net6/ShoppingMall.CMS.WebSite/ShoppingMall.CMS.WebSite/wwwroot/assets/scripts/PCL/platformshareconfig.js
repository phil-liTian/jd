

// 返回选择的商家ID
var seller_shopIdList = [];
// 控件不显示的商家ID
var seller_not_shopIdList = [];
// 已选中的商家ID
var seller_shopIdListd = [];
// 因为 seller_shopIdList 和 busine_lastEditData 是控件定义好的变量，该页面有多个相同控件，所以需要数组来暂存这两个值。
var seller_shopIdListArray = [[]];

//VOP类型的渠道，不支持选择商户
var sourceType_NotSupportSelectShop = 6;
//VOP类型渠道
var sourceType_VOP = 6;



(function () {

    var init = function () {
        getConfigList(0);

        $("#shopSelect").click(function () {
            var mallID = $("#MallID").val();
            var id = $("#ConfigID").val();

            if (mallID > 0) {
                // 获取不属于电商的商户Id
                getNotShopIds(mallID, id);
            } else {
                App.showTips('请先选择商场');
            }
        });
        if (groupId > 0) {
            //选择商场绑定变更事件
            $("#MallID").on("change", function () {
                getSharePayAccountByMall();
            });
        }
    };

    // 查询
    $("#btnSearch").click(function () {
        getConfigList(0);
    });

    // 编辑
    var showEdit = function (config) {
        $("#ConfigID").val(config.ID);
        $("#MallID").val(config.MallID).select2();
        $("#ChannelID").val(config.ProductChannelID).select2();
        $("#BrokerageScale").val(config.BrokerageScale);
        $("#oldMchId").val(config.MchID);

        $.uniform.update($("input[name='accountType'][value=" + config.AccountType + "]").attr("checked", true));
        $.uniform.update();

        doChecked("OpenBudgetControl", config.OpenBudgetControl);

        seller_shopIdList = config.ShopIDList == null ? [] : config.ShopIDList;

        //更新已选择的商户数量
        $("#selectedShopCount").text(seller_shopIdList.length);
        displayShopInfo();
        changePType(config.AccountType);

        //预算控制按钮的显示和隐藏
        budgetControlDiv();

        if (groupId > 0) {
            getSharePayAccountByMall();
        }

        $("#div_AddConfig").modal('show');
    };

    //预算控制按钮的显示和隐藏
    var budgetControlDiv = function () {
        var channelSourceType = $("#ChannelID").find('option:selected').attr("sourcetype");
        if ($("#vopChannel").val() == channelSourceType || $("#fuluChannel").val()) {
            $("#div_BudgetControl").show();
        }
        else {
            $("#div_BudgetControl").hide();
            doChecked("OpenBudgetControl", false);
        }
    }

    var getConfigList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            GroupID: groupId,
            MallID: $("#Search_MallID").val(),
            MallName: $("#Search_MallName").val(),
            ShopName: $("#Search_ShopName").val(),
            ProductChannelID: $("#Search_ChannelID").val()
        };
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        _pageIndex = postData.PageIndex;
        var url = "/PCL/PlatformShareConfig/ConfigListPage";
        if (isGroup) {
            url = "/PCL/PlatformShareConfig/ConfigListPageForGroup";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    // 新增
    $("#addConfig").click(function () {
        $("#ConfigID").val(0);
        $("#MallID").val(0).select2();
        $("#ChannelID").val(0).select2();
        $("#BrokerageScale").val('');
        $("#span_mainName").html("平台");
        doChecked("OpenBudgetControl", false);

        $("#mchId").empty();
        $("#oldMchId").val("");

        //更新已选择的商户数量
        $("#selectedShopCount").text(0);

        seller_shopIdList = [];

        $("#div_AddConfig").modal('show');
    });

    // 获取不属于电商的商户Id
    var getNotShopIds = function (mallID, id) {
        $.ajax({
            type: "POST",
            url: "/PCL/PlatformShareConfig/GetNotShopIdList?mallId=" + mallID + "&id=" + id,
            success: function (res) {
                if (res.Code == 1) {
                    seller_not_shopIdList = res.Data;

                    // 弹出选择商户控件
                    initSelShopList(mallID);
                }
            },
            error: function (res) {
                App.showTips('加载数据失败!');
            }
        });
    };

    // 弹出选择商户控件
    var initSelShopList = function (mallID) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_MP + "SelBusiness/Index?mallId=" + mallID,
            success: function (res) {
                $("#seller_Content").html(res);
                $("#btnConfirmSeller").html("确认");
                $("#btnConfirmSeller").attr("data-dismiss", "");
                App.unblockUI(pageContent);
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    };

    // 监听商品渠道选中值
    $("#ChannelID").on('change', function () {
        displayShopInfo();
    });

    var displayShopInfo = function () {
        var sourceType = $("#ChannelID").find("option:selected").attr("sourcetype");

        if (sourceType == sourceType_NotSupportSelectShop) {
            // 不支持选择商户
            $("#DisplayShopInfo").hide();
        } else {
            $("#DisplayShopInfo").show();
        }

        //分账比例主体名称修改
        mainNameUpdate();

        //预算控制按钮的显示和隐藏
        budgetControlDiv();
    };

    // 弹框选择商户控件确认按钮
    $(document).delegate("#btnConfirmSeller", "click", function () {
        if (seller_shopIdList.length === 0) {
            App.showTips("请选择商户");
            return;
        }
        if (seller_shopIdList.length > 1) {
            App.showTips("您最多只能选择 1 个商户");
            return;
        }


        $("#selectedShopCount").text(seller_shopIdList.length);
        $('#seller_Modal').modal('hide');
    })

    // 新增/编辑 提交
    $("#btn_updateConfig").click(function () {
        var postData = {
            ID: $("#ConfigID").val(),
            MallID: $("#MallID").val(),
            GroupID: groupId,
            MallName: $("#MallID").find("option:selected").attr("mallname"),
            ShopIDList: seller_shopIdList,
            AccountType: $('input[name="accountType"]:checked').val(),
            MchID: $("#mchId").val(),
            MchName: $('#mchId option:selected').attr('data-name'),
            ProductChannelID: $("#ChannelID").val(),
            BrokerageScale: $("#BrokerageScale").val(),
            OpenBudgetControl: $("#OpenBudgetControl").prop("checked")
        };

        if (postData.ProductChannelID == 0) {
            App.showTips("请选择商品渠道");
            return;
        }
        //分账比例主体名称修改
        mainNameUpdate();

        if (postData.MallID == 0) {
            App.showTips("请选择商场");
            return;
        }

        var sourceType = $("#ChannelID").find("option:selected").attr("sourcetype");
        if (sourceType != sourceType_NotSupportSelectShop) {
            if (postData.ShopIDList == null || postData.ShopIDList.length == 0) {
                if (groupId <= 0) {
                    App.showTips("请选择商户");
                    return;
                }
            }
        }
        if (groupId > 0) {
            if ($("#mchId").val() == null) {
                App.showTips("请选择收款商户号");
                return;
            }
        }
        if (postData.BrokerageScale == '') {
            App.showTips(groupId > 0 ? "请输入商场抽佣比例" : "请输入平台分账比例");
            return;
        }
        if (postData.BrokerageScale < 0 || postData.BrokerageScale > 30) {
            App.showTips(groupId > 0 ? "商场抽佣比例必须是0到30的整数" : "平台分账比例必须是0到30的整数");
            return;
        }
        var url = "/PCL/PlatformShareConfig/UpdateConfig";
        if (isGroup) {
            url = "/PCL/PlatformShareConfig/UpdateConfigForGroup";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("新增/编辑成功");
                    $("#div_AddConfig").modal('hide');
                    getConfigList(0);
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });

    //获取指定商场对应的收款方信息
    var getSharePayAccountByMall = function () {
        $("#mchId").empty();

        var mallID = $("#MallID").val();
        if (mallID <= 0) {
            return;
        }
        $.ajax({
            type: "POST",
            data: null,
            url: "/PCL/PlatformShareConfig/GetSharePayAccountByMall?mallID=" + mallID + "&mgroupId=" + groupId,
            success: function (res) {

                if (res != null && res.length > 0) {
                    for (var t = 0; t < res.length; t++) {
                        var select = "";
                        if (res[t].MchId == $("#oldMchId").val()) {
                            select = "selected";
                        }
                        $("#mchId").append("<option " + select + " value=" + res[t].MchId + " data-name=" + res[t].Name + ">" + res[t].MchId + "[" + res[t].Name + "]" + "[" + res[t].AccountTypeDesc + "]" + "<\/option>");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //分账比例主体名称修改
    var mainNameUpdate = function () {
        var sourceType = $("#ChannelID").find("option:selected").attr("sourcetype");
        if (sourceType == sourceType_VOP) {
            $("#span_mainName").html("商场");
        }
        else {
            $("#span_mainName").html("平台");
        }
    }

    //操作多选框
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    };

    var changeStatusConfirm = function (mallId, channelId, type) {
        var msg = "是否确认禁用？";
        if (type == 1) {
            msg = "是否确认启用？";
        }
        App.showConfirm({
            msg: msg, yesBtnShow: true, yesBtnCallback: function () {
                changeStatus(mallId, channelId, type)
            }, cancelBtnShow: true
        })
    }

    //更新状态 1 启用  2 禁用
    var changeStatus = function (mallId, channelId, type) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var url = "/PCL/PlatformShareConfig/";
        if (type == 1) {
            url += "ConfigEnableForGroup";
        } else {
            url += "ConfigDisEnableForGroup";
        }
        $.ajax({
            type: "POST",
            data: {
                mallId,
                channelId,
                groupId
            },
            url: url,
            success: function (res) {

                if (res.Code != 1) {
                    App.showTips("操作失败：" + res.Message)
                    return;
                }
                App.showTips("操作成功")
                App.unblockUI(pageContent);
                getConfigList(0);
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var configlist = {
        init: init,
        getConfigList: getConfigList,
        showEdit: showEdit,
        changeStatusConfirm: changeStatusConfirm
    };

    var changePType = function (type) {
        if (type == 1) {
            $("#mchId").show();
            $("#shopSelect").hide();
        } else if (type == 2) {
            $("#mchId").hide();
            $("#shopSelect").show();
        }
    }
    window.configlist = configlist;
    window.changePType = changePType;
})();