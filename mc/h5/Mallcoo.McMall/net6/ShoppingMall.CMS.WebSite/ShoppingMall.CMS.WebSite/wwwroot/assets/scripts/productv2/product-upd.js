

$(document).ready(function () {
    initVideo();
    $("#submit-confirm").click(function () {
        Update();
    })
    $("#product-save-submit").click(function () {
        Update();
    })
    var pickUpConfigList = $("#pickUpConfigList").val();
    if (!pickUpConfigList) {
        selectPickUpIDList = [];
    } else {
        selectPickUpIDList = JSON.parse(pickUpConfigList);
    }
    initPickUpSelecData();
    GoodVideo.setVideoValue($("#img_video"), videoStr);
    GoodPhoto.setPhotoValue($("#img_SharePhoto"), { Photo: sharePhoet, PhotoWidth: 500, PhotoHeight: 400 });
    guige = $("#guigeInput").val();
    guigeData = $("#guigeDataInput").val();

    guige = jQuery.parseJSON(guige);
    guigeData = jQuery.parseJSON(guigeData);
    $("#guigeInput").val("");
    $("#guigeDataInput").val("");

    seller_CategoryIdList = jQuery.parseJSON(seller_CategoryIdList);
    $(".has-Cate-Business-Select-Num").html(seller_CategoryIdList.length);


    IsPcl = $("#IsPCL").val();


    if (guige.length > 0) {
        pushGuigeData();
        $itemTools.hide();
    } else {
        $itemTools.show();
        pageType = 0;
        guigeData = [];
    }

    //电子卡券商品

    if (productPType == 2) {
        showCouponProduct();
    }

    //View模式
    var isViewMode = $("#IsViewMode").val();
    if (isViewMode == 1) {
        $('input').attr("disabled", true);
        $itemTools.remove();
        $(".couponSpecNode .addCouponBtn").hide();//View模式，隐藏添加券、删除券按钮
        $(".couponSpecNode .delCouponBtn").hide();
    } else if (isHideUpdCoupon) {//上架过不可以修改券
        $(".couponSpecNode .addCouponBtn").hide();
        $(".couponSpecNode .delCouponBtn").hide();
    }

    //复制模式
    if (isCopyMode == 1) {
        //$itemTools.show();
        isToolsArea();
        pageType = 0;
    }

    handleUploadify();

    ////设置上下限时间区间
    //laydate.render({
    //    elem: '#PutawayStartTime',
    //    type: 'datetime',
    //    min: getDateFormat(new Date())
    //});

    //laydate.render({
    //    elem: '#PutawayEndTime',
    //    type: 'datetime',
    //    min: getDateFormat(new Date())
    //});
    //laydate.render({
    //    elem: '#BeginTime'
    //    , type: 'datetime'

    //});
    //laydate.render({
    //    elem: '#EndTime'
    //    , type: 'datetime'

    //});
    //var Startdate =
    //    new Date('@Html.Raw(Model.ProductOneDomain.Product.PutawayStartTime.ToString(" yyyy-MM-dd HH:mm:ss"))');
    //var Enddate =
    //    new Date('@Html.Raw(Model.ProductOneDomain.Product.PutawayEndTime.ToString(" yyyy-MM-dd HH:mm:ss"))');

    //if (Startdate != 'Invalid Date')
    //    laydate.render({
    //        elem: '#PutawayStartTime',
    //        value: getDateFormat(Startdate)
    //    });

    //if (Enddate != 'Invalid Date')
    //    laydate.render({
    //        elem: '#PutawayEndTime',
    //        value: getDateFormat(Enddate)
    //    });

    //绑定规格值相关的值变更事件
    bindChangeEvent();

    //选择 商品分类
    bindOpenCategory();

    //隐藏添加规格值按钮
    if (isThirdPartyProduct == 'True') {
        hideAddGuigeWraper();
    }
    if (isThirdPartyProduct == 'True') {
        hideBatchSetPriceAndStoreCount();
    }
    //昂捷放开商品规格值新增
    if (isThirdPartyProduct == 'True' && isRMIS != 'True') {
        setAttrToReadOnly();
    }

    //@*var desc = '@Html.Raw(Json.Encode(Model.ProductOneDomain.ProductDesc.Desc.ToString()))';

    ////获取desc中引用的样式文件
    //loadStyles(desc);* @


    //绑定运费模板值变更事件
    deliverTemplateChange();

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
    changePType($("input[type='radio'][name='ProductPrepaidType']:checked").val());
});
var flag = true;
var newShow = false;

function getData() {
    var data = $("#form1").ToMVCData();
    data.CustomerCategoryID = seller_CategoryIdList;
    data.QtyLimit = $("#QtyLimit" + data.QtyLimitType).val();
    data.OpenedPreSaleCount = $("#ckbIsPreSaleCount").is(':checked');
    data.IsFullScreen = $("#ckbIsFullScreen").is(':checked');
    data.CloseShare = $("#ckbCloseShare").is(':checked');
    data.OnlyLiveBroadcast = $("#ckbOnlyLiveBroadcast").is(':checked');
    data.TiktokProductType = $("input[type='radio'][name='TiktokProductType']:checked").val();
    data.RechargeAccountTypeList = $('input[type="checkbox"][name="RechargeAccountType"]:checked').map(function () {
        return $(this).val();
    }).get();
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
    var isPCL = $("#IsPCL").val();

    data.Code = $("#Code").val();

    if (isPCL != 1) {
        data.ProductSource = 1; //商场自建
    } else if (isPCL == 1) {
        data.ProductSource = 4; //表示新增产品
    }
    if (isGroup) {
        data.ProductSource = 5;//集团商品
    }
    if (data.TimeType == 3) {
        data.overDueType = $("#pickUpType-2 #overDueType").val()
    } else {
        data.overDueType = $("#pickUpType-1 #overDueType").val()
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

    //自提点
    if (productPType == 2) {
        data.ProductPlatform = $("select[name='ProductPlatform_1']").val()
        data.storePickUpConfigID = $("#CouponDeliveryPortletBody #storePickUpConfigIDforCoupon").val();
    }
    else {
        data.storePickUpConfigID = $("#CommonDeliveryPortletBody #storePickUpConfigID").val()
    }
    data.Content = window.filterXSSVal(data.Content);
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


    //--抖音码---
    data.TiktokShopIdList = seller_shopIdList;
    data.TiktokCodeTimeType = $("input[name='TiktokProductTime'][type='radio']:checked").val();
    data.TiktokCodeSTime = $("#tiktokStartTime").val();
    data.TiktokCodeETime = $("#tiktokEndTime").val();
    data.TiktokCodeValidDay = $("#div_selecinputbox_Effective .showoption").attr("data-value");
    //--抖音码---
    return data;
}

function Update() {
    if (pageType == 0 && guige.length > 0 && isCopyMode != 1) {
        if (confirm("是否将无规格的商品转换为有规格的商品,转换后不可反向操作!") == false) {
            return false;
        }
    }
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
                        App.showTips(isCopyMode == 1 ? "复制成功" : "编辑成功",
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