var _warpItem = "";
var _template = "";
var Edit = function () {
    var folder = "mc";
    var init = function () {
        _warpItem = $("#deductType").val() == 0 ? ".wrap_item" : ".wrap_item1";
        _template = $("#deductType").val() == 0 ? "#template" : "#template1";
    }

    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                console.log("flag=false");
                return flag;
            }
        });
        return flag;
    }

    var form = $('#form');

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');

            var deductType = $("#deductType").val();
            var arr = [];
            var rulesArr = [];
            var flag = true;
            $(_warpItem).each(function () {
                var $this = $(this), name = $this.find(".item_tit").text().replace("：", ""), cardGradeID = $this.find(".item_tit").data("cardgradeid"), $items = $this.find(".item_ope_line");
                $items.each(function (index, item) {
                    var $that = $(this), indexValue = index + 1, score = $that.find("[data-name='score']").val();
                    var price = deductType == 0 ? $that.find("[data-name='price']").val() * 100 : 0;
                    var minutes = deductType == 1 ? $that.find("[data-name='price']").val() : 0;
                    if (deductType == 0) {
                        var err = checking(score, price);
                        if (err != "") {
                            flag = false;
                            App.showTips(name + ":" + indexValue + "." + err, 4000);
                            return flag;
                        }
                    } else {
                        var err = checking1(score, minutes);
                        if (err != "") {
                            flag = false;
                            App.showTips(name + ":" + indexValue + "." + err, 4000);
                            return flag;
                        }
                    }

                    var exists = arr.findIndex(function (v, i, l) {
                        return v.CardGradeID == cardGradeID && v.score == score;
                    })
                    if (exists > -1) {
                        flag = false;
                        App.showTips(name + ":" + "使用积分数有重复", 4000);
                        return flag;
                    }
                    arr.push({
                        IndexValue: indexValue,
                        CardGradeID: cardGradeID,
                        CardGradeTitle: name,
                        Score: score,
                        Price: price,
                        Minutes: minutes,
                    });
                });
                //rulesArr.push({
                //    CardGradeID: cardGradeID,
                //    UsedBonusDailyLimit: $this.find("[name='UsedBonusDailyLimit']").val()
                //});
            });

            if (!flag) { return false; }
            var sect = $("#selDate").val();
            var startTime = $("#theTime").val();
            var endTime = $("#selTime").val();
            var limitType = $("input[name='LimitType']:checked").val();
            var useCount = $("#useCount").val();
            var errMsg = "";
            if (limitType == 1) {
                var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
                if (useCount == "") {
                    errMsg += "请填写每日限制次数";
                }
                else if (!reg1.test(useCount)) {
                    errMsg += "每日限制次数请输入大于0的整数";
                }
            }
            if (errMsg != "") {
                App.showTips(errMsg);
                return false;
            }

            // 表单数据
            var formData = form.serializeObject();
            //规则配置
            formData.HgyBonusConfigSet = {};
            formData.HgyBonusConfigSet.HgyCardScoreSetList = arr;
            formData.HgyBonusConfigSet.EffectiveStartTime = startTime == "" ? "00:00:00" : startTime;
            formData.HgyBonusConfigSet.ByDay = sect;
            formData.HgyBonusConfigSet.EffectiveEndTime = endTime == "" ? "00:00:00" : endTime;
            formData.HgyBonusConfigSet.LimitType = limitType;
            formData.HgyBonusConfigSet.UseCount = limitType == 0 ? 0 : useCount;
            formData.HgyBonusConfigSet.DeductType = deductType;
            //智选，0元限制
            formData.BonusIsIntellegent = formData.BonusIsIntellegent == 'on'
            formData.BonusZeroLimit = formData.BonusZeroLimit == 'on'
            var postData = { formData: JSON.stringify(formData) };
            console.log(postData);
            //return true;

            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/HgyBonusRightsSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }


    //初始化数据
    var handleEdit = function () {

        //保存数据
        $('#btnSave').click(function () {
            //if (!verify()) {
            //    return;
            //}
            postData();
        });

        $(document).on("click", ".item_ope_btn", function () {
            var $this = $(this);
            var $item = $this.closest(".item_ope").find(".item_ope_line_wrap");
            var indexValue = $item.find(".item_ope_line").length + 1;
            var name = $this.closest(_warpItem).find(".item_tit").text().replace("：", "");
            var cardGradeID = $this.closest(_warpItem).find(".item_tit").data("cardgradeid");
            var content = doT.template($(_template).text());

            var dataInter = {
                "index": indexValue,
                "name_bouns": "name_bouns_" + cardGradeID + "_" + indexValue,
                "name_price": "name_price_" + cardGradeID + "_" + indexValue,
                "bonusValue": "",
                "priceValue": "",
                "minutesValue": "",
            };
            $item.append(content(dataInter));
        });

        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".item_ope_line"), $wrap = $this.closest(".item_ope").find(".item_ope_line_wrap");
            $item.remove();
            refreshDom($wrap);
        });

        //$('#btnClear').click(function () {
        //    closewin();
        //});

        $("#deductType").change(function () {
            if ($(this).val() == 0) {
                $(".wrap_item").show();
                $(".wrap_item1").hide();
                _warpItem = ".wrap_item";
                _template = "#template";
                clearItemOpe(".wrap_item");
            } else {
                $(".wrap_item1").show();
                $(".wrap_item").hide();
                _warpItem = ".wrap_item1";
                _template = "#template1";
                clearItemOpe(".wrap_item1");
            }
        });
        //for (var i = 0; i < 2; i++) {
        //    $(document).on("click", "input[name='btnBatchSave" + i + "']", function () { });
        //}
        //立即生成 需要点保存才插入数据库 -金额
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
            //var item = that.parents(".exe").next().next(".item_ope").find(".item_ope_line_wrap");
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

        //立即生成 需要点保存才插入数据库 -时长
        $(document).on("click", ".btnBatchSave1", function () {
            //if (form.validate().form()) {
            var that = $(this);
            var index = that.data("index");
            var level = that.data("level");
            var bonus = $("input[name='bouns1" + index + "']").val();
            var price = $("input[name='minutes" + index + "']").val();
            var priceMax = $("input[name='minutesMax" + index + "']").val();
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
                errMsg += "减免分钟必填|";
                //App.showTips("减免金额必填", 1500);
                flag = false;
            }
            else if (!reg1.test(price)) {
                //$("input[name='price" + index + "']").next("span").show();
                //$("input[name='price" + index + "']").next("span").text("减免金额请输入大于0的数字");
                errMsg += "减免金额请输入大于0的整数|";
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
            else if (!reg1.test(priceMax)) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("上限请输入大于0的数字");
                errMsg += "减免上限请输入大于0的整数|";
                //App.showTips("减免上限请输入大于0的数字", 1500);
                flag = false;
            }
            else if (parseInt(priceMax) > 1440) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("上限不能大于500");
                errMsg += "减免上限不能大于24小时|";
                //App.showTips("减免上限不能大于500", 1500);
                flag = false;
            }
            else if (price != "" && priceMax != "" && parseInt(priceMax) < parseInt(price)) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("减免上限需大于减免金额");
                errMsg += "减免上限需大于减免分钟|";
                //App.showTips("减免上限需大于减免金额", 1500);
                flag = false;
            }
            else if (price != "" && priceMax != "" && parseInt(price) > 0 && parseFloat(priceMax * 100) % parseFloat(price * 100) != 0) {
                //$("input[name='priceMax" + index + "']").next("span").show();
                //$("input[name='priceMax" + index + "']").next("span").text("减免上限需是减免金额的整数倍");
                errMsg += "减免上限需是减免分钟的整数倍|";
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
            var count = (priceMax * 100) / (price * 100);//数量
            //var item = that.parents(".exe").next().next(".item_ope").find(".item_ope_line_wrap");
            var item = that.parents(".exe").next(".item_ope").find(".item_ope_line_wrap");
            item.html("");
            for (var i = 1; i <= count; i++) {
                dataList.push({ bonus: bonus * i, price: price * i });
                //console.log("bonus=" + dataList[i - 1].bonus + " price=" + dataList[i - 1].price);
                var content = doT.template($(_template).text());
                var dataInter = {
                    "index": i,
                    "name_bouns": "name_bouns_" + level + "_" + i,
                    "name_price": "name_price_" + level + "_" + i,
                    "bonusValue": dataList[i - 1].bonus,
                    "minutesValue": dataList[i - 1].price,
                };

                item.append(content(dataInter));
            }
            //}
        });

        Inputmask("hh:mm:ss").mask($("#theTime"));
        Inputmask("hh:mm:ss").mask($("#selTime"));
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

    var checking = function (score, price) {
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

    var checking1 = function (score, minutes) {
        var errMsg = "";
        var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
        if (score == "") {
            errMsg += "使用积分数必填|";
        }
        else if (!reg1.test(score)) {
            errMsg += "使用积分数请输入大于0的整数|";
        }
        var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;//请输入大于0的数字
        if (minutes == "") {
            errMsg += "减免分钟必填|";
        }
        else if (!reg1.test(minutes)) {
            errMsg += "减免分钟请输入大于0的整数|";
        }
        if (errMsg.length > 0) { errMsg = errMsg.substring(0, errMsg.length - 1) }
        return errMsg;
    }

    var clearItemOpe = function (ele) {
        var item = $(ele).find(".item_ope_line_wrap");
        item.html("");
    }

    return {
        init: function () {
            init();
            handleEdit();

        }
    };
}();