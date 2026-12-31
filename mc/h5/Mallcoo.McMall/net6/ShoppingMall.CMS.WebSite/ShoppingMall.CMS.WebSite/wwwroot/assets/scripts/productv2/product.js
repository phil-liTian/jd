//保存数据前的商品规格保存
function guigeSaveCheck() {
    if (!guige || guige.length == 0) {
        App.showTips("请设置商品规格");
        return false;
    }
    for (var key in guige) {
        if (!guige[key].option || guige[key].option.length == 0) {
            App.showTips("请给“" + guige[key].select + "”设置规格值");
            return false;
        }
    }
    return true;
}

//打开 商品分类 选择弹窗
var seller_CategoryIdList = [];
function bindOpenCategory() {
    $(document).delegate("#seller_Choose", "click", function () {
        var pageContent = $("#seller_Choose");
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: urlChange("/CustomerCategory/CustomerControl?mallID=" + $("#MallID").val()),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    });
}

//绑定规格值相关的值变更事件
function bindChangeEvent() {
    //规格“总价”和“需支付”文本框内容变更事件
    $(document).delegate("input[name='price']", "change",
        function () {
            convertToBonus(this);
        }
    );
    $(document).delegate("input[name='sumPrice']", "change",
        function () {
            converyToNoBonus(this);
        }
    );
}

//自动选中渠道对应的物流模板
function chosenChannel() {
    //不同第三方渠道，在页面上 展示/隐藏 不一样的元素
    var sourceType = $('#ChannelID option:selected').data("sourcetype");
    if (sourceType == $("#ProductSource3TP_JDInternational").val()) {
        $("#div_WarehouseCode").show();
    }
    else {
        $("#div_WarehouseCode").hide();
    }

    var dtID = $('#ChannelID option:selected').data("dtid");
    if (!dtID || dtID <= 0) { return; }



    $("select[name='DeliverTemplateID'] option").each(function () {
        //遍历所有option  
        var value = $(this).val();   //获取option值   
        if (dtID == value) {
            $("select[name='DeliverTemplateID']").val(dtID);
            return false;
        }
    });
}

//自动隐藏或展示“支持用户预约配送时间”开关
function showHideIsSBDTime() {
    //运送方式选择了“物流”且选择了京东的物流模板
    var jdsend = $('#DeliverType2').prop('checked') && $("select[name='DeliverTemplateID'] option:selected").data("jdsend");
    if (jdsend) {
        $("#div_IsSBDTime").show();
    }
    else {
        $("#div_IsSBDTime").hide();
        //将开关置为关闭
        if (JSON.parse($("#IsSBDTime").val())) {
            $("#ckbIsSBDTime").trigger("click");
        }
    }
}

//绑定运费模板值变更事件
function deliverTemplateChange() {
    $(document).delegate("select[name='DeliverTemplateID']", "change", function () {
        //自动隐藏或展示“支持用户预约配送时间”开关
        showHideIsSBDTime();
    });
}

function GoNext(i) {
    if (i <= 5) {
        var currentSelImg = $('#imgPhoto' + i).attr("src");
        var currentSelPho = $('#Photo' + i).val();
        var next = i + 1;
        $('#imgPhoto' + i).attr("src", ($('#imgPhoto' + next).attr("src")));
        $('#Photo' + i).val($('#Photo' + next).val());
        $('#imgPhoto' + next).attr("src", currentSelImg);
        $('#Photo' + next).val(currentSelPho);
    }
}

function GoBack(i) {
    if (i > 1) {
        var currentSelImg = $('#imgPhoto' + i).attr("src");
        var currentSelPho = $('#Photo' + i).val();
        var back = i - 1;
        $('#imgPhoto' + i).attr("src", ($('#imgPhoto' + back).attr("src")));
        $('#Photo' + i).val($('#Photo' + back).val());
        $('#imgPhoto' + back).attr("src", currentSelImg);
        $('#Photo' + back).val(currentSelPho);
    }
}

function AddPicture() {
    for (var i = 2; i <= 5; i++) {
        var pic = $("#pic" + i).is(":visible");
        if (pic == false) {
            $("#pic" + i).show();
            return false;
        }
    }
    App.showTips('最多只能5张图片');
    return false;
}

