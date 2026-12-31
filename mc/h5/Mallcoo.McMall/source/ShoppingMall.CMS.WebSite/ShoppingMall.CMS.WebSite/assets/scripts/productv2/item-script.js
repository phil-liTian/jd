var pageType = $("#ID").val() ? $("#ID").val() : '0'; // 0 添加 1编辑或复制
var guige = [];
var guigeData = [];
var baseGuigeSelectLength = 0;
var maxItem = 2;//
var $itemTools = $('.item-container .item-tools');
var $itemTable = $('.item-tableWrapper');
var plType = '';//批量设置类型
var allStock = 0;//总库存
var baseStock = 0;//原始库存
var basePrice = 0;//原始价格
var basePoint = 0;//原始积分
var regNum = /^[0-9]*$/;
var regNumDot = /^0{1}([.]\d{1,2})?$|^[1-9]\d*([.]{1}[0-9]{1,2})?$/;
var baseGuigeVal = '';
var payType = 1; // 1 = 现金，2=积分，12=现金+积分
var IsPcl = 0;//0 商户商品编辑，1 PCL商品编辑
var InputingGuige = "";//正在输入的规格内容，用于新增规制值未按空格保存后直接点击确定按钮后的保存
var addCouponSpecNode;//当前选券操作时的规格

function getGuigeHtml() {//添加商品规格模版
    var html = '';
    html += '<div class="item-each">';
    html += '<div class="item-title">';
    html += '<div class="title-save">';
    html += '<form class="selectForm">';
    html += '<input type="text" class="form-control input-large isSelect" placeholder="请输入规格" maxlength="20" />';
    html += '<button type="submit" class="btn bg-blue-steel isSelectSave">确定</button>';
    html += '</form>';
    html += '</div>';
    html += '<div class="title-mod" style="display:none;">';
    html += '<span class="isSelectVal" data-id="0" ></span>';
    html += '<button type="button" class="link isSelectMod">[编辑]</button>';
    if ($('.item-each').length == 0) { html += '<label class="isUpImg"><input type="checkbox" />添加规格图片</label>'; }

    html += '</div>';
    if (pageType == 0) { html += '<i class="fa fa-times-circle btn_del"></i>'; }
    html += '</div>';
    html += '<div class="item-content clearfix">';
    html += '<div class="GuigeDetailsWrapper"></div>';
    html += '<p class="uploadImgTip">设置规格图片设置后，用户选择不同规格会显示相应的图片，建议尺寸：640 * 640 像素</p>';
    html += '<div class="addGuigeVal-wraper">';
    html += '<button type="button" class="link show-guigeVal">+添加规格值<span style="color:red;">（在输入规格值时，可单击 空格键 来创建新的标签）</span></button>';
    html += '<div class="addGuigeVal-absolute">';
    html += '<select class="selectTag select-guigeVal" multiple="multiple"></select><button type="button" class="btn bg-blue-steel btn_save">确定</button><button type="button"  class="btn btn_cancel">取消</button>';
    html += '</div>';
    html += '</div>';
    html += '</div>';
    html += '</div>';
    $('.item-eachWrapper').append(html);
    $('.item-each').eq($('.item-each').length - 1).find('.isSelect').focus();
    //$('.item-each').eq($('.item-each').length - 1).find('.select-guigeVal').select2({ tags: true });
    select2Init($('.item-each').eq($('.item-each').length - 1).find('.select-guigeVal'));
}

function select2Init(select2Obj) {
    //实际输入长度：20，因为需要 空格 或 逗号 结尾，所以实际长度要加1
    var maxLength = 21;
    select2Obj.select2({
        tags: true,
        tokenSeparators: [' '],
        maximumInputLength: maxLength,
        //selectOnClose:true,
        createTag: function (params) {
            var str = params.term;
            if (str.length > maxLength) {
                str = str.substr(0, maxLength - 1);
                return null;
            }
            var c = str.substr(str.length - 1, str.length);
            var s = str.substr(0, str.length - 1);
            if ((c == ' ' || c == "," || c == "，") && $.trim(str) != "") {
                if (s.indexOf("'") >= 0 || s.indexOf('"') >= 0) {
                    alert("规格值不能包含单引号或双引号"); return null;
                }
                InputingGuige = "";
                return {
                    id: s,
                    text: s,
                    newTag: true
                }
            }
            else {
                InputingGuige = str;
                return null;
            }
        }
    });
}

function isToolsArea() {//是否显示添加规格按钮
    if ($('.item-each').length == maxItem) {
        $itemTools.hide();
    } else {
        $itemTools.show();
    }
}

//隐藏‘添加规格值’按钮
function hideAddGuigeWraper() {
    $('.addGuigeVal-wraper').hide();

    $(".title-mod .isSelectMod").hide();//隐藏编辑规格名称按钮
}

//隐藏‘批量设置 价格，库存’ DIV
function hideBatchSetPriceAndStoreCount() {
    $('.item-tableWrapper .item-tools').hide();
}

//设置部分属性为只读属性
function setAttrToReadOnly() {
    $('.item-table .table tbody tr').each(function (i) {
        var code = $(this).find('.code').val();
        var costPrice = $(this).find(".costPrice").val();

        //未导入的规格，需要全部只读
        if (code == "" && costPrice == "") {
            $(this).find(".marketPrice").prop('disabled', true);
            $(this).find(".sumPrice").prop('disabled', true);
            $(this).find(".price").prop('disabled', true);
            $(this).find(".stock").prop('disabled', true);
            $(this).find(".isSale").prop('checked', false);
            $(this).find(".isSale").prop('disabled', true);
            $(this).find(".isDefault").prop('disabled', true);
        }

        $(this).find(".code").prop('readonly', true);
        $(this).find(".isSale").prop('disabled', true);
        $(this).find(".isDefault").prop('disabled', true);
        $(this).find(".costPrice").prop('disabled', true);
    });
}

//设置部分属性的值为空
function removeAttrsToShow() {
    $('.item-table .costPrice').val("");
}

