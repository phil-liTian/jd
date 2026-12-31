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
        $("#mchId").val(config.MchID);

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
            MallID: $("#Search_MallID").val(),
            MallName: $("#Search_MallName").val(),
            ShopName: $("#Search_ShopName").val(),
            ProductChannelID: $("#Search_ChannelID").val()
        };
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        _pageIndex = postData.PageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PCL/PlatformShareConfig/ConfigListPage",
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
            MallName: $("#MallID").find("option:selected").attr("mallname"),
            ShopIDList: seller_shopIdList,
            AccountType: $('input[name="accountType"]:checked').val(),
            MchID: $("#mchId").val(),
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
                App.showTips("请选择商户");
                return;
            }
        }

        if (postData.BrokerageScale == '') {
            App.showTips("请输入平台分账比例");
            return;
        }
        if (postData.BrokerageScale < 0 || postData.BrokerageScale > 30) {
            App.showTips("平台分账比例必须是0到30的整数");
            return;
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PCL/PlatformShareConfig/UpdateConfig",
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

    var configlist = {
        init: init,
        getConfigList: getConfigList,
        showEdit: showEdit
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