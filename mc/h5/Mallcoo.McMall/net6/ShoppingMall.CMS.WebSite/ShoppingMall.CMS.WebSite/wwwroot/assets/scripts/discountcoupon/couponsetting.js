var setting = function () {
    var selectObj = {
        couponId: "",
        couponName: "",
        couponCode: ""
    };
    var couponShops = [];//券商户
    selected_ProductList = [];//已选择商品sku集合
    //var url = baseUrl + "CVRuleTemp/SelCVRule/List?mallid=" + mallId + "&type=1,2&platformsToShow=1";
    var getCouponView = function () {
        $("#divCouponIframe").attr("src", "/ShopProduct/SelectCouponIframe?mallID=" + mallId + "&type=1,2&platformsToShow=1");
        $('#CouponModal').modal('show');
        //$.ajax({
        //    type: "Get",
        //    xhrFields: { withCredentials: true },
        //    url: url,
        //    success: function (res) {
        //        $("#divCoupon").html(res);
        //        $('#CouponModal').modal('show');
        //        $("#divConfirm button").attr("data-dismiss", "")
        //        $("#divConfirm button").click(function () {
        //            $("#divConfirm").modal("hide");
        //        })
        //    },
        //    error: function (res) {

        //    }
        //});

    }
    var getCouponInfo = function () {
        var couponCode = $("#couponCode").val();
        if (!couponCode) {
            formReset();
            return;
        }
        var couponCategory = parseInt($("#selectCouponCate").val());
        //if (couponCategory === 2) {
        //    return;
        //}
        $.ajax({
            type: "Get",
            url: "/PromotionCoupon/GetCouponInfo",
            data: { mallId: mallId, couponCode: couponCode, couponCategory: couponCategory },
            success: function (res) {
                if (res.Code == 1 && !!res.Data) {
                    $("#couponCode").val(res.Data.RuleNo);
                    $("#couponType").html(res.Data.TypeName);
                    $("#couponExp").html(res.Data.YXQ);
                    $("#couponStock").html(res.Data.StoreOverCount + "张");

                    if (res.Data.Verification == 2) {
                        $("#couponBussiness").html("全部商户");
                    } else {
                        $("#couponBussiness").html(res.Data.ShopNameList);
                        couponShops = res.Data.ShopIDList;
                    }
                    selectObj = {
                        couponId: res.Data.ID,
                        couponName: res.Data.Name,
                        couponCode: res.Data.RuleNo,
                        couponType: res.Data.Type
                    }
                } else {
                    App.showTips(res.Message);
                    formReset();
                }
            },
            error: function (res) {

            }
        });
    }
    var formReset = function () {
        $("#couponCode").val("");
        $("#couponType").html("");
        $("#couponExp").html("");
        $("#couponStock").html("");
        $("#couponBussiness").html("");
        selectObj = {
            couponId: 0,
            couponName: "",
            couponCode: "",
            couponType: 0
        }
    }
    var selectConfirm = function () {
        var item = $("#divCouponIframe")[0].contentWindow.confirmOn();
        $.ajax({
            type: "post",
            url: "/PromotionCoupon/CheckCouponExist?mallId=" + mallId,
            data: { mallId: mallId, couponId: item.ID },
            dataType: "JSON",
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips("接口调取失败");
                    return;
                }
                if (res.Data) {
                    App.showTips("券已存在，请重新选择");
                    return;
                } else {
                    if (!!item) {
                        $("#couponCode").val(item.RuleNo);
                        $("#couponType").html(item.TypeName);
                        $("#couponExp").html(item.YXQ);
                        $("#couponStock").html(item.StoreOverCount + "张");

                        if (item.Verification == 2) {
                            $("#couponBussiness").html("全部商户");
                        } else {
                            $("#couponBussiness").html(item.ShopNameList);
                        }
                        $('#CouponModal').modal('hide');
                        couponShops = [];
                        if (item.Verification == 3) {
                            couponShops = item.ShopIDList;
                        }
                        selectObj = {
                            couponId: item.ID,
                            couponName: item.Name,
                            couponCode: item.RuleNo,
                            couponType: item.Type
                        }
                    }
                }
            },
            error: function () {
                return true;
            }

        })


    }

    var saveData = function () {
        if (id != 0 && info != null) {
            selectObj = {
                couponId: info.CouponID,
                couponName: info.CouponName,
                couponCode: info.CouponCode,
                couponType: info.CouponType
            }
        }
        var couponCategory = parseInt($("#selectCouponCate").val());
        if (couponCategory === 2) {
            selectObj.couponCode = $("#couponCode").val();
        }
        if (couponCategory === 2 && !selectObj.couponCode) {
            App.showTips("请填写需要跨商场使用的集团券模板");
            return;
        }
        if (couponCategory === 1 && (!selectObj.couponId || !selectObj.couponCode)) {
            App.showTips("请选择优惠券");
            return;
        }
        var perUsedLimit = $("#perUsedLimit").val();
        var orderUsedLimit = $("#orderUsedLimit").val();
        if (perUsedLimit == "") {
            App.showTips("请填写单人使用上限");
            return;
        } else if (orderUsedLimit == "") {
            App.showTips("请填写单笔订单使用上限");
            return;
        }
        if (parseInt(perUsedLimit) < parseInt(orderUsedLimit)) {
            App.showTips("单人使用上限需大于单笔订单使用上限");
            return;
        }

        if ($("#SupportProduct").is(':checked') && selected_ProductList.length == 0) {
            App.showTips("请选择适用商品");
            return;
        }
        var limitList = [{
            JoinLimitType: 1,
            Quantity: $("#perUsedLimit").val()
        }, {
            JoinLimitType: 2,
            Quantity: $("#orderUsedLimit").val()
        }];

        var skuList = [];
        for (var i = 0; i < selected_ProductList.length; i++) {
            skuList.push({
                ProductID: selected_ProductList[i].ProductID || selected_ProductList[i].ProductId,
                PropertyValueIds:selected_ProductList[i].PropertyValueIds,
            })
        }
        var param = {
            ID: id,
            MallID: mallId,
            CouponCategory: couponCategory,
            CouponID: selectObj.couponId,
            CouponName: selectObj.couponName,
            CouponCode: selectObj.couponCode,
            CouponType: selectObj.couponType,
            IsFold: $("#IsRemind").is(':checked'),
            CouponAndMoneyOff: $("#CouponAndMoneyOff").is(':checked'),
            SupportProduct: $("#SupportProduct").is(':checked'),
            SkuList: skuList,
            JoinLimitList: limitList
           
        };

        $.ajax({
            type: "POST",
            url: "/PromotionCoupon/Save?mallId=" + mallId,
            data: param,
            dataType: "JSON",
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功!");
                    setTimeout(function () {
                        window.location.href = "./DiscountCouponList?mallId=" + mallId;
                    }, 1000)
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function () {

            }
        })


        //$("#IsRemind").is(':checked')
    }
    var selectProduct = function () {
        var couponCode = $("#couponCode").val();
        if (!couponCode) {
            App.showTips("请先选择券");
            return;
        }
        var joinedProducts = [];
        for (var i = 0; i < selected_ProductList.length; i++) {
            joinedProducts.push(selected_ProductList[i].PropertyValueIds)
        }
        select_Sku.openModal([], joinedProducts, [], couponShops);
    }

    //商品选择确认
    var selectProductOk = function (list) {
        var tableHtml = "";
        for (var i = 0; i < list.length; i++) {
            selected_ProductList.push({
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
                IsInvalid: list[i].IsInvalid || false,
            })
        }
        for (var i = 0; i < 5; i++) {
            if (!selected_ProductList[i]) {
                break;
            }
            var item = selected_ProductList[i];
            tableHtml += $("#tableTrData").html();
            tableHtml = tableHtml.replace(/\$img/g, item.PhotoFullUrl).replace(/\$productCode/g, item.ProductCode)
                .replace(/\$shopName/g, item.ShopName).replace(/\$productName/g, item.ProductName)
                .replace(/\$propertyValueNames/g, item.PropertyValueNames).replace(/\$storeCount/g, item.StoreCount)
                .replace(/\$sumPrice/g, item.SumPrice).replace(/\$propertyValueIds/g, item.PropertyValueIds).replace(/\$productId/g, item.ProductID)
                .replace(/\$shopId/g, item.ShopId)
                .replace(/\$block/g, item.IsInvalid?"none":"block")
                .replace(/\$none/g, item.IsInvalid ? "block" :"none");
        }
        $("#selectedProduct").html(tableHtml);
        $("#selectProductNum").html(selected_ProductList.length);
        if (selected_ProductList.length > 0) {
            $("#selectedProduct-div").show();
        } else {
            $("#selectedProduct-div").hide();
        }
        var pageHtml = getPageHtml(1, 5, selected_ProductList.length);
        $(".select-product-page").html(pageHtml);
        $("#selectCouponCate option[value='1']").prop("selected", true);
    }

    //获取分页html
    var getPageHtml = function (pageindex = 1, pagesize = 10, total = 0) {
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
        pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : "setting.getItemList(1," + pagesize + ")") + "\"") + ">首页</a></li>";
        pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : "setting.getItemList(" + (pageindex - 1) + "," + pagesize + ")") + "\"") + ">« </a></li>";
        for (var i = iFirst; i <= iLast; i++) {
            if (i === pageindex) {
                pageHtml += "<li class=\"active\" title=\"第" + i + "页\"><a href=\"####\">" + i + "</a></li>";
            } else {
                pageHtml += "<li><a title=\"转到第" + i + "页\" href=\"javascript:void(0);\" onclick=\"setting.getItemList(" + i + "," + pagesize + ")\">" + i + "</a></li>";
            }
        }
        pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : "setting.getItemList(" + (pageindex + 1) + "," + pagesize + ")") + "\"") + ">»</a></li>";
        pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : "setting.getItemList(" + pageCount + "," + pagesize + ")") + "\"") + ">尾页</a></li>";
        pageHtml += "</ul>";
        pageHtml += "<div style=\"padding:15px; \" class=\"record-count\">共" + total + "条数据, 共" + pageCount + "页</div>";
        pageHtml += "</div>";
        return pageHtml;
    }

    var getItemList = function (pageindex, pagesize = 5) {
        var tableHtml = "";
        var list = selected_ProductList;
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
                .replace(/\$shopId/g, item.ShopId)
                .replace(/\$block/g, item.IsInvalid ? "none" : "block")
                .replace(/\$none/g, item.IsInvalid ? "block" : "none");;
        }
        $("#selectedProduct").html(tableHtml);
        var pageHtml = getPageHtml(pageindex, pagesize, list.length);
        $(".select-product-page").html(pageHtml);
    }

    var delSelectProduct = function (obj, id) {
        var list = selected_ProductList;
        for (var i = 0; i < list.length; i++) {
            if (list[i].PropertyValueIds === id) {
                list.splice(i, 1);
                break;
            }
        }
        $("#selectProductNum").html(list.length);
        if (list.length > 0) {
            $("#selectedProduct-div").show();
        } else {
            $("#selectedProduct-div").hide();
        }
        getItemList(1, 5);
    }

    return {
        init: function () {
            /*$(".sel_div").hide();*/
            $("#btnSelect").click(function () {
                getCouponView()

            });
            if (!info) {
                $("#couponCode").blur(function () {
                    getCouponInfo();
                });
            }

            if (info) {
                var skuList = JSON.parse($("#table-data-sku").val())
                if (skuList && selectProductOk.length > 0) {
                    selectProductOk(skuList)
                }
                couponShops = info.ShopIdList;
            }
            $(document).delegate("#IsRemind", "switchChange.bootstrapSwitch", function () {
                if ($(this).is(':checked')) {
                    $(".orderUsedLimit").show();
                }
                else {
                    $(".orderUsedLimit").hide();
                    $("#orderUsedLimit").val(1);
                }
            });

            $(document).delegate("#SupportProduct", "switchChange.bootstrapSwitch", function () {
                if ($(this).is(':checked')) {
                    $(".sel_div").show();
                }
                else {
                    selected_ProductList = [];
                    $(".sel_div").hide();
                    $("#select-table-head").hide();
                    $("#selectedProduct").html("");
                    $("#selectProductNum").html(0);
                }
            });

            $("#selectCouponCate").on("change", function () {
                var val = parseInt($(this).val());
                if (val === 1) {
                    $(".hidDiv").show();
                    $("#couponCode").attr("placeholder", "请输入代金券或折扣券券编号")
                } else if (val === 2) {
                     $(".hidDiv").hide();
                    $("#couponCode").attr("placeholder", "请填写需要跨商场使用的集团券模板")
                }
            })
            window.confirmOk = selectProductOk;
        },
        selectConfirm: selectConfirm,
        saveData: saveData,
        selectProduct: selectProduct,
        delSelectProduct: delSelectProduct,
        getItemList: getItemList,
    }
}();