function getTableList() {
    var html = '';
    var row1 = 1;
    var row2 = 1;
    if (guige[1]) { row1 = guige[1].option.length; }
    if (guige[2]) { row2 = guige[2].option.length; }
    if (row1 == 0) { row1 = 1; }
    if (row2 == 0) { row2 = 1; }
    for (var i = 0; i < guige[0].option.length; i++) {
        html += '<tr>';
        html += '<td class="isOption1" data-id="' + guige[0].option[i].id + '" rowspan="' + row1 * row2 + '">' + guige[0].option[i].name + '</td>';
        if (guige[1] && guige[1].option.length > 0) {
            html += dgTable1(guige[1].option);
        } else {
            html += getTdContent();
            html += '</tr>';
        }
    }
    return html;
};

//删除选中的券
function delContent(elem) {
    if (confirm("确认要删除该记录？")) {
        //isEditContent = 1;

        var cvrID = $(elem).parents("tr").find('input[data-name="CVRID"]').val();

        //数据数据集合中该条数据
        var couponSpecNode = $(elem).closest('.couponSpecNode');//当前操作的规格区域
        var guigeDataIndex = couponSpecNode.data("index");

        guigeData[guigeDataIndex].guigeCouponDatas.forEach(function (value, i) {
            if (value.CVRID == cvrID) {
                guigeData[guigeDataIndex].guigeCouponDatas.splice(i, 1);//从数组中删除元素
            }
        });

        $(elem).parents("tr").remove();
    }
};

//生成选择券区域
function getCouponSelectNode() {
    $("#selectCouponDiv").html("");

    var guigedataIndex = 0;
    for (var i = 0; i < guige[0].option.length; i++) {
        var option1Name = guige[0].option[i].name;
        if (guige[1] && guige[1].option.length > 0) {
            for (var j = 0; j < guige[1].option.length; j++) {
                var option12Name = option1Name + "  " + guige[1].option[j].name;
                var _html = $($("#template_selectCoupon").text()).clone();
                _html.find("#specPVNames").val(option12Name);
                _html.find("#specPVNamesLable").html(option12Name);
                _html.attr("option1", option1Name);
                _html.attr("option2", guige[1].option[j].name);
                _html.attr("data-index", guigedataIndex);
                $("#selectCouponDiv").append(_html);
                guigedataIndex++;
            }
        }
        else {
            var _html = $($("#template_selectCoupon").text()).clone();
            _html.find("#specPVNames").val(option1Name);
            _html.find("#specPVNamesLable").html(option1Name);
            _html.attr("option1", option1Name);
            _html.attr("data-index", guigedataIndex);
            $("#selectCouponDiv").append(_html);
            guigedataIndex++;
        }
    }


};

//弹出选券控件【Iframe方式，因为Select2.js版本冲突导致页面展示不完整】
var isLoadIframe = false;
function addCoupon(e) {
    addCouponSpecNode = $(e).closest('.couponSpecNode');//当前操作的规格
    var addCouponSpecIndex = addCouponSpecNode.data("index");
    if (guigeData[addCouponSpecIndex].stock == "") {
        App.showTips('请先设置库存，再添加券', 10000);
        return;
    }
    if ($("input[type='radio'][name='ProductPrepaidType']:checked").val() == 2 && $("select[name='ProductPlatform_1']").val() == 11 && !!guigeData[addCouponSpecIndex].guigeCouponDatas && guigeData[addCouponSpecIndex].guigeCouponDatas.length >= 1) {
        App.showTips('西瓜券不支持关联多张券', 10000);
        return;
    }
    var selectCouponUrl = "/ShopProduct/SelectCouponIframe?mallID=" + $("#MallID").val() + "&platformsToShow=1";
    if (isMallShop == 0) {
        selectCouponUrl = "/ShopProduct/SelectCouponIframe?mallID=" + $("#MallID").val() + "&shopID=" + $("#ShopID").val() + "&platformsToShow=1";
    }

    if (isLoadIframe == false) {
        $("#divCouponIframe").attr("src", selectCouponUrl);
        $('#CouponModal').modal('show');
        isLoadIframe = true;
    }
    else {
        $('#CouponModal').modal('show');
    }

    //$.ajax({
    //    type: "Get",
    //    url: "/ShopProduct/SelectCouponIframe?mallID=" + $("#MallID").val(),
    //    success: function (res) {
    //        $("#divCouponIframe").attr("src", "/ShopProduct/SelectCouponIframe?mallID=" + $("#MallID").val());
    //        $('#CouponModal').modal('show');
    //    },
    //    error: function (res) {
    //        App.unblockUI(pageContent);
    //    }
    //});

    return;
}

//确认选择某张券
var selectConfirm = function () {
    var item = $("#divCouponIframe")[0].contentWindow.confirmOn();

    //将item中的数据，根据addCouponSpecIndex序号加入到guigeData中的guigeCouponData数组中
    var addCouponSpecIndex = addCouponSpecNode.data("index");
    if (guigeData[addCouponSpecIndex].guigeCouponDatas == undefined) {
        guigeData[addCouponSpecIndex].guigeCouponDatas = [];
    }

    //1. 每个规格添加的券不能重复
    for (var i = 0; i < guigeData[addCouponSpecIndex].guigeCouponDatas.length; i++) {
        if (item.ID == guigeData[addCouponSpecIndex].guigeCouponDatas[i].CVRID) {
            App.showTips('该规格已存在相同的券!');
            return;
        }
    }
    //2. 每个规格只能添加[1,10]种券
    if (guigeData[addCouponSpecIndex].guigeCouponDatas.length >= 10) {
        App.showTips('每个规格只能添加[1,10]种券!');
        return;
    }

    //3. 微信券暂时不支持
    if (item.PlatformType != 1) {
        App.showTips('微信券暂时不支持!');
        return;
    }

    //4. 判断券剩余库存是否大于等于规格库存
    var totalStockNeed = Number(guigeData[addCouponSpecIndex].stock);//当前规格需要投放的库存
    guigeData.forEach(function (value, i) {
        if (value.guigeCouponDatas != undefined) {
            value.guigeCouponDatas.forEach(function (data, j) {
                if (data.CVRID == item.ID) {
                    totalStockNeed += Number(guigeData[i].stock);
                }
            });
        }
    });

    if (item.StoreOverCount < totalStockNeed) {
        App.showTips('所选券库存不足!');
        return;
    }

    //重新加载数据来展示
    var guigeCounponData = {
        "CVRID": item.ID,
        "Type": item.Type,
        "TypeName": item.TypeName,
        "RuleNo": item.RuleNo,
        "Name": item.Name,
        "StoreOverCount": item.StoreOverCount,
        "Provide": item.MallOrShopName,
        "IsSupportPassword": item.IsPwdForVerify,//是否支持口令验证
        "IsThirdVCode": item.IsThirdVCode,//是否是第三方券，第三方券不支持退款
        "YXQ": item.YXQ,//券有效期描述
    };

    guigeData[addCouponSpecIndex].guigeCouponDatas.push(guigeCounponData);
    isTableArea();

    $('#CouponModal').modal('hide');
}

