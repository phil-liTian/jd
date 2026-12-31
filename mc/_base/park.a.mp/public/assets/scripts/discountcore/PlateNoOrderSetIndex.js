var Edit = function () {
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
        
        return true;
    }
    // 保存限制信息
    var saveLimitData = function () {
        var formData = form.serializeObject();
        var pageContent = $('.form');
        App.blockUI(pageContent, false);

        formData.IsLimitPlateNoRight = formData.IsLimitPlateNoRight == 'on'
        if (formData.IsLimitPlateNoRight) {
            var UsedPlateNoDailyLimit = $("#UsedPlateNoDailyLimit").val();
            if (!regNum.test(UsedPlateNoDailyLimit)) {
                App.unblockUI(pageContent);
                App.showTips('单车权益使用限制-每天-必须为数字!');
                return
            }
            formData.UsedPlateNoDailyLimit = UsedPlateNoDailyLimit;
        } else {
            UsedPlateNoDailyLimit = 0;
        }

        var postData = {
            ID: formData.ID,
            MallID: formData.MallID,
            ParkID: formData.ParkID,
            IsLimitPlateNoRight: formData.IsLimitPlateNoRight,
            UsedPlateNoDailyLimit: formData.UsedPlateNoDailyLimit,
        }

        var postDataT = {
            formData: JSON.stringify(postData)
        };
        //console.log(optType)
        //console.log(postDataT)
        //App.unblockUI(pageContent);
        //return;
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/DoEditPlateNoOrder"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.e == "success") {
                    App.showTips("保存成功！", 1500, function () {
                        location.reload();
                    });
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
    }
    //初始化数据
    var handleEdit = function () {
        $(document).ready(function () {
            //保存数据
            $('#btnSave').click(function () {
                if (!verify()) {
                    if (errMsg != "") {
                        App.showTips(errMsg);
                    }
                    return;
                }
                saveLimitData();
            });
            //保存
            $("#btnSaveConfig").click(function () {
                saveLimitData();
            });

            $("#IsLimitPlateNoRight-switch").on("switch-change", function (e, data) {
                if (data.value) {
                    $('[data-name="plateGroup"]').show();
                } else {
                    $('[data-name="plateGroup"]').hide();
                }
            });
        });
    }

    var regNum = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;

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

    function accMul(arg1, arg2) {
        var m = 0, s1 = arg1.toString(), s2 = arg2.toString();
        try { m += s1.split(".")[1].length } catch (e) { }
        try { m += s2.split(".")[1].length } catch (e) { }
        return Number(s1.replace(".", "")) * Number(s2.replace(".", "")) / Math.pow(10, m)
    }

    return {
        init: function () {
            handleEdit();
        },
    };
}();