//根据运送方式 展示/隐藏 运费模板下拉框
function ShowDeliverTemplate(obj) {
    //if ($(obj).val() == 2) {
    if ($(obj).is(':checked')) {
        $("#DeliverTemplateDiv").show();
    }
    else {
        $("#DeliverTemplateDiv").hide();
    }
    //自动隐藏或展示“支持用户预约配送时间”开关
    showHideIsSBDTime();
}

function ShowPickUpTemplate(obj) {
    if ($(obj).is(':checked')) {
        $("#PickUpConfigDiv").show();
    }
    else {
        $("#PickUpConfigDiv").hide();
    }
}

function ClearStartTime() {
    $("#PutawayStartTime").val("");
}

function ClearEndTime() {
    $("#PutawayEndTime").val("");
}

//切换商品类型
function changePType(type) {
    $(".item-table td .txtMarketPrice").html("划线价");
    if (type == 2) {
        showCouponProduct();
    }
    else if (type == 3) {
        if ($("input[name='ProductPrepaidType']:checked").val() == 3) {
            showVirtualProduct();
        }
    }
    else if (type == 4) {
        showTakeOutProduct();
    }
    else {
        hideCouponProduct();
    }

}

//电子卡券时的显示
function showCouponProduct() {
    $("#HasCustomClearRow").hide(); //清关信息 区域隐藏
    $("#div_Platform_Limit").hide(); //充值手机号限制 区域隐藏
    $("#div_Packing_fee").hide(); //包装费
    $("#CommonDeliveryPortletBody").hide();//物流服务 区域隐藏
    var couponType = $("select[name='ProductPlatform_1']").val();
    if (couponType == 20) {
        $("#CouponSelectPortletBody").hide();//卡券选择 区域显示
        $("#TiktokPartBody").show();//抖音商品时效
        tiktokTimeChg();
    } else {
        $("#CouponSelectPortletBody").show();//卡券选择 区域显示
        $("#TiktokPartBody").hide();//抖音商品时效
    }
    $("#CouponDeliveryPortletBody").show();//券兑换地点 区域显示
    $("#takeOutCategory-div").hide();
    $("#div_Platform_RechargeType").hide();
    $("#select-category").show();
}
function tiktokTimeChg() {
    var type = $("input[name='TiktokProductTime'][type='radio']:checked").val();
    if (type == 1) {
        $("#tiktokFixTime").show();
        $("#tiktokRelxTime").hide();
    } else {
        $("#tiktokFixTime").hide();
        $("#tiktokRelxTime").show();
    }
}

//普通商品时的显示
function hideCouponProduct() {
    $("#HasCustomClearRow").show();
    $("#div_Packing_fee").hide(); //包装费
    $("#CommonDeliveryPortletBody").show();
    $("#CouponDeliveryPortletBody").hide();
    $("#CouponSelectPortletBody").hide();
    $("#takeOutCategory-div").hide();
    $("#div_Platform_RechargeType").hide();
    $("#select-category").show();
    $("#div_Platform_Limit").hide(); //充值手机号限制 区域隐藏
}

//餐饮商品
function showTakeOutProduct() {
    $("#CommonDeliveryPortletBody").hide();
    $("#CouponDeliveryPortletBody").hide();
    $("#CouponSelectPortletBody").hide();
    $("#HasCustomClearRow").hide();
    $("#div_Platform_RechargeType").hide();
    $("#div_Packing_fee").show(); //包装费
    $("#takeOutCategory-div").show();
    $("#div_Platform_Limit").hide(); //充值手机号限制 区域隐藏
    $("#select-category").hide();
    getCategory();
}