function dgTable1(arr) {
    var html = '';
    var row2 = 1;
    if (guige[2]) { row2 = guige[2].option.length; }
    if (row2 == 0) { row2 = 1; }
    for (var i = 0; i < arr.length; i++) {
        if (i > 0) { html += '<tr>'; }
        html += '<td class="isOption2" data-id="' + arr[i].id + '" rowspan="' + row2 + '">' + arr[i].name + '</td>';
        if (guige[2] && guige[2].option.length > 0) {
            html += dgTable2(guige[2].option);
        } else {
            html += getTdContent();
        }
    }
    html += '</tr>';
    return html;
}

function dgTable2(arr) {
    var html = '';
    for (var i = 0; i < arr.length; i++) {
        html += '<td class="isOption3" data-id="' + arr[i].id + '">' + arr[i].name + '</td>';
        html += getTdContent();

        if (i != arr.length - 1) {
            html += '</tr>';
            html += '<tr>';
        }
    }
    return html;
}

function isTableArea() {
    if ($('.item-each').length > 0) {
        var count = 0;
        for (var key in guige) {
            if (guige[key].option.length > 0) {
                count++;
            }
        }
        if (count > 0) {
            var html = '';
            html += '<table class="table table-bordered">';
            html += '<thead>';
            html += '<tr>';
            for (var key in guige) {
                if (guige[key].option.length > 0) { //只有“规格”，没有“规格值”的不展示
                    html += '<th class="th_select th_select' + key + '">' + guige[key].select + '</th>';
                }
            }
            var pointLabelText = "积分与金额的兑换比例在基础设置页面中";
            if (IsPcl == 1)
                pointLabelText = "金额与积分的兑换比例按1.00元折合100积分";
            html += '<th>价格<lable style="font-size:11px;color:red;">' + pointLabelText + '</lable></th><th>库存(件)</th><th>商品sku编码</th><th>默认</th><th>是否销售</th>';
            html += '</tr>';
            html += '</thead>';
            html += '<tbody>';
            html += getTableList();
            html += '</tbody>';
            html += '</table>';
            $('.item-table').html(html);

            getCouponSelectNode();//初始化卡券选择区域

            $itemTable.show();
            GetData();
            if ($("#ProductSource3TP").val() == "Fulu") {
                $(".item-table td input[name='marketPrice']").attr("disabled", true);
                $(".item-table td .txtMarketPrice").html("面值");
            }
        } else {
            $itemTable.hide();
        }

    } else {
        $itemTable.hide();
    }
}

function getRedText(text) {
    return '<lable style="color: red;">' + text + '</lable>';
}

function getTdContent() {
    var deliveryChannelType = $("#DeliveryChannelType").val();
    var hideSpan = deliveryChannelType == 24 ? "none" : "block";
    var disabled = deliveryChannelType == 24 ? "disabled" : "";
    var html = '<td><span class="txtMarketPrice">划线价</span>：<input type="number" name="marketPrice" step="0.01" min="0.01" max="9999999" class="form-control input-large marketPrice" />'
        + getRedText("元") + '  成本价：<input type="number" name="costPrice" step="0.01" min="0.01" max="9999999" class="form-control input-large costPrice"  />'
        + '  销售价：<input type="number" name="sumPrice" step="0.01" min="0.01" max="9999999" class="form-control input-large sumPrice"  />'
        + getRedText("元")
        + '需支付：<input type="number" name="price" step="0.01" min="0" max="9999999" class="form-control input-large price" ' + disabled + '/>'
        + getRedText("元")
        + '<span style="display:' + hideSpan + '"> '
        + ' + <input type="number" name="point" step="1" min="0" max="9999999" disabled="disabled" class="form-control input-large point" />' + getRedText("积分")
        + '</span>'
        + '</td > '
        + '<td><input type="number" step="1" min="1" max="9999999" class="form-control input-large stock" /></td>'
        + '<td><input type="text" class="form-control input-large code" maxlength="40" /></td>'
        + '<td><input type="radio" name="isDefault" onclick="isDefaultChose(this)"  checked="true" class="form-control isDefault"></td>'
        + '<td><input type="checkbox" name="isSale" onclick="isSaleChose(this)" checked="true" class="form-control isSale"></td>';
    return html;
}

//SKU 默认 点击事件
function isDefaultChose(e) {
    var isSale = $(e).parent().parent().find(".isSale");
    //当将指定SKU设为“默认”时，则必须要销售
    if ($(e).prop('checked') && !isSale.prop('checked')) {
        //isSale.prop('checked', true);
        isSale.click();
    }
}

//SKU 是否销售 点击事件
function isSaleChose(e) {
    //当将指定SKU设为“默认”时，则必须要销售
    if ($(e).parent().parent().find(".isDefault").prop('checked')) {
        if (!$(e).prop('checked')) {
            App.showTips("默认SKU不可隐藏销售", 1500);
        }
        $(e).prop('checked', true);
        return false;
    }
}

function getOption(arr, index) {//添加规格值详细内容
    var html = '';
    for (var key in arr) {
        html += '<div class="GuigeDetails">';
        html += '<span class="guigeName isSelectValueMod">' + arr[key].name + '</span>';
        if (arr[key].id <= 0 || pageType == 0) { html += '<i class="fa fa-times-circle btn_delOption" count="' + key + '"></i>'; }
        html += '<div class="upload-img-wrap">';
        html += '<div class="arrow"></div>';
        html += '<div class="js-upload-container">';
        html += '<i class="fa fa-times-circle btn_imgdel" count="' + key + '"></i>';
        html += '<input type="file" class="inputFile" id="files_' + index + '_' + key + '" count="' + key + '"/>';
        html += '<div class="img" index="' + index + '" count="' + key + '">' + ((!arr[key].img || arr[key].img == '') ? '+' : '<img src="' + App.ImgBaseURL + "/mc/" + App.getNewImage(arr[key].img, 500, 1) + '" alt="" />') + '</div>';
        html += '</div>';
        html += '</div>';
        html += '</div>';
    }
    return html;
}

