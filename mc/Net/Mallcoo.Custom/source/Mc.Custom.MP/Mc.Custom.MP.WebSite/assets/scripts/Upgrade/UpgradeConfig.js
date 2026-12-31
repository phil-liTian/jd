
var seller_shopIdList = [];
var unselected_shopIdList = [];
isselectShop2 = false
var Page = function () {


    let initDate = function (selecter) {
        $(selecter).daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '后7天': [moment().format('YYYY-MM-DD'), moment().add(7, 'days').format('YYYY-MM-DD')],
                '后30天': [moment().format('YYYY-MM-DD'), moment().add(30, 'days').format('YYYY-MM-DD')],
                '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth()],
            },
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $(selecter).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            $(this).data("begin", picker.startDate.format('YYYY-MM-DD HH:mm:ss'))
            $(this).data("end", picker.endDate.format('YYYY-MM-DD HH:mm:ss'))
        });

        $(selecter).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $(this).data("begin", null)
            $(this).data("end", null)
        });

    }
    var form = $('#formInfo');

    var opShop;
    var curr_shop_row;
    var handleBasicInfo = function () {

        ACardLists = []
        Page.cardTypeList.forEach(item => {
            ACardLists.push({ id: item.ID, text: item.Name })
        });
        $.each($("input[name='ACards']"), function (index, ele) {
            $(ele).select2({
                placeholder: "请选择卡集",
                tags: ACardLists,
                formatSelection: function (shop) {
                    return shop.text;
                }
            });
            $(ele).val($(ele).data("initdata")).trigger('change')
        })

        $('#btnSave').click(function () {
            saveInfo();
        });

        $(document).delegate("a[name='ShopItem']", "click", function () {
            $(this).parents('tr').remove();
        });
        $(document).delegate("a[name='RuleItem']", "click", function () {
            $(this).parents('tr').remove();
        });

        $(document).delegate("a[name='ShopView']", "click", function () {
            var row = $(this).parents('tr');
            selectShop(row)
            //selectShop(selectShops, disabledsids);
        });

        $('body').on('click', '#table_2 input[type="checkbox"]', function (e) {
            var isAll = $(this).data("set");
            if ($(this).is(":checked")) {
                if (isAll == "allcardcheckboxes") {
                    $("#table_2 .group-checkable").attr("checked", true);
                    $("#table_2 .group-checkable").parent().addClass('checked');
                    $('#table_2 tbody input[type="checkbox"]').each(function (idx, inner) {
                        console.log(inner)
                        $(inner).attr("checked", true);
                        $(inner).parent().addClass('checked');
                        $(inner).closest("tr").find("input[type='text'],select,input[name='ACards']").removeAttr("disabled");
                    });
                }
                else {
                    $(this).attr("checked", true);
                    $(this).parent().addClass('checked');
                    $(this).closest("tr").find("input[type='text'],select,input[name='ACards']").removeAttr("disabled");
                }
            }
            else {
                if (isAll == "allcardcheckboxes") {
                    $("#table_2 .group-checkable").attr("checked", false);
                    $("#table_2 .group-checkable").parent().removeClass('checked');
                    $('#table_2 tbody input[type="checkbox"]').each(function (idx, inner) {
                        $(inner).attr("checked", false);
                        $(inner).parent().removeClass('checked');
                        $(inner).closest("tr").find("input[type='text'],select,input[name='ACards']").attr("disabled", true);
                    });
                }
                else {
                    $(this).attr("checked", false);
                    $(this).closest("tr").find("input[type='text'],select,input[name='ACards']").attr("disabled", true);
                    $(this).parent().removeClass('checked');
                }
            }

            // 全部选中
            var tablechecks = $("#table_2 tbody").find('input[type="checkbox"]');
            var all_checked = allchecked(tablechecks);
            if (all_checked) {
                $("#table_2 .group-checkable").attr("checked", true);
                var clear = setTimeout(function () {
                    $("#table_2 .group-checkable").parent().addClass('checked');
                    clearTimeout(clear);
                }, 100);
            } else {
                $("#table_2 .group-checkable").attr("checked", false);
                var clear = setTimeout(function () {
                    $("#table_2 .group-checkable").parent().removeClass('checked');
                    clearTimeout(clear);
                }, 100);
            }
            initNewCardTypeSelect()
        });

        $("#addUpRule").click(function () {
            var newr = $("#table_2 tr:last").clone()
            newr.find("input[type='checkbox']").val("-1").removeAttr("checked").parent("span").removeClass("checked")
            newr.find("td[name='cname']").html("<input style='width:200px' disabled='disabled' name='ACards'>")
            newr.find("input[name='diAmount']").val("").attr("disabled", "disabled")
            newr.find("select[name='NewCardType']").val("").attr("disabled", "disabled")

            newr.find("input[name='ACards']").select2({
                placeholder: "请选择卡集",
                tags: ACardLists,
                formatSelection: function (shop) {
                    return shop.text;
                }
            });
            newr.appendTo("#table_2 tbody")
            initNewCardTypeSelect()
        })
        initNewCardTypeSelect()

        initDate($(".TimeControl"))
    }

    var initNewCardTypeSelect = function () {
        selectval = []
        $.each($("select[name='NewCardType']"), function (index2, select) {
            if (select.value != "" && $(select).attr("disabled") !="disabled") {
                selectval.push(select.value)
            }
        });
        $.each($("select[name='NewCardType'] option"), function (index, ele) {
            if (selectval.indexOf(ele.value) != -1) {
                $(ele).attr("disabled", "disabled")
            } else {
                $(ele).removeAttr("disabled")
            }
        })
        $("select[name='NewCardType']").change(function (e) {
            initNewCardTypeSelect()
        });
    }

    var saveInfo = function () {
        // 判断金额是否合法
        var isValid = true;
        var msg = ""
        var CardTypeList = []
        $("#table_2 tbody tr").each(function (idx, item) {
            var ckx = $(item).find(".checkboxes")
            var isSelected = ckx.prop('checked');
            var amount = $(item).find("input[name='diAmount']").val() || '0'
            if (isSelected) {
                // 校验 金额与积分
                var reg = /^[1-9]\d*$/;
                if (!reg.test(amount)) {
                    isValid = false;
                    msg = "升级金额需为大于0的正整数"
                    return false;
                }
                var newCardType = $(item).find("select[name='NewCardType']");
                if (!newCardType[0].value) {
                    isValid = false;
                    msg = "请选择升级卡级"
                    return false;
                }
                if ($(ckx).val() == -1) {
                    $(item).find("input[name='ACards']").select2("val").forEach(cardId => {
                        CardTypeList.push({
                            OldCardType: { ID: cardId, Name: Page.cardTypeList.filter(x => x.ID == cardId)[0].Name },
                        NewCardType: { ID: newCardType[0].value, Name: $.trim($(newCardType).find("option:selected").text()) },
                        Amount: amount
                    })
                    })

                } else {
                    CardTypeList.push({
                        OldCardType: { ID: $(ckx).val(), Name: $.trim($(item).find("td[name='cname']").text()) },
                        NewCardType: { ID: newCardType[0].value, Name: $.trim($(newCardType).find("option:selected").text()) },
                        Amount: amount
                    })
                }
            }
        })
        if (!isValid) {
            App.showTips(msg);
            return false;
        }
        // 商户规则
        var specials = []
        $("#table_3 tbody tr").each(function (idx, item) {
            var shops = JSON.parse(decodeURIComponent($(item).data("item")))
            // 原始卡级别
            var old_level = $(item).children('td').eq(2).find("select")
            if (!$(old_level).val()) {
                isValid = false;
                msg = "请选择当前卡级"
                return false;
            }
            // 升级卡级别
            var new_level = $(item).children('td').eq(3).find("select")
            if (!$(new_level).val()) {
                isValid = false;
                msg = "请选择升级卡级"
                return false;
            }
            let begin = $(item).find(".TimeControl").data("begin");
            let end = $(item).find(".TimeControl").data("end");
            if (!begin || !end) {
                isValid = false;
                msg = "活动时间不正确"
                return false;
            }

            specials.push({
                OldCardType: { ID: $(old_level).val(), Name: $.trim($(old_level).find("option:selected").text()) },
                NewCardType: { ID: $(new_level).val(), Name: $.trim($(new_level).find("option:selected").text()) },
                Amount: 0,
                AmountType: 0,
                Shops: shops,
                BeginTime: begin,
                EndTime: end
            })
        });

        // 积分规则
        var rules = []
        $("#table_4 tbody tr").each(function (idx, item) {
            // 积分类型
            var RuleType = $(item).children('td').eq(0).find("select")
            if (!$(RuleType).val()) {
                isValid = false;
                msg = "请选择积分类型"
                return false;
            }
            // 会员卡级
            var CardType = $(item).children('td').eq(1).find("select")
            if (!$(CardType).val()) {
                isValid = false;
                msg = "请选择积分卡级"
                return false;
            }
            // 积分倍数
            var Multiple = $(item).children('td').eq(2).find("select")
            if (!$(Multiple).val()) {
                isValid = false;
                msg = "请选择积分倍数"
                return false;
            }
            // 校验 金额与积分
            var reg = /^[1-9]\d*$/;
            var amount = $(item).children('td').eq(3).find("input").val()
            if (!reg.test(amount)) {
                isValid = false;
                msg = "积分上限为大于0的正整数"
                return false;
            }
            rules.push({
                RuleType: $(RuleType).val(),
                CardType: { ID: $(CardType).val(), Name: $.trim($(CardType).find("option:selected").text()) },
                Multiple: $(Multiple).val(),
                LimitBonus: amount,
                Remark: $(item).children('td').eq(4).find("textarea").val()
            })
        });
        let SingleConsumption = []
        $("#table_5 tbody tr").each(function (idx, item) {
            var rule=  $(item).data("rule");
            var beginend = $(item).find('td:eq(0) input').val()
            if (!beginend) {
                isValid = false;
                msg = "请选择时间"
                return false;
            }
            let shops = $(item).find('td:eq(1) a').data("shops")
            if (!shops) {
                isValid = false;
                msg = "请选择商户"
                return false;
            }
            // 消费金额
            let Amount = $(item).find('td:eq(2)').find("input").val()
            var reg = /^[1-9]\d*$/;
            if (!reg.test(Amount)) {
                isValid = false;
                msg = "消费金额为大于0的正整数"
                return false;
            }

            // 积分倍数
            var Multiple = $(item).find('td:eq(3)').find("select").val()
            if (!Multiple) {
                isValid = false;
                msg = "请选择积分倍数"
                return false;
            }

            // 校验 金额与积分
            var LimitBonus = $(item).find('td:eq(4)').find("input").val()
            if (!reg.test(LimitBonus)) {
                isValid = false;
                msg = "积分上限为大于0的正整数"
                return false;
            }

            Limitreg = /^[0-9]\d*$/;
            // 每周上限名额
            var WeekLimit = $(item).find('td:eq(5)').find("input").val()
            if (!Limitreg.test(WeekLimit)) {
                isValid = false;
                msg = "周上限名额必须为正整数"
                return false;
            }
            // 每周上限名额
            var TotalLimit = $(item).find('td:eq(6)').find("input").val()
            if (!Limitreg.test(TotalLimit)) {
                isValid = false;
                msg = "总上限名额必须为正整数"
                return false;
            }
            // 是否包含基础积分
            var HasBasics = $(item).find('td:eq(7)').find("select").val()

            SingleConsumption.push({
                Id: rule ? rule.Id:0,
                BeginTime: beginend.split("~")[0],
                EndTime: beginend.split("~")[1],
                Shops: shops,
                Amount: Amount ,
                Multiple: Multiple,
                LimitBonus: LimitBonus,
                WeekLimit: WeekLimit,
                TotalLimit: TotalLimit,
                HasBasics: HasBasics
            })
        });

        if (!isValid) {
            App.showTips(msg);
            return false;
        }

        var pageContent = $("#pageContent");
        App.blockUI(pageContent, false);

        var formJson = { ID: $("#ID").val() }
        if (Page.HasCommonPolicys) {
            formJson.CommonPolicys = CardTypeList
        }
        if (Page.HasSpecialPolicys) {
            formJson.SpecialPolicys = specials
        }
        if (Page.HasSpecialBonusRules) {
            formJson.SpecialBonusRules = rules
        }
        if (Page.HasSingleConsumption) {
            formJson.SingleConsumptionRules = SingleConsumption
        }
        console.log(formJson)
        $.ajax({
            type: "POST",
            data: "formData=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/Upgrade/SaveUpgradeConfig?mallID=" + $("#MallID").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success == true) {
                        App.showTips("保存成功！", 1500, function () {
                            location.reload();
                        })
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
    }

    var selectShop = function (row) {
        isselectShop2 = false
        var opShop = $("#pageContent")
        if (typeof (row) == 'undefined') {
            curr_shop_row = null;
            seller_shopIdList = []
            disabledsids = []
            $("#table_3 tbody tr").each(function (idx, item) {
                unselected_shopIdList = unselected_shopIdList.concat(JSON.parse(decodeURIComponent($(item).data("sids"))))
            })
        }
        else {
            curr_shop_row = row;
            var subTrs = row.siblings();
            seller_shopIdList = JSON.parse(decodeURIComponent(row.data("sids")));
            unselected_shopIdList = []
            subTrs.each(function (idx, item) {
                unselected_shopIdList = disabledsids.concat(JSON.parse(decodeURIComponent($(item).data("sids"))))
            })
        }
        App.blockUI(opShop, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Coupons/SelectShopView?mallID=" + Tools.GetParam("mallid"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(opShop);
                $('#seller_Modal').modal('show');
                setTimeout(function () {
                    seller_shopIdList = []
                    unselected_shopIdList = []
                }, 500);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(opShop);
            }
        });
    }

    var selectShop2 = function (atag) {
        row = $(atag).parents("tr");
        let shops = row.find("[name='ShopView2']").data("shops");
        seller_shopIdList = []
        shops.forEach(x => {
            seller_shopIdList.push(x.ShopID)
        })
        isselectShop2=true
        curr_shop_row = row;
        var opShop = $("#pageContent")
        App.blockUI(opShop, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Coupons/SelectShopView?mallID=" + Tools.GetParam("mallid"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(opShop);
                $('#seller_Modal').modal('show');
                setTimeout(function () {
                    seller_shopIdList = []
                    unselected_shopIdList = []
                }, 500);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(opShop);
            }
        });
    }

    var addShop = function (shops, sids) {
        var shopNames = []
        for (var idx in shops) { shopNames.push(shops[idx].ShopName) }
        
        if (!isselectShop2) {
            if (curr_shop_row && curr_shop_row != null) {
                // 更新
                if (sids.length == 0) {
                    // 删除
                    $(curr_shop_row).remove()
                    curr_shop_row = null;
                    return;
                }
                // 
                var shopNames = []
                for (var idx in shops) { shopNames.push(shops[idx].ShopName) }
                $(curr_shop_row).data("sids", encodeURIComponent(JSON.stringify(sids)));
                $(curr_shop_row).data("item", encodeURIComponent(JSON.stringify(shops)));
                $(curr_shop_row).find("a[name='ShopView']").text(shopNames.join(","));
                curr_shop_row = null;
                return;
            }
            var levelTemplate = $("#cardLevelTemplate").html()
            var addHtml = "<tr data-sids='" + encodeURIComponent(JSON.stringify(sids)) + "' data-item='" + encodeURIComponent(JSON.stringify(shops)) + "'>"
            addHtml += "<td  style='word-break:break-all; word-wrap:break-word; white-space:inherit'><a name='ShopView' class='btn btn-default cont'>" + shopNames.join(",") + "</a></td>";
            // 类型
            addHtml += "<td><div class='form-group'><div class='col-md-10'><select class='form-control'><option value='0'>任意金额</option></select></div></div></td>";
            // 当前卡级
            addHtml += "<td>" + levelTemplate + "</td>"
            // 升级卡级
            addHtml += "<td>" + levelTemplate + "</td>"
            // 时间控件
            addHtml += "<td><input type=\"text\" class=\"form-control daterangepicker-large TimeControl\"></td>"
            // 操作
            addHtml += '<td><a name="ShopItem" class="btn btn-default">删除</a></td>'
            addHtml = $(addHtml)
            initDate(addHtml.find(".TimeControl"))
            $("#table_3 tbody").append(addHtml);
        } else {
            curr_shop_row.find("[name='ShopView2']").data("shops", shops)
            curr_shop_row.find("[name='ShopView2']").html(shopNames.join(","))
        }
    }

    //判断是否全部选中
    var allchecked = function (o) {
        var all_checked = true;
        if (o.length == 0) {
            if (!$("#table_2 thead").find('input[type="checkbox"]').prop('checked')) {
                all_checked = false;
                return false;
            }
        }
        o.each(function () {
            //判断是否全选
            if (this.checked == false) {
                all_checked = false;
                return false;
            }
        });
        return all_checked;
    }

    var addBonusRule = function () {
        var template = $("#ruleTemplate").find("tr").html()
        $("#table_4 tbody").append("<tr>" + template + "</tr>");
    }

    var addSingleConsumptionRule = function () {
        var template = $("#SingleConsumptionRuleTemplate").find("tr").html()
        $("#table_5 tbody").append("<tr>" + template + "</tr>");
        initDate($("#table_5 tbody tr:last td:first input"))
        $("#table_5 tbody tr:last td:eq(1) a").click(function () {
            selectShop2(this);
        });
        
    }
    return {
        init: function () {
            handleBasicInfo();
        },
        addShop: addShop,
        selectShop: selectShop,
        selectShop2: selectShop2,
        addBonusRule: addBonusRule,
        addSingleConsumptionRule: addSingleConsumptionRule
    };

}();
