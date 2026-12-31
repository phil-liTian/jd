
var busines_shopList = [];
var temp_busines_shopList = []; //从列表页点击编辑进入该页面，存储临时商户数据。
// 返回选择的商家ID
var seller_shopIdList = [];
// 控件不显示的商家ID
var seller_not_shopIdList = [];

// 因为 seller_shopIdList 和 busine_lastEditData 是控件定义好的变量，该页面有多个相同控件，所以需要数组来暂存这两个值。
var seller_shopIdListArray = [[]];
// 定义当前商户选择控件索引
var arrayIndex = 0;


var _readOnly = false;

var Edit = function () {
    var isPosting = false; //是否正在提交，防js重复提交

    var totalIdIndex = 1;
    var concessionIndex = [1];

    var selected_ProductList = [[]];

    var clearStartTime = function () {
        $("#StartTime").val("");
    }
    var clearEndTime = function () {
        $("#EndTime").val("");
    }

    // 校验参数
    var checkConcessionDoorValue = function (obj) {
        //获取是满额，还是满件
        var typeOfActive = $(":radio[name='TypeOfActive']:checked").val();

        if (typeOfActive == 1) { //满额
            let value = $(obj).val().replace(/[^\d.]/g, "");
            let newValue = value.replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //限制两位小数
            $(obj).val(newValue);
        }
        else {
            // 满件，限制整数
            let value = $(obj).val().replace(/[^\d.]/g, "");
            $(obj).val("");
            $(obj).val(Math.floor(value));
        }
    }

    // 校验参数
    var checkConcessionAmount = function (obj) {
        var tempName = $(obj).attr("name").split("_");

        if (tempName[3] == "Discount") {
            // 订单打折
            let value = $(obj).val().replace(/[^\d.]/g, "");

            let newValue = value.replace(/^(\-)*(\d+)\.(\d).*$/, '$1$2.$3'); //限制一位小数
            if (parseFloat(newValue) > 9.9) {
                $(obj).val("9.9");
            }
            else {
                $(obj).val(newValue);
            }
        } else {
            //其它
            let value = $(obj).val().replace(/[^\d.]/g, "");;
            let newValue = value.replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //限制两位小数
            $(obj).val(newValue);
        }
    }

    //两位小数验证
    var checkDecimal = function (obj) {
        //其它
        let value = $(obj).val().replace(/[^\d.]/g, "");;
        let newValue = value.replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //限制两位小数
        $(obj).val(newValue);
    }

    // 切换满减类型
    var changeTypeofActive = function (type) {
        var itemIndex = parseInt($("#addItem").prev().attr("itemIndex"));
        $("[name='Item_0']").nextAll("[itemIndex]").remove();
        $("#SubItem_0_0").nextAll("[index]").remove();
        concessionIndex[0] = 1;
        $("#AddSomeConcessionBtn_0").text("添加" + getChineseNumber(2) + "级优惠");
        $("#AddSomeConcession_0").show();
        clearInput(0);
        totalIdIndex = 1;
        concessionIndex = [1];
        if (type == 1) {
            $("[index]").each(function (i) {
                var indexList = $(this).attr("id").split('_');

                $("#SubItem_" + indexList[1] + "_" + indexList[2] + "_ConcessionDoor").attr("placeholder", "请输入金额");
                $("#SubItem_" + indexList[1] + "_" + indexList[2] + "_ConcessionDoor").next().text("元");
            })
        }
        else {
            $("[index]").each(function (i) {
                var indexList = $(this).attr("id").split('_');

                $("#SubItem_" + indexList[1] + "_" + indexList[2] + "_ConcessionDoor").attr("placeholder", "请输入件数");
                $("#SubItem_" + indexList[1] + "_" + indexList[2] + "_ConcessionDoor").next().text("件");
            })
        }
        var formData = $("#form1").serializeObject();
        if (formData["DiscountRuleType_0"] == "2") {
            $("#AddSomeConcession_0").hide();
        } else {
            $("#AddSomeConcession_0").show();
        }

        for (var i = 1; i <= itemIndex; i++) {
            if (!!selected_ProductList[i]) {
                selected_ProductList[i] = [];
            }
            if (!!seller_shopIdListArray[i]) {
                seller_shopIdListArray[i] = [];
            }
        }
    }

    // 切换参与的商户
    var changeJoinShop = function (obj) {
        var itemIndex = $(obj).parents("[itemIndex]").attr("itemIndex");
        $(obj).parent().addClass("checked");
        $(":radio[name='JoinShop_" + itemIndex + "'][value!='" + $(obj).val() + "']").parent().removeClass("checked");
        // 全部商户
        if ($(obj).attr("value") == 1) {
            $("#seller_DivModal_" + itemIndex).hide();

            // 若选择全部商户，则不能继续添加 ‘业态/商户优惠’
            $("#addItem").hide();
            $("#SplitLine_" + itemIndex).hide();

            // 移除添加过的 '业态/商户优惠'
            $(obj).parents("[itemIndex]").nextAll("[itemIndex]").remove();
            $(".seller_budget_" + itemIndex).hide();
        }
        else {
            $("#seller_DivModal_" + itemIndex).show();

            // 若选择部分商户，则可以继续添加 ‘业态/商户优惠’
            $("#addItem").show();
            $("#SplitLine_" + itemIndex).show();
            if ($("#OpenBudget").bootstrapSwitch('state')) {
                $(".seller_budget_" + itemIndex).show();
            } else {
                $(".seller_budget_" + itemIndex).hide();
            }
        }
        delBudget(itemIndex);
    }

    // 切换优惠规则类型
    var changeDiscountRuleType = function (obj) {
        var itemIndex = $(obj).attr("name").split("_")[1];

        $(obj).parent().addClass("checked");
        $(":radio[name='DiscountRuleType_" + itemIndex + "'][value!='" + $(obj).val() + "']").parent().removeClass("checked");

        if ($(obj).val() == 1) {
            // 阶梯满减
            $("#AddSomeConcession_" + itemIndex).show();
            $(obj).parents(".radio-list").next().show();
            $("#SubItem_" + itemIndex + "_0 > div:first-child").show();

            $("#SubItem_" + itemIndex + "_0_ConcessionDoor").prev().text("满");

            $(":radio[name='SubItem_" + itemIndex + "_0_ConcessionContent'][value='2']").parents(".radio-inline").show();
            $("#SubItem_" + itemIndex + "_0_LimitAmount").hide();
            $("#SubItem_" + itemIndex + "_0_LimitAmountTips").hide();
        }
        else {
            // 循环满减
            $("#AddSomeConcession_" + itemIndex).hide();
            $(obj).parents(".radio-list").next().hide();
            $("#SubItem_" + itemIndex + "_0").nextAll("[index]").remove();
            $("#SubItem_" + itemIndex + "_0 > div:first-child").hide();

            $("#SubItem_" + itemIndex + "_0_ConcessionDoor").prev().text("每满");
            $(":radio[name='SubItem_" + itemIndex + "_0_ConcessionContent'][value='2']").parents(".radio-inline").hide();
            $("input[name='SubItem_" + itemIndex + "_0_ConcessionContent'][value=1]").attr("checked", true);

            concessionIndex[itemIndex] = 1;
            $("#AddSomeConcessionBtn_" + itemIndex).text("添加" + getChineseNumber(2) + "级优惠");
            $("#SubItem_" + itemIndex + "_0_LimitAmount").show();
            $("#SubItem_" + itemIndex + "_0_LimitAmountTips").show();

        }

        // 清空输入参数
        clearInput(itemIndex);
    }

    var clearInput = function (itemIndex) {
        $("#SubItem_" + itemIndex + "_0_ConcessionDoor").val("");
        $(":radio[name='SubItem_" + itemIndex + "_0_ConcessionContent'][value='1']").parent().addClass('checked').prop("checked", true)
        $(":radio[name='SubItem_" + itemIndex + "_0_ConcessionContent'][value='2']").parent().removeClass('checked').prop("checked", false)
        showConcessionContent($(":radio[name='SubItem_" + itemIndex + "_0_ConcessionContent'][value='1']"));

        clearSubInput(itemIndex, 0);
    }

    var clearSubInput = function (itemIndex, subIndex) {
        $("[name='SubItem_" + itemIndex + "_" + subIndex + "_Discount']").val("");
        $("[name='SubItem_" + itemIndex + "_" + subIndex + "_ConcessionAmount']").val("");
        $("[name='SubItem_" + itemIndex + "_" + subIndex + "_LimitAmount']").val("");
    }

    // 选择商户数据
    var sellerChoose = function (obj) {
        arrayIndex = $(obj).attr("id").split("_")[2];
        seller_shopIdList = seller_shopIdListArray[arrayIndex];
        seller_not_shopIdList = [].concat.apply([], seller_shopIdListArray.filter(check_seller_not_shopIdList));
        var itemIndex = parseInt($("#addItem").prev().attr("itemIndex"));
        //已选中的商品对应的商户也不能被选
        for (var i = 0; i < itemIndex; i++) {
            $("#selectedProduct_" + i + " .select-table-tr").each(function (index, e) {
                seller_not_shopIdList.push($(e).children("div:first").attr("data-shopid"));
            })
        }

        Edit.initSelShopList();
    }

    var check_seller_not_shopIdList = function (id, index) {
        return index != arrayIndex;
    }

    // 弹出选择商户控件
    var initSelShopList = function () {
        var pageContent = $('#seller_DivModal_' + arrayIndex);
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_MP + "SelBusiness/Index?mallId=" + $('#MallID').val(),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);

                $("#seller_DivModal_" + arrayIndex).addClass('seller_SelShopCss');
                $('#seller_Modal').modal('show');

                // 如果是查看，则隐藏 确定 按钮
                if (_readOnly == true) {
                    $("#btnConfirmSeller").hide();
                }
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    $(document).delegate("#btnConfirmSeller", "click", function () {

        //})
        //$('#seller_Modal').on('hide.bs.modal', function () {

        temp_busines_shopList = [];

        // 校验当前选择的商户列表是否与之前选择的重叠
        var temp_seller_shopIdListArray = JSON.parse(JSON.stringify(seller_shopIdListArray));
        temp_seller_shopIdListArray.splice(arrayIndex, 1);
        var tempArray = [].concat.apply([], temp_seller_shopIdListArray);

        var resultNameArray = [];

        for (var i = 0; i < seller_shopIdList.length; i++) {
            for (var j = 0; j < tempArray.length; j++) {
                if (tempArray[j] == seller_shopIdList[i]) {
                    resultNameArray.push(findName(seller_shopIdList[i]));
                    break;
                }
            }
        }

        if (resultNameArray.length > 0) {
            App.showTips('商户【' + resultNameArray.join('，') + '】重复');
            return;
        }

        seller_shopIdListArray[arrayIndex] = seller_shopIdList;

        //预算调整
        var budgetItems = getShopBudgetItems(arrayIndex);
        if (budgetItems.length > 0) {
            for (var i = 0; i < budgetItems.length; i++) {
                var index = $.inArray(budgetItems[i].ShopID + "", seller_shopIdList);
                if (index < 0) {
                    budgetItems.splice(i, 1);
                }
            }
            getCurrentShopBudget(arrayIndex);
        }


        // 更新选择的商家数量
        $(".has-Business-Select-Num_" + arrayIndex).text(seller_shopIdList.length);
    })

    // 优惠内容单选按钮切换时隐藏显示相关内容
    var showConcessionContent = function (obj) {
        var id = $(obj).parents("[index]").attr("id");

        $(obj).parent().addClass("checked");
        $(":radio[name='" + id + "_ConcessionContent'][value!='" + $(obj).val() + "']").parent().removeClass("checked");

        if ($(obj).attr("value") == 1) {
            $("#" + id + "_ConcessionAmount").show();
            $("#" + id + "_Discount").hide();
        }
        else {
            $("#" + id + "_ConcessionAmount").hide();
            $("#" + id + "_Discount").show();
        }

        clearSubInput(id.split("_")[1], id.split("_")[2]);
    }

    // 添加多级优惠
    var addSomeConcession = function (obj) {
        // 获取当前是第几组 业态/商户 优惠规则
        var itemIndex = parseInt($(obj).parents("[itemIndex]").attr("itemIndex"));

        var currentConcessionIndex = concessionIndex[itemIndex];

        if (currentConcessionIndex <= 5) {
            var newTxt = "";
            var formData = $("#form1").serializeObject();
            if (formData.TypeOfActive == 1) {
                newTxt = $("#SubItemTemplate").html().replace(new RegExp("ItemIndex", "g"), itemIndex).replace(new RegExp("SubIndex", "g"), currentConcessionIndex).replace('Index', currentConcessionIndex).replace('#', getChineseNumber(currentConcessionIndex + 1));
            } else if (formData.TypeOfActive == 2) {
                newTxt = $("#SubItemTemplateForQuantity").html().replace(new RegExp("ItemIndex", "g"), itemIndex).replace(new RegExp("SubIndex", "g"), currentConcessionIndex).replace('Index', currentConcessionIndex).replace('#', getChineseNumber(currentConcessionIndex + 1));
            }
            $("#AddSomeConcession_" + itemIndex).before(newTxt);
            $("input[name=SubItem_" + itemIndex + "_" + currentConcessionIndex + "_ConcessionContent][value=1]").click();

            totalIdIndex++;
            currentConcessionIndex++;

            concessionIndex[itemIndex] = currentConcessionIndex;
            if (currentConcessionIndex >= 5) {
                // 已经添加了五级优惠，隐藏添加按钮
                $("#AddSomeConcession_" + itemIndex).hide()
            }
            else {
                $(obj).text("添加" + getChineseNumber(currentConcessionIndex + 1) + "级优惠");
            }
        }

        //initSelectCheckboxRadio(); 
    }

    var crossShopBtn = ' <input type="checkbox" id="IsCrossShop_¥" name="IsCrossShop_¥" class="make-switch" data-on="success" data-off="warning" /> <div style="font-size: 13px; margin-top: 10px; color: #888;"> 关闭后则按单店铺计算满减规则 </div>';
    // 添加业态/商户优惠
    var addItem = function () {
        var itemIndex = parseInt($("#addItem").prev().attr("itemIndex"));
        var newHtml = "";
        var formData = $("#form1").serializeObject();
        if (formData.TypeOfActive == 1) {
            newHtml = $("#ItemTemplate").html().replace(new RegExp("¥", "g"), itemIndex + 1);
        } else if (formData.TypeOfActive == 2) {
            newHtml = $("#ItemTemplateForQuantity").html().replace(new RegExp("¥", "g"), itemIndex + 1);
        }
        $("#addItem").before(newHtml);
        $("input[name=DiscountRuleType_" + (itemIndex + 1) + "][value=1]").click();
        $("input[name=JoinShop_" + (itemIndex + 1) + "][value=1]").parent().addClass("checked");
        concessionIndex.push(1);
        if (!seller_shopIdListArray[itemIndex]) {
            seller_shopIdListArray.push([]);
        }
        if (!selected_ProductList[itemIndex]) {
            selected_ProductList.push([]);
        }
        selectMode(itemIndex + 1);
        //$("#addItem").hide();

        //initSelectCheckboxRadio();
        var index = itemIndex + 1;
        var joinType = $(":radio[name='JoinShop_" + index + "']:checked").val();
        var joinMode = $("#joinMode_" + index).val();
        if (joinMode == 1 && joinType == 2 && $("#OpenBudget").bootstrapSwitch('state')) {
            $(".seller_budget_" + index).show();
        } else {
            $(".seller_budget_" + index).hide();
        }
        $(".CrossShop_Div_" + (itemIndex + 1)).html(crossShopBtn.replace(new RegExp("¥", "g"), itemIndex + 1));
        $("#IsCrossShop_" + (itemIndex + 1)).bootstrapSwitch('state', true)
    }

    //  删除某一级优惠
    var deleteSub = function (obj) {
        // 获取当前是第几组 业态/商户 优惠规则
        var itemIndex = parseInt($(obj).parents("[itemIndex]").attr("itemIndex"));

        var currentConcessionIndex = parseInt(concessionIndex[itemIndex]); concessionIndex

        $(obj).parents("[index]").nextAll("[index]").each(function (i) {
            var index = parseInt($(this).attr("index"));
            var newIndex = index - 1;
            $(this).attr("index", newIndex);
            $(this).find("[name='SubTitle_" + itemIndex + "']").text(getChineseNumber(index) + "级优惠");
        })

        $(obj).parents("[index]").remove();


        currentConcessionIndex--;
        $("#AddSomeConcessionBtn_" + itemIndex).text("添加" + getChineseNumber(currentConcessionIndex + 1) + "级优惠");

        if (currentConcessionIndex < 5) {
            $("#AddSomeConcession_" + itemIndex).show();
        }

        concessionIndex[itemIndex] = currentConcessionIndex;
    }

    // 删除某一组优惠
    var deleteGroup = function (obj) {
        var itemIndex = parseInt($(obj).parents("[itemIndex]").attr("itemIndex"));
        $(obj).parents("[itemIndex]").remove();
        concessionIndex[itemIndex] = 1;
        seller_shopIdListArray.splice(itemIndex, 1);
        selected_ProductList[itemIndex] = [];
        delBudget(itemIndex);
        $("#addItem").show();
    };

    var getChineseNumber = function (number) {
        if (number < 1 || number > 5) {
            return number;
        }
        switch (number) {
            case 2: return "二";
            case 3: return "三";
            case 4: return "四";
            case 5: return "五";
            case 6: return "六";
        }
    }

    var initSelectCheckboxRadio = function () {
        $("select, input:checkbox, input:radio, input:file").uniform();
    }

    var doEdit = function () {
        if (isPosting == true) {
            App.showTips('正在保存，请稍候！');
            return;
        }
        else {
            isPosting = true;
        }

        var formData = $("#form1").serializeObject();

        // 组装请求参数
        var postData = {
            ID: formData.ID,
            MallID: formData.MallID,
            moneyOffType: formData.TypeOfActive,
            name: formData.ActiveName,
            beginTime: formData.StartTime,
            endTime: formData.EndTime,
            OpenBudget: $("#OpenBudget").bootstrapSwitch('state'),
            TotalBudget: formData.TotalBudget,
            BudgetDesc: formData.BudgetDesc,
            isOnline: false,
            status: 1,
            moneyOffDiscountList: []
        };

        $("#form1 [itemIndex]").each(function (i) {
            var firstItem = $(this).attr("name").split("_")[1];
            var item = {
                UniqueCode: formData["UniqueCode_" + firstItem],
                JoinMode: formData["JoinMode_" + firstItem],
                JoinType: formData["JoinShop_" + firstItem],
                IsCrossShop: formData["IsCrossShop_" + firstItem]=="on",
                //isAllShop: formData["JoinShop_" + firstItem],
                //joinShopList: [],
                Items: [],
                discountRuleType: formData["DiscountRuleType_" + firstItem],
                discountRuleList: [],
                budgetList: []
            };
            if (item.JoinMode + "" === "2") {
                item.JoinType = "3";
            }
            //选择商户
            if (item.JoinMode == 1 || item.JoinMode == "1") {
                var currentArray = seller_shopIdListArray[firstItem];
                console.log(currentArray);
                for (var i = 0; i < currentArray.length; i++) {
                    item.Items.push({
                        ShopId: currentArray[i],
                        ShopName: findName(currentArray[i])
                    });
                }
            } else {//选择商品
                item.Items = selected_ProductList[firstItem];
                //$("#selectedProduct_" + firstItem + " table tbody tr").each(function (index, e) {
                //    item.Items.push({
                //        ProductID: parseInt($(e).children("td:first").attr("data-productid")),
                //        ShopName: $(e).children("td:first").attr("data-shopname"),
                //        ProductName: $(e).children("td:first").attr("data-productname"),
                //        PropertyValueIds: $(e).children("td:first").attr("data-propertyvalueids"),
                //        ShopId: $(e).children("td:first").attr("data-shopid")
                //    })
                //})
            }

            $(this).children("div [index]").each(function (i) {
                var secondItem = $(this).attr("id").split("_")[2];
                var subItem = {

                    satisfyAmount: formData["SubItem_" + firstItem + "_" + secondItem + "_ConcessionDoor"],
                    discountType: formData["SubItem_" + firstItem + "_" + secondItem + "_ConcessionContent"],
                    discount: null,
                    limitAmount: formData["SubItem_" + firstItem + "_" + secondItem + "_LimitAmount"]
                };
                if (subItem.discountType == 1) {
                    subItem.discount = formData["SubItem_" + firstItem + "_" + secondItem + "_ConcessionAmount"];
                }
                else {
                    subItem.discount = Math.round(parseFloat(formData["SubItem_" + firstItem + "_" + secondItem + "_Discount"]) * 10) / 100;
                }

                item.discountRuleList.push(subItem);
            });
            item.budgetList = getShopBudgetItems(firstItem);
            postData.moneyOffDiscountList.push(item);
        });

        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/MoneyOff/DoEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = "/MoneyOff/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('保存失败！' + res.err);
                    isPosting = false;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
                isPosting = false;
            }
        });
    };

    var findName = function (id) {
        var tempArray = temp_busines_shopList.length == 0 ? busines_shopList.data : temp_busines_shopList;
        for (var i = 0; i < tempArray.length; i++) {
            if (tempArray[i].ID == id) {
                return tempArray[i].Name;
            }
        }

        return null;
    }

    var handle = function () {

        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            minuteStep: 1,
            forceParse: 0
        });

        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            minuteStep: 1,
            forceParse: 0
        });

        $(document).delegate("#OpenBudget", "switchChange.bootstrapSwitch", function () {
            var isChecked = $(this).is(':checked');
            var itemIndex = parseInt($("#addItem").prev().attr("itemIndex"));
            for (var i = 0; i <= itemIndex; i++) {
                var joinMode = $("#joinMode_" + i).val();
                var joinType = $(":radio[name='JoinShop_" + i + "']:checked").val();
                //仅打开活动预算以及参与方式为按商户才可以配置预算
                if (joinMode == 1 && joinType == 2 && isChecked) {
                    $(".seller_budget_" + i).show();
                } else {
                    $(".seller_budget_" + i).hide();
                }
            }
            if (isChecked) {
                $(".budgetDiv").show();
            }
            else {
                $(".budgetDiv").hide();
            }
        });

    }

    // 由列表页面点击编辑按钮时，需要通过数据初始化以下参数。
    var initParams = function (str) {
        // str 是 MoneyOff 实体对应的字符串。
        str = str.replace(/\n/g, "\\n").replace(/\r/g, "\\r");
        var obj = eval('(' + str + ')');
        if (obj.MoneyOffDiscountList != null) {
            $("#AddSomeConcessionBtn_" + 0).text("");
            for (var i = 0; i < obj.MoneyOffDiscountList.length; i++) {
                var temp = [];
                if (obj.MoneyOffDiscountList[i].Items != null) {
                    obj.MoneyOffDiscountList[i].Items.forEach(function (val, index) {
                        temp.push(val.ProductId);
                        temp_busines_shopList.push({ ID: val.ShopId, Name: val.ShopName });
                    });
                }

                seller_shopIdListArray[i] = temp_busines_shopList;
                var len = obj.MoneyOffDiscountList[i].DiscountRuleList.length;
                concessionIndex[i] = len;
                if (obj.MoneyOffDiscountList[i].DiscountRuleType == 2) {
                    $("#SubItem_" + i + "_0").nextAll("[index]").remove();
                    $("#SubItem_" + i + "_0 > div:first-child").hide();
                    $("#lab_" + i).hide();
                }
                $("#AddSomeConcessionBtn_" + i).text("添加" + getChineseNumber(len + 1) + "级优惠");
                if (len == 5 || obj.MoneyOffDiscountList[i].DiscountRuleType == 2) {
                    $("#AddSomeConcession_" + i).hide();
                }
                if (obj.MoneyOffDiscountList[i].JoinMode == 1 && obj.MoneyOffDiscountList[i].JoinType == 1) {
                    $("#addItem").hide();
                }
            }
        }
    }
    //商品选择确认
    var selectProductOk = function (list) {
        var tableHtml = "";

        if (!selected_ProductList[currentIndex]) {
            selected_ProductList[currentIndex] = [];
        }
        var temp_SelectedList = selected_ProductList[currentIndex]
        for (var i = 0; i < list.length; i++) {
            temp_SelectedList.push({
                PhotoFullUrl: list[i].PhotoFullUrl,
                ProductCode: list[i].ProductCode,
                ProductId: list[i].ProductID,
                ProductName: list[i].ProductName,
                PropertyValueIds: list[i].PropertyValueIds,
                PropertyValueNames: list[i].PropertyValueNames,
                ShopId: list[i].ShopId,
                ShopName: list[i].ShopName,
                StoreCount: list[i].StoreCount,
                SumPrice: list[i].SumPrice,
            })
        }
        list = temp_SelectedList
        selected_ProductList[currentIndex] = list;
        for (var i = 0; i < 5; i++) {
            if (!list[i]) {
                break;
            }
            var item = list[i];
            tableHtml += $("#tableTrData").html();
            tableHtml = tableHtml.replace(/\$img/g, item.PhotoFullUrl).replace(/\$productCode/g, item.ProductCode)
                .replace(/\$shopName/g, item.ShopName).replace(/\$productName/g, item.ProductName)
                .replace(/\$propertyValueNames/g, item.PropertyValueNames).replace(/\$storeCount/g, item.StoreCount)
                .replace(/\$sumPrice/g, item.SumPrice).replace(/\$propertyValueIds/g, item.PropertyValueIds).replace(/\$productId/g, item.ProductID)
                .replace(/\$index/g, currentIndex).replace(/\$shopId/g, item.ShopId);
        }
        $("#selectedProduct_" + currentIndex).html(tableHtml);
        $("#selectProductNum_" + currentIndex).html(list.length);
        if (list.length > 0) {
            $("#selectedProduct-div_" + currentIndex).show();
        } else {
            $("#selectedProduct-div_" + currentIndex).hide();
        }
        var pageHtml = getPageHtml(currentIndex, 1, 5, list.length);
        $(".select-product-page_" + currentIndex).html(pageHtml);
    }
    var currentIndex = 0;
    //打开商品选择弹框
    var openModal = function (index) {
        currentIndex = index;
        var selectedList = [];
        var joinedProducts = [];
        var itemIndex = parseInt($("#addItem").prev().attr("itemIndex"));
        for (var i = 0; i <= itemIndex; i++) {
            if (!selected_ProductList[i]) {
                continue;
            }
            if (currentIndex === i) {
                selected_ProductList[i].forEach(function (v) {
                    joinedProducts.push(v.PropertyValueIds);
                });

            } else {
                var joinMode = parseInt($("#joinMode_" + i).val())
                if (joinMode == 1) {
                    if (!seller_shopIdListArray[i]) {
                        seller_shopIdListArray[i] = [];
                    }
                    seller_shopIdListArray[i].forEach(function (e) {
                        selectedList.push(parseInt(e))
                    });
                } else {
                    selected_ProductList[i].forEach(function (v) {
                        joinedProducts.push(v.PropertyValueIds);
                    });
                    //selected_ProductList[i].forEach(function (e) {
                    //    selectedList.push(parseInt(e.ShopId))
                    //})
                }

            }
        }
        var joinedShops = selectedList;
        //for (var i = 0; i < selectedList.length; i++) {
        //    joinedShops.push(parseInt(selectedList[i].ShopId));
        //}
        select_Sku.openModal([], joinedProducts, joinedShops);
    }
    //选择参与模式
    var selectMode = function (index) {
        var mode = parseInt($("#joinMode_" + index).val());
        $(".shopDiv_" + index).show();
        $(".productDiv_" + index).hide();
        if (mode == 1) {
            $(".shopDiv_" + index).show();
            $(".productDiv_" + index).hide();
            $(".crossShop_" + index).show();
            if (index > 0) {
                $(":radio[name='JoinShop_" + index + "'][value='2']").parent().addClass("checked");
                $(":radio[name='JoinShop_" + index + "'][value!='2']").parent().removeClass("checked");
                $(":radio[name='JoinShop_" + index + "'][value='2']").attr("checked", true);
            } else {
                $(":radio[name='JoinShop_" + index + "'][value='1']").attr("checked", true);
                $(":radio[name='JoinShop_" + index + "'][value='1']").parent().addClass("checked");
                $(":radio[name='JoinShop_" + index + "'][value!='1']").parent().removeClass("checked");
            }
            selected_ProductList[index] = [];
            $("#selectedProduct_" + index).html("");
            $("#selectedProduct-div_" + index).hide();
            $("#selectProductNum_" + index).html(0);
            $(".select-product-page_" + index).html("");

            if (index > 0) {
                $(":radio[name='JoinShop_" + index + "'][value='2']").click();
            } else {
                $(":radio[name='JoinShop_" + index + "'][value='1']").click();
            }
            //预算配置
            if ($("#OpenBudget").bootstrapSwitch('state')) {
                var joinType = $(":radio[name='JoinShop_" + index + "']:checked").val();
                var joinMode = $("#joinMode_" + index).val();
                if (joinMode == 1 && joinType == 2) {
                    $(".seller_budget_" + index).show();
                } else {
                    $(".seller_budget_" + index).hide();
                }
            } else {
                $(".seller_budget_" + index).hide();
            }
        } else if (mode == 2) {
            $(".seller_budget_" + index).hide();
            $(".shopDiv_" + index).hide();
            $(".crossShop_" + index).hide();
            $(".productDiv_" + index).show();
            $(":radio[name='JoinShop_" + index + "'][value='3']").parent().addClass("checked");
            $(":radio[name='JoinShop_" + index + "'][value!='3']").parent().removeClass("checked");
            $(":radio[name='JoinShop_" + index + "'][value='3']").attr("checked", true);
            seller_shopIdListArray[index] = [];
            $(".has-Business-Select-Num_" + index).html(0);
        }
        if (mode == 1 && $(":radio[name='JoinShop_" + index + "']:checked").val() == 1) {
            //显示添加业态/商户优惠
            $("#seller_DivModal_" + index).hide();
            // 若选择部分商户，则可以继续添加 ‘业态/商户优惠’
            $("#addItem").hide();
            $("#SplitLine_" + index).hide();
        } else {
            //显示添加业态/商户优惠
            $("#seller_DivModal_" + index).show();
            // 若选择部分商户，则可以继续添加 ‘业态/商户优惠’
            $("#addItem").show();
            $("#SplitLine_" + index).show();
        }
        delBudget(index);
    }
    //删除已选择商品
    var delSelectProduct = function (obj, id) {
        var divIndex = parseInt($(obj).attr("data-index"));
        //$(obj).parent().parent().remove();
        var list = selected_ProductList[divIndex];
        for (var i = 0; i < list.length; i++) {
            if (list[i].PropertyValueIds === id) {
                list.splice(i, 1);
                break;
            }
        }
        $("#selectProductNum_" + divIndex).html(list.length);
        if (list.length > 0) {
            $("#selectedProduct-div_" + divIndex).show();
        } else {
            $("#selectedProduct-div_" + divIndex).hide();
        }
        getItemList(divIndex, 1, 5);
    }

    //获取分页html
    var getPageHtml = function (index = 0, pageindex = 1, pagesize = 10, total = 0) {
        if (total === 0) {
            return "";
        }
        var pageCount = Math.floor(total / pagesize);
        if (total % pagesize > 0) {
            pageCount += 1;
        }
        pageindex = pageindex < 1 ? 1 : pageindex;
        pageindex = pageindex > pageCount ? pageCount : pageindex;
        var iFirst = pageindex - 2;
        var iLast = pageindex + 3;
        if (iFirst < 1) { iFirst = 1; }
        if (pageindex < 3) { iLast = 5; }
        if (iLast > pageCount) { iLast = pageCount; }
        var pageHtml = "<div style=\"display: flex;\"><ul class=\"pagination pagination-sm fl\">";
        var isFirst = pageindex <= 1;
        var isLast = pageindex >= pageCount;
        pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : "Edit.getItemList(" + index + ",1," + pagesize + ")") + "\"") + ">首页</a></li>";
        pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : "Edit.getItemList(" + index + "," + (pageindex - 1) + "," + pagesize + ")") + "\"") + ">« </a></li>";
        for (var i = iFirst; i <= iLast; i++) {
            if (i === pageindex) {
                pageHtml += "<li class=\"active\" title=\"第" + i + "页\"><a href=\"####\">" + i + "</a></li>";
            } else {
                pageHtml += "<li><a title=\"转到第" + i + "页\" href=\"javascript:void(0);\" onclick=\"Edit.getItemList(" + index + "," + i + "," + pagesize + ")\">" + i + "</a></li>";
            }
        }
        pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : "Edit.getItemList(" + index + "," + (pageindex + 1) + "," + pagesize + ")") + "\"") + ">»</a></li>";
        pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : "Edit.getItemList(" + index + "," + pageCount + "," + pagesize + ")") + "\"") + ">尾页</a></li>";
        pageHtml += "</ul>";
        pageHtml += "<div style=\"padding:15px; \" class=\"record-count\">共" + total + "条数据, 共" + pageCount + "页</div>";
        pageHtml += "</div>";
        return pageHtml;
    }
    var getItemList = function (index, pageindex, pagesize = 5) {
        var tableHtml = "";

        if (!selected_ProductList[index]) {
            selected_ProductList[index] = [];
        }
        var list = selected_ProductList[index];
        for (var i = (pageindex - 1) * pagesize; i < pageindex * pagesize; i++) {
            if (!list[i]) {
                break;
            }
            var item = list[i];
            tableHtml += $("#tableTrData").html();
            tableHtml = tableHtml.replace(/\$img/g, item.PhotoFullUrl).replace(/\$productCode/g, item.ProductCode)
                .replace(/\$shopName/g, item.ShopName).replace(/\$productName/g, item.ProductName)
                .replace(/\$propertyValueNames/g, item.PropertyValueNames).replace(/\$storeCount/g, item.StoreCount)
                .replace(/\$sumPrice/g, item.SumPrice).replace(/\$propertyValueIds/g, item.PropertyValueIds).replace(/\$productId/g, item.ProductID)
                .replace(/\$index/g, index).replace(/\$shopId/g, item.ShopId);
        }
        $("#selectedProduct_" + index).html(tableHtml);
        var pageHtml = getPageHtml(index, pageindex, pagesize, list.length);
        $(".select-product-page_" + index).html(pageHtml);
    }
    var bingData = function () {
        var id = parseInt($("#ID").val());
        if (id === 0) {
            selectMode(0);
            return;
        }
        var itemIndex = parseInt($("#addItem").prev().attr("itemIndex"));
        for (var i = 0; i <= itemIndex; i++) {
            var shop_budget_data = $("#edit_shop_budget_" + i).val();
            if (shop_budget_data) {
                var budgetList = JSON.parse(shop_budget_data);
                var _shopBudgetItems = [];
                for (var e = 0; e < budgetList.length; e++) {
                    var budget = budgetList[e];
                    _shopBudgetItem = {
                        ID: budget.ID,
                        ShopID: budget.ShopID,
                        TotalBudget: budget.TotalBudget / 100,
                        RemainBudget: budget.RemainBudget / 100,
                    }
                    _shopBudgetItems.push(_shopBudgetItem)
                }
                _shopBudgetList.push({ Index: i + "", List: _shopBudgetItems })
            }
            $("#totalRemainBudget").html(_totalmainBudget);
            var list = $("#table-data-" + i).val();
            if (!list) {
                selected_ProductList[i] = [];
                continue;
            }
            selected_ProductList[i] = [];
            seller_shopIdListArray[i] = [];
            var joinMode = parseInt($("#joinMode_" + i).val())
            if (joinMode === 2) {
                selected_ProductList[i] = JSON.parse(list);
            } else {
                var selected_ShopList = JSON.parse(list);
                for (var j = 0; j < selected_ShopList.length; j++) {
                    seller_shopIdListArray[i].push(selected_ShopList[j].ShopId)
                }
            }
            //预算配置
            if ($("#OpenBudget").bootstrapSwitch('state')) {
                var joinType = $(":radio[name='JoinShop_" + itemIndex + "']:checked").val();
                var joinMode = $("#joinMode_" + itemIndex).val();
                if (joinMode == 1 && joinType == 2) {
                    $(".seller_budget_" + itemIndex).show();
                } else {
                    $(".seller_budget_" + itemIndex).hide();
                }
            } else {
                $(".seller_budget_" + itemIndex).hide();
            }
            var pageHtml = getPageHtml(i, 1, 5, selected_ProductList[i].length);
            $(".select-product-page_" + i).html(pageHtml);
            $("#table-data-" + i).val("");

        }

    }
    //商户预算----------------------------
    var budgetTips = "剩余可用预算(元）：";
    var noBudgetTips = "当前未配置预算，按活动总预算计算";
    var budgetFlat = false;//防止重复点击
    var _totalBudget = $("#TotalBudget").val(); //活动总预算
    var _totalmainBudget = $("#RemainBudget").val();//总剩余可用预算
    var _remainBudget = $("#optRemainBudget").val();//活动总可支配预算
    var _shopIds = [];//记录每次弹框时所有的商户Id集合
    var setBudget = function (index) {
        index = index + "";
        _changeBudget = [];
        var hh = seller_shopIdListArray[index];
        if (!hh || hh.length == 0) {
            App.showTips("请先选择商户", 2000)
            return
        }
        var totalBudget = $("#TotalBudget").val();
        if (totalBudget <= 0) {
            App.showTips("请先输入活动总预算", 2000);
            return;
        }
        var formData = $("#form1").serializeObject();
        var joinMode = $("#JoinMode_" + index).val();

        if (joinMode == 1 && shopList.length == 0) {
            App.showTips("请先选择商户", 2000);
            return;
        }

        if (budgetFlat) {
            return;
        }

        var shopList = [];
        var joinShop = $(":radio[name='JoinShop_" + index + "']:checked").val()
        if (joinShop == 2) {
            for (var i = 0; i < seller_shopIdListArray[index].length; i++) {
                shopList.push(seller_shopIdListArray[index][i]);
            }
        }
        budgetFlat = true;
        $("#moneyOff_index").val(index);
        var postData = {
            mallID: formData.MallID,
            ShopIDList: shopList
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallShop/GetShopByIds",
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips("获取商户失败", 2000);
                    return;
                }
                var shopList = res.Data;
                $("#seller_budget_Content").html("");
                _shopIds = [];
                var shopBudgetItems = getShopBudgetItems(index);
                for (var i = 0; i < shopList.length; i++) {
                    var shop = shopList[i];
                    var shopId = shop.ID;
                    _shopIds.push(shopId);
                    var shopHtml = $("#shop_budget_item").html();
                    shopHtml = shopHtml.replace(new RegExp("¥", "g"), shopId);
                    $("#seller_budget_Content").append(shopHtml);
                    $("#shop_name_" + shopId).html(shop.Name + "：");
                    $("#budget_" + shopId + "_remain").html(noBudgetTips);
                    var _shopBudgetItem = getShopBudget(shopId, shopBudgetItems);
                    if (_shopBudgetItem.ShopID) {
                        $("#shop_" + shopId).val(_shopBudgetItem.TotalBudget);
                        if (_shopBudgetItem.TotalBudget) {
                            $("#budget_" + shopId + "_remain").html(budgetTips + _shopBudgetItem.RemainBudget);
                        } else {
                            $("#budget_" + shopId + "_remain").html(noBudgetTips);
                        }
                    }
                }
                $("#shop_budget_Modal").modal("show");
                getCurrentShopBudget(index);
                budgetFlat = false;
                getOptRemainBudget()
            },
            error: function (res) {
                budgetFlat = false;
            }
        })
    }
    var _shopBudgetList = [];//记录商户预算
    //单商户 预算配置确认
    var confirmBudget = function () {
        var index = $("#moneyOff_index").val();
        var budgetObj = $("#seller_budget_Content").serializeObject();
        //var shopList = budgetObj.shopId.split(",");
        //var shopBudgetList = budgetObj.shopBudget.split(",");
        var _shopBudgetItems = getShopBudgetItems(index);
        var remain_Budget = getOptRemainBudget();
        for (var i = 0; i < _shopIds.length; i++) {
            var shopId = _shopIds[i];
            var shopBudget = budgetObj["shopBudget_" + shopId];
            reaminBudget = shopBudget;
            var _shopBudgetItem = getShopBudget(shopId, _shopBudgetItems);
            if (_shopBudgetItem.ShopID) {
                if (calcSub(shopBudget, _shopBudgetItem.TotalBudget) > remain_Budget) {
                    App.showTips("超过可支付预算,请重新选择", 2000)
                    return;
                }
                /*remain_Budget = _shopBudgetItem.RemainBudget;*/
                var incBuget = calcSub(shopBudget * 1000, _shopBudgetItem.TotalBudget * 1000)
                reaminBudget = num2Fixed(calcAdd(_shopBudgetItem.RemainBudget *1000, incBuget) / 1000);
                _shopBudgetItem.TotalBudget = shopBudget;
                _shopBudgetItem.RemainBudget = reaminBudget;
            } else {
                //if (reaminBudget > _remainBudget) {
                //    App.showTips("超过可支付预算,请重新选择", 2000)
                //    return;
                //}
                //remain_Budget = (remain_Budget * 1000 - reaminBudget * 1000) / 1000;
                _shopBudgetItem = {
                    ID: 0,
                    ShopID: shopId,
                    TotalBudget: shopBudget,
                    RemainBudget: shopBudget
                }
                if (_shopBudgetItems.length == 0) {
                    _shopBudgetList.push({ Index: index, List: _shopBudgetItems })
                }
                _shopBudgetItems.push(_shopBudgetItem);
            }
        }
        getCurrentShopBudget(index);
        $("#totalRemainBudget").html(_totalmainBudget);
        $("#shop_budget_Modal").modal("hide");
        _remainBudget = getOptRemainBudget();
    }
    //获取单商户预算配置
    var getShopBudget = function (shopid, shopBudgetItems) {
        var _shopBudgetItem = {};
        for (var i = 0; i < shopBudgetItems.length; i++) {
            if (shopBudgetItems[i].ShopID == shopid) {
                _shopBudgetItem = shopBudgetItems[i];
                break;
            }
        }
        return _shopBudgetItem
    }
    //获取当前预算配置
    var getShopBudgetItems = function (index) {
        var _shopBudgetItems = [];
        for (var i = 0; i < _shopBudgetList.length; i++) {
            if (_shopBudgetList[i].Index == index) {
                _shopBudgetItems = _shopBudgetList[i].List;
                break;
            }
        }
        return _shopBudgetItems;
    }
    //计算当前参与商户的总预算配置
    var getCurrentShopBudget = function (index) {
        var _shopBudgetItems = getShopBudgetItems(index);
        if (_shopBudgetItems.length == 0) {
            $(".has-budget-set-Num_" + index).html(0);
            return;
        }
        var shopBudgetList = _shopBudgetItems;
        var totalBudget = 0;
        var totalRemainBudget = 0;
        for (var i = 0; i < shopBudgetList.length; i++) {
            if (!shopBudgetList[i].TotalBudget) { continue; }
            //totalBudget += shopBudgetList[i].TotalBudget * 1000;
            totalBudget = calcAdd(totalBudget, shopBudgetList[i].TotalBudget * 1000);
            //totalRemainBudget += shopBudgetList[i].RemainBudget * 1000;
            totalRemainBudget = calcAdd(totalRemainBudget, shopBudgetList[i].RemainBudget * 1000);
        }
        $("#totalBudgetModel").html(num2Fixed(totalBudget / 1000));
        $("#reaminBudgetModel").html(num2Fixed(totalRemainBudget / 1000));
        $(".has-budget-set-Num_" + index).html(num2Fixed(totalBudget / 1000));
    }
    //单个预算修改触发
    var _changeBudget = [];

    //弹框时，临时预算增量计算，防止超过可操作预算
    var getChangeShopBudget = function (shopid) {
        for (var i = 0; i < _changeBudget.length; i++) {
            if (_changeBudget[i].shopid == shopid) {
                return _changeBudget[i];
            }
        }
    }
    //弹框时，临时预算增量计算，防止超过可操作预算
    var getAllChangeShopBudget = function () {
        var totalBudget = 0;
        for (var i = 0; i < _changeBudget.length; i++) {
            totalBudget = calcAdd(totalBudget, _changeBudget[i].budget);
        }
        return totalBudget;
    }
    var changeBudget = function (shopid) {
        var index = $("#moneyOff_index").val();
        var shopBudgetItems = getShopBudgetItems(index);
        var shopBudgetItem = getShopBudget(shopid, shopBudgetItems);
        var budget = $("#shop_" + shopid).val();
        var incBudget = 0;
        var optRemainBudget = getOptRemainBudget();
        var _changeShopBudget = getChangeShopBudget(shopid);
        var allchgShopBudget = getAllChangeShopBudget();
        if (shopBudgetItem.TotalBudget) {
            if (!budget && shopBudgetItem.ID == 0) {
                delBudgetItem(index, shopid);
                $("#budget_" + shopid + "_remain").html(noBudgetTips);
                return;
            }
            if (!budget) {
                $("#shop_" + shopid).val(shopBudgetItem.TotalBudget);
                App.showTips("请填写预算", 2000)
                return;
            }
            incBudget = calcSub(budget, shopBudgetItem.TotalBudget);
            if (incBudget < 0) {
                if (shopBudgetItem.RemainBudget < -incBudget) {
                    $("#shop_" + shopid).val(shopBudgetItem.TotalBudget)
                    App.showTips("修改预算不能低于剩余预算", 2000)
                    return;
                }
            } else if (calcAdd(incBudget * 1000, 0) > optRemainBudget) {
                $("#shop_" + shopid).val(shopBudgetItem.TotalBudget)
                App.showTips("修改预算不能高于可支配预算", 2000)
                return;
            }
            if (_changeShopBudget) {
                if (calcAdd(calcSub(allchgShopBudget, _changeShopBudget.budget), incBudget * 1000) > optRemainBudget) {
                    $("#shop_" + shopid).val(shopBudgetItem.TotalBudget)
                    App.showTips("修改预算不能高于可支配预算", 2000)
                    return;
                }
                _changeShopBudget.budget = calcAdd(incBudget * 1000, 0);
            } else {
                if (calcAdd(allchgShopBudget, incBudget * 1000) > optRemainBudget) {
                    $("#shop_" + shopid).val(shopBudgetItem.TotalBudget)
                    App.showTips("修改预算不能高于可支配预算", 2000)
                    return;
                }
                _changeBudget.push({ shopid: shopid, budget: incBudget * 1000 })
            }

        } else {
            if (optRemainBudget < calcAdd(budget * 1000, 0)) {
                $("#shop_" + shopid).val("")
                App.showTips("修改预算不能高于可支配预算", 2000)
                return;
            }

            if (_changeShopBudget) {
                if (calcAdd(calcSub(allchgShopBudget, _changeShopBudget.budget), budget * 1000) > optRemainBudget) {
                    $("#shop_" + shopid).val(shopBudgetItem.TotalBudget)
                    App.showTips("修改预算不能高于可支配预算", 2000)
                    return;
                }
                _changeShopBudget.budget = calcAdd(budget, 0);
            } else {
                if (calcAdd(allchgShopBudget, budget * 1000) > optRemainBudget) {
                    $("#shop_" + shopid).val(shopBudgetItem.TotalBudget)
                    App.showTips("修改预算不能高于可支配预算", 2000)
                    return;
                }
                _changeBudget.push({ shopid: shopid, budget: budget * 1000 })
            }

        }
        $("#budget_" + shopid + "_remain").html(budgetTips + calcAdd(shopBudgetItem.RemainBudget, incBudget));
        if (!shopBudgetItem.TotalBudget) {
            $("#budget_" + shopid + "_remain").html(budgetTips + budget);
        }
        if (!budget) {
            $("#budget_" + shopid + "_remain").html(noBudgetTips);
        }
    }
    var calcAdd = function (num1, num2) {
        var num = ((num1 * 1000 + num2 * 1000) / 1000).toFixed(2);
        return parseFloat(num)
    }
    var calcSub = function (num1, num2) {
        var num = ((num1 * 1000 - num2 * 1000) / 1000).toFixed(2);
        return parseFloat(num)
    }
    var num2Fixed = function (num) {
        var num = num.toFixed(2);
        return parseFloat(num)
    }
    //修改总预算 触发
    var cheBudget = function (obj) {
        var tmpBudget = $("#TotalBudget").val();
        var incBuget = calcSub(_totalBudget, tmpBudget);
        if (_remainBudget < calcSub(_totalBudget, tmpBudget)) {
            App.showTips("预算减少不能低于可支配预算", 2000)
            $("#TotalBudget").val(_totalBudget);
            return;
        }
        _totalBudget = tmpBudget;
        _remainBudget = calcSub(_remainBudget, incBuget);
        _totalmainBudget = calcSub(_totalmainBudget, incBuget);
        $("#totalRemainBudget").html(_totalmainBudget);
        var remainBudget = $("#RemainBudget").val();
        remainBudget = calcSub(remainBudget - incBuget);
        $("#RemainBudget").val(remainBudget);
    }
    //计算可支配预算
    var getOptRemainBudget = function () {
        var remainBudget = $("#TotalBudget").val() * 1000;
        for (var i = 0; i < _shopBudgetList.length; i++) {
            var _shopBudgetItems = _shopBudgetList[i].List;
            for (var j = 0; j < _shopBudgetItems.length; j++) {
                var _shopBudgetItem = _shopBudgetItems[j];
                if (_shopBudgetItem.TotalBudget) {
                    //remainBudget -= _shopBudgetItem.TotalBudget * 1000;
                    remainBudget = calcSub(remainBudget, _shopBudgetItem.TotalBudget * 1000)
                }
            }
        }
        $("#optBudgetModel").html(num2Fixed(remainBudget / 1000));
        return remainBudget;
    }

    //重置当前设置预算，主要是参与方式、参与商户切换
    var delBudget = function (index) {
        var _remain_Budget = 0;
        for (var i = 0; i < _shopBudgetList.length; i++) {
            if (_shopBudgetList[i].Index == index) {
                var _shopBudgetItems = _shopBudgetList[i].List;
                for (var j = 0; j < _shopBudgetItems.length; j++) {
                    var _shopBudgetItem = _shopBudgetItems[j];
                    _remain_Budget = calcAdd(_remain_Budget * 1000, _shopBudgetItem.RemainBudget) / 1000;
                }
                _shopBudgetList.splice(i, 1);
                break;
            }
        }
        _remainBudget = calcAdd(_remainBudget, _remain_Budget);
        getCurrentShopBudget(index);
    }
    var delBudgetItem = function (index, shopid) {
        var shopBudgetItems = _shopBudgetList[index].List
        for (var i = 0; i < shopBudgetItems.length; i++) {
            if (shopBudgetItems[i].ShopID == shopid) {
                shopBudgetItems.splice(i, 1);
                break;
            }
        }
    }
    //商户预算----------------------------

    return {
        init: function (objStr) {
            handle();
            initParams(objStr);
            window.confirmOk = selectProductOk;
            bingData();
        },
        doEdit: doEdit,
        checkConcessionDoorValue: checkConcessionDoorValue,
        checkConcessionAmount: checkConcessionAmount,
        clearStartTime: clearStartTime,
        clearEndTime: clearEndTime,
        showConcessionContent: showConcessionContent,
        changeTypeofActive: changeTypeofActive,
        addSomeConcession: addSomeConcession,
        deleteSub: deleteSub,
        deleteGroup: deleteGroup,
        addItem: addItem,
        changeJoinShop: changeJoinShop,
        initSelShopList: initSelShopList,
        sellerChoose: sellerChoose,
        changeDiscountRuleType: changeDiscountRuleType,
        openModal: openModal,
        selectMode: selectMode,
        delSelectProduct: delSelectProduct,
        getItemList: getItemList,
        setBudget: setBudget,
        confirmBudget: confirmBudget,
        changeBudget: changeBudget,
        checkDecimal: checkDecimal,
        cheBudget: cheBudget,

    };
}();