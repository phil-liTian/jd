var FRXTDBounsWithMobile = function () {


    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                return flag;
            }
        });
        console.log("verify flag=" + flag);
        return flag;
    }

    var form = $('#formParkFee');

    // 新增、编辑
    var postData = function () {
        //if (form.validate().form()) {
        var pageContent = $('.form');
        // 表单数据
        var formData = form.serializeObject();

        var mallID = $("#mallID").val();
        var ParkID = $("#ParkID").val();

        var arr = [];
        var flag = true;
        $(".wrap_item").each(function () {
            var $this = $(this), id = $this.attr("data-id"), name = $this.find(".item_tit").text().replace("：", ""), $items = $this.find(".item_ope_line");
            $items.each(function (index, item) {
                var $that = $(this), indexValue = index + 1, socre = $that.find("[data-name='score']").val(), price = $that.find("[data-name='price']").val() * 100;
                var err = checking(socre, price);
                if (err != "") {
                    flag = false;
                    App.showTips(name + ":" + indexValue + "." + err, 4000);
                    return flag;
                }
                   
                var exists = arr.findIndex(function (v, i, l) {
                    return v.CardTypeID == id && v.socre == socre;
                })
                if (exists > -1) {
                    flag = false;
                    App.showTips(name + ":" + "使用积分数有重复", 4000);
                    return flag;
                }
                arr.push({
                    indexValue: indexValue,
                    CardTypeID: id,
                    MemberLevel: name,
                    socre: socre,
                    price: price,
                    mallID: mallID,
                    ParkID: ParkID
                });
            });
        });
        if (!flag) { return false; }
        if (arr.length == 0) {
            App.showTips("请至少设置一个会员卡等级配置信息", 4000);
            return false;
        }
        var IsLimit = formData.IsLimit == "on"
        var LimitValue = 0;
        var LimitType = 0;
        var errMsg = "";
            if (IsLimit) {
                var LimitType = $("#LimitType").val();
                if (LimitType == 0) {
                    App.showTips("请选择限制周期", 4000);
                    return false;
                }
                var LimitValue = $("#LimitValue").val();
                var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
                if (LimitValue == "") {
                    errMsg += "限制数必填|";
                    App.showTips(errMsg, 4000);
                    return
                }
                else if (!reg1.test(LimitValue)) {
                    errMsg += "限制数请输入大于0的整数|";
                    App.showTips(errMsg, 4000);
                    return
                }
            }
            
        App.blockUI(pageContent, false);
        var formDataT = {
            ID: $("#id").val(),
            mallID: mallID,
            ParkID: ParkID,
            IsLimit: IsLimit,
            LimitType: LimitType,
            LimitValue: LimitValue,
            BonusLimitSettingConfigs: arr
        };
        var postData = {
            formData: JSON.stringify(formDataT),
        };
        console.log(postData);
        //App.unblockUI(pageContent);
        //return true;
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/DoFRBounsWithMobile"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        //window.location.reload();
                        location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
        //}
        }

    var refreshDom = function ($obj) {
        var $items = $obj.find(".item_ope_line"), name = $obj.closest(".wrap_item").find(".item_tit").html();
        $items.each(function (index, item) {
            var $this = $(this), $em = $this.find("em"), $ipnut = $this.find("input"), indexValue = index + 1;
            $em.html(indexValue);
            $ipnut.eq(0).attr("name", "name_bouns_" + name + indexValue);
            $ipnut.eq(1).attr("name", "name_price_" + name + indexValue);
        });
    }

    function closewin() {
        if (navigator.userAgent.indexOf("Firefox") != -1 || navigator.userAgent.indexOf("Chrome") != -1) {
            window.location.href = "about:blank";
            window.close();
        } else {
            window.opener = null;
            window.open("", "_self");
            window.close();
        }

    }

    //初始化数据
    var handleEdit = function () {

        //var error = $('.alert-danger', form);
        //var success = $('.alert-success', form);///

        //form.validate({
        //    errorElement: 'span', //default input error message container
        //    errorClass: 'help-block', // default input error message class
        //    focusInvalid: true, // do not focus the last invalid input
        //    ignore: "",
        //    rules: {
        //    },
        //    messages: {
        //    },
        //    invalidHandler: function (event, validator) { //display error alert on form submit
        //        success.hide();
        //        error.show();
        //    },
        //    highlight: function (element) { // hightlight error inputs
        //        $(element)
        //            .closest('.form-group').addClass('has-error'); // set error class to the control group
        //    },
        //    unhighlight: function (element) { // revert the change done by hightlight
        //        $(element)
        //            .closest('.form-group').removeClass('has-error'); // set error class to the control group
        //    },
        //    success: function (label) {
        //        label
        //            .closest('.form-group').removeClass('has-error'); // set success class to the control group
        //    },
        //    submitHandler: function (form) {
        //        success.show();
        //        error.hide();
        //    }
        //});

        //$(".wrap_item").on("blur", "input", function () {
        //    if ($(this).val() == '') $(this).val(0);
        //});

        $(document).on("click", ".item_ope_btn", function () {
            var $this = $(this), $item = $this.closest(".item_ope").find(".item_ope_line_wrap"), indexValue = $item.find(".item_ope_line").length + 1
                , name = $this.closest(".wrap_item").find(".item_tit").text().replace("：", "");
            var content = doT.template($("#template").text());
            var dataInter = {
                "index": indexValue,
                "name_bouns": "name_bouns_" + name + "_" + indexValue,
                "name_price": "name_price_" + name + "_" + indexValue,
                "bonusValue": "",
                "priceValue": "",
            };
            $item.append(content(dataInter));
        });

        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".item_ope_line"), $wrap = $this.closest(".item_ope").find(".item_ope_line_wrap");
            $item.remove();
            refreshDom($wrap);
        });

        $('#btnClear').click(function () {
            closewin();
        });
        $('#btnSave').click(function () {
            //if (!verify()) {
            //    return;
            //}
            postData();
        });

        $("#IsLimit-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#IsLimitUnit").show();
            } else {
                $("#IsLimitUnit").hide();
            }
        });

        for (var i = 0; i < 2; i++) {
            $(document).on("click", "input[name='btnBatchSave" + i + "']", function () { });
        }
        //立即生成 需要点保存才插入数据库
        $(document).on("click", ".btnBatchSave", function () {
            //if (form.validate().form()) {
            var that = $(this);
            var index = that.data("index");
            var level = that.data("level");
            var bonus = $("input[name='bouns" + index + "']").val();
            var price = $("input[name='price" + index + "']").val();
            var priceMax = $("input[name='priceMax" + index + "']").val();
            console.log("bonus=" + bonus + " price=" + price + " priceMax=" + priceMax);
            var flag = true;
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;//请输入大于0的数字
            var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
            var errMsg = '';
            if (bonus == "") {
                //$("input[name='bouns" + index + "']").next("span").show();
                //$("span[name='bouns" + index + "']").next("span").text("积分必填");
                errMsg += "积分必填|";
                //App.showTips("积分必填", 1500);
                flag = false;
            }
            else if (!reg1.test(bonus)) {
                //$("input[name='bouns" + index + "']").next("span").show();
                //$("input[name='bouns" + index + "']").next("span").text("积分请输入大于0的整数");
                errMsg += "积分请输入大于0的整数|";
                //App.showTips("积分请输入大于0的整数", 1500);
                flag = false;
            }
            if (price == "") {
                //$("input[name='price" + index + "']").next("span").show();
                //$("input[name='price" + index + "']").next("span").text("减免金额必填");
                errMsg += "减免金额必填|";
                //App.showTips("减免金额必填", 1500);
                flag = false;
            }
            else if (!reg.test(price)) {
                //$("input[name='price" + index + "']").next("span").show();
                //$("input[name='price" + index + "']").next("span").text("减免金额请输入大于0的数字");
                errMsg += "减免金额请输入大于0的数字|";
                //App.showTips("减免金额请输入大于0的数字", 1500);
                flag = false;
            }
            if (priceMax == "") {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("上限必填");
                errMsg += "减免上限必填|";
                //App.showTips("减免上限必填", 1500);
                flag = false;
            }
            else if (!reg.test(priceMax)) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("上限请输入大于0的数字");
                errMsg += "减免上限请输入大于0的数字|";
                //App.showTips("减免上限请输入大于0的数字", 1500);
                flag = false;
            }
            else if (parseFloat(priceMax) > 1000) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("上限不能大于500");
                errMsg += "减免上限不能大于1000|";
                //App.showTips("减免上限不能大于500", 1500);
                flag = false;
            }
            else if (price != "" && priceMax != "" && parseFloat(priceMax) < parseFloat(price)) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("减免上限需大于减免金额");
                errMsg += "减免上限需大于减免金额|";
                //App.showTips("减免上限需大于减免金额", 1500);
                flag = false;
            }
            else if (price != "" && priceMax != "" && parseFloat(price) > 0 && signFigures(parseFloat(priceMax) * 100) % signFigures(parseFloat(price) * 100) != 0) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("减免上限需是减免金额的整数倍");
                errMsg += "减免上限需是减免金额的整数倍|";
                //App.showTips("减免上限需是减免金额的整数倍", 1500);
                flag = false;
            }
            if (!flag) {
                //that.parents(0).addClass("has-error");
                App.showTips(errMsg.substring(0, errMsg.length - 1), 4000);
                return false;
            }
            //if (priceMax % price != 0) {
            //    App.showTips("减免上限需是减免金额的整数倍", 1500);
            //    return false;
            //}
            //if (priceMax % price != 0) {
            //    App.showTips("减免上限需是减免金额的整数倍", 1500);
            //    return false;
            //}
            var dataList = [];
            var count = signFigures((priceMax * 100) / (price * 100));//数量
            var item = that.parents(".exe").next(".item_ope").find(".item_ope_line_wrap");
            item.html("");
            for (var i = 1; i <= count; i++) {
                dataList.push({ bonus: bonus * i, price: signFigures(price * i) });
                console.log("bonus=" + dataList[i - 1].bonus + " price=" + dataList[i - 1].price);
                var content = doT.template($("#template").text());
                var dataInter = {
                    "index": i,
                    "name_bouns": "name_bouns_" + level + "_" + i,
                    "name_price": "name_price_" + level + "_" + i,
                    "bonusValue": dataList[i - 1].bonus,
                    "priceValue": dataList[i - 1].price,
                };

                item.append(content(dataInter));
            }
            //}
        });
    }

    var signFigures = function (num, rank) {
        rank = rank || 6;
        if (!num) return (0);
        var sign = num / Math.abs(num);
        var number = num * sign;
        var temp = rank - 1 - Math.floor(Math.log10(number));
        var ans = 0.0;
        if (temp > 0) {
            ans = parseFloat(number.toFixed(temp));
        }
        else if (temp < 0) {
            ans = Math.round(number / Math.pow(10, temp)) * temp;
        }
        else {
            ans = Math.round(number);
        }
        return (ans * sign);
    };

    var checking = function(score,price){
        var errMsg = "";
        var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
        if (score == "") {
            errMsg += "使用积分数必填|";
        }
        else if (!reg1.test(score)) {
            errMsg += "使用积分数请输入大于0的整数|";
        }
        var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;//请输入大于0的数字
        if (price == "") {
            errMsg += "减免金额必填|";
        }
        else if (!reg.test(price)) {
            errMsg += "减免金额请输入大于0的数字|";
        }
        if (errMsg.length > 0) { errMsg = errMsg.substring(0, errMsg.length - 1) }
        return errMsg;
    }

    return {
        init: function () {
            handleEdit();
        },
    };
}();