function updatePValue(element, oldhtml) {
    var newHtml = $.trim(element.val());
    var pValueSpan = element.parent();

    if (newHtml == '') {
        alert('请输入商品规格名称');
        pValueSpan[0].innerHTML = oldhtml;
        return;
    };
    if (newHtml.length > 20) {
        alert('规格名称不能超过 20 个字符');
        pValueSpan[0].innerHTML = oldhtml;
        return;
    }
    if (newHtml.indexOf("'") >= 0 || newHtml.indexOf('"') >= 0) {
        alert('规格名称不能包含单引号或双引号');
        pValueSpan[0].innerHTML = oldhtml;
        return;
    }
    if (newHtml.indexOf(",") >= 0) {
        alert('规格名称不能包含英文逗号');
        pValueSpan[0].innerHTML = oldhtml;
        return;
    }
    //当触发时判断新增元素值是否为空，为空则不修改，并返回原有值
    if (newHtml != oldhtml) {

        var pValueDiv = pValueSpan.parents('.GuigeDetails');
        var pValueIndex = pValueDiv.index();

        var pDiv = pValueDiv.parents('.item-each');
        var pIndex = pDiv.index();

        //同一属性下，两个规格名称不能重复
        //pIndex = 0, 表示改动的是第一个属性颜色，对应option1
        //pIndex = 1, 表示改动的是第二个属性尺寸, 对应option2
        //pIndex = 3, 表示改动的是第三个属性产地, 对应option3，暂时不支持
        //pValueIndex 是属性值的位置，如蓝色是颜色下的第二个，则pValueIndex = 1

        if (guige && guige.length > pIndex) {
            var option = guige[pIndex].option;
            for (var i = 0; i < option.length; i++) {
                if (newHtml == option[i].name) {
                    alert('规格名称“' + newHtml + '”不能重复');
                    pValueSpan[0].innerHTML = oldhtml;
                    return;
                }
            }
            for (var i = 0; i < guigeData.length; i++) {
                if (pIndex == 0 && guigeData[i].option1 == oldhtml) {
                    guigeData[i].option1 = newHtml;
                }
                else if (pIndex == 1 && guigeData[i].option2 == oldhtml) {
                    guigeData[i].option2 = newHtml;
                }
                else if (pIndex == 2 && guigeData[i].option3 == oldhtml) {
                    guigeData[i].option3 = newHtml;
                }

            }

            guige[pIndex].option[pValueIndex].name = newHtml;

            //修改规格选择缓存数据
            var html = '';
            for (var j = 0; j < guige[pIndex].option.length; j++) {
                html += '<option selected="selected">' + guige[pIndex].option[j].name + '</option>';
            }
            select2Init($('.select-guigeVal').eq(pIndex).html(html));
        }

        if (oldhtml != "") {
            $('.item-table .table tbody tr').each(function (i) {
                var option1 = $(this).find('.isOption1');
                var option2 = $(this).find('.isOption2');
                var option3 = $(this).find('.isOption3');

                if (pIndex == 0 && option1.text() == oldhtml) {
                    option1.text(newHtml);
                    $('.item-table .table tbody tr').eq(i).attr('option1', newHtml);
                }
                else if (pIndex == 1 && option2.text() == oldhtml) {
                    option2.text(newHtml);
                    $('.item-table .table tbody tr').eq(i).attr('option2', newHtml);
                }
                else if (pIndex == 2 && option3.text() == oldhtml) {
                    option3.text(newHtml);
                    $('.item-table .table tbody tr').eq(i).attr('option3', newHtml);
                }
            });
        }

        pValueSpan[0].innerHTML = newHtml;
        //isTableArea();
    }
    else {
        pValueSpan[0].innerHTML = oldhtml;
    }
}

////所有number类型的input输入框，最大值不能超过 9999999（注：直接这样写，在各种自动赋值中会有意想不到的bug，暂时废弃）
//$(document).delegate("input[type='number']", "change", function () {
//    var max = 9999999;
//    var value = $(this).val();
//    if (value && value > max) {
//        $(this).val(max);
//        return false;
//    }
//});

$('.btn-addGuige').click(function () {//添加商品规格项目
    if ($('.isSelect').length !== guige.length) { alert('请先输入规格名称'); return false; }
    if (guige[guige.length - 1]) { if (guige[guige.length - 1].option.length == 0) { alert('请先输入规格值'); return false; } }

    getGuigeHtml();
    //isTableArea();
    isToolsArea();
});

$('.item-eachWrapper').on('submit', '.selectForm', function () {//保存商品规格名称
    var select = $(this).find('input');
    var val = $.trim(select.val());
    if (val == '') {
        alert('请输入商品规格名称'); return false;
    };
    if (val.length > 20) {
        alert('规格名称不能超过 20 个字符'); return false;
    }
    if (val.indexOf("'") >= 0 || val.indexOf('"') >= 0) {
        alert('规格名称不能包含单引号或双引号'); return false;
    }
    //两个规格名称不能重复
    if (guige && guige.length > 0) {
        for (var guigeIndex = 0; guigeIndex < guige.length; guigeIndex++) {
            if (val == guige[guigeIndex].select && !guige[$(this).parents('.item-each').index()]) {
                alert('规格名称“' + val + '”不能重复'); return false;
            }
        }
    }

    select.val(val);
    $(this).parent().hide().next().show().find('.isSelectVal').text(val);
    $('.th_select' + $(this).parents('.item-each').index()).text(val);
    $(this).parents('.item-each').find('.show-guigeVal').show();
    if (guige[$(this).parents('.item-each').index()]) {
        guige[$(this).parents('.item-each').index()].select = val;
    } else {
        guige[$(this).parents('.item-each').index()] = { "select": val, "option": [] };
    }
    return false;
});

$('.item-eachWrapper').on('click', '.isSelectMod', function () {//修改商品规格名称
    $(this).parent().hide().prev().show();
});