//虚拟商品
function showVirtualProduct() {
    $("#HasCustomClearRow").hide();
    $("#div_Packing_fee").hide(); //包装费
    $("#CommonDeliveryPortletBody").hide();//物流服务 区域隐藏
    $("#CouponDeliveryPortletBody").hide();//券兑换地点 区域显示
    $("#CouponSelectPortletBody").hide();
    $("#takeOutCategory-div").hide();
    var productPlatform = $('select[name="ProductPlatform"] option:selected').val();
    if (productPlatform == 1) {
        $("#div_Platform_Limit").show(); //充值手机号限制
    } else {
        $("#div_Platform_Limit").hide(); //充值手机号限制
    }
    if (productPlatform == 2 || productPlatform == 1 || productPlatform == 12) {
        $(".item-table td .txtMarketPrice").html("面值");
    } else {
        $(".item-table td .txtMarketPrice").html("划线价");
    }
    if (productPlatform == 13) {
        $("#div_Platform_RechargeType").show();
    } else {
        $("#div_Platform_RechargeType").hide();
    }
    $("#select-category").show();
}


function getDateFormat(nTime) {
    var format = "";
    format += nTime.getFullYear() + "-";
    format += (nTime.getMonth() + 1) < 10 ? "0" + (nTime.getMonth() + 1) : (nTime.getMonth() + 1);
    format += "-";
    format += nTime.getDate() < 10 ? "0" + (nTime.getDate()) : (nTime.getDate());
    format += " ";
    format += nTime.getHours() < 10 ? "0" + (nTime.getHours()) : (nTime.getHours());
    format += ":";
    format += nTime.getMinutes() < 10 ? "0" + (nTime.getMinutes()) : (nTime.getMinutes());
    format += ":";
    format += nTime.getSeconds() < 10 ? "0" + (nTime.getSeconds()) : (nTime.getSeconds());

    return format;
}

function GetOutData() {
    var code = $("#Code").val();
    if (code == "") {
        alert("请输入商品编码");
    }
    else {
        $.ajax({
            type: "post",
            url: urlChange("/ShopProduct/GetOutData"),
            data: { code: code, shopCode: $("#ShopCode").val() },
            traditional: true,
            success: function (result) {
                if (typeof result == "object") {
                    if (result.AlertMessage) {
                        App.showTips(result.AlertMessage, 2500);
                    }
                    else {
                        $("#Code").val(result.SkuCode);
                        $("#Name").val(result.Name);
                        if ($("#StoreCount").readOnly != true) {
                            $("#StoreCount").val(result.Stock);
                        }
                        $("#Price").val(result.Price);
                        $("#MarketPrice").val(result.Price);
                        $("#Bonus").val(result.Bonus);
                    }
                }
            },
            error: function () {
            }
        });
    }
}


