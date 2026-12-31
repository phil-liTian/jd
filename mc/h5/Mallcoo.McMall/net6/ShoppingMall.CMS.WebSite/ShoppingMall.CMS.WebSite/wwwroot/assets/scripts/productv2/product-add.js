
function clearTime(obj) {
    $(obj).val("")
}
$(document).ready(function () {
    initVideo();
    handleUploadify();
    IsPcl = $("#IsPCL").val();

    //绑定规格值相关的值变更事件
    bindChangeEvent();

    //进入新增页面时，设置默认选中的渠道对应的物流
    chosenChannel();

    //选择 商品分类
    bindOpenCategory();

    //绑定运费模板值变更事件
    deliverTemplateChange();

    //自动隐藏或展示“支持用户预约配送时间”开关
    showHideIsSBDTime();

    $("#PickUpConfigDiv #timeType").change(function () {
        $("#PickUpConfigDiv #time").val("");
    })
    $("input[type=radio][name=QtyLimitType]").change(function () {
        if (this.value == 1) {
            $(".totalLimit").show();
            $(".periodLimit").hide();
        } else {
            $(".totalLimit").hide();
            $(".periodLimit").show();
        }
    })
    var productPrepaidType = $("input[name='ProductPrepaidType']:checked").val();

    //电子券商品
    if (productPrepaidType == 2) {
        showCouponProduct();
    }
    $("#submit-confirm").click(function () {
        Add();
    })
    $("#product-save-submit").click(function () {
        Add();
    })
});


function getData() {
    var data = $("#form1").ToMVCData();
    data.CustomerCategoryID = seller_CategoryIdList;
    data.QtyLimit = $("#QtyLimit" + data.QtyLimitType).val();
    data.OpenedPreSaleCount = $("#ckbIsPreSaleCount").is(':checked');
    data.IsFullScreen = $("#ckbIsFullScreen").is(':checked');
    data.CloseShare = $("#ckbCloseShare").is(':checked');
    data.OnlyLiveBroadcast = $("#ckbOnlyLiveBroadcast").is(':checked');
    var val = parseInt($("input[type='radio'][name='PickUpType']:checked").val());
    if (val == 2) {
        data.TimeType = 3;
    } else if (val == 3) {
        if (data.TimeType == 1) {
            data.TimeType = 4;
        } else {
            data.TimeType = 5;
        }
    }
    if (data.TimeType == 3) {
        data.overDueType = $("#pickUpType-2 #overDueType").val()
    } else {
        data.overDueType = $("#pickUpType-1 #overDueType").val()
    }
    var isPCL = $("#IsPCL").val();
    if (isPCL != 1) {
        data.ProductSource = 1;//表示商户自建产品

    } else if (isPCL == 1) {
        data.ProductSource = 4;//表示新增产品
    }
    if (isGroup) {
        data.ProductSource = 5;//集团商品
    }

    //如果是京东国际的，则将第三方渠道赋值为京东国际
    var sourceType = $('#ChannelID option:selected').data("sourcetype");
    if (sourceType == $("#ProductSource3TP_JDInternational").val()) {
        data.ProductSource3TP = sourceType;
    }

    if (!$('.isUpImg input').prop('checked') && $('.isUpImg input').length > 0 && guige.length > 0) {
        for (var key in guige[0].option) {
            if (guige[0].option[key].img) {
                guige[0].option[key].img = '';
            }
        }
    }

    //规格值检查
    if (!guigeSaveCheck()) { return null; }

    data.GuiGes = JSON.stringify(guige);
    data.GuiGeDatas = JSON.stringify(guigeData);
    data.Content = window.filterXSSVal($("#Content").val());

    //自提点
    if (data.ProductPrepaidType == 2) {
        data.ProductPlatform = $("select[name='ProductPlatform_1']").val()
        data.storePickUpConfigID = $("#CouponDeliveryPortletBody #storePickUpConfigIDforCoupon").val();
    }
    else {
        data.storePickUpConfigID = $("#CommonDeliveryPortletBody #storePickUpConfigID").val();
    }
    data.PickUpConfigIDList = selectPickUpIDList;
    data.CategoryIdList = $("#takeOutCategorySelect").val();
    data.ThirdSkuList = thirdSku;
    if (isPCL == 1) {
        data.OpenServiceLabel = false;

    } else if ($('#ckbServiceTag').length > 0) {
        data.OpenServiceLabel = $('#ckbServiceTag').bootstrapSwitch("state");
        if (data.OpenServiceLabel) {
            data.ServiceLabelIds = $('input[name="ServiceLabelIds"]:checked').map(function () { return this.value; }).get();
        }
    }
    data.RechargeAccountTypeList = $('input[type="checkbox"][name="RechargeAccountType"]:checked').map(function () {
        return $(this).val();
    }).get();

    //--抖音码---
    data.TiktokShopIdList = seller_shopIdList;
    data.TiktokCodeTimeType = $("input[name='TiktokProductTime'][type='radio']:checked").val();
    data.TiktokCodeSTime = $("#tiktokStartTime").val();
    data.TiktokCodeETime = $("#tiktokEndTime").val();
    data.TiktokCodeValidDay = $("#div_selecinputbox_Effective .showoption").attr("data-value");
    //--抖音码---
    return data;
}

//提交数据
function Add() {
    var data = getData();
    if (data == null) {
        return;
    }
    var isPCL = $("#IsPCL").val();
    var pageContent = $('#form1');
    App.blockUI(pageContent, false);
    var url = "/ShopProduct/AddUpdate";
    if (isPCL == 1) {
        url = "/ShopProduct/AddUpdatePCL";
    }
    if (isDouYin == "True") {
        url = "/ShopProduct/AddUpdateDY";
    }
    if (isGroup) {
        url = "/PCL/ShopProduct/AddUpdateGroup";
    }
    if (flag) {
        flag = false;
        $.ajax({
            type: "post",
            url: urlChange(url),
            data: data,
            traditional: false,
            success: function (result) {
                App.unblockUI(pageContent);
                if (typeof result == "object") {
                    if (result.AlertMessage) {
                        App.showTips(result.AlertMessage, 2500);
                    } else {
                        App.showTips("添加成功",
                            2500,
                            function () {
                                location.reload();
                            });
                    }
                    flag = true;
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                flag = true;
            }
        });
    }
    return false;
}