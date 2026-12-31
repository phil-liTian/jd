var seller_shopIdList = [];
var unselected_shopIdList = [];
var Edit = function () {

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    let initinputmask = function (selecter, options) {
        selecter.inputmask("datetime", options);
    }

    //新增、编辑
    var postData = function () {
        let form = $(".form-horizontal")
        var data = form.serializeObject();
        let checkbox = ["HasAvailableTime", "HasAvailableWeek", "HasSingeTotalAmountLimit", "HasSingeTotalNumberLimit", "PayingMember"]
        checkbox.forEach(x => {
            if (data[x] == "on") {
                data[x] = true;
            } else {
                data[x] = false;
            }
        })
        if (data.ActivityTime) {
            data.ActivityBegin = data.ActivityTime.split("~")[0].trim();
            data.ActivityEnd = data.ActivityTime.split("~")[1].trim();
        }
        data.WeekDays = []
        if (data.HasAvailableWeek) {
            for (let i = 0; i < 7; i++) {
                if ($(".dayOfWeek" + i).attr("checked")) {
                    data.WeekDays.push(i)
                }
            }
            if (data.WeekDays.length == 0) {
                App.showTips("请选择可用时间段【周】");
                return false

            }
        }
        if (!data.HasAvailableTime) {
            data.AvailableTimeBegin = "";
            data.AvailableTimeEnd = "";
        }
        else {
            if (isNullOrEmpty(data.AvailableTimeBegin)) {
                App.showTips("每日开始时间不能为空");
                return false
            }
            if (isNullOrEmpty(data.AvailableTimeEnd)) {
                App.showTips("每日结束时间不能为空");
                return false
            }
            if (data.AvailableTimeBegin == data.AvailableTimeEnd) {
                App.showTips("每日开始时间不能等于结束时间");
                return false;
            }
            let AvailableTimeBegins = data.AvailableTimeBegin.split(":")
            let AvailableTimeEnds = data.AvailableTimeEnd.split(":")
            for (let i = 0; i < 3; i++) {
                if (AvailableTimeBegins[i] > AvailableTimeEnds[i]) {
                    App.showTips("每日开始时间不能大于结束时间");
                    return false;
                } else {
                    break
                }
            }
        }
        if (!data.HasSingeTotalAmountLimit) {
            data.SingeTotalAmountLimit = null
        }
        else {
            if (isNullOrEmpty(data.SingeTotalAmountLimit)) {
                App.showTips("单日总金额不能为空");
                return false;
            }
            if (Number(data.SingeTotalAmountLimit) > Number(data.ActivityTotalAmount)) {
                App.showTips("单日总金额不能大于活动总金额");
                return false;
            }
        }
        if (!data.HasSingeTotalNumberLimit) {
            data.SingeTotalNumberLimit = null
        }
        else {
            if (isNullOrEmpty(data.SingeTotalNumberLimit)) {
                App.showTips("单日总笔数不能为空");
                return false;
            }
            if (Number(data.SingeTotalNumberLimit) > Number(data.ActivitiesTotalNumber)) {
                App.showTips("单日总笔数不能大于活动总笔数");
                return false;
            }
        }

        if (data.OrderDeductionRatio > 100 || data.OrderDeductionRatio < 0) {
            App.showTips("整单抵扣比率不能大于100或小于0");
            return false;
        }
        data.Shops = []
        if ($("#SelectShops").data("sobjs")) {
            $("#SelectShops").data("sobjs").forEach(x => {
                data.Shops.push({ "ShopId": x.ShopID, "ShopName": x.ShopName })
            })
        }
        if (data.Shops.length == 0) {
            App.showTips("请选择店铺");
            return false;
        }
        data.CardRules = []
        $.each($("#CardRule tr"), function (index, ele) {
            if ($(ele).find("input[type='checkbox']").attr("checked")) {
                let item = {
                    "CardId": $(ele).find("td:first input").data("cardid"),
                    "CardTitle": $(ele).find("td:first").text(),
                    "CashInRatio": $(ele).find("td:eq(1) input").val(),
                    "CashNumberLimit": $(ele).find("td:eq(2) input").val(),
                    "SingleShopNumberLimit": $(ele).find("td:eq(3) input").val(),
                    "CreditLimit": $(ele).find("td:eq(4) input").val(),
                    "SingleShopCreditLimit": $(ele).find("td:eq(5) input").val(),
                    "SingleMinDeductionAmount": $(ele).find("td:eq(6) input").val(),
                    "SingleMaxDeductionAmount": $(ele).find("td:eq(7) input").val()
                }
                data.CardRules.push(item)
            }
        });
        if (data.CardRules.length == 0) {
            App.showTips("请至少选择一个会员等级");
            return false;
        }
        for (let item in data.CardRules) {
            if (isNullOrEmpty(data.CardRules[item].CashInRatio)) {
                App.showTips(data.CardRules[item].CardTitle + "抵现比例" + "不能为空");
                return false
            }
            if (data.CardRules[item].CashInRatio <= 0) {
                App.showTips(data.CardRules[item].CardTitle + "抵现比例" + "必须大于0");
                return false
            }
            if (isNullOrEmpty(data.CardRules[item].CashNumberLimit)) {
                App.showTips(data.CardRules[item].CardTitle + "抵现笔数限制" + "不能为空");
                return false
            }
            if (isNullOrEmpty(data.CardRules[item].SingleShopNumberLimit)) {
                App.showTips(data.CardRules[item].CardTitle + "单店笔数限制" + "不能为空");
                return false
            }
            if (Number(data.CardRules[item].SingleShopNumberLimit) > Number(data.CardRules[item].CashNumberLimit)) {
                App.showTips(data.CardRules[item].CardTitle + "单店笔数限制" + "不能大于抵现笔数限制");
                return false
            }
            //卡级抵扣金额限制
            var creditLimit = Number(data.CardRules[item].CreditLimit);
            if (isNullOrEmpty(data.CardRules[item].CreditLimit)) {
                App.showTips(data.CardRules[item].CardTitle + "抵现金额限制" + "不能为空");
                return false
            }
            if (data.CardRules[item].CreditLimit < 0) {
                App.showTips(data.CardRules[item].CardTitle + "抵现金额限制" + "不能小于0");
                return false
            }
            //卡级单店金额限制
            var singleShopCreditLimit = Number(data.CardRules[item].CreditLimit);
            if (isNullOrEmpty(data.CardRules[item].SingleShopCreditLimit)) {
                App.showTips(data.CardRules[item].CardTitle + "单店金额限制" + "不能为空");
                return false
            }
            if (data.CardRules[item].SingleShopCreditLimit < 0) {
                App.showTips(data.CardRules[item].CardTitle + "单店金额限制" + "不能小于0");
                return false
            }
            if (Number(data.CardRules[item].CreditLimit) < Number(data.CardRules[item].SingleShopCreditLimit)) {
                App.showTips(data.CardRules[item].CardTitle + "单店金额限制" + "不能大于抵现金额限制");
                return false
            }
            if (isNullOrEmpty(data.CardRules[item].SingleMinDeductionAmount)) {
                App.showTips(data.CardRules[item].CardTitle + "单笔最低抵扣金额" + "不能为空");
                return false
            }
            if (data.CardRules[item].SingleMinDeductionAmount < 0) {
                App.showTips(data.CardRules[item].CardTitle + "单笔最低抵扣金额" + "不能小于0");
                return false
            }
            if (isNullOrEmpty(data.CardRules[item].SingleMaxDeductionAmount)) {
                App.showTips(data.CardRules[item].CardTitle + "单笔最高抵扣金额" + "不能为空");
                return false
            }
            if (data.CardRules[item].SingleMaxDeductionAmount < 0) {
                App.showTips(data.CardRules[item].CardTitle + "单笔最高抵扣金额" + "不能小于0");
                return false
            }
            if (creditLimit != 0) {
                if (Number(data.CardRules[item].SingleMaxDeductionAmount) > Number(data.CardRules[item].CreditLimit)) {
                    App.showTips(data.CardRules[item].CardTitle + "单笔最高抵扣金额" + "不能大于抵现金额限制");
                    return false
                }
            }
            if (singleShopCreditLimit != 0) {
                if (Number(data.CardRules[item].SingleMinDeductionAmount) > Number(data.CardRules[item].SingleMaxDeductionAmount)) {
                    App.showTips(data.CardRules[item].CardTitle + "单笔最低抵扣金额" + "不能大于单笔最高抵扣金额");
                    return false
                }
            }
        }
        if (isNullOrEmpty(data.ActivityName)) {
            App.showTips("活动名称不能为空");
            return false
        }
        if (isNullOrEmpty(data.ActivityTime)) {
            App.showTips("请选择活动时间");
            return false
        }
        if (isNullOrEmpty(data.OrderDeductionRatio)) {
            App.showTips("整单抵扣比率不能为空");
            return false
        }
        if (isNullOrEmpty(data.ActivityTotalAmount)) {
            App.showTips("活动总金额不能为空");
            return false
        }
        if (data.ActivityTotalAmount < 0) {
            App.showTips("活动总金额不能小于0");
            return false
        }
        if (isNullOrEmpty(data.ActivitiesTotalNumber)) {
            App.showTips("活动总笔数不能为空");
            return false
        }
        let pageContent = $(document)
        $.ajax({
            url: "/IntegralDeductionRule/SaveIntegralDeductionRule",    //请求的url地址
            dataType: "json",   //返回格式为json
            contentType: "application/json",
            data: JSON.stringify(data),    //参数值
            type: "POST",   //请求方式
            success: function (res) {
                //请求成功时处理
                if (res.success == true) {
                    App.unblockUI(pageContent);
                    App.showTips('保存成功!', 2000, function () {
                        location.href = "/IntegralDeductionRule/IntegralDeductionRuleList?mallid=" + $("#MallID").val();
                    });
                } else {
                    App.unblockUI(pageContent);
                    var $msg = $("<div></div>");
                    if (res.dic != null) {
                        var $hr = function () {
                            return $("<hr />");
                        };
                        $.each(res.dic, function (o, index) {
                            if (index > 0) {
                                $msg.append($hr);
                            }
                            $msg.append("活动：" + o);
                            $msg.append("<br />")
                            $msg.append("会员卡级：" + this.Item1.join(','));

                            var shops = [];
                            $.each(this.Item2, function (s) {
                                shops.push(this.ShopName);
                            });
                            $msg.append("<br />")
                            $msg.append("商户：" + shops.join(','));
                        });
                    }
                    showErrModal($msg, res.err);
                }
            },
            error: function (res) {
                //请求出错处理
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }
    var showErrModal = function (msg, title) {
        if (title) {
            $('#modal_err_title').html(title);
        }
        $('#modal_err_body').html(msg);
        $('#modal_err').modal();
    }

    var handleEdit = function () {
        $("#SelectShops").click(function () {
            Page.selectShop($("#MallID").val(), this)
        })

        $('#ActivityTime').daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }
        });

        $('#ActivityTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#ActivityTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        initinputmask($("#AvailableTimeBegin"), {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        })

        initinputmask($("#AvailableTimeEnd"), {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        })

        $("#btnSave").click(function () {
            postData()
        })

        $("#HasAvailableWeek").change(function () {
            if ($(this).attr("checked")) {
                $(".HasAvailableWeek").removeClass("hideContent")
            } else {
                $(".HasAvailableWeek").addClass("hideContent")
            }
            $(this).attr("checked")
        })
        $("#HasAvailableTime").change(function () {
            if ($(this).attr("checked")) {
                $(".HasAvailableTime").removeClass("hideContent")
            } else {
                $(".HasAvailableTime").addClass("hideContent")
                $("#AvailableTimeBegin").val("")
                $("#AvailableTimeEnd").val("")
            }
            $(this).attr("checked")
        })
        $("#HasSingeTotalAmountLimit").change(function () {
            if ($(this).attr("checked")) {
                $("#SingeTotalAmountLimit").removeAttr("disabled")
            } else {
                $("#SingeTotalAmountLimit").val("")
                $("#SingeTotalAmountLimit").attr("disabled", "disabled")
            }
        })
        $("#HasSingeTotalNumberLimit").change(function () {
            if ($(this).attr("checked")) {
                $("#SingeTotalNumberLimit").removeAttr("disabled")
            } else {
                $("#SingeTotalNumberLimit").val("")
                $("#SingeTotalNumberLimit").attr("disabled", "disabled")
            }
        })
        $("#CardRule input[type='checkbox']").change(function () {
            if ($(this).attr("checked")) {
                $(this).parents("tr").find("input:gt(0)").removeAttr("disabled")
            } else {
                $(this).parents("tr").find("input:gt(0)").val("")
                $(this).parents("tr").find("input:gt(0)").attr("disabled", "disabled")
            }
        })
        $.each($("#CardRule tr"), function (index, ele) {
            if (!$(ele).find("td:first input").attr("checked")) {
                $(ele).find("input:gt(0)").attr("disabled", "disabled")
            }
        })
    }


    return {
        init: function () {
            handleEdit();
        }
    };
}();

var Page = function () {
    var opShop;
    var addShop = function (shops, sids) {
        opShop.data("sobjs", shops).data("sids", sids);
        $("#shopCount").text(shops.length)
    };

    var selectShop = function (mallid, target) {
        opShop = $(target);
        seller_shopIdList = opShop.data("sids") || [];

        unselected_shopIdList = [];
        unselected_shopIdList = $.unique(unselected_shopIdList);
        form = $("#formData")
        App.blockUI(form, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl + "/Coupons/SelectShopView?mallID=" + mallid,
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(form);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(form);
            }
        });
        return false;
    };
    return {
        addShop: addShop,
        selectShop: selectShop
    }
}();