var handleUploadify = function () {
    var folder = "mc";
    var maxWidth = 640;
    var maxHeight = 640;
    var maxSize = 1024 * 1024 * 4;
    var strSize = "4M";

    $("i[name='btnRemovePhoto']").bind("click", function () {
        var btnRemovePhotoIndex = $(this).data("index");
        var imgPhotoID = "imgPhoto" + btnRemovePhotoIndex;
        var photoID = "Photo" + btnRemovePhotoIndex;
        $("#" + imgPhotoID).attr("src", $("#" + imgPhotoID).attr("defaultSrc"));
        $("#" + photoID).val("");
    });

    imageModule.init("Photo1Uploadify", 640, 640, function (resJSON) {
        $("#imgPhoto1").attr("src", resJSON.fullPath);
        $("#Photo1").val(folder + "/" + resJSON.filePath);
        $("#Photo1").attr("pwidth", 640);
        $("#Photo1").attr("pheight", 640);
    })

    imageModule.init("Photo2Uploadify", 640, 640, function (resJSON) {
        $("#imgPhoto2").attr("src", resJSON.fullPath);
        $("#Photo2").val(folder + "/" + resJSON.filePath);
        $("#Photo2").attr("pwidth", 640);
        $("#Photo2").attr("pheight", 640);
    })

    imageModule.init("Photo3Uploadify", 640, 640, function (resJSON) {
        $("#imgPhoto3").attr("src", resJSON.fullPath);
        $("#Photo3").val(folder + "/" + resJSON.filePath);
        $("#Photo3").attr("pwidth", 640);
        $("#Photo3").attr("pheight", 640);
    })

    imageModule.init("Photo4Uploadify", 640, 640, function (resJSON) {
        $("#imgPhoto4").attr("src", resJSON.fullPath);
        $("#Photo4").val(folder + "/" + resJSON.filePath);
        $("#Photo4").attr("pwidth", 640);
        $("#Photo4").attr("pheight", 640);
    })

    imageModule.init("Photo5Uploadify", 640, 640, function (resJSON) {
        $("#imgPhoto5").attr("src", resJSON.fullPath);
        $("#Photo5").val(folder + "/" + resJSON.filePath);
        $("#Photo5").attr("pwidth", 640);
        $("#Photo5").attr("pheight", 640);
    })



    $(".editgoods .fileupload-new").hover(function () {
        $(this).find(".operate").show()
    }, function () { $(this).find(".operate").hide() });

    $('#ckbHasQtyLimit').on('switchChange.bootstrapSwitch', function (event, state) {
        if ($("#ckbHasQtyLimit").is(':checked') == true) {
            $('#DivQtyLimit').show();
            $("#HasQtyLimit").val("true");
        } else {
            $('#DivQtyLimit').hide();
            $('#QtyLimit').val(0);
            $("#HasQtyLimit").val("false");
        }
    });

    $("#ckbIsPreSaleCount").on('switchChange.bootstrapSwitch', function (event, state) {
        if ($("#ckbIsPreSaleCount").is(':checked') == true) {
            $('#divPreStock').show();
            //$("#PreStock").val(0);
        } else {
            $('#divPreStock').hide();
            //$('#PreStock').val(0);
        }
    });

    $('#ckbHasCustomClear').on('switchChange.bootstrapSwitch', function (event, state) {
        if ($("#ckbHasCustomClear").is(':checked') == true) {
            $("#HasCustomClear").val("true");
        } else {
            $("#HasCustomClear").val("false");
        }
    });
    $('#ckbIsOpenCLDiscount').on('switchChange.bootstrapSwitch', function (event, state) {
        if ($("#ckbIsOpenCLDiscount").is(':checked') == true) {
            $("#IsOpenCLDiscount").val("true");
        } else {
            $("#IsOpenCLDiscount").val("false");
        }
    });
    $('#ckbIsSBDTime').on('switchChange.bootstrapSwitch', function (event, state) {
        if ($("#ckbIsSBDTime").is(':checked') == true) {
            $("#IsSBDTime").val("true");
        } else {
            $("#IsSBDTime").val("false");
        }
    });

    //$('#PutawayStartTime').datetimepicker({
    //    language: 'zh-CN',
    //    todayBtn: 1,
    //    autoclose: 1,
    //    todayHighlight: 1,
    //    startView: 2,
    //    minView: 2,
    //    forceParse: 0,
    //    format: 'yyyy-mm-dd hh:ii:00'
    //});

    //$('#PutawayEndTime').datetimepicker({
    //    language: 'zh-CN',
    //    todayBtn: 1,
    //    autoclose: 1,
    //    todayHighlight: 1,
    //    startView: 2,
    //    minView: 2,
    //    forceParse: 0,
    //    format: 'yyyy-mm-dd hh:ii:00'
    ////});
    //$('#PutawayEndTime').

    $('#Content').xheditor({
        tools: 'skin1',
        cleanPaste: 2,
        inlineScript: false,
        internalScript: false,
        linkTag: false,
        onPaste: function (res) {
            res = res.replace(/<img.*?(?:>|\/>)/gi, '');
            return res;
        },
        loadCSS: "https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/xheditorResetSet.css",
        upImgUrl: "!https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
    });
    pickUpTypeChange();
    $("input[type='radio'][name='PickUpType']").change(function () {
        pickUpTypeChange();
    })


    $('#ckbServiceTag').on('switchChange.bootstrapSwitch', function (event, state) {
        if ($("#ckbServiceTag").is(':checked') == true) {
            $('#ckbServiceTag_div').show();

        } else {
            $('#ckbServiceTag_div').hide();
            $("input[type='checkbox'][name='serviceTagId']:checked").prop('checked', false)
            $.uniform.update("input[type='checkbox'][name='serviceTagId']");
        }
    });

}
var pickUpTypeChange = function () {
    var val = parseInt($("input[type='radio'][name='PickUpType']:checked").val());
    if (val == 2) {
        $("#pickUpType-2,#tips-span").show();
        $("#pickUpType-1").hide();
        $("#pickUpType-3").hide();
        $("#select_pickup,#select_pickup_tips").hide();
        initPickUpData();
        //selectPickUpIDList = [];
    } else if (val == 1) {
        $("#pickUpType-1").show();
        $("#pickUpType-2,#tips-span").hide();
        $("#pickUpType-3").hide();
        $("#select_pickup,#select_pickup_tips").hide();
        initPickUpData();
        //selectPickUpIDList = [];
    } else {
        $("#pickUpType-1").show();
        $("#pickUpType-2,#tips-span").hide();
        $("#pickUpType-3").show();
        $("#select_pickup,#select_pickup_tips").show();
        initPickUpSelecData();
    }
}
var initVideo = function () {
    GoodVideo.init($("#img_video"), "VideoUrl", {
        whType: 0,
        width: 0,
        height: 0,
        mb: 20,
        sugWidth: 0,
        sugHeight: 0
    }, function (resJSON) {
        $("#Video").val(resJSON.filePath);
    }, function () {
        $("#Video").val("");
    }, null, "请上传20M以内的视频");

    GoodPhoto.init($("#img_SharePhoto"), "sharePhoto", {
        whType: 1,
        width: 500,
        height: 400,
        mb: 2,
        sugWidth: 0,
        sugHeight: 0,
        fileType: "png,jpeg,jpg"
    }, function (resJSON) {
        $("#SharePhoto").val("mc/" + resJSON.filePath);
    }, function () {
        $("#SharePhoto").val("");
    }, null, "请上传500x400,2M以内的图片")
}

