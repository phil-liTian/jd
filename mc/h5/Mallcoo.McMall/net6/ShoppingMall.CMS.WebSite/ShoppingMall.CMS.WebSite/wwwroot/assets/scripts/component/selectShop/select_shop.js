var sel_Shop = function () {

    var _selectShopIdList = [];
    var _mallId = 0;
    var allShopList = [];
    var _callBackFunc;
    //获取分页列表
    var getShopList = function () {
        var url = "/MallConfig/GetMallShopList?mallId=" + _mallId;
        $.ajax({
            type: "POST",
            data: {},
            url: url,
            success: function (res) {
                if (res.Code != 1) {
                    return;
                }
                var list = res.Data;
                var html = "";
                $("#__floor_shop_div").html("");
                for (var i = 0; i < list.length; i++) {
                    var floor = list[i];
                    var floorHtml = $("#_floor__item").html();
                    floorHtml = floorHtml.replace(new RegExp("¥", "g"), floor.ID);
                    floorHtml = floorHtml.replace("$floorName", floor.Name);

                    var allShopHtml = "";
                    for (var j = 0; j < floor.ShopList.length; j++) {
                        var shop = floor.ShopList[j];
                        var shopItemHtml = $("#_floor__item_shop_item").html();
                        shopItemHtml = shopItemHtml.replace(new RegExp("¥", "g"), shop.ShopID);
                        shopItemHtml = shopItemHtml.replace("$floor", floor.ID);
                        shopItemHtml = shopItemHtml.replace("$shopname", shop.Name);
                        if (_selectShopIdList.indexOf(shop.ShopID) >= 0) {
                            shopItemHtml = shopItemHtml.replace("$shopActive", "active");
                        } else {
                            shopItemHtml = shopItemHtml.replace("$shopActive", "");
                        }
                        allShopHtml += shopItemHtml;
                        allShopList.push({
                            ID: shop.ShopID,
                            Name: shop.Name,
                        })
                    }
                    html += floorHtml.replace("$shop_item", allShopHtml);
                }
                $("#__floor_shop_div").html(html);

                //输入框
                $("#search_busines_Key").bind('input propertychange focus', function () {
                    searchData();
                });

                $(":checkbox").uniform();

                $("#select_shop__").modal("show")

            },
            error: function (res) {

            }
        });
    }

    var floorChk = function (obj) {
        var isCheck = $(obj).is(":checked");
        var floorId = $(obj).val();
        if (isCheck) {
            $(".floor_" + floorId).addClass("active");
        } else {
            $(".floor_" + floorId).removeClass("active");
        }
        checkAllCheck();

    }

    var shopChk = function (obj) {
        var isCheck = $(obj).hasClass("active");
        if (isCheck) {
            $(obj).removeClass("active");
        } else {
            $(obj).addClass("active");
        }
        checkAllCheck();

    }

    var initSearch = function () {
        //下拉框单选
        $('.i-check-busines-btn').unbind('click').click(function () {
            //var type = $(this).attr('data-type');
            var Id = $(this).attr('data-shopId');
            $(this).toggleClass('active');
            var isChecked = $(this).hasClass('active');
            if (isChecked) {
                $(".shop_id_" + Id).addClass("active");
            } else {
                $(".shop_id_" + Id).removeClass("active");
            }
            checkAllCheck();
        });
    }

    var searchData = function () {
        var html = "";
        var val = $("#search_busines_Key").val();
        if (!val) {
            $("#search_busines_Key").siblings('.result-inner').hide().find('.result-list').html('');
            initSearch();
            return;
        }
        //var filterData = [];
        //$(allShopList).each(function (index, item) {
        //    if (item.Name.match(new RegExp(val, 'i'))) {
        //        filterData.push(item.ShopID);
        //    }

        //});

        for (var i = 0; i < allShopList.length; i++) {
            var shop = allShopList[i];
            var isSearch = false;
            if (shop.Name.match(new RegExp(val, 'i'))) {
                isSearch = true;
            }
            if (!isSearch) { continue; }
            if (i > 10) {
                break;
            }
            var isChecked = false;
            if (isSearch) {
                //查看是否选中
                isChecked = $(".shop_id_" + shop.ID).hasClass("active");
            }
            var h = $("#_floor__item_shop_search").html();
            h = h.replace(new RegExp("¥", "g"), shop.ID);
            h = h.replace("$shopName", shop.Name);
            h = h.replace("$shopChk", isChecked ? "active" : "");
            html += h;
        }

        $("#search_busines_Key").siblings('.result-inner').show().find('.result-list').html(html);
        if (html.length == 0) {
            $("#search_busines_Key").siblings('.result-inner').show().find('.result-list').html('<p class="nodata-tips">暂无数据</p>');
        }
        initSearch();
        //$(":checkbox").uniform();

    }

    var confirmBtn = function () {
        _selectShopIdList = [];
        $("#__floor_shop_div .select-business-inner .active").each(function () {
            var shopId = $(this).attr('data-shopId');
            _selectShopIdList.push(parseInt(shopId));
        })
        if (_selectShopIdList.length == 0) {
            App.showTips("请选择商户");
            return;
        }
        $("#select_shop__").modal("hide");
        _callBackFunc(_selectShopIdList);
    }

    var openModal = function (selectShopIds, callbackFunc) {
        _selectShopIdList = selectShopIds || _selectShopIdList;
        _callBackFunc = callbackFunc;
        getShopList();
    }
    var checkAll = function (obj) {
        var isCheck = $(obj).is(":checked");
        $(".floor_div").attr("checked", isCheck);
        $(":checkbox").uniform();
        if (isCheck) {
            $(".shop_sp").addClass("active");
        } else {
            $(".shop_sp").removeClass("active");
        }
    }

    var checkAllCheck = function () {
        $("#chkAll").attr("check", allShopList.length == $("#__floor_shop_div .select-business-inner .active").length);
        $(":checkbox").uniform();
    }


    return {
        init: function (mallId, selectShopIds) {
            _mallId = mallId;
            _selectShopIdList = selectShopIds || [];
            //关闭按钮
            $(".close-btn").click(function () {
                $(this).parents(".result-inner").hide();
            });
        },
        getShopList: getShopList,
        floorChk: floorChk,
        shopChk: shopChk,
        confirmBtn: confirmBtn,
        openModal: openModal,
        checkAll: checkAll,
    }
}();



