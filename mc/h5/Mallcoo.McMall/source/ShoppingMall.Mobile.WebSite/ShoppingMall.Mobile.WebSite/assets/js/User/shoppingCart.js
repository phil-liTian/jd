;
(function ($) {
    window.items = {};
    //获取购物车信息
    function getShoppingCarts() {
        invokeAPIAsync("UserInfo/GetListShoppingCart", {}, true, null, function (res) {
            var resData = {};
            if (res.d != null && res.d.ShoppingCartList != null && res.d.ShoppingCartList.length > 0) {
                for (var i = 0; i < res.d.ShoppingCartList.length; i++) {
                    var model = res.d.ShoppingCartList[i];
                    if (!resData[model.ShopID]) {
                        resData[model.ShopID] = [];
                        shopList[model.ShopID] = model.ShopName;
                    }

                    resData[model.ShopID].push(model);
                    items[model.ProductID + "_" + model.PropertyValueIds] = model;
                }

                $("#shoppingCartSettlement").show();

                var htmlStr = template.render({ resData: resData });
                var $htmlStr = $(htmlStr);
                $htmlStr.find('.mc_count').each(function () {
                    var _this = $(this);
                    //商品限购
                    var qtyLimit = 0;
                    var productIdS = _this.attr("data-id");
                    for (var i = 0 ; i < res.d.ShoppingCartList.length; i++) {
                        var itemS = res.d.ShoppingCartList[i];
                        if (itemS.ProductID == productIdS) {
                            qtyLimit = itemS.QtyLimit;
                            break;
                        }
                    }
                    $(this).mcCount({
                        min: 1,
                        max: qtyLimit,
                        callback: function (e, obj) {
                            var id = _this.parents("[data-id]").attr("data-id");
                            var quantity = _this.parent(".addplus").prev().find(".quantity").html();
                            if (quantity == e) {
                                //点击加号且当前数量已达到上限
                                if (e == qtyLimit && typeof (obj) != "undefined") {
                                    dialog("当前商品已到达购买上限");
                                }
                                return;
                            }
                            _this.parent(".addplus").prev().find(".quantity").html(e);

                            updateQuantity(id, e);
                        }
                    });
                });

                $("#shoppingCartList").empty();
                $("#shoppingCartList").append($htmlStr);
            }
            else {
                $(".nothings").show();
                $("#shoppingCartList").empty();
            }

            formatTotalPrice();
        });
    }

    //更新数量
    function updateQuantity(id, quantity) {
        invokeAPIAsync("/UserInfo/UpdateQuantityShoppingCart", {
            id: id,
            quantity: quantity
        }, true, "post", function (res) {
            formatTotalPrice();
            $dom = $("[data-id='" + id + "']");
            var ProductID = $dom.attr("data-item-id");
            var _temp = ProductID.split("_");
            ProductID = _temp[0];
            var PropertyValueIds = _temp[1];
            var ShopId = $dom.parents("[data-sid]").attr("data-sid");
            updateShopItemQuantity(ShopId, ProductID, PropertyValueIds, quantity);
            formatShopTotalPrice(ShopId);
        });
    }

    //更新商户商品数量
    function updateShopItemQuantity(shopId, ProductID, PropertyValueIds, Quantity) {
        for (var i in items) {
            if (items[i].ShopID == shopId) {
                if (items[i].ProductID == ProductID && items[i].PropertyValueIds == PropertyValueIds) {
                    items[i].Quantity = Quantity;
                }
            }
        }
    }

    //根据商户聚合价格
    function formatShopTotalPrice(shopId) {
        var totalPrice = 0;
        var totalBonus = 0;
        //var hasShowBonus = true;
        //var hasShowPrice = true;
        for (var i in items) {
            if (items[i].ShopID == shopId) {
                var key = items[i].ID;
                if ($(".gwc_productBox[data-id='" + key + "']").attr("data-checked") == "true") {
                    if (((items[i].ExpensesType & 1) == 1 || items[i].ExpensesType == 4) && items[i].Price > 0) {
                        totalPrice += items[i].Quantity * items[i].Price;
                    }
                    if (((items[i].ExpensesType & 2) == 2 || items[i].ExpensesType == 4) && items[i].Bonus > 0) {
                        totalBonus += items[i].Quantity * items[i].Bonus;
                    }
                    //if (hasShowPrice && ((items[i].ExpensesType & 1) == 1 || items[i].ExpensesType == 4) && items[i].Price > 0) {
                    //    totalPrice += items[i].Quantity * items[i].Price;
                    //}
                    //else {
                    //    hasShowPrice = false;
                    //    totalPrice = 0;
                    //}
                    //if (hasShowBonus && ((items[i].ExpensesType & 2) == 2 || items[i].ExpensesType == 4) && items[i].Bonus > 0) {
                    //    totalBonus += items[i].Quantity * items[i].Bonus;
                    //} else {
                    //    hasShowBonus = false;
                    //    totalBonus = 0;
                    //}
                }
            }
        }
        var shopTotalHtml = shopTotalTemp.render({ shopTotalPrice: totalPrice, shopTotalBonus: totalBonus });
        $("#shopTotal_" + shopId).html(shopTotalHtml);
    }

    //总价统计
    function formatTotalPrice() {
        var ids = [];
        var $ckbItem = $(".gwc_productBox[data-checked='true']").find("[data-name='ckbItem']");
        if ($ckbItem.length == 0) {
            $("#shoppingCartSettlement").hide();
        }
        else {
            $("#shoppingCartSettlement").show();
        }

        var totalQuantity = 0;
        var totalPrice = 0;
        var totalMPrice = 0;
        var totalBonus = 0;
        var $ItemSID;
        $ckbItem.each(function () {
            var $items = $(this).parents(".gwc_productBox");
            var ProductID = $items.attr("data-item-id");
            var quantity = parseInt($items.find(".quantity").html());
            totalQuantity = totalQuantity + quantity;
            totalPrice += parseFloat(items[ProductID].Price) * quantity;
            totalMPrice += parseFloat(items[ProductID].MarketPrice) * quantity;
            totalBonus += parseFloat(items[ProductID].Bonus) * quantity;
        });

        var totalPriceTemp = new EJS({ text: $("#totalPriceTemp").html() });
        var htmlStr = totalPriceTemp.render({
            data: {
                p: totalPrice,
                mp: totalMPrice,
                b: totalBonus,
                q: totalQuantity
            }
        });
        $("#allTotalBox").html(htmlStr);
        $("#btnBuynow").html("结算(" + totalQuantity + ")");

    }

    function ShoppingCart() {
        this.init = function () {
            itemTemp = new EJS({ text: $("#itemTemp").html() });
            template = new EJS({ text: $("#listTemp").html() });
            shopTotalTemp = new EJS({ text: $("#shopTotalTemp").html() });

            // 移动商品
            $(".p_inner").live("swipeLeft", function (event) {
                $(this).animate({ "margin-left": -55 }, 200);
            });
            $(".p_inner").live("swipeRight", function (event) {
                $(this).animate({ "margin-left": 0 }, 200);
            });

            // 编辑按钮
            $(".editBtn").tapLive(function () {
                editBtn();
                $('.p_inner').animate({ "margin-left": 0}, 200);
            });
            //商家集合选择
            $(".ckbbox0").tapLive(function () {
                var className = "green_bg";
                if ($(".editBtn").html() == "编辑") {
                    if (!$(this).find("[data-name='ckbShop']").hasClass(className)) {
                        $(this).find("[data-name='ckbShop']").addClass(className);

                        $(this).parents(".gwc_InfoBox").find("[data-name='ckbItem']").addClass(className);
                        $(this).parents(".gwc_InfoBox").find(".gwc_productBox").attr("data-checked", "true");
                    }
                    else {
                        $(this).find("[data-name='ckbShop']").removeClass(className);

                        $(this).parents(".gwc_InfoBox").find("[data-name='ckbItem']").removeClass(className);
                        $(this).parents(".gwc_InfoBox").find(".gwc_productBox").attr("data-checked", "false");
                    }
                }

                var shopId = $(this).find("[data-name='ckbShop']").parents(".gwc_InfoBox").attr("data-sid");
                formatShopTotalPrice(shopId);
                formatTotalPrice();
            });

            //商品项选择
            $(".ckbbox1").tapLive(function () {
                var className = "green_bg";
                if ($(".editBtn").html() == "编辑") {
                    if (!$(this).find("[data-name='ckbItem']").hasClass(className)) {
                        $(this).parents(".gwc_productBox").attr("data-checked", "true")
                        $(this).find("[data-name='ckbItem']").addClass(className);
                    }
                    else {
                        $(this).parents(".gwc_productBox").attr("data-checked", "false")
                        $(this).find("[data-name='ckbItem']").removeClass(className);
                    }
                }
                else {
                    $(this).parents(".p_inner").animate({ "margin-left": -55 }, 200);
                    return false;
                }
                var shopId = $(this).find("[data-name='ckbItem']").parents(".gwc_InfoBox").attr("data-sid");
                formatShopTotalPrice(shopId);

                formatTotalPrice();
            });

            // 删除商品
            $(".p_del").tapLive(function (event) {
                var that = this;
                var ids = [];
                var id = $(this).parents(".gwc_productBox").attr("data-id");
                ids.push(id);
                invokeAPIAsync("/UserInfo/DeleteShoppingCart", {
                    ids: ids.join(",")
                }, true, "post", function (res) {
                    var $infoBox = $(that).parents(".gwc_InfoBox");
                    var $gwc_productBox = $(that).parents(".gwc_productBox");
                    $gwc_productBox.remove();
                    if ($infoBox.find(".p_inner").length == 0) {
                        $infoBox.remove();
                    }

                    var shopId = $infoBox.attr("data-sid");
                    formatShopTotalPrice(shopId);
                    formatTotalPrice();

                    //显示"购物车还是空的，好可怜"的图片
                    if (!($(".gwc_InfoBox").length > 0)) {
                        app.pageRefresh();
                    }
                });
            });

            //清空购物车
            $("#btnClear").tapLive(function () {
                $mcConfirm("确认要清空购物车吗？", "提示", function () {
                    var that = this;
                    var ids = [];
                    $(".gwc_productBox[data-id]").each(function () {
                        ids.push($(this).attr("data-id"));
                    });

                    invokeAPIAsync("/UserInfo/DeleteShoppingCart", {
                        ids: ids.join(",")
                    }, true, "post" , function (res) {
                        app.pageRefresh();
                    });
                    }, "好的", null, "取消"
                );
            });

            // 编辑数量
            $("[data-name='ckbItemNum']").tapLive(function (event) {
                $(this).parent().hide().siblings('.addplus').show();
            });

            // 确定商品数量
            $(".addplus .icon-check").tapLive(function (event) {
                //海信电商写法
                $(this).parent().hide().siblings('.p_attr').show();
                //良食局写法
                $(this).parent().parent().find(".p_price").show();
                $(this).parent().parent().find(".p_price1").show();
            });

            //下单
            $("#btnBuynow").tapLive(function (event) {
                var shopCartIds = [];
                var $ckbItem = $(".green_bg[data-name='ckbItem']");
                if ($ckbItem.length == 0) {
                    dialog("请选择商品");
                    return;
                }
                $ckbItem.each(function () {
                    var id = $(this).parents(".gwc_productBox").attr("data-id");
                    shopCartIds.push(id);
                });
                app.gotoPage(urlConfirm + "?shoppingCartIdsStr=" + shopCartIds.join(',') + "&propertyValueIds=0");
            });
        }

        this.action = function () {
            $("#shoppingCartSettlement").hide();

            getShoppingCarts();
        };
    }

    window.shoppingCart = new ShoppingCart;

})(Zepto || jQuery);