var refreshPickUp = function (id) {
    var url = "/ShopProduct/GetShopPickUp?shopID=" + $("#ShopID").val();
    if (isGroup) {
        url = "/PCL/ShopProduct/GetShopPickUpForGroup?mgroupID=" + groupId;
    }
    $.ajax({
        type: "Post",
        xhrFields: { withCredentials: true },
        url: urlChange(url),
        success: function (res) {
            if (res.Code != 1) {
                App.showTips('获取自提点配置失败!');
                return;
            }
            var selectId = $("#" + id).val();
            var data = res.Data;
            pickUpList = data;
            var val = parseInt($("input[type='radio'][name='PickUpType']:checked").val());
            if (val == 3) {
                $("#pickUp_address_list").html("");
                for (var i = 0; i < data.length; i++) {
                    initSelectPK(i + 1, data[i]);
                }
                $(':checkbox[name="pickupId"]').uniform();
                App.showTips("自提点刷新成功", 800);
                return;
            }
            var str = "<option>请选择</option>";

            for (var i = 0; i < data.length; i++) {
                if (selectId == data[i].ID) {
                    str += "<option value=" + data[i].ID + " selected >" + data[i].PText + data[i].CText + data[i].AText + data[i].Address + "</option>";
                } else {
                    str += "<option value=" + data[i].ID + "  >" + data[i].PText + data[i].CText + data[i].AText + data[i].Address + "</option>";
                }

            }
            $("#" + id).html(str);
            App.showTips("自提点刷新成功", 800)
        },
        error: function (res) {
            App.showTips('加载数据失败!');
        }
    });
}

var initPickUpData = function () {
    var val = parseInt($("input[type='radio'][name='PickUpType']:checked").val());
    if (val == 3) { return }
    //var pickUpListJson = $("#pickUpListHide").val();
    //var pickUpList = JSON.parse(pickUpListJson)  || [];
    var storePickUpConifgId = $("#hid_storePickUpConfigID").val();
    $("#storePickUpConfigID").empty();
    $("#storePickUpConfigID").append('<option>请选择</option>');
    for (var i = 0; i < pickUpList.length; i++) {
        var item = pickUpList[i];
        var selStr = "";
        if (item.ID == storePickUpConifgId) {
            selStr = 'selected="selected"';
        }
        var optionText = '<option value="' + item.ID + '"' + selStr + '>' + item.PText + item.CText + item.AText + item.Address + '</option>';
        $("#storePickUpConfigID").append(optionText);
    }
}