$('.item-eachWrapper').on('dblclick', '.isSelectValueMod', function () {//修改商品规格值名称
    var pValueSpan = $(this);
    var element = pValueSpan[0];
    var oldhtml = HTML_Decode(element.innerHTML);

    pValueSpan.parent().css("width", "220px");//点击时，需要变大输入区域，编辑完成之后，需要还原掉

    //如果已经双击过，内容已经存在input，不做任何操作
    if (oldhtml.indexOf('type="text"') > 0) {
        return;
    }
    //创建新的input元素
    var newobj = document.createElement('input');
    //为新增元素添加类型
    newobj.className = "inputHandle";
    newobj.type = 'text';
    newobj.maxLength = 20;

    if (isThirdPartyProduct == 'True') {
        newobj.readOnly = true;//第三方商品，规格名称不支持修改，目前只有开普勒商品
    }
    //为新增元素添加value值
    newobj.value = oldhtml;
    //为新增元素添加光标离开事件
    newobj.onblur = function (e) {

        updatePValue($(this), oldhtml);

        pValueSpan.parent().css("width", "100px");
    }

    //设置该标签的子节点为空
    element.innerHTML = '';
    //添加该标签的子节点，input对象
    element.appendChild(newobj);
    //设置选择文本的内容或设置光标位置（两个参数：start,end；start为开始位置，end为结束位置；如果开始位置和结束位置相同则就是光标位置）
    newobj.setSelectionRange(0, oldhtml.length);
    //设置获得光标
    newobj.focus();
});

$('.item-eachWrapper').on('click', '.btn_del', function () {//删除商品规格名称
    var parents = $(this).parents('.item-each');
    guige.splice(parents.index(), 1);
    parents.remove();
    guigeData = [];
    isToolsArea();
    isTableArea();
});

$('.item-eachWrapper').on('click', '.isUpImg input', function () {//添加规格图片
    $(this).parents('.item-each').find('.item-content').toggleClass('uploadImg');
});

$('.item-eachWrapper').on('click', '.btn_imgdel', function (e) {//删除图片
    var parents = $(this).parents('.item-each');
    $(this).parent().find('.img').html('+');
    guige[parents.index()].option[$(this).attr('count')].img = '';
});

$('.item-eachWrapper').on('click', '.show-guigeVal', function () {//添加规格值
    $(this).next().show();
    baseGuigeVal = $(this).next().find('.select-guigeVal').select2('val');
});

$('.item-eachWrapper').on('click', '.btn_save', function () {//保存规格值

    var selectGuigeVal = $(this).parent().find('.select-guigeVal');

    //新增规格值未按空格保存时，需要直接直接点击‘确定’方式保存
    if ($.trim(InputingGuige) != "") {
        if (InputingGuige.length > 20) {
            alert('规格名称不能超过 20 个字符');
            return false;
        }

        if (InputingGuige.indexOf("'") >= 0 || InputingGuige.indexOf('"') >= 0) {
            alert("规格值不能包含单引号和双引号");
            return false;
        }
        if (InputingGuige.indexOf(",") >= 0) {
            alert("规格值不能包含英文逗号");
            return false;
        }
        var newOption = new Option(InputingGuige, InputingGuige, true, true);//定义一个新的option,设置option的值是输入框未空格保存的规格值
        selectGuigeVal.append(newOption).trigger('change');//同时生成标签
    }

    var optionDraft = selectGuigeVal.val();

    var parents = $(this).parents('.item-each');
    var obj = guige[parents.index()].option;
    if (optionDraft == null) {
        alert('请输入规格值')
        return false;
    }

    //option中所有规格值的首位空格移除
    var option = []
    for (var i = 0; i < optionDraft.length; i++) {

        var isSame = false;
        for (var key in option) {
            if (option[key].trim() == optionDraft[i].trim()) {
                isSame = true;
                break;
            }
        }
        if (isSame == false) {
            option.push(optionDraft[i].trim());
        }
        else {
            parents.find('.select2-selection__choice[title="' + optionDraft[i] + '"] span').click();
        }
    }
    select2Init(parents.find('select'));

    //if (baseGuigeVal != null) { if (baseGuigeVal.join(',') == option.join(',')) { $(this).parent().hide(); return false; } }

    if (obj.length > 0) {
        //删除数据
        var isLen = 0;
        var objLen = obj.length;
        for (var i = 0; i < objLen; i++) {
            var isCheck = option.length;
            for (var inKey in option) {
                if (obj[isLen].name !== option[inKey].trim()) {
                    isCheck--;
                } else {
                    isLen++;
                    break;
                }
            }
            if (isCheck == 0) {
                obj.splice(isLen, 1);
            }
        }
        //新增数据
        for (var key in option) {
            var isCheck = obj.length;
            for (var inKey in obj) {
                if (option[key].trim() == obj[inKey].name) {
                    break;
                } else {
                    isCheck--;
                }
            }
            if (isCheck == 0) {
                obj.push({ "id": 0, "name": option[key].trim() })
            }
        }
    } else {
        for (var key in option) {
            var isSame = false;
            for (var inKey in obj) {
                if (option[key].trim() == obj[inKey].name) {
                    isSame = true;
                    break;
                }
            }
            if (isSame == false) {
                obj[key] = { "id": 0, "name": option[key].trim() };
            }
        }
    }
    $(this).parent().hide();
    parents.find('.GuigeDetailsWrapper').html(getOption(guige[parents.index()].option, parents.index()));
    parents.find('.GuigeDetailsWrapper input[type="file"]').each(function () {
        var folder = "mc";
        var maxWidth = 640;
        var maxHeight = 640;
        var maxSize = 1024 * 1024 * 4;
        var strSize = "4M";
        var that = $(this).attr('id');
        App.uploadifive(that, "", 100, 100, "", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > maxWidth || ph > maxHeight) {
                            window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                            return false;
                        }
                        if (resJSON.fileSize > maxSize) {
                            window.alert("图片大小必须小于" + strSize);
                            return false;
                        }
                        var img = folder + "/" + resJSON.filePath;
                        var src = App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(img, 500, 1);
                        var imgArea = $('#uploadifive-' + that).parent().find('.img');
                        imgArea.html('<img src="' + src + '" alt="" />');
                        guige[imgArea.attr('index')].option[imgArea.attr('count')].img = img;
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    });
    isTableArea();
});

$('.item-eachWrapper').on('click', '.btn_cancel', function () {//关闭规格值
    $(this).parent().hide();
});

