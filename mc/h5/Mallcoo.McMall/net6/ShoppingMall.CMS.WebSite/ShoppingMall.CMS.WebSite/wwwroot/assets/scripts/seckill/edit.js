var Edit = function () {
    var seckillPeriod = {
        "0": { start: "00:00:00", end: "02:00:59" },
        "2": { start: "02:00:00", end: "04:00:59" },
        "4": { start: "04:00:00", end: "06:00:59" },
        "6": { start: "06:00:00", end: "08:00:59" },
        "8": { start: "08:00:00", end: "10:00:59" },
        "10": { start: "10:00:00", end: "12:00:59" },
        "12": { start: "12:00:00", end: "14:00:59" },
        "14": { start: "14:00:00", end: "16:00:59" },
        "16": { start: "16:00:00", end: "28:00:59" },
        "18": { start: "18:00:00", end: "20:00:59" },
        "20": { start: "20:00:00", end: "22:00:59" },
        "22": { start: "22:00:00", end: "24:00:59" },
    }
    var isPosting = false; //是否正在提交，防js重复提交
    var regNum = /^[0-9]*$/;
    var regNumDot = /^0{1}([.]\d{1,2})?$|^[1-9]\d*([.]{1}[0-9]{1,2})?$/;
    var productMoney = parseFloat($("#productMoney").val());
    var productBonus = parseFloat($("#productBonus").val());
    var _SeckillItems = []; //只有进入页面时才从db取，其他时间变更都在浏览器端，然后保存时提交到db
    var initSeckillItems = function () {
        var json = $("#ItemModels").val();
        var items = JSON.parse(json);
        for (var i in items) {
            _SeckillItems.push(items[i]);
        }

        $("#ItemModels").val("");
    }

    var getSeckillItemBySpecID = function (specID) {
        var resItem = null;
        $.each(_SeckillItems, function (index, item) {
            if (item.SpecID == specID) {
                resItem = item;
                return false;
            }
        });
        return resItem;
    };

    var removeSeckillItemBySpecID = function (specID) {
        $.each(_SeckillItems, function (index, item) {
            if (item.SpecID == specID) {
                _SeckillItems.splice(index, 1);
                return false;
            }
        });
    };


    var clearDate = function (obj) {
        obj.val("");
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

    // 搜索商品
    var searchItemData = function (pageIndex, isInit = false) {
        var pageContent = $('#list');
        var sTime = "", eTime = "", type = $("#activityTypeSelect").val(); 
       
        if (type == 2) {
            sTime = $("#BeginTime").val();
            eTime = $("#EndTime").val();
        } else if (type == 1) {
            var period = $("#Period").val();
            var activityDate = $("#ActivityDate").val();
            var periodDic = seckillPeriod[period];
            if (!!periodDic) {
                sTime = activityDate +" "+ periodDic.start;
                eTime = activityDate +" "+ periodDic.end;
            }
        }
        
        var postData = {
            mallId: $("#MallID").val(),
            keyword: $("#keyword").val(),
            isInit: isInit,
            jsFunc: "searchItemData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5,
            sTime: sTime,
            eTime: eTime,
            shopId: $("#ShopID").val()
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/ProductListView"),
            success: function (res) {
                if (res) {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
             
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    // 获取弹出框已选商品
    var getProductsSelectedInModal = function ($products) {
        var postDataList = [];
        $.each($products, function (index, item) {
            var postData = {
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
                SeckillStock: $(item).data("seckillStock"),
                Rank: $(item).data("rank"),
                SeckillPrice: $(item).data("seckillprice"),
                Price: $(item).data("price"),
                Points:$(item).data("points")
            }
            postDataList.push(postData);
        });

        return postDataList;
    };

    //展示选中商品
    var showProductsSelected = function () {

        var $products = $("#table_selectProduct tbody input[type='checkbox']:checked");
        var postData = {
            Data: getProductsSelectedInModal($products)
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/ProductSelectedListView"),
            success: function (res) {
                if (res) {
                    $('#list2').html(res);
                    
                } else {
                    $('#list2').html("暂无数据");
                }
                if ($("#activityTypeSelect").val() == 1) {
                    $(".price_span").hide();
                } else {
                    $(".price_span").show();
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //全部-勾选精选商品
    var checkboxAll = function (e) {
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            $(item).prop("checked", $(e).prop("checked"));
        });
    }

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
        checkThis.prop("checked", !(checkThis.prop("checked")));
        var isChecked = false;   //“勾选全部”当前的选择状态
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            if ($(item).prop("checked")) {
                isChecked = true;
                return false;
            }
        });
        $("#chk_allCheck").prop("checked", isChecked);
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

    // 在商品弹出框中修改秒杀价
    var changeSeckillPriceInModal = function (obj, marketPrice) {
        var dataElement = $($(obj).closest("tr").find("input[type='checkbox']"));
        var seckillPrice = $(obj).val();
        if (seckillPrice <= 0 || seckillPrice >= marketPrice) {
            $(obj).val(0);
            dataElement.data("seckillprice", 0);
            seckillPrice = 0;
            App.showTips("秒杀价必须大于0且小于销售价");
        }

        dataElement.data("seckillprice", seckillPrice);
        dataElement.data("price", seckillPrice);
        dataElement.data("points", 0);
        $(obj).next().children(".txtPrice").val(seckillPrice)
        $(obj).next().children(".txtPoint").val(0)
    };
    //在商品弹框中修改秒杀的需支付价与积分
    var changeSeckillPriceAndPointsInModel = function (obj) {
        var dataElement = $($(obj).closest("tr").find("input[type='checkbox']"));
        var price = $(obj).val();
        var seckillPrice = parseFloat(dataElement.data("seckillprice"));;
        if (price < 0 || price > seckillPrice) {
            $(obj).val(seckillPrice);
            dataElement.data("price", seckillPrice);
            App.showTips("需支付价必须大于等于0且小于等于秒杀价");
            return;
        }
        var priceObj = calculationPriceAndPoints(seckillPrice, price);
       
        dataElement.data("price", priceObj.price);
        dataElement.data("points", priceObj.points);
        $(obj).val(priceObj.price);
        $(obj).next().val(priceObj.points);
    }
    //在商品弹出框中修改秒杀库 
    var changeSeckillStockInModal = function (obj, storeCount) {
        var dataElement = $($(obj).closest("tr").find("input[type='checkbox']"));
        var seckillStock = $(obj).val();
        dataElement.data("seckillStock", seckillStock);

        if (seckillStock < 0 || seckillStock > storeCount) {
            App.showTips("秒杀价必须大于0且小于等于当前Sku库存");
        }
    };

    // 添加商品到秒杀明细列表
    var addItems = function (newSeckillItems) {
        _SeckillItems = _SeckillItems.concat(newSeckillItems);
        var postData = {
            Data: _SeckillItems
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/ItemListView"),
            success: function (res) {
                if (res) {
                    $('#items').html(res);
                } else {
                    $('#items').html("暂无数据");
                }
                if ($("#activityTypeSelect").val() == 1) {
                    $(".price_span").hide();
                } else {
                    $(".price_span").show();
                }
                $("#seckillStockReset").click(function () {
                    seckillStockReset();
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
    var validateRanks = function (seckillItems) {
        var flag = true;
        $.each(seckillItems, function (index, item) {
            var rank = item.Rank;
            if (!validateRank(rank)) {
                flag = false;
                return false;
            }
        });
        return flag;
    };

    // 验证秒杀价
    var validateSeckillPrice = function (seckillPrice, marketPrice, tagMsg) {
        if (!seckillPrice) {
            App.showTips("未设置秒杀价：" + tagMsg);
            return false;
        }

        if (!regNumDot.test(seckillPrice)) {
            App.showTips("秒杀价只能输入两位小数的正实数：" + tagMsg);
            return false;
        }

        seckillPrice = parseFloat(seckillPrice);
        marketPrice = parseFloat(marketPrice);

        if (seckillPrice <= 0 || seckillPrice > 999999) {
            App.showTips("秒杀价必须大于0且小于等于999999：" + tagMsg);
            return false;
        }
        if (!(seckillPrice < marketPrice)) {
            App.showTips("秒杀价必须小于销售价：" + tagMsg);
            return false;
        }

        return true;
    };

    // 验证秒杀价
    var validateSeckillPrices = function (seckillItems) {
        var flag = true;
        $.each(seckillItems, function (index, item) {
            var tagMsg = item.ProductName + " " + item.PropertyValueNames;
            if (!validateSeckillPrice(item.SeckillPrice, item.MarketPrice, tagMsg)) {
                flag = false;
                return false;
            }
        });
        return flag;
    };

    // 验证秒杀库存
    var validateSeckillStock = function (seckillItems) {
        var flag = true;
        $.each(seckillItems, function (index, item) {
            var tagMsg = item.ProductName + " （" + item.PropertyValueNames + ")";
            if (!validateSeckillStockItem(item.SeckillStock, item.StoreCount, tagMsg)) {
                flag = false;
                return false;
            }
        });
        return flag;
    };
    // 验证秒杀库存
    var validateSeckillStockItem = function (seckillStock, stock, tagMsg) {
        if (!seckillStock) {
            seckillStock = 0;
        }
        if (seckillStock < 0) {
            App.showTips("未设置秒杀库存：" + tagMsg);
            return false;
        }

        if (!regNum.test(seckillStock)) {
            App.showTips("秒杀库存只能输入正整数：" + tagMsg);
            return false;
        }

        if (seckillStock > stock) {
            App.showTips("秒杀库存不能大于Sku库存：" + tagMsg);
            return false;
        }

        return true;
    }
    // 验证sku是否已在本秒杀活动中
    var validateDuplicateSkuInCurrent = function (newSeckillItems, targetSeckillItems) {
        var flag = true;

        var err = "商品规格已在本秒杀活动中：";
        for (var i in newSeckillItems) {
            var newItem = newSeckillItems[i];
            var specID = newItem.SpecID;

            for (var j in targetSeckillItems) {
                if (targetSeckillItems[j].SpecID == specID) {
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

    // 确定选中商品
    var confirmOK = function () {
        // 获取确定选中的商品
        var $products = $("#table_selectProduct2 tbody input[type='checkbox']");
        var newSeckillItems = getProductsSelectedInModal($products);

        // 验证权重
        if (!validateRanks(newSeckillItems)) {
            return;
        }

        // 验证秒杀价
        var flag = validateSeckillPrices(newSeckillItems);
        if (!flag) {
            return;
        }

        if (!validateSeckillStock(newSeckillItems)) {
            return;
        }

        var specIDs = [];
        for (var i in newSeckillItems) {
            specIDs.push(newSeckillItems[i].SpecID);
        }

        // 验证sku 商品规格是否已在本秒杀活动中
        if (!validateDuplicateSkuInCurrent(newSeckillItems, _SeckillItems)) {
            return;
        }



        // 验证sku 商品规格是否已在同时段的其他秒杀活动中
        var isOk = false;
        var postData = {
            mallId: $("#MallID").val(),
            id: $("#ID").val(),
            ActivityDate: $("#ActivityDate").val(),
            Period: $("#Period").val(),
            SpecIDs: specIDs,
            ActivityType: $("#activityTypeSelect").val(),
            BeginTime: $("#BeginTime").val() ,
            EndTime: $("#EndTime").val(),
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/ExistSamePeriod"),
            success: function (res) {
                if (res.success) {
                    if (res.data.length == 0) {
                        isOk = true;
                    }
                    else {
                        // 商品规格已在同时段的其他秒杀活动中
                        var err = "商品规格已在同时段的其他秒杀活动中：";
                        for (var i in res.data) {
                            var specID = res.data[i];
                            for (var j in newSeckillItems) {
                                if (newSeckillItems[j].SpecID == specID) {
                                    err += newSeckillItems[j].ProductName + "(" + newSeckillItems[j].PropertyValueNames + "),"
                                }
                            }
                        }

                        isOk = false;
                        App.showTips(err);
                        return;
                    }
                } else {
                    App.showTips('检查商品失败，请重试！');
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });

        if (!isOk) {
            return;
        }

        // 添加商品到秒杀明细列表

        addItems(newSeckillItems);
        //
        $("#itemSelectModal").modal("hide");
    };


    var beginChangeRank = function (obj) {
        var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).val();
        var item = getSeckillItemBySpecID(specID);
        var rank = item.Rank;
        $("#textRank").val(rank);
        $("#changeRankOKModal #specID").val(specID);
        $("#changeRankOKModal").modal("show");
    };

    var beginChangeSeckillPrice = function (obj) {
        var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).val();
        var item = getSeckillItemBySpecID(specID);
        var seckillPrice = $(obj).val();
        var marketPrice = item.MarketPrice;
        item.SeckillPrice = seckillPrice;
        if (seckillPrice <= 0 || seckillPrice >= marketPrice) {
            $(obj).val(0);
            seckillPrice = 0;
            App.showTips("秒杀价必须大于0且小于销售价");
        }
        //var priceObj = calculationPriceAndPoints(item.SeckillPrice, $(obj).val());
        item.Price = seckillPrice;
        item.Points = 0;
        $($(obj).closest("tr").find("input[name='price']")).val(seckillPrice);
        $($(obj).closest("tr").find("input[name='points']")).val(0);
        $($(obj).closest("tr").find("input[name='seckillprice']")).val(seckillPrice);
    };

    var changeSeckillPriceAndPoints = function (obj) {
        var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).val();
        var item = getSeckillItemBySpecID(specID);
        var priceObj = calculationPriceAndPoints(item.SeckillPrice, $(obj).val());
        item.Price = priceObj.price;
        item.Points = priceObj.points;
        $($(obj).closest("tr").find("input[name='price']")).val(item.Price);
        $($(obj).closest("tr").find("input[name='points']")).val(item.Points);
    };

    var beginChangeSeckilStock = function (obj) {
        var specID = $($(obj).closest("tr").find("input[name='chk_CheckProduct']")).val();
        var item = getSeckillItemBySpecID(specID);
        $("#txtProductName").val(item.ProductName);
        $("#txtPropertyValueNames").val(item.PropertyValueNames);
        $("#txtSeckillStock").val(item.SeckillStock);
        $("#txtStock").val(item.StoreCount + parseInt(item.SeckillStock));
        $("#changeSeckillStockOKModal #txtspecID").val(specID);
        $("#changeSeckillStockOKModal").modal("show");
    };

    var changeRankOK = function () {
        var specID = $("#changeRankOKModal #specID").val();
        var rank = $("#textRank").val();

        if (!validateRank(rank)) {
            return;
        }

        var item = getSeckillItemBySpecID(specID);
        item.Rank = rank;

        var tr = $("#items tbody input[name='chk_CheckProduct'][value=" + specID + "]").closest("tr");
        tr.find("a.item-rank").text(item.Rank);
        $("#changeRankOKModal").modal("hide");
    };

    var changeSeckillPriceOK = function () {
        var specID = $("#changeSeckillPriceOKModal #specID").val();
        var seckillPrice = $("#textSeckillPrice").val();
        var marketPrice = $("#textMarketPrice").val();
        var tagMsg = $("#textProductName").val() + " " + $("#textPropertyValueNames").val() + " ";
        if (!validateSeckillPrice(seckillPrice, marketPrice, tagMsg)) {
            return;
        }

        var item = getSeckillItemBySpecID(specID);
        item.SeckillPrice = seckillPrice;

        var tr = $("#items tbody input[name='chk_CheckProduct'][value=" + specID + "]").closest("tr");
        tr.find("a.item-seckillprice").text(item.SeckillPrice);
        $("#changeSeckillPriceOKModal").modal("hide");
    };

    var changeSeckillStockOk = function () {
        var specID = $("#changeSeckillStockOKModal #txtspecID").val();
        var seckillStock = $("#txtSeckillStock").val();
        var stock = $("#txtStock").val();
        var tagMsg = $("#txtProductName").val() + " " + $("#txtPropertyValueNames").val() + " ";
        if (!validateSeckillStockItem(parseInt(seckillStock), parseInt(stock), tagMsg)) {
            return;
        }

        var tr = $("#items tbody input[name='chk_CheckProduct'][value=" + specID + "]").closest("tr");

        var item = getSeckillItemBySpecID(specID);
        if (!!item.SeckillStock) {
            item.StoreCount = item.StoreCount - (parseInt(seckillStock) - item.SeckillStock);
        } else {
            item.StoreCount = item.StoreCount - parseInt(seckillStock);
        }
        tr.find(".item-stock").text(item.StoreCount);
        item.SeckillStock = seckillStock;
        tr.find("a.item-seckillstock").text(item.SeckillStock);
        $("#changeSeckillStockOKModal").modal("hide");
    };

    var beginDelSeckillItem = function (obj) {
        if (confirm("确定删除？")) {
            var specID = $(obj).closest("tr").find("input[name='chk_CheckProduct']").val();
            removeSeckillItemBySpecID(specID);

            $(obj).closest("tr").remove();
        }
    };

    var delItemInModal = function (obj) {
        $(obj).closest("tr").remove();
    };

    var seckillStockReset = function () {
        $.each(_SeckillItems, function (index, item) {
            var tr = $("#items tbody input[name='chk_CheckProduct'][value=" + item.SpecID + "]").closest("tr");
            item.StoreCount = parseInt(item.StoreCount) + parseInt(item.SeckillStock);
            tr.find(".item-stock").text(item.StoreCount);
            item.SeckillStock = 0;
            tr.find("a.item-seckillstock").text(item.SeckillStock);
        });
    }

    var doEdit = function () {
        if (isPosting == true) {
            console.log("resubmit");
            return;
        }
        else {
            isPosting = true;
        }

        var postData = $("#form1").serializeObject();
        postData.ActivityType = $("#activityTypeSelect").val();
        postData.Items = _SeckillItems;
        postData.OpenedPT = postData.OpenedPT == "on" ? true : false;
        postData.StockReleaseType = postData.StockReleaseType == "on" ? 1 : 0;
        postData.DPTList = [];
        postData.openedDPT = postData.openedDPT == 1;
        if (postData.ActivityType == 2 && postData.OpenedPT && postData.openedDPT) {
            $("#divDPT>div").each(function (index, e) {
                postData.DPTList.push({
                    timeBegin: $(e).find("input[name='txt_TimeBegin']").val(),
                    timeEnd: $(e).find("input[name='txt_TimeEnd']").val()
                })
            })
        }
        postData.PartTimeList = [];
    
        if (postData.ActivityType == 2 && postData.OpenedPT) {
            $("#weekSelect input[type='checkbox'][name='PartTimeList']:checked").each(function (index, e) {
                postData.PartTimeList.push($(e).val())
            })
        }

        //数据校验
        if (verificationDailyPartTime(postData)) {
            isPosting = false;
            return;
        }
        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/DoEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = "/Seckill/Index?mallID=" + $('#MallID').val();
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

    var verificationDailyPartTime = function (postData) {
        if (postData.ActivityType != 2) {
            return false;
        }

        var activityStartDate = new Date(postData.BeginTime);
        var activityEndDate = new Date(postData.EndTime);
        if (activityEndDate <= activityStartDate) {
            App.showTips('活动结束时间必须大于开始时间');
            return true;
        }

        if (postData.OpenedPT && postData.PartTimeList.length==0) {
            App.showTips('【时段配置】请至少选择一天');
            return true;
        }


        //开始时间集合
        var timeBeginDateList = [];
        //结束时间集合
        var timeEndDateList = [];
        for (var i = 0; i < postData.DPTList.length; i++) {
            var timeBeginString = postData.DPTList[i].timeBegin;
            var timeEndString = postData.DPTList[i].timeEnd;

            var indexDesc = "第" + (i + 1) + "行"

            if (timeBeginString == null || timeBeginString == "") {
                App.showTips('【每日可用时段（' + indexDesc + '）】的[开始时间]不能为空');
                return true;
            }
            if (timeEndString == null || timeEndString == "") {
                App.showTips('【每日可用时段（' + indexDesc + '）】的[结束时间]不能为空');
                return true;
            }

            var timeBeginDate = new Date("2020-12-08 " + timeBeginString);
            timeBeginDateList.push(timeBeginDate);
            var timeEndDate = new Date("2020-12-08 " + timeEndString);
            timeEndDateList.push(timeEndDate);

            var date = timeEndDate - timeBeginDate;
            if (date < 0) {
                App.showTips('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]不能大于[结束时间]');
                return true;
            }

            if (date == 0) {
                App.showTips('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]不能等于[结束时间]');
                return true;
            }

            if (date < 300000) {
                App.showTips('【每日可用时段（' + indexDesc + '）】输入错误，开始和结束时间的间隔不能小于5分钟');
                return true;
            }
        }

        //多个时段输入重复的判断
        timeBeginDateList = timeBeginDateList.sort();
        timeEndDateList = timeEndDateList.sort();
        for (var i = 1; i < timeBeginDateList.length; i++) {
            if (timeBeginDateList[i] <= timeEndDateList[i - 1]) {
                App.showTips('【每日可用时段（第' + i + '行）】输入错误，两个时段不能重叠');
                return true;
            }
        }
    }

    var handle = function () {
        $('#ActivityDate').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0,
        });
        $('#BeginTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii:00',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0,
        });

        $('#EndTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii:59',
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

        // 确定修改秒杀价
        $("#btnChangeSeckillPriceOK").click(function () {
            changeSeckillPriceOK();
        });
        $("#btnChangeSeckillStockOK").click(function () {
            changeSeckillStockOk();
        });

        $("#btnAddProduct").click(function () {
            var postData = $("#form1").serializeObject();
            if (postData.ActivityType == 1 && (!postData.ActivityDate || postData.Period == -1)) {
                App.showTips("请选择活动时间、时段后，再添加秒杀商品");
                return;
            } else if (postData.ActivityType == 2 && (!postData.BeginTime || !postData.EndTime)) {
                App.showTips("请选择活动开始时间与结束时间后，再添加秒杀商品");
                return;
            }


            searchItemData(1, true);

            showItemModal();
        });

        $("#seckillStockReset").click(function () {
            seckillStockReset();

        });

        //新增单日时段
        $("#btnAddDPT").click(function () {
            if ($("button[name='btn_DeleteDPT']").length >= 5) {
                App.showTips("最多只能添加5个时段")
                return;
            }
            addDPTDiv();
            initInputmask();

        })

        // inputmask 初始化
        initInputmask();

        //按时段配置按钮
        $("input[name='OpenedPT']").on('switchChange.bootstrapSwitch', function (event, state) {
            openedPTChange();
        });

        delDPT();
       
    }
    //活动类型切换
    var activityTypeChange = function () {
        var actType = $("#activityTypeSelect").val();
        if (actType == 1) {
            $(".divPeriod").show();
            $(".divExpire").hide();
            $("#weekSelect,#tipMsg").hide();
            $(".price_span").hide();
        } else if (actType == 2) {
            $(".divPeriod").hide();
            $(".divExpire,#tipMsg").show();
            openedPTChange();
            $(".price_span").show();
        }
    }

    //配置但是时段按钮事件
    var dptChange = function () {
        var dpt = $("input[name='openedDPT']:checked").val();
        if (dpt == 1) {
            $("#btnAddDPT,#divDPT").show();
            var len = $("#divDPT>div").length;
            if (len == 0) {
                addDPTDiv();
                initInputmask();
            }
        } else {
            $("#btnAddDPT,#divDPT").hide();
        }

    }

    //新增单日时段配置
    var addDPTDiv = function () {
        var str = "<div style=\"border:1px solid #cccccc; display: inline-block; padding:7px;\"> <div style=\"display:inline-block; width:110px;\"> <input name=\"txt_TimeBegin\" type=\"text\" class=\"form-control inputmask\" tabindex=\"104\" data-inputmask=\"'alias': 'time'\"> </div> <label style=\"display:inline-block; margin-left:10px; margin-right:10px;\">至</label> <div style=\"display:inline-block; width:110px;\"> <input name=\"txt_TimeEnd\" type=\"text\" class=\"form-control inputmask\" tabindex=\"104\" data-inputmask=\"'alias': 'time'\"> </div> <div style=\"display:inline-block;\"> <button type=\"button\" name=\"btn_DeleteDPT\" class=\"btn btn-default\">删除</button> </div> </div>";
        $("#divDPT").append(str);
        delDPT();
    }

    //初始化 inputmask
    var initInputmask = function () {
        $("#divDPT").children("div:last").find("input").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
    }

    //按时段配置按钮切换
    var openedPTChange = function () {
        var openedPT = $("input[name='OpenedPT']").is(':checked');
        if (openedPT) {
            $("#weekSelect,.divDPT").show();
            //$(".divExpire").show();
        } else {
            $("#weekSelect,.divDPT").hide();
            //$(".divExpire").hide();
        }
    }

    //删除时段按钮绑定事件
    var delDPT = function () {
        $("button[name='btn_DeleteDPT']").click(function () {
            $(this).parent("div").parent("div").remove();
            var len = $("#divDPT>div").length;
            if (len == 0) {
                $.uniform.update($("input[type='checkbox'][name='openedDPT']").attr("checked", false));
                $("#btnAddDPT,#divDPT").hide();
            }
        })
    }

    //计算需支付价格与积分
    var calculationPriceAndPoints = function (seckillPrice, price) {
        var _priceAndPoints = {
            price: price,
            points:0,
        };
        if (seckillPrice == price) {
            return _priceAndPoints;
        } else if (seckillPrice < 1) {
            return {
                price: seckillPrice,
                points: 0,
            }
        }

        var seckillPriceStr = seckillPrice + "";
        //获取 总价 的小数部分
        var seckillPriceDecimal = 0;
        if (seckillPriceStr.indexOf(".") >= 0) {
            seckillPriceDecimal = parseFloat("0." + seckillPriceStr.split(".")[1]);
        }
        //如果总数有小数，则直接将小数放到 需支付 金额里面
        if (seckillPriceDecimal > 0) {
            _priceAndPoints.price = calculationUtil.accAdd(Math.floor(price), seckillPriceDecimal)
        }
        //如果没有小数，则 需支付 也不能有小数
        else {
            _priceAndPoints.price = Math.floor(price);
        }

        //（总价 - 需支付） / 每xx元 * 换算的xx积分，结果向上取整
        var point = calculationUtil.accMul(calculationUtil.accDivied((calculationUtil.accSub(seckillPrice, _priceAndPoints.price)), productMoney), productBonus);
        _priceAndPoints.points = Math.ceil(point);
        return _priceAndPoints;
    }

    return {
        init: function () {
            handle();
            var id = $("#ID").val();
            if (id > 0) {
                initSeckillItems();
            }

            window.searchItemData = searchItemData;
            window.checkboxOne = checkboxOne;
            window.checkboxAll = checkboxAll;
            activityTypeChange();
            dptChange();
            openedPTChange();
        },
        doEdit: doEdit,

        clearDate: clearDate,
        switchModal: switchModal,
        changeRankInModal: changeRankInModal,
        changeSeckillPriceInModal: changeSeckillPriceInModal,
        beginChangeRank: beginChangeRank,
        beginChangeSeckillPrice: beginChangeSeckillPrice,
        beginDelSeckillItem: beginDelSeckillItem,
        delItemInModal: delItemInModal,
        _SeckillItems: _SeckillItems,
        changeSeckillStockInModal: changeSeckillStockInModal,
        beginChangeSeckilStock: beginChangeSeckilStock,
        dptChange: dptChange,
        changeSeckillPriceAndPointsInModel: changeSeckillPriceAndPointsInModel,
        activityTypeChange: activityTypeChange,
        changeSeckillPriceAndPoints: changeSeckillPriceAndPoints,

    };
}();