var selectPickUpIDList = [];
var initPickUpSelecData = function () {
    var val = parseInt($("input[type='radio'][name='PickUpType']:checked").val());
    if (val != 3) { return }
    //var pickUpListJson = $("#pickUpListHide").val();
    //var pickUpList = JSON.parse(pickUpListJson) || [];
    $("#storePickUpConfigID").empty();
    for (var i = 0; i < pickUpList.length; i++) {
        var item = pickUpList[i];
        if (selectPickUpIDList.indexOf(item.ID) == -1) { continue; }
        var optionText = '<option value="' + item.ID + '">' + item.PText + item.CText + item.AText + item.Address + '</option>';
        $("#storePickUpConfigID").append(optionText);
    }
}

var pickUp_modal = function () {
    for (var i = 0; i < selectPickUpIDList.length; i++) {
        var id = selectPickUpIDList[i];
        $("input[name='pickupId'][value=" + id + "]").attr("checked", "checked");
    }
    $(':checkbox[name="pickupId"]').uniform();
    $("#select_pickup_modal").modal("show")
}

var selectConfirmPickUp = function () {
    var len = $('input[name="pickupId"]:checked').length
    if (len == 0) {
        App.showTips("请选择自提点")
        return;
    }
    selectPickUpIDList = [];
    $('input[name="pickupId"]:checked').each(function () {
        selectPickUpIDList.push(parseInt($(this).val()));
    })
    initPickUpSelecData();
    $("#select_pickup_modal").modal("hide")

}

var initSelectPK = function (index, item) {
    var _html = $($("#template_selectPickUp").text()).clone();
    _html.find("input[name='pickupId']").val(item.ID);
    var address = "地址" + index + ":" + item.PText + item.CText + item.AText + item.Address;
    _html.find(".addressDiv").html(address);
    $("#pickUp_address_list").append(_html);
}

var pickUpListJson = $("#pickUpListHide").val();
var pickUpList = JSON.parse(pickUpListJson) || [];


initPickUpSelecData();

initPickUpData();


var getCategory = function () {
    $.ajax({
        type: "post",
        url: urlChange("/Category/GetCategorySelect"),
        data: {
            mallId: $("#MallID").val(),
            shopId: $("#ShopID").val()
        },
        traditional: true,
        success: function (result) {
            if (result.Code != 1) {
                return;
            }
            $("#takeOutCategorySelect").empty();
            for (var i = 0; i < result.Data.length; i++) {
                var item = result.Data[i];
                var option = '<option value="' + item.Id + '">' + item.Name + '</option>';
                $("#takeOutCategorySelect").append(option);
                $("#takeOutCategorySelect").select2({
                    placeholder: "请选择"
                });
            }

            var categoryIdList = $("#categoryIdListHide").val();
            if (categoryIdList) {
                $("#takeOutCategorySelect").val(JSON.parse(categoryIdList));
                $('#takeOutCategorySelect').trigger('change');
            }

        },
        error: function () {

        }
    });
}


//两位小数验证
var checkDecimal = function (obj) {
    //其它
    let value = $(obj).val().replace(/[^\d.]/g, "");;
    let newValue = value.replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //限制两位小数
    $(obj).val(newValue);
}

var selectPlatformLimit = function (type) {
    if (type == 1) {
        $(".div_Platform_Limit_Tips").show();
    } else {
        $(".div_Platform_Limit_Tips").hide();
    }
}


//------ 关联第三方 sku ------------

var showSkuModal = function () {
    $("#show_sku_modal").modal("show");
    var _third_sku_num = [...third_sku_num];
    for (var i = 0; i < _third_sku_num.length; i++) {
        if (i == 0) { continue; }
        delThirdSku(_third_sku_num[i]);
    }
    third_sku_num = [1];
    for (var i = 0; i < thirdSku.length; i++) {
        var sku = thirdSku[i];
        if (i == 0) {
            $(".sku_name_1").val(sku.skuName);
            $(".sku_code_1").val(sku.skuCode);
            $(".sku_price_1").val(Number(sku.skuPrice).toFixed(2));
            continue;
        }
        addThirdSku();
        $(".sku_name_" + third_sku_index).val(sku.skuName);
        $(".sku_code_" + third_sku_index).val(sku.skuCode);
        $(".sku_price_" + third_sku_index).val(Number(sku.skuPrice).toFixed(2));
    }
    if (!!newShow) {
        $(".btn_sku_del").hide();
        $(".search_btn").hide();
        $("#btn_sku_confirm").hide();
        $("#btn_sku_add").hide();
        $('input').attr("disabled", true);
    }
}