$('.item-eachWrapper').on('click', '.btn_delOption', function () {//删除规格值
    var parents = $(this).parents('.item-each');
    var count = $(this).attr('count');
    $(this).parents('.GuigeDetails').remove();
    parents.find('.select2-selection__choice[title="' + guige[parents.index()].option[count].name + '"] span').click();
    //parents.find('select').select2({ tags: true });
    select2Init(parents.find('select'));
    if (parents.find('select').select2('val') == null) {
        guige[parents.index()].option = [];
        isTableArea();
        $('.allStock').val('').prop('readonly', false);
    } else {
        parents.find('.btn_save').click();
        allStock = 0;
        $('.item-table .table tbody tr').each(function (i) {
            allStock += Number(guigeData[i].stock);
        });

        if (allStock <= 0) {
            allStock = '';
            $('.allStock').val(allStock).prop('readonly', false);
        } else {
            $('.allStock').val(allStock).prop('readonly', true);
        }

        isTableArea();
    }

});

$('.pl_tools').click(function () {//批量设置
    $('.tools-btnArea').hide();
    $('.tools-input').show();
    $('.pl_input').val('');
    plType = $(this).attr('plType');
    if (plType == "1") {
        $(".pl_input").hide();
        $(".pl_batchPrice").show();
    }
    else if (plType == "2") {
        $(".pl_input").show();
        $(".pl_batchPrice").hide();
    }
});

$('.pl_btn').click(function () {//批量保存
    var stock = $('.pl_input').val();

    var pl_marketPrice = $(".pl_marketPrice").val();
    var pl_costPrice = $(".pl_costPrice").val();
    var pl_sumPrice = $(".pl_sumPrice").val();
    var pl_price = $(".pl_price").val();
    var pl_point = $(".pl_point").val();

    if (plType == '1') { //批量设置价格
        //if (pl_marketPrice == "") { alert("请输入划线价"); return; }
        if (pl_sumPrice == "") { alert("请输入销售价"); return; }
        if (pl_price == "") { alert("请输入需支付的价格"); return; }
        //if (pl_costPrice == "") { alert("请输入成本价格");return; }
        if (!regNumDot.test(pl_sumPrice) || !regNumDot.test(pl_price) || !regNumDot.test(pl_point)) { alert("只能输入两位小数的正实数!"); return false; }

        pl_marketPrice = parseFloat(pl_marketPrice);
        pl_costPrice = parseFloat(pl_costPrice);
        pl_sumPrice = parseFloat(pl_sumPrice);
        pl_price = parseFloat(pl_price);
        //if (pl_marketPrice <= 0) { alert("划线价必须大于0"); return; }
        //if (pl_costPrice <= 0) { alert("成本价必须大于0"); return; }
        if (pl_sumPrice <= 0) { alert("销售价必须大于0"); return; }
        if (pl_price > pl_sumPrice) { alert("需支付价格 不能大于该规格的 销售价"); return; }

        $('.table .marketPrice').val(pl_marketPrice);
        $('.table .costPrice').val(pl_costPrice);
        $('.table .sumPrice').val(pl_sumPrice);
        $('.table .price').val(pl_price);
        $('.table .point').val(pl_point);
        $('.table .point').trigger("change");

    } else if (plType == '2') { //批量设置库存
        if (stock == '') { alert('请输入库存'); return false; }
        if (!regNum.test(stock)) { alert("只能输入整数"); return false; }
        $('.table .stock').val(stock);
        allStock = stock * $('.table .stock').length;
        if (allStock <= 0) {
            allStock = '';
            $('.allStock').val(allStock).prop('readonly', false);
        } else {
            $('.allStock').val(allStock).prop('readonly', true);
        }
    }
    for (var key in guigeData) {
        if (plType == '1') {
            guigeData[key].marketPrice = pl_marketPrice;
            guigeData[key].costPrice = pl_costPrice;
            guigeData[key].sumPrice = pl_sumPrice;
            guigeData[key].price = pl_price;
            guigeData[key].point = pl_point;
        } else if (plType == '2') {
            guigeData[key].stock = stock;
        }
    }
    $('.tools-btnArea').show();
    $('.tools-input').hide();
});

$('.pl_cancel').click(function () {//批量取消
    $('.tools-btnArea').show();
    $('.tools-input').hide();
});

$('.item-table').on('change', '.marketPrice', function () {//划线价
    guigeData[$(this).parents('tr').index()].marketPrice = $(this).val();
});
$('.item-table').on('change', '.costPrice', function () {//成本价
    guigeData[$(this).parents('tr').index()].costPrice = $(this).val();
});
$('.item-table').on('change', '.sumPrice', function () {//总价
    guigeData[$(this).parents('tr').index()].sumPrice = $(this).val();
});
$('.item-table').on('focus', '.price', function () {//获取焦点保存当前值
    basePrice = $(this).val();
}).on('change', '.price', function () {//修改值计算需支付金额
    var val = $(this).val();
    if (!regNumDot.test(val) && val.length > 0) {
        alert("只能输入两位小数的正实数");
        $(this).val(basePrice).focus();
        return false;
    }
    if (val == 0) { val = 0; $(this).val(val); }
    guigeData[$(this).parents('tr').index()].price = val;
});

$('.item-table').on('focus', '.point', function () {//获取焦点保存当前值
    basePoint = $(this).val();
}).on('change', '.point', function () {//修改值计算需扣除积分值
    var val = $(this).val();
    if (!regNum.test(val) && val.length > 0) {
        alert("只能输入整数");
        $(this).val(basePoint).focus();
        return false;
    }
    if (val == 0) { val = 0; $(this).val(val); }
    guigeData[$(this).parents('tr').index()].point = val;
});

$('.item-table').on('focus', '.stock', function () {//获取焦点保存当前值
    baseStock = $(this).val();
}).on('change', '.stock', function () {//修改值计算总库存
    var val = $(this).val();
    if (!regNum.test(val)) {
        alert("只能输入整数");
        $(this).val(baseStock).focus();
        return false;
    }
    guigeData[$(this).parents('tr').index()].stock = val;
    allStock = 0;
    $(".item-table .stock").each(function (index, item) {
        var _val = $(item).val() == "" ? 0 : $(item).val();
        allStock += parseInt(_val);
    });
    //if (val == 0) {
    //    allStock = allStock - baseStock;
    //} else {
    //    allStock = allStock - (baseStock - val);
    //}
    if (allStock <= 0) {
        allStock = '';
        $('.allStock').val(allStock).prop('readonly', false);
    } else {
        $('.allStock').val(allStock).prop('readonly', true);
    }
});

