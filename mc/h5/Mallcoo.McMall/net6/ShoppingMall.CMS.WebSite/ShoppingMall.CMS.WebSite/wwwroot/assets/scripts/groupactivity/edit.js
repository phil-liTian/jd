
var Edit = function () {
    var isPosting = false; //是否正在提交，防js重复提交
    var regNum = /^[0-9]*$/;
    var regNumDot = /^0{1}([.]\d{1,2})?$|^[1-9]\d*([.]{1}[0-9]{1,2})?$/;
    var regSizeNum = /^[1-9]\d*$/;

    var _GroupItems = []; //只有进入页面时才从db取，其他时间变更都在浏览器端，然后保存时提交到db

    var initGroupItems = function () {
        var json = $("#ItemModels").val();
        var items = JSON.parse(json);
        for (var i in items) {
            _GroupItems.push(items[i]);
        }

        $("#ItemModels").val("");
    }

    //var getSeckillItemBySpecID = function (specID) {
    //    var resItem = null;
    //    $.each(_GroupItems, function (index, item) {
    //        if (item.SpecID == specID) {
    //            resItem = item;
    //            return false;
    //        }
    //    });
    //    return resItem;
    //};

    var removeGroupItem = function (propertyValueIds) {
        $.each(_GroupItems, function (index, item) {
            if (item.PropertyValueIds == propertyValueIds) {
                _GroupItems.splice(index, 1);
                return false;
            }
        });
    };
    var clearSTime = function () {
        $("#STime").val("");
    };
    var clearETime = function () {
        $("#ETime").val("");
    };
    var groupCountAdd = function () {
        $("#groupCountAdd").css("display", "none");
        $("#three").css("display", "block");
        var val = $("#GroupCount").val();
        $("#GroupCount").val(parseInt(val) + 1);
        $("#three input[name='AdvancedGroupSize']").val(0);
    }
    var deleteCountAdd = function () {
        $("#groupCountAdd").css("display", "block");
        $("#three").css("display", "none");
        var val = $("#GroupCount").val();
        $("#GroupCount").val(parseInt(val) - 1);
        $("#three input[name='AdvancedGroupSize']").val("");
    }
    var changeGAType = function (d) {
        if (d == 1) {
            $("#AdvancedGroup").css("display", "none");
            $("#GeneralGroup").css("display", "block");
        }
        else {
            $("#GeneralGroup").css("display", "none");
            $("#AdvancedGroup").css("display", "block");
        }
    }

    var showItemModal = function () {
        $("#keyword").val("");
        if (!$(".progressive div[data-count=1]").hasClass("active")) {
            switchModal();
        }
        $("#itemSelectModal").modal("show");
        $("#itemSelectModal").on("shown.bs.modal", function () {
            $("#ShopID").val(0);
            $('#itemSelectModal #ShopID').select2({
                placeholder: "请选择",
                allowClear: true
            });
            _selectSku = [];
        })
    }

    var switchModal = function () {

        var progressiveVal = $(".progressive div.active").data("count");
        if (progressiveVal == 1 && $("#table_selectProduct tbody input[type='checkbox']:checked").length == 0) {
            App.showTips("请选择商品");
            return;
        }

        var newProgressiveVal = (progressiveVal + 1);
        if (newProgressiveVal == 3) {
            newProgressiveVal = 1;
        }

        $(".progressive div.active").removeClass("active");
        $(".progressive div[data-count=" + newProgressiveVal + "]").addClass("active");

        $("#itemSelectFormInfo").hide();
        $("#itemSelectFormInfo2").hide();
        $("#btnCancel").hide();
        $("#btnConfirmOK").hide();
        if (newProgressiveVal == 1) {
            $("#itemSelectFormInfo").show();
            $("#btnSwitchModal").text("下一步");
            $("#btnSwitchModal").removeClass("default").addClass("blue");

            $("#btnCancel").show();
        }
        else {
            showProductsSelected();

            $("#itemSelectFormInfo2").show();
            $("#btnSwitchModal").text("上一步");
            $("#btnSwitchModal").removeClass("blue").addClass("default");

            $("#btnConfirmOK").show();
        }
    }
    var getPeriod = function (day, hour, minute) {
        if (!day)
            day = 0;
        if (!hour)
            hour = 0;
        if (!minute)
            minute = 0;
        return parseInt(day) * 1440 + parseInt(hour) * 60 + parseInt(minute);
    }
    // 搜索商品
    var searchItemData = function (pageIndex, isInit = false) {
        var pageContent = $('#list');
        //App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            keyword: $("#keyword").val(),
            isInit: isInit,
            jsFunc: "searchItemData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5,
            STime: $("#STime").val(),
            ETime: $("#ETime").val(),
            shopId: $("#ShopID").val()
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/ProductListView"),
            success: function (res) {
                if (res) {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
                checkedDefault();
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    // 获取弹出框已选商品
    var getProductsSelectedInModal = function ($products) {
        //var postDataList = [];
        var postDataList = _selectSku;
        //$.each($products, function (index, item) {
        //    var postData = {
        //        ShopName: $(item).data("shopname"),
        //        ProductID: $(item).data("productid"),
        //        ProductName: $(item).data("productname"),
        //        ProductCode: $(item).data("productcode"),
        //        SpecID: $(item).data("specid"),
        //        PropertyValueNames: $(item).data("propertyvaluenames"),
        //        PropertyValueIds: $(item).data("propertyvalueids"),
        //        PhotoUrl: $(item).data("photourl"),
        //        PhotoFullUrl: $(item).data("photofullurl"),
        //        MarketPrice: $(item).data("marketprice"),
        //        StoreCount: $(item).data("storecount"),

        //        Rank: $(item).data("rank")
        //    }
        //    postDataList.push(postData);
        //});

        return postDataList;
    };

    //默认选择
    var checkedDefault = function () {
        if (_selectSku.length == 0) { return; }
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            var specId = $(item).data("specid");
            for (var i = 0; i < _selectSku.length; i++) {
                if (_selectSku[i].SpecID == specId) {
                    $(item).prop("checked", true);
                    break;
                }
            }
        });
    }

    //展示选中商品
    var showProductsSelected = function () {
        var isParentDisCount = $("#ckbIsParentDisCount").is(':checked');

        var $products = $("#table_selectProduct tbody input[type='checkbox']:checked");
        var postData = {
            GroupCount: $("#GroupCount").val(),
            GAType: $(":radio[name='GAType']:checked").val(),
            IsParentDisCount: isParentDisCount,
            Products: getProductsSelectedInModal($products)
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/ProductSelectedListView"),
            success: function (res) {
                if (res) {
                    $('#list2').html(res);
                } else {
                    $('#list2').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //全部-勾选精选商品
    var checkboxAll = function (e) {
        var isChecked = $(e).prop("checked");
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            $(item).prop("checked", isChecked);
            setSelectSku(isChecked, item);
        });
    }
    //弹框选择的商品
    var _selectSku = [];
    //单选商品
    var checkboxOne = function (e) {
        var checkThis = null;
        if (e.tagName == "INPUT") {
            checkThis = $(e).parent().parent().find("input[type='checkbox']");
            $(e).parent().find("input[type='checkbox']").prop("checked", !($(e).parent().find("input[type='checkbox']").prop("checked")));
        }
        else if (e.tagName == "TD") {
            checkThis = $(e).parent().find("input[type='checkbox']");
        }
        var thisChecked = !(checkThis.prop("checked"));
        console.log(thisChecked);
        checkThis.prop("checked", thisChecked);
        var isChecked = false;   //“勾选全部”当前的选择状态
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            if ($(item).prop("checked")) {
                isChecked = true;
                return false;
            }
        });
        $("#chk_allCheck").prop("checked", isChecked);
        setSelectSku(thisChecked, checkThis)
    }

    //选中或者取消
    var setSelectSku = function (thisChecked, item) {
        if (thisChecked) {
            for (var i = 0; i < _selectSku.length; i++) {
                if (_selectSku[i].SpecID == $(item).data("specid")) {
                    return;
                }
            }
            _selectSku.push({
                ShopName: $(item).data("shopname"),
                ProductID: $(item).data("productid"),
                ProductName: $(item).data("productname"),
                ProductCode: $(item).data("productcode"),
                SpecID: $(item).data("specid"),
                PropertyValueNames: $(item).data("propertyvaluenames"),
                PropertyValueIds: $(item).data("propertyvalueids"),
                PhotoUrl: $(item).data("photourl"),
                PhotoFullUrl: $(item).data("photofullurl"),
                MarketPrice: $(item).data("marketprice"),
                StoreCount: $(item).data("storecount"),
                Rank: $(item).data("rank")
            })
        } else {
            for (var i = 0; i < _selectSku.length; i++) {
                if (_selectSku[i].SpecID == $(item).data("specid")) {
                    _selectSku.splice(i, 1);
                    break;
                }
            }
        }
    }

    // 在商品弹出框中修改权重
    var changeRankInModal = function (obj) {
        var dataElement = $($(obj).closest("tr").find("input[type='checkbox']"));
        var rank = $(obj).val();
        dataElement.data("rank", rank);

        if (rank < 0 || rank > 9999) {
            App.showTips("权重必须大于等于0且小于等于9999");
        }
    };

    //商品弹框中修改拼团库存
    var changeGroupStoreInModal = function (obj) {
        var dataElement = $($(obj).closest("tr").find("input[type='checkbox']"));
        var groupStock = parseInt($(obj).val());
        var storeCount = parseInt(dataElement.data("storecount"));
        if (groupStock < 0 || groupStock > storeCount) {
            App.showTips("拼团库存不能大于商品总库存");
            $(obj).val(storeCount);
            dataElement.data("groupstock", storeCount);
            return;
        }
        dataElement.data("groupstock", groupStock);

    }

    // 在商品弹出框中修改拼团价
    //var changeSeckillPriceInModal = function (obj) {
    //    var dataElement = $($(obj).closest("tr").find("input[type='checkbox']"));
    //    var seckillPrice = $(obj).val();
    //    dataElement.data("seckillprice", seckillPrice);

    //    if (seckillPrice <= 0 || seckillPrice > 999999) {
    //        App.showTips("拼团价必须大于0且小于等于999999");
    //    }
    //};

    // 添加商品到拼团明细列表
    var addItems = function (newGroupItems) {
        var isParentDisCount = $("#ckbIsParentDisCount").is(':checked');

        _GroupItems = _GroupItems.concat(newGroupItems);
        var postData = {
            GroupCount: $("#GroupCount").val(),
            GAType: $(":radio[name='GAType']:checked").val(),
            IsParentDisCount: isParentDisCount,
            Products: _GroupItems
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            //contentType: 'application/json',
            url: urlChange("/GroupActivity/ItemListView"),
            success: function (res) {
                if (res) {
                    $('#items').html(res);
                } else {
                    $('#items').html("暂无数据");
                }

                $("#groupStockReset").click(function () {
                    groupStockReset();
                });
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    // 验证权重
    var validateRank = function (rank) {
        if (rank < 0 || rank > 9999) {
            flag = false;
            App.showTips("权重必须大于等于0且小于等于9999的正整数");
            return false;
        }

        if (!regNum.test(rank)) {
            App.showTips("权重必须大于等于0且小于等于9999的正整数");
        }

        return true;
    }

    // 验证权重
    var validateRanks = function (groupItems) {
        var flag = true;
        $.each(groupItems, function (index, item) {
            var rank = item.Rank;
            if (!validateRank(rank)) {
                flag = false;
                return false;
            }
        });
        return flag;
    };

    // 验证拼团价
    var validateGroupPrice = function (groupPrice, marketPrice, priceMsg, tagMsg) {
        if (!groupPrice) {
            App.showTips("未设置拼团价：" + tagMsg);
            return false;
        }

        if (!regNumDot.test(groupPrice)) {
            App.showTips("拼团价只能输入两位小数的正实数：" + tagMsg);
            return false;
        }

        groupPrice = parseFloat(groupPrice);
        marketPrice = parseFloat(marketPrice);

        if (groupPrice <= 0 || groupPrice > 999999) {
            App.showTips("拼团价必须大于0且小于等于999999：" + tagMsg);
            return false;
        }
        if (!(groupPrice < marketPrice)) {
            App.showTips(priceMsg + tagMsg, 5000);
            return false;
        }

        return true;
    };
    // 验证支付价
    var validatePrice = function (price, groupPrice, priceMsg, tagMsg) {
        if (!price) {
            App.showTips("未设置支付价：" + tagMsg);
            return false;
        }

        if (!regNumDot.test(price)) {
            App.showTips("支付价只能输入两位小数的正实数：" + tagMsg);
            return false;
        }

        price = parseFloat(price);
        groupPrice = parseFloat(groupPrice);

        if (price < 0 || price > 999999) {
            App.showTips("支付价必须大于等于0且小于等于999999：" + tagMsg);
            return false;
        }
        if (!(price <= groupPrice)) {
            App.showTips(priceMsg + tagMsg, 5000);
            return false;
        }

        return true;
    };
    // 验证拼团价
    var validatePrices = function (groupItems) {
        var flag = true;
        $.each(groupItems, function (index, item) {
            var tagMsg = item.ProductName + " " + item.PropertyValueNames;
            var groupPriceMsg = "拼团价必须小于销售价:";
            var priceMsg = "支付价必须小于拼团价:";
            var isParentDisCount = $("#ckbIsParentDisCount").is(':checked');
            var ladderPrices = [];
            if (isParentDisCount) {
                ladderPrices = $.grep(item.GroupLadderItems, function (it, ix) {
                    return it.GLItemType == 2;
                });
            }
            var groupPrices = $.grep(item.GroupLadderItems, function (it, ix) {
                return it.GLItemType == 1;
            });
            $.each(groupPrices, function (index, groupprice) {
                if (index > 0) {
                    var adviceMsg = "第" + (index + 1) + "阶梯拼团价必须小于第" + index + "阶梯拼团价:";
                    if (!validateGroupPrice(groupprice.GroupPrice, groupPrices[index - 1].GroupPrice, adviceMsg, tagMsg)) {
                        flag = false;
                        return false;
                    }
                }
                if (!validateGroupPrice(groupprice.GroupPrice, item.MarketPrice, groupPriceMsg, tagMsg)) {
                    flag = false;
                    return false;
                }
                if (!validatePrice(groupprice.Price, groupprice.GroupPrice, priceMsg, tagMsg)) {
                    flag = false;
                    return false;
                }
            })
            if (isParentDisCount) {
                $.each(ladderPrices, function (index, ladderprice) {
                    if (index > 0) {
                        var adviceMsg = "第" + (index + 1) + "阶梯团长价必须小于第" + index + "阶梯团长价:";
                        if (!validateGroupPrice(ladderprice.GroupPrice, ladderPrices[index - 1].GroupPrice, adviceMsg, tagMsg)) {
                            flag = false;
                            return false;
                        }
                    }
                    //判断同阶梯 拼团价和团长价
                    if (ladderPrices.length > 1) {
                        var adviceMsg = "第" + (index + 1) + "阶梯团长价必须小于第" + (index + 1) + "阶梯拼团价:";
                        if (!validateGroupPrice(ladderprice.GroupPrice, groupPrices[index].GroupPrice, adviceMsg, tagMsg)) {
                            flag = false;
                            return false;
                        }
                    }
                    else {
                        var adviceMsg = "团长价必须小于拼团价:";
                        if (!validateGroupPrice(ladderprice.GroupPrice, groupPrices[index].GroupPrice, adviceMsg, tagMsg)) {
                            flag = false;
                            return false;
                        }
                    }
                    if (!validatePrice(ladderprice.Price, ladderprice.GroupPrice, priceMsg, tagMsg)) {
                        flag = false;
                        return false;
                    }
                })
            }
        });
        return flag;
    };
    var validateAdvanced = function () {
        var flag = true;
        var radioGAtype = $(":radio[name='GAType']:checked").val();
        if (radioGAtype == "1") {
            var size = $("#GeneralGroupSize").val();

            if (!regSizeNum.test(size)) {
                flag = false;
                App.showTips("参团人数仅支持2-100人之间的正整数");
                return flag;
            }
            if (size < 2 || size > 100) {
                flag = false;
                App.showTips("参团人数仅支持2-100人之间的正整数");
                return flag;
            }
        }
        if (radioGAtype == "2") {
            var Advanceds = $("#AdvancedGroup input[name='AdvancedGroupSize']");
            Advanceds.each(function (index, item) {
                var size = $(item).val();
                if (size && size != "") {
                    var presize = $(Advanceds[index - 1]).val();
                    size = parseInt(size);
                    presize = parseInt(presize);
                    if (size < 2 || size > 100) {
                        flag = false;
                        App.showTips("第" + (index + 1) + "阶梯参团人数仅支持2-100人之间的正整数");
                        return flag;
                    }

                    if (!regSizeNum.test(size)) {
                        flag = false;
                        App.showTips("第" + (index + 1) + "阶梯参团人数仅支持2-100人之间的正整数");
                        return flag;
                    }
                    if (index > 0) {
                        var errMsg = "第" + (index + 1) + "阶梯人数必须大于第" + index + "阶梯人数";
                        if (size <= presize) {
                            App.showTips(errMsg, 5000);
                            flag = false;
                            return flag;
                        }
                    }
                }
            });
        }
        return flag;
    };
    var validateAutoGroup = function () {
        var flag = true;
        var isAutoFull = $("#ckbIsAutoFull").is(':checked');
        var autoGroupType = $(":radio[name='AutoGroupType']:checked").val();

        if (isAutoFull) {
            if (autoGroupType == "2") {
                var autosize = $("#AutoNumber").val();
                if (autosize && autosize != "") {
                    if (!regSizeNum.test(autosize)) {
                        flag = false;
                        App.showTips("自动成团参团人数仅支持1-99人之间的正整数");
                        return flag;
                    }
                    if (size < 1 || size > 99) {
                        flag = false;
                        App.showTips("自动成团参团人数仅支持1-99人之间的正整数");
                        return flag;
                    }
                    var radioGAtype = $(":radio[name='GAType']:checked").val();
                    if (radioGAtype == "1") {
                        var size = $("#GeneralGroupSize").val();
                        if (parseInt(autosize) >= parseInt(size)) {
                            flag = false;
                            App.showTips("自动成团人数应小于最大参团人数");
                            return flag;
                        }
                    }
                    if (radioGAtype == "2") {
                        var Advanceds = $("#AdvancedGroup input[name='AdvancedGroupSize']");
                        var maxsize = 0;
                        var currtsize = 0;
                        Advanceds.each(function (index, item) {
                            currtsize = parseInt($(item).val());
                            if (currtsize && currtsize > maxsize)
                                maxsize = currtsize;
                        });
                        if (parseInt(autosize) >= maxsize) {
                            flag = false;
                            App.showTips("自动成团人数应小于最大参团人数");
                            return flag;
                        }
                    }
                }
            }
        }
        return flag;
    };

    // 验证sku是否已在本拼团活动中
    var validateDuplicateSkuInCurrent = function (newGroupItems, targetGroupItems) {
        var flag = true;

        var err = "商品规格已在本拼团活动中：";
        for (var i in newGroupItems) {
            var newItem = newGroupItems[i];
            var propertyValueIds = newItem.PropertyValueIds;

            for (var j in targetGroupItems) {
                if (targetGroupItems[j].PropertyValueIds == propertyValueIds) {
                    err += newItem.ProductName + "(" + newItem.PropertyValueNames + "), "
                    flag = false;
                }
            }
        }

        if (!flag) {
            if (err.endsWith(", ")) {
                err = err.substring(0, err.length - 2);
            }
            App.showTips(err);
        }

        return flag;
    }
    //获取确定选中商品的拼团价
    var getGroupPriceSelectedInModal = function ($products) {
        var isParentDisCount = $("#ckbIsParentDisCount").is(':checked');

        var postDataList = [];
        $.each($products, function (index, item) {
            var groupstock = $(item).data("groupstock");
            groupstock = !groupstock ? "0" : groupstock;
            var postData = {
                ID: $(item).data("id"),
                ShopName: $(item).data("shopname"),
                ProductID: $(item).data("productid"),
                ProductName: $(item).data("productname"),
                ProductCode: $(item).data("productcode"),
                PropertyValueNames: $(item).data("propertyvaluenames"),
                PropertyValueIds: $(item).data("propertyvalueids"),
                PhotoUrl: $(item).data("photourl"),
                PhotoFullUrl: $(item).data("photofullurl"),
                MarketPrice: $(item).data("marketprice"),
                StoreCount: parseInt($(item).data("storecount")) - parseInt(groupstock),
                ItemID: $(item).data("productid"),
                SpecID: $(item).data("specid"),
                GroupStock: groupstock,
                Rank: $(item).data("rank")
            }
            postData.GroupLadderItems = [];

            var groups = $("#table_selectProduct2 tbody tr[data-specid=" + postData.SpecID + "] td[name=Group]");
            groups.each(function () {
                var price = {};
                price.GroupPrice = $(this).find("input[name=groupPrice]").val();
                price.Price = $(this).find("input[name=price]").val();
                price.Points = $(this).find("input[name=point]").val();
                price.GLItemType = 1;
                postData.GroupLadderItems.push(price);
            });
            if (isParentDisCount == true) {
                var LadderGroups = $("#table_selectProduct2 tbody tr[data-specid=" + postData.SpecID + "] td[name=LadderGroup]");
                LadderGroups.each(function () {
                    var price = {};
                    price.GroupPrice = $(this).find("input[name=groupPrice]").val();
                    price.Price = $(this).find("input[name=price]").val();
                    price.Points = $(this).find("input[name=point]").val();
                    price.GLItemType = 2;
                    postData.GroupLadderItems.push(price);
                });
            }
            postDataList.push(postData);
        });

        return postDataList;
    };

    // 确定选中商品
    var confirmOK = function () {
        // 获取确定选中的商品
        var $products = $("#table_selectProduct2 tbody input[type='checkbox']");
        var newGroupItems = getGroupPriceSelectedInModal($products);

        // 验证权重
        if (!validateRanks(newGroupItems)) {
            return;
        }

        // 验证拼团价
        var flag = validatePrices(newGroupItems);
        if (!flag) {
            return;
        }
        // 验证sku 商品规格是否已在本拼团活动中
        if (!validateDuplicateSkuInCurrent(newGroupItems, _GroupItems)) {
            return;
        }
        // 添加商品到拼团列表
        addItems(newGroupItems);

        //
        $("#itemSelectModal").modal("hide");
        $("#groupStockReset").click(function () {
            groupStockReset();
        });
    };


    //var beginChangeRank = function (obj) {
    //    var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).val();
    //    var item = getSeckillItemBySpecID(specID);
    //    var rank = item.Rank;
    //    $("#textRank").val(rank);
    //    $("#changeRankOKModal #specID").val(specID);
    //    $("#changeRankOKModal").modal("show");
    //};

    //var beginChangeSeckillPrice = function (obj) {
    //    var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).val();
    //    var item = getSeckillItemBySpecID(specID);
    //    $("#textProductName").val(item.ProductName);
    //    $("#textPropertyValueNames").val(item.PropertyValueNames);
    //    $("#textSeckillPrice").val(item.SeckillPrice);
    //    $("#textMarketPrice").val(item.MarketPrice);
    //    $("#changeSeckillPriceOKModal #specID").val(specID);
    //    $("#changeSeckillPriceOKModal").modal("show");
    //};

    //var changeRankOK = function () {
    //    var specID = $("#changeRankOKModal #specID").val();
    //    var rank = $("#textRank").val();

    //    if (!validateRank(rank)) {
    //        return;
    //    }

    //    var item = getSeckillItemBySpecID(specID);
    //    item.Rank = rank;

    //    var tr = $("#items tbody input[name='chk_CheckProduct'][value=" + specID + "]").closest("tr");
    //    tr.find("a.item-rank").text(item.Rank);
    //    $("#changeRankOKModal").modal("hide");
    //};

    //var changeSeckillPriceOK = function () {
    //    var specID = $("#changeSeckillPriceOKModal #specID").val();
    //    var seckillPrice = $("#textSeckillPrice").val();
    //    var marketPrice = $("#textMarketPrice").val();
    //    var tagMsg = $("#textProductName").val() + " " + $("#textPropertyValueNames").val() + " ";
    //    if (!validateSeckillPrice(seckillPrice, marketPrice, tagMsg)) {
    //        return;
    //    }

    //    var item = getSeckillItemBySpecID(specID);
    //    item.SeckillPrice = seckillPrice;

    //    var tr = $("#items tbody input[name='chk_CheckProduct'][value=" + specID + "]").closest("tr");
    //    tr.find("a.item-seckillprice").text(item.SeckillPrice);
    //    $("#changeSeckillPriceOKModal").modal("hide");
    //};

    var beginDelGroupItem = function (obj) {
        if (confirm("确定删除？")) {
            var propertyValueIds = $(obj).closest("tr").find("input[name='chk_CheckProduct']").val();
            removeGroupItem(propertyValueIds);

            $(obj).closest("tr").remove();
        }
    };

    var delItemInModal = function (obj, specId) {
        $(obj).closest("tr").remove();
        for (var i = 0; i < _selectSku.length; i++) {
            if (_selectSku[i].SpecID == specId) {
                _selectSku.splice(i, 1);
                break;
            }
        }
    };
    //获取确定选中商品编辑页修改后的的拼团价
    var getGroupItemsAndGroupPrice = function () {
        var products = $("#table_items tbody input[type='checkbox']");

        var isParentDisCount = $("#ckbIsParentDisCount").is(':checked');

        var postDataList = [];
        $.each(products, function (index, item) {
            var postData = {
                ID: $(item).data("id"),
                ShopName: $(item).data("shopname"),
                ProductID: $(item).data("productid"),
                ProductName: $(item).data("productname"),
                ProductCode: $(item).data("productcode"),
                PropertyValueNames: $(item).data("propertyvaluenames"),
                PropertyValueIds: $(item).data("propertyvalueids"),
                PhotoUrl: $(item).data("photourl"),
                PhotoFullUrl: $(item).data("photofullurl"),
                MarketPrice: $(item).data("marketprice"),
                StoreCount: $(item).data("storecount"),
                ItemID: $(item).data("productid"),
                SpecID: $(item).data("specid"),
                GroupStock: $(item).data("groupstock"),
                Rank: $(item).data("rank"),
            }
            postData.GroupLadderItems = [];

            var groups = $("#table_items tbody tr[data-specid=" + postData.SpecID + "] td[name=Group]");
            groups.each(function () {
                var price = {};
                price.ID = $(this).data("id");
                price.GroupPrice = $(this).find("input[name=groupPrice]").val();
                price.Price = $(this).find("input[name=price]").val();
                price.Points = $(this).find("input[name=point]").val();
                price.GLItemType = 1;
                postData.GroupLadderItems.push(price);
            });
            if (isParentDisCount == true) {
                var LadderGroups = $("#table_items tbody tr[data-specid=" + postData.SpecID + "] td[name=LadderGroup]");
                LadderGroups.each(function () {
                    var price = {};
                    price.ID = $(this).data("id");
                    price.GroupPrice = $(this).find("input[name=groupPrice]").val();
                    price.Price = $(this).find("input[name=price]").val();
                    price.Points = $(this).find("input[name=point]").val();
                    price.GLItemType = 2;
                    postData.GroupLadderItems.push(price);
                });
            }
            postDataList.push(postData);
        });
        return postDataList;
    };
    var GetForm = function () {
        var isDisabled = $("#Day").attr("disabled") == "disabled";
        if (isDisabled) {
            $("#Day").removeAttr("disabled");
            $("#Hour").removeAttr("disabled");
            $("#Minute").removeAttr("disabled");
        }
        var postData = $("#form1").serializeObject();
        if (isDisabled) {
            $("#Day").attr("disabled", true);
            $("#Hour").attr("disabled", true);
            $("#Minute").attr("disabled", true);
        }
        postData.JoinTypeList = [];
        $("input[name=JoinTypeList]:checked").each(function (index, e) {
            postData.JoinTypeList.push($(e).val())
        })

        return postData;
    };
    var doEdit = function () {
        if (isPosting == true) {
            console.log("resubmit");
            return;
        }
        else {
            isPosting = true;
        }
        var postData = GetForm();
        postData.GroupItems = getGroupItemsAndGroupPrice();
        // 验证权重
        if (!validateRanks(postData.GroupItems)) {
            isPosting = false;
            return;
        }

        // 验证拼团价
        var flag = validatePrices(postData.GroupItems);
        if (!flag) {
            isPosting = false;
            return;
        }
        // 验证阶梯参团人数
        var flag2 = validateAdvanced();
        if (!flag2) {
            isPosting = false;
            return;
        }
        var flag3 = validateAutoGroup();
        if (!flag3) {
            isPosting = false;
            return;
        }
        //有效期
        var period = getPeriod(postData.Day, postData.Hour, postData.Minute);
        postData.Period = period;
        if (!postData.STime || !postData.ETime || postData.Name == "" || postData.Period == 0) {
            App.showTips("请选择活动时间、名称、有效期");
            isPosting = false;
            return;
        }
        if (postData.Name.length < 2 || postData.Name.length > 20) {
            App.showTips("活动名称请输入2-20个字");
            isPosting = false;
            return;
        }
        if (postData.Period < 15 || postData.Period > 10080) {
            App.showTips("拼团有效期需在15分钟至7天之间");
            isPosting = false;
            return;
        }
        if (postData.STime >= postData.ETime) {
            App.showTips("活动结束时间必须大于活动开始时间");
            isPosting = false;
            return;
        }
        // 验证权重
        if (!validateRank(postData.Rank)) {
            isPosting = false;
            return;
        }
        //拼团类型
        var radioGAtype = $(":radio[name='GAType']:checked").val();
        postData.GAType = radioGAtype;
        if (postData.GAType == "1") {
            postData.GroupLadder = [{
                Size: postData.GeneralGroupSize
            }];
        }
        if (postData.GAType == "2") {
            var groupLadder = [];
            $("#AdvancedGroup input[name='AdvancedGroupSize']").each(function () {
                if ($(this).val() && $(this).val() != "")
                    groupLadder.push({ Size: $(this).val() });
            });
            postData.GroupLadder = groupLadder;
        }
        //是否凑团
        postData.IsPublic = $("#ckbIsPublic").is(':checked');
        //是否到期自动成团
        postData.IsAutoFull = $("#ckbIsAutoFull").is(':checked');
        var radioAutoGroupType = $(":radio[name='AutoGroupType']:checked").val();
        postData.AutoGroupType = radioAutoGroupType;
        //是否团长优惠
        postData.IsParentDisCount = $("#ckbIsParentDisCount").is(':checked');
        //是否开启参团限制
        postData.LimitType = $("#ckbLimitType").is(':checked') ? 1 : 0;
        //是否自动释放库存
        postData.StockReleaseType = $("#StockReleaseType").is(':checked') ? 1 : 0;
        if (postData.IsLimit) {
            postData.JoinTypeList = [];
            $("input[type=checkbox][name=JoinTypeList]:checked").each(function (index, e) {
                postData.JoinTypeList.push($(e).val())
            })
            if (postData.TimeLimitType == 1 && (!regSizeNum.test(postData.LimitDays) || postData.LimitDays < 1 || postData.LimitDays > 365)) {
                App.showTips("新会员专享开卡时间限制仅支持365天之间的正整数");
                isPosting = false;
                return;
            }
            if (postData.JoinTypeList.length == 0) {
                App.showTips("请选择参与用户身份限制");
                isPosting = false;
                return;
            }
        }

        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/DoEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1000, function () {
                        window.location.href = "/GroupActivity/Index?mallID=" + $('#MallID').val();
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
    //绑定规格值相关的值变更事件
    var bindChangeEvent = function () {
        //规格“总价”和“需支付”文本框内容变更事件
        $(document).delegate("input[name='price']", "change",
            function () {
                convertToBonus(this);
            }
        );
        $(document).delegate("input[name='groupPrice']", "change",
            function () {
                converyToNoBonus(this);
            }
        );
    }
    var handle = function () {
        $('#STime,#ETime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        // 查询商品
        $("#btnSearchItem").click(function () {
            searchItemData();
        });

        // 确定选中商品
        $("#btnConfirmOK").click(function () {
            confirmOK();
        });

        // 确定修改权重
        $("#btnChangeRankOK").click(function () {
            changeRankOK();
        });

        // 确定修改拼团价
        $("#btnChangeSeckillPriceOK").click(function () {
            changeSeckillPriceOK();
        });

        $("#btnAddProduct").click(function () {
            var postData = GetForm();
            var period = getPeriod(postData.Day, postData.Hour, postData.Minute);
            postData.Period = period;
            if (!postData.STime || !postData.ETime || postData.Name == "" || postData.Period == 0) {
                App.showTips("请选择活动时间、名称、有效期后，再添加拼团商品");
                return;
            }
            searchItemData(1, true);

            showItemModal();
        });
        //开关切换
        //$('#ckbIsPublic').on('switchChange.bootstrapSwitch', function (event, state) {
        //    $("#ckbIsPublic").val($("#ckbIsPublic").is(':checked'));
        //});
        //开关切换
        $('#ckbIsAutoFull').on('switchChange.bootstrapSwitch', function (event, state) {
            $("#ckbIsAutoFull").val($("#ckbIsAutoFull").is(':checked'));
            var isAutoFull = $("#ckbIsAutoFull").val();
            if (isAutoFull == "true")
                $("#AGTypediv").css("display", "block");
            else
                $("#AGTypediv").css("display", "none");
        });
        //开关切换
        //$('#ckbIsParentDisCount').on('switchChange.bootstrapSwitch', function (event, state) {
        //    $("#ckbIsParentDisCount").val($("#ckbIsParentDisCount").is(':checked'));
        //    //var isParentDisCount = $("#ckbIsParentDisCount").val();
        //});

        $("#btnChangeGroupStockOK").click(function () {
            changeGroupStockOk();
        });

        $("#groupStockReset").click(function () {
            groupStockReset();
        });

        $('#ckbLimitType').on('switchChange.bootstrapSwitch', function (event, state) {
            if ($("#ckbLimitType").is(':checked'))
                $("#MemberLimitDiv").css("display", "block");
            else
                $("#MemberLimitDiv").css("display", "none");
        });
    }

    //修改库存
    var changeGroupStock = function (obj) {
        var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).data("specid");
        var item = getGroupItemBySpecID(specID);
        $("#txtProductName").val(item.ProductName);
        $("#txtPropertyValueNames").val(item.PropertyValueNames);
        $("#txtGroupStock").val(item.GroupStock);
        $("#hidGroupStock").val(item.GroupStock);
        $("#txtStock").val(parseInt(item.StoreCount));
        $("#changeGroupStockOKModal #txtspecID").val(specID);
        $("#changeGroupStockOKModal").modal("show");
    };

    ///获取选择商品列表
    var getGroupItemBySpecID = function (specID) {
        var resItem = null;
        $.each(_GroupItems, function (index, item) {
            if (item.SpecID == specID) {
                resItem = item;
                return false;
            }
        });
        return resItem;
    };

    //修改库存确认
    var changeGroupStockOk = function () {
        var specID = $("#changeGroupStockOKModal #txtspecID").val();
        var groupStock = $("#txtGroupStock").val();
        var stock = $("#txtStock").val();
        var hidGroupStock = $("#hidGroupStock").val();
        var tagMsg = $("#txtProductName").val() + " " + $("#txtPropertyValueNames").val() + " ";
        groupStock = !groupStock ? "0" : groupStock;
        if (!validateGroupStockItem(parseInt(groupStock), parseInt(stock), parseInt(groupStock) - parseInt(hidGroupStock), tagMsg)) {
            return;
        }
        var tr = $("#items tbody input[name='chk_CheckProduct'][data-specid=" + specID + "]").closest("tr");
        var item = getGroupItemBySpecID(specID);
        if (!!item.GroupStock) {
            item.StoreCount = item.StoreCount - (parseInt(groupStock) - item.GroupStock);
        } else {
            item.StoreCount = item.StoreCount - parseInt(groupStock);
        }
        tr.find(".item-stock").text(item.StoreCount);
        item.GroupStock = groupStock;
        tr.find("a.item-groupstock").text(item.GroupStock);
        $("#items tbody input[name='chk_CheckProduct'][data-specid=" + specID + "]").attr("data-groupstock", item.GroupStock)

        $("#changeGroupStockOKModal").modal("hide");
    };

    // 验证拼团库存
    var validateGroupStockItem = function (groupStock, stock, subStock, tagMsg) {
        if (!groupStock) {
            groupStock = 0;
        }
        if (groupStock < 0) {
            App.showTips("未设置拼团库存：" + tagMsg);
            return false;
        }

        if (!regNum.test(groupStock)) {
            App.showTips("拼团库存只能输入正整数：" + tagMsg);
            return false;
        }

        if (subStock > stock) {
            App.showTips("拼团库存不能大于Sku库存：" + tagMsg);
            return false;
        }

        return true;
    }

    //库存重置
    var groupStockReset = function () {
        $.each(_GroupItems, function (index, item) {
            var tr = $("#items tbody input[name='chk_CheckProduct'][data-specid=" + item.SpecID + "]").closest("tr");
            item.StoreCount = parseInt(item.StoreCount) + parseInt(item.GroupStock);
            tr.find(".item-stock").text(item.StoreCount);
            item.GroupStock = 0;
            tr.find("a.item-groupstock").text(item.GroupStock);
            $("#items tbody input[name='chk_CheckProduct'][data-specid=" + item.SpecID + "]").attr("data-groupstock", item.GroupStock)
        });
    }

    return {
        init: function () {
            handle();
            bindChangeEvent();
            var id = $("#ID").val();
            if (id > 0) {
                initGroupItems();
            }

            window.searchItemData = searchItemData;
            window.checkboxOne = checkboxOne;
            window.checkboxAll = checkboxAll;
        },
        doEdit: doEdit,

        groupCountAdd: groupCountAdd,
        deleteCountAdd: deleteCountAdd,
        changeGAType: changeGAType,
        switchModal: switchModal,
        changeRankInModal: changeRankInModal,
        changeGroupStoreInModal: changeGroupStoreInModal,
        //changeSeckillPriceInModal: changeSeckillPriceInModal,
        //beginChangeRank: beginChangeRank,
        //beginChangeSeckillPrice: beginChangeSeckillPrice,
        beginDelGroupItem: beginDelGroupItem,
        delItemInModal: delItemInModal,
        clearSTime: clearSTime,
        clearETime: clearETime,
        changeGroupStock: changeGroupStock,
        changeGroupStockOk: changeGroupStockOk
    };
}();