var third_sku_num = [1]
var third_sku_index = 0;
var addThirdSku = function () {
    if (third_sku_num.length >= 10) {
        App.showTips("最多可关联10个SKU", 2000)
        return;
    }
    third_sku_index = third_sku_num[third_sku_num.length - 1] + 1;
    third_sku_num.push(third_sku_index);
    var newHtml = $("#template_sku_modal").text().replace(new RegExp("¥", "g"), third_sku_index);
    $(".btn_add_area").before(newHtml);
}

var delThirdSku = function (index) {
    $("#sku_item_" + index).remove();
    for (var i = 0; i < third_sku_num.length; i++) {
        if (third_sku_num[i] == index) {
            third_sku_num.splice(i, 1);
        }
    }
}
var thirdSku = [];
var saveThirdSku = function () {
    _thirdSku = [];
    for (var i = 0; i < third_sku_num.length; i++) {
        var index = third_sku_num[i];
        var skuName = $(".sku_name_" + index).val();
        var skuCode = $(".sku_code_" + index).val();
        var skuPrice = $(".sku_price_" + index).val();
        if (!skuName && !skuCode) { continue; }
        if (!skuName || !skuCode) {
            App.showTips("信息填写不完整，请检查", 2000);
            return;
        }
        _thirdSku.push({
            skuName: skuName,
            skuCode: skuCode,
            skuPrice: skuPrice
        })
    }
    thirdSku = [..._thirdSku];
    $(".thirdSkuNum").html(thirdSku.length);
    $("#show_sku_modal").modal("hide");
}

var initThirdSku = function () {
    var thirdSkuJsonStr = $("#thirdSkuHide").val();
    if (!thirdSkuJsonStr) { return; }
    var list = JSON.parse(thirdSkuJsonStr);
    for (var i = 0; i < list.length; i++) {
        thirdSku.push({
            skuName: list[i].SkuName,
            skuCode: list[i].SkuCode,
            skuPrice: list[i].SkuPrice
        })
    }
}
initThirdSku();

var getRMISProduct = function (index, cls) {
    var code = $("." + cls).val();
    if (!code) { return; }
    var mallid = $("#MallID").val();
    $.ajax({
        type: "POST",
        url: "/ShopProduct/GetRIMSProductInfo",
        data: {
            mallId: mallid,
            code: code
        },
        success: function (res) {
            if (res.Code != 1) {
                App.showTips(res.Message);
                $(".sku_name_" + index).val("");
                $(".sku_price_" + index).val("");
                return;
            }
            $(".sku_name_" + index).val(res.Data.c_name);
            $(".sku_price_" + index).val((Number(res.Data.c_price)).toFixed(2));

        },
        error: function (res) {
            App.showTips('加载数据失败!');
        }
    });
}

var selectProductSource3TP = function (type) {
    if (type == 4) {
        $("#third_sku_div").show();
    } else {
        $("#third_sku_div").hide();
    }
}

selectProductSource3TP($("input[name='ProductSource3TP']:checked").val());
//------ 关联第三方 sku ------------


//------ 商品保存二次弹框 ------------

function getRedSpan(str) {
    return "<span style='color:red;'>" + str + "</span>";
}