$('.item-table').on('change', '.code', function () {//编号
    var code = $(this).val();
    if (code && (code.indexOf("'") >= 0 || code.indexOf('"') >= 0)) {
        alert("规格编码“" + code + "”不能包含单引号或双引号"); return false;
    }
    guigeData[$(this).parents('tr').index()].code = code;
});
$('.item-table').on('change', '.isDefault', function () {//默认
    for (var i = 0; i < guigeData.length; i++) {
        guigeData[i].isDefault = false;
    }
    guigeData[$(this).parents('tr').index()].isDefault = this.checked;
});
$('.item-table').on('change', '.isSale', function () {//是否销售
    guigeData[$(this).parents('tr').index()].isSale = this.checked;
});

$('.allStock').change(function () {
    var val = $(this).val();
    if (!regNum.test(val) && val.length > 0) {
        alert("只能输入整数");
        $(this).val('').focus();
    }
});

function chkExpireAutoRefund(e) {
    var checked = $(e).is(":checked");
    guigeData[$(e).closest('.couponSpecNode').data("index")].expireAutoRefund = checked;
};

function chkAnyRefund(e) {
    var checked = $(e).is(":checked");
    guigeData[$(e).closest('.couponSpecNode').data("index")].anyRefund = checked;
};

function GetData() {
    var base = [];
    var params = [];
    base = guigeData;

    function getParams() {
        params = [];

        $('.item-table .table tbody tr').each(function (i) {
            var option1 = $(this).find('.isOption1');
            var option1Row = Number(option1.attr('rowspan'));
            var option2 = $(this).find('.isOption2');
            var option2Row = Number(option2.attr('rowspan'));
            var option3 = $(this).find('.isOption3');

            for (var j = 0; j < option1Row; j++) {
                if (!params[i + j]) { params[i + j] = {}; }
                params[i + j].option1 = option1.text();
                params[i + j].option1ID = option1.attr("data-id");
            }

            if (option2.length > 0) {
                for (var j = 0; j < option2Row; j++) {
                    params[i + j].option2 = option2.text();
                    params[i + j].option2ID = option2.attr("data-id");
                }
            }

            if (option3.length > 0) {
                params[i].option3 = option3.text();
                params[i].option3ID = option3.attr("data-id");
            }
            params[i].costPrice = $(this).find(".costPrice").val();
            params[i].marketPrice = $(this).find(".marketPrice").val();
            params[i].sumPrice = $(this).find(".sumPrice").val();
            params[i].costPrice = $(this).find(".costPrice").val();
            params[i].price = $(this).find('.price').val();
            params[i].point = $(this).find('.point').val();
            params[i].stock = $(this).find('.stock').val();
            params[i].code = $(this).find('.code').val();
            params[i].isDefault = $(this).find('.isDefault').prop('checked');
            params[i].isSale = $(this).find('.isSale').prop('checked');
            $('.item-table .table tbody tr').eq(i).attr('option1', params[i].option1).attr('option2', params[i].option2).attr('option3', params[i].option3);
        });

        //从页面获取卡券数据
        $('#selectCouponDiv .couponSpecNode').each(function (i) {
            var guigeDataIndex = $(this).data("index");
            params[guigeDataIndex].expireAutoRefund = $(this).find('#isExpireAutoRefund').is(":checked");
            params[guigeDataIndex].anyRefund = $(this).find('#isAnyRefund').is(":checked");

            var tbCounponTRs = $(this).find('#tbCoupon tbody tr');
            tbCounponTRs.each(function (j) {
                var couponData = {
                    CVRID: $(this).find('input[data-name="CVRID"]').val(),
                    Type: $(this).find('input[data-name="Type"]').val(),
                    TypeName: $(this).find('[data-name="TypeName"]').text(),
                    RuleNo: $(this).find('[data-name="RuleNo"]').text(),
                    Name: $(this).find('[data-name="Name"]').text(),
                    StoreOverCount: $(this).find('[data-name="StoreOverCount"]').text(),
                    Provide: $(this).find('[data-name="Provide"]').text(),
                    IsSupportPassword: $(this).find('[data-name="IsSupportPassword"]').text() == "是" ? true : false,
                    IsThirdVCode: $(this).find('[data-name="IsThirdVCode"]').text() == "是" ? true : false,
                    YXQ: $(this).find('[data-name="YXQ"]').text(),
                };
                if (params[guigeDataIndex].guigeCouponDatas == undefined) {
                    params[guigeDataIndex].guigeCouponDatas = [];
                }
                params[guigeDataIndex].guigeCouponDatas.push(couponData);
            });
        });

        return params;
    }

    if (guigeData.length == 0 || baseGuigeSelectLength != $('.th_select').length) {
        guigeData = getParams();
        baseGuigeSelectLength = $('.th_select').length;
    } else {
        getParams();//似乎可以删除，无用代码
        for (var key in base) {
            var isClass = '.item-table .table tbody tr';
            isClass += '[option1="' + HTML_Decode(base[key].option1) + '"]';
            if (base[key].option2) { isClass += '[option2="' + HTML_Decode(base[key].option2) + '"]'; }
            if (base[key].option3) { isClass += '[option3="' + HTML_Decode(base[key].option3) + '"]'; }
            $(isClass).find(".marketPrice").val(base[key].marketPrice > 0 ? base[key].marketPrice : "");
            $(isClass).find(".sumPrice").val(base[key].sumPrice);
            $(isClass).find(".costPrice").val(base[key].costPrice);
            $(isClass).find('.price').val(base[key].price);
            $(isClass).find('.point').val(base[key].point);
            $(isClass).find('.stock').val(base[key].stock);
            $(isClass).find('.code').val(base[key].code);
            $(isClass).find(".isDefault").prop('checked', base[key].isDefault);
            $(isClass).find(".isSale").prop('checked', base[key].isSale);

            //设置卡券数据到页面
            var couponData = base[key].guigeCouponDatas;
            if (couponData != undefined) {
                var isRelatedTable = '#selectCouponDiv .couponSpecNode';
                isRelatedTable += '[option1="' + HTML_Decode(base[key].option1) + '"]';
                if (base[key].option2) { isRelatedTable += '[option2="' + HTML_Decode(base[key].option2) + '"]'; }
                if (base[key].option3) { isRelatedTable += '[option3="' + HTML_Decode(base[key].option3) + '"]'; }
                //relatedTable = $("#selectCouponDiv").find('.couponSpecNode[data-index="' + key + '"]').find('#tbCoupon tbody');
                var relatedTable = $(isRelatedTable).find('#tbCoupon tbody');

                relatedTable.html("");
                for (var i = 0; i < couponData.length; i++) {
                    var html = $($("#template_couponTR").text()).clone();
                    html.find('input[data-name="CVRID"]').val(couponData[i].CVRID);
                    html.find('input[data-name="Type"]').val(couponData[i].Type);
                    html.find('[data-name="TypeName"]').html(couponData[i].TypeName);
                    html.find('[data-name="RuleNo"]').html(couponData[i].RuleNo);
                    html.find('[data-name="Name"]').html(couponData[i].Name);
                    html.find('[data-name="StoreOverCount"]').html(couponData[i].StoreOverCount);
                    html.find('[data-name="Provide"]').html(couponData[i].Provide);
                    html.find('[data-name="IsSupportPassword"]').html(couponData[i].IsSupportPassword == true ? "是" : "否");
                    html.find('[data-name="IsThirdVCode"]').html(couponData[i].IsThirdVCode == true ? "是" : "否");
                    html.find('[data-name="YXQ"]').html(couponData[i].YXQ);
                    relatedTable.append(html);
                }
            }
            //设置卡券的退款方式
            var couponSpecNode = $("#selectCouponDiv").find('.couponSpecNode[data-index="' + key + '"]');
            couponSpecNode.find("#isExpireAutoRefund").prop('checked', base[key].expireAutoRefund);
            couponSpecNode.find("#isAnyRefund").prop('checked', base[key].anyRefund);
        }
        guigeData = getParams();
    }

}

