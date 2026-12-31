var shopReductionFactoryEdit = function () {
    var form = $('#formLJ');
    var errMsg = "";

    // 区分中英文，中文占2，英文占1
    var getLength = function (str) {
        if (str == null) return 0
        if (typeof str != "string") {
            str += ""
        }
        return str.replace(/[^\x00-\xff]/g, "01").length;
    }

    //保存前验证
    var verify = function () {
        var formData = form.serializeObject();
        errMsg = "";
        var flag = true;
        var OperateType = $('[name="OperateType"]:checked').val() || ""
        if ("" == OperateType) {
            flag = false
            errMsg = "必须选择变额度变动账户属性"
            return false
        }
        var shopID = $("#ShopName").val() || 0
        var shopName = $("#ShopName").select2("data").text || ""
        if (1 == OperateType && shopID == 0) {
            flag = false
            errMsg = "变动账户属性为商户，必须选择变动商户"
            return false
        }
        var Operate = $('[name="Operate"]:checked').val() || ""
        if ("" == Operate) {
            flag = false
            errMsg = "必须选择变额度变动类型"
            return false
        }
        if (0 == formData.Amount) {
            flag = false
            errMsg = "变动额度必须大于0"
            return false
        } else {
            if (2 == Operate && ((signFigures(formData.Amount * 100) > signFigures($("#shopMoney").html() * 100.0) && 1 == OperateType)
                || (signFigures(formData.Amount * 100) > signFigures($("#mallMoney").html() * 100.0) && 2 == OperateType))) {
                flag = false
                errMsg = "请检查减少额度"
                return false
            }
        }

        var Desc = $.trim($("#Desc").val())
        if (getStrRealLength(Desc) > 24) {
            flag = false
            errMsg = "请填写12字以内备注留言"
            return false
        }

        return flag;
    }

    //初始化数据
    var handleEdit = function () {

        $(document).ready(function () {
            $('input[type=radio][name=OperateType]').change(function () {
                if (this.value == '1') {
                    $('[data-group="Shop"]').show();
                    $('[data-group="Mall"]').hide();
                } else if (this.value == '2') {
                    $('[data-group="Shop"]').hide();
                    $('[data-group="Mall"]').show();
                    shopReductionFactoryEdit.getMoney(2)
                }
            });

        });

        //  变动额度
        $(document).on("blur", ".js-Amount", function () {
            console.log($(this).val())
            limitInput(this)
        });
       
        //保存数据
        $('#btnSave').click(function () {
            if (!verify()) {
                if (errMsg != "") {
                    App.showTips(errMsg);
                }
                return;
            }
            saveData()
        });

    }

    //保存数据
    var saveData = function () {
        var formData = form.serializeObject();
        var pageContent = $('.form');
        App.blockUI(pageContent, false);
        var shopID = $("#ShopName").val() || 0
        var shopName = $("#ShopName").select2("data").text || ""
        console.log(formData)
        var postData = {
            MallID: formData.MallID,
            MallName: formData.MallName,
            ShopID: shopID,
            ShopName: shopName == "请选择" ? "" : shopName,
            OperationIdentity: $('[name="OperateType"]:checked').val(),
            OperateType: $('[name="Operate"]:checked').val(),
            Amount: signFigures($("#Amount").val() * 100),
            Desc: $("#Desc").val(),
        }
        console.log(postData)
        var postDataT = {
            formData: JSON.stringify(postData)
        };
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/ShopReductionSave"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/DiscountManage/ShopReductionFactory" + location.search);
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    }


    var limitInput = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
        $(obj).val(replaceV)
    }

    var limitInputInt = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头
        $(obj).val(replaceV)
    }

    var getBoxCheck = function (id) {
        var $inputs = $(".checkbox-list .checkbox-inline input");
        var textValue = "";
        $inputs.each(function (index, item) {
            var $this = $(this);
            if ($this.prop("checked")) {
                textValue += $this.val() + (",");
            }
        });
        $('#' + id).val((textValue == "") ? "" : textValue.substring(0, textValue.length - 1));
    }

    var orderExport = function () {

    }

    var getMoney = function (type) {
        var postData = {
            Type: type,
            mallID: $('#mallID').val() || 0,
            ShopID: $('#ShopName').val() || 0
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/GetMoney"),
            success: function (res) {
                if (res != null && res != "") {
                    if (2 == type) {
                        $("#mallMoney").html(signFigures(res.d / 100.0))
                    } else if (1 == type) {
                        $("#shopMoney").html(signFigures(res.d / 100.0))
                    }
                }
            },
            error: function (res) {
                App.showTips('请重试!');
            }
        });
    }
    
var changeShop = function (type) {
    getMoney(1)
} 
    return {
        init: function () {
            handleEdit();        
        },
        getBoxCheck: getBoxCheck,
        orderExport: orderExport,
        getMoney: getMoney,
        changeShop: changeShop
    };
}();