function setConfirmModal(data) {
    $("#cfm_table_spec tbody").html("");
    $("#cfm_productName").html(data.Name);
    $("#cfm_sku_count").html(guigeData.length);
    var html = "";
    for (var i = 0; i < guigeData.length; i++) {
        var item = guigeData[i];
        var tr = $("#template_cfm").text();
        var skuName = item.option1;
        if (item.option2) {
            skuName += "," + item.option2;
        }
        tr = tr.replace("$marketPrice", item.marketPrice)
            .replace("$costPrice", item.costPrice)
            .replace("$sumPrice", item.sumPrice)
            .replace("$price", item.price)
            .replace("$point", item.point)
            .replace("$stock", item.stock)
            .replace("$skuName", skuName);

        if (item.price > 0) {
            tr = tr.replace("$redprice", "red");
        }
        if (item.point > 0) {
            tr = tr.replace("$redpoint", "red");
        }

        html += tr;
    }
    $("#cfm_table_spec tbody").append(html);
    var hasPickUp = data.DeliverType && (data.DeliverType == 1 || data.DeliverType.indexOf("1") >= 0) && data.ProductPrepaidType == 0;
    if (!hasPickUp) {
        $(".cfm-pickUp").hide();
    } else {
        var pickUpAddr = $("#storePickUpConfigID option:selected").text();

        $(".cfm-pickUp").show();
        var pickUpHtml = "";
        if (data.PickUpType == 1) {
            pickUpHtml = "下单后";
            pickUpHtml += getRedSpan(data.time);
            if (data.TimeType == 2) {
                pickUpHtml += getRedSpan("天内");
            } else if (data.TimeType == 1) {
                pickUpHtml += getRedSpan("小时内");
            }

        } else if (data.PickUpType == 2) {
            pickUpHtml += getRedSpan(formatTime($("#BeginTime").val(), "yyyy年MM月dd日 HH:mm:ss") + "-" + formatTime($("#EndTime").val(), "yyyy年MM月dd日 HH:mm:ss") + "内");

        } else if (data.PickUpType == 3) {
            pickUpAddr = "";
            $('#storePickUpConfigID option').each(function () {
                pickUpAddr += "<div>" + $(this).text() + "</div>";
            });
            pickUpHtml = "超过预约时段";
            pickUpHtml += getRedSpan(data.time);
            if (data.TimeType == 5) {
                pickUpHtml += getRedSpan("天内");
            } else if (data.TimeType == 4) {
                pickUpHtml += getRedSpan("小时内");
            }
        }
        pickUpHtml += "提货有效，逾期将";
        if (data.overDueType == 1) {
            pickUpHtml += getRedSpan("自动退款");
        } else if (data.overDueType == 2) {
            pickUpHtml += getRedSpan("完成交易");
        }

        $("#cfm_pickupAddr").html(pickUpAddr)
        $("#cfm_pickupTime").html(pickUpHtml);
    }

    var isCoupon = data.ProductPrepaidType == 2;
    if (!isCoupon) {
        $(".cfm-exchage").hide();
    } else {
        $(".cfm-exchage").show();
        $("#cfm_exchangeAddr").html($("#storePickUpConfigIDforCoupon option:selected").text());
    }
    $("#confirm_modal").modal("show");
}

function saveConfirm() {
    var data = getData();
    if (!data) {
        return;
    }
    var pageContent = $('#form1');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "post",
        url: urlChange("/ShopProduct/PreCheck"),
        data: data,
        traditional: false,
        success: function (result) {
            App.unblockUI(pageContent);
            if (result.Code != 1) {
                App.showTips(result.Message);
                return;
            }
            setConfirmModal(data);
        },
        error: function () {
            App.unblockUI(pageContent);
            flag = true;
        }
    });

}



//------ 商品保存二次弹框 ------------//------抖音码------------------

// 返回选择的商家ID
var seller_shopIdList = [];
// 控件不显示的商家ID
var seller_not_shopIdList = [];

var sellerChoose = function () {
    initSelShopList();

}
// 弹出选择商户控件
var initSelShopList = function () {
    $.ajax({
        type: "Get",
        xhrFields: { withCredentials: true },
        url: Menu.siteUrl_MP + "SelBusiness/Index?mallId=" + $('#MallID').val(),
        success: function (res) {
            $("#seller_shop_Content").html(res);
            $('#seller_shop_Modal').modal('show');
            // 如果是查看，则隐藏 确定 按钮
            //if (_readOnly == true) {
            //    $("#btnConfirmSeller").hide();
            //}
        },
        error: function (res) {
            App.showTips('加载数据失败!');
        }
    });
}

$(document).delegate("#btnConfirmSeller", "click", function () {
    // 更新选择的商家数量
    $(".has-Business-Select-Shop-Num").text(seller_shopIdList.length);
})

//------抖音码------------------