function pushGuigeData() {
    baseGuigeSelectLength = guige.length;
    for (var i = 0; i < guige.length; i++) {
        getGuigeHtml();
        isToolsArea();
        var parents = $('.item-each').eq(i);

        parents.find('.title-save').hide();
        parents.find('.isSelect').val(guige[i].select);

        parents.find('.isSelectVal').text(guige[i].select);
        parents.find('.isSelectVal').attr("data-id", guige[i].selectID);

        parents.find('.show-guigeVal').show();
        parents.find('.title-mod').show();

        parents.find('.GuigeDetailsWrapper').html(getOption(guige[i].option, i));
        var html = '';
        for (var j = 0; j < guige[i].option.length; j++) {
            html += '<option selected="selected">' + guige[i].option[j].name + '</option>';
        }
        //$('.select-guigeVal').eq(i).html(html).select2({ tags: true });
        select2Init($('.select-guigeVal').eq(i).html(html));
        if (i == 0) {
            var isUpChecked = false;
            for (var j = 0; j < guige[0].option.length; j++) { if (guige[0].option[j].img !== '') { isUpChecked = true; } }
            if (isUpChecked) {
                $('.isUpImg .checker > span').addClass('checked');
                $('.isUpImg  input').prop('checked', true);
                $('.item-content').addClass('uploadImg');
            } else {
                $('.isUpImg .checker > span').removeClass('checked');
                $('.isUpImg input').prop('checked', false);
                $('.item-content').removeClass('uploadImg');
            }

            parents.find('.GuigeDetailsWrapper input[type="file"]').each(function (key) {
                var folder = "mc";
                var maxWidth = 640;
                var maxHeight = 640;
                var maxSize = 1024 * 1024 * 4;
                var strSize = "4M";
                var that = $(this).attr('id');
                App.uploadifive(that, "", 100, 100, "", folder, App.UpLoadType.File, function () {
                    if (arguments[3] != null && arguments[2] != null) {
                        var resJSON = eval('(' + arguments[3] + ')');
                        if (resJSON.err == '') {
                            var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                            App.imgLoad(upUrl, function (pw, ph) {
                                if (pw > maxWidth || ph > maxHeight) {
                                    window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                                    return false;
                                }
                                if (resJSON.fileSize > maxSize) {
                                    window.alert("图片大小必须小于" + strSize);
                                    return false;
                                }
                                var img = folder + "/" + resJSON.filePath;
                                var src = App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(img, 500, 1);
                                var imgArea = $('#uploadifive-' + that).parent().find('.img');
                                imgArea.html('<img src="' + src + '" alt="" />');
                                guige[imgArea.attr('index')].option[imgArea.attr('count')].img = img;
                            });
                        }
                        else {
                            window.alert(resJSON.err);
                        }
                    }
                });

            });
        }

    }

    isTableArea();

    $('.item-table .table tbody tr').each(function (i) {
        $(this).find(".costPrice").val(guigeData[i].costPrice);
        $(this).find(".marketPrice").val(guigeData[i].marketPrice);
        $(this).find(".costPrice").val(guigeData[i].costPrice);
        $(this).find(".sumPrice").val(guigeData[i].sumPrice);
        $(this).find('.price').val(guigeData[i].price);
        $(this).find('.point').val(guigeData[i].point);
        $(this).find('.stock').val(guigeData[i].stock);
        $(this).find('.code').val(guigeData[i].code);
        $(this).find(".isDefault").prop('checked', guigeData[i].isDefault);
        $(this).find(".isSale").prop('checked', guigeData[i].isSale);
        allStock += Number(guigeData[i].stock);
    });

    if (allStock <= 0) {
        allStock = '';
        $('.allStock').val(allStock).prop('readonly', false);
    } else {
        $('.allStock').val(allStock).prop('readonly', true);
    }

    //用户可能变更了商场的积分兑换比例，此处重新计算
    $.each($("table input[name='price']"), function (index, item) {
        convertToBonus(item);
        $(item).trigger("change");
    });
}


/**
*转义
*/
function HTML_Encode(html) {
    var temp = document.createElement("div");
    (temp.textContent != null) ? (temp.textContent = html) : (temp.innerText = html);
    var output = temp.innerHTML;
    temp = null;
    return output;

}

/**
*反转义
*/
function HTML_Decode(text) {
    var temp = document.createElement("div");
    temp.innerHTML = text;
    var output = temp.innerText || temp.textContent;
    temp = null;
    return output;
}