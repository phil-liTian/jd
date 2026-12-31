var select_Sku = function () {
    var _mallId = 0;
    var _joinedProducts = [];
    var _joinedShops = [];
    var _selectedList = [];
    var _searchShops = [];
    var currentData = [];
    var _includePCL = false;
    var _includeGroup = false;
    var getProduct = function (pageIndex) {
        var postData = {
            mallId: _mallId,
            keyword: $("#key-word").val(),
            shopId: $("#shop-Id").val(),
            pageIndex: pageIndex,
            ShopIdList: _searchShops,
            pageSize: 5,
            includePCL: _includePCL,
            IncludeGroupPCL: _includeGroup
        }
        var tableHtml = "";
        $.post("/Product/GetProductForModal", postData, function (res) {
            if (res.Code === 1) {
                currentData = [];
                if (res.Data.length === 0) {
                    $("#skuSelect-Modal .table-responsive .table-data").html($("#trNoData-template").html());
                } else {
                    currentData = res.Data;

                    for (var i = 0; i < res.Data.length; i++) {
                        var isChecked = "";
                        var item = res.Data[i];
                        var firstTd = $("#trData-checked").html()
                        if (_joinedShops.length > 0 && _joinedShops.indexOf(item.ShopId) > -1) {
                            firstTd = $("#trData-joined").html();
                        }
                        else if (_joinedProducts.length > 0 && _joinedProducts.indexOf(item.PropertyValueIds) > -1) {
                            firstTd = $("#trData-joined").html();
                        } else if (_selectedList.length > 0) {
                            isChecked = _selectedList.filter(x => x.PropertyValueIds === item.PropertyValueIds).length > 0 ? "checked" : "";
                        }
                        tableHtml += $("#trData-template").html();
                        firstTd = firstTd.replace(/\$checked/g, isChecked);
                        tableHtml = tableHtml.replace(/\$td1/g, firstTd)
                            .replace(/\$img/g, item.PhotoFullUrl).replace(/\$productCode/g, item.ProductCode)
                            .replace(/\$shopName/g, item.ShopName).replace(/\$productName/g, item.ProductName)
                            .replace(/\$propertyValueNames/g, item.PropertyValueNames).replace(/\$storeCount/g, item.StoreCount)
                            .replace(/\$sumPrice/g, item.SumPrice).replace(/\$propertyValueIds/g, item.PropertyValueIds);
                    }

                    $("#skuSelect-Modal  .table-responsive .table-data").html(tableHtml);
                }
                $("#skuSelect-Modal #pageDiv-modal").html(res.Data2);
            } else {
                $("#skuSelect-Modal .table-responsive .table-data").html("");
                $("#skuSelect-Modal #pageDiv-modal").html("");
            }
            $("#chk_allCheck").attr("checked", $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").length === $(" .table-responsive .table-data .table-tr input[type='checkbox']").length && $(" .table-responsive .table-data .table-tr input[type='checkbox']").length !== 0);
        });
    }

    var getShop = function () {
        var shopHtml = "<option value=\"0\">全部商户</option>";
        $.post("/Product/GetShops?mallId=" + _mallId + "&includeGroup=" + _includeGroup, null, function (res) {
            if (res.Code == 1) {
                var shops = res.Data;
                for (var i = 0; i < shops.length; i++) {
                    var shop = shops[i];
                    shopHtml += "<option value=" + shop.ID + ">" + shop.Name + "</option>";
                }
            }
            $("#skuSelect-Modal #shop-Id").html(shopHtml);
        })

    }
    var openModal = function (selectedList, joinedProducts, joinedShops,searchShops=[]) {
        _selectedList = selectedList || [];
        _joinedProducts = joinedProducts || [];
        _joinedShops = joinedShops || [];
        _searchShops = searchShops || [];
        $("#skuSelect-Modal #shop-Id").val(0);
        $("#skuSelect-Modal #key-word").val("");
        getProduct(1);
        $("#skuSelect-Modal").modal("show");
    }
    var checkboxAll = function (obj) {
        $(" .table-responsive .table-data .table-tr input[type='checkbox']").attr("checked", $(obj).is(":checked"));
        if ($(obj).is(":checked")) {
            $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").each(function (index, e) {
                var propertyValueIds = $(e).attr("data-id");
                var isHave = _selectedList.filter(x => x.PropertyValueIds === propertyValueIds).length > 0;
                if (!isHave) {
                    for (var i = 0; i < currentData.length; i++) {
                        if (propertyValueIds === currentData[i].PropertyValueIds) {
                            _selectedList.push(currentData[i])
                            break;
                        }
                    }
                }

            })
        } else {
            for (var i = 0; i < currentData.length; i++) {
                for (var j = 0; j < _selectedList.length; j++) {
                    if (_selectedList[j].PropertyValueIds === currentData[i].PropertyValueIds) {
                        _selectedList.splice(j, 1);
                        break;
                    }
                }
            }
        }
    }
    var checkboxOne = function (obj) {
        var id = $(obj).attr("data-id");
        if ($(obj).is(":checked")) {
            for (var i = 0; i < currentData.length; i++) {
                if (id === currentData[i].PropertyValueIds) {
                    _selectedList.push(currentData[i]);
                    break;
                }
            }
        } else {
            for (var i = 0; i < _selectedList.length; i++) {
                if (id === _selectedList[i].PropertyValueIds) {
                    _selectedList.splice(i, 1);
                    break;
                }
            }
        }
        $("#chk_allCheck").attr("checked", $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").length === $(" .table-responsive .table-data .table-tr input[type='checkbox']").length && $(".table-responsive .table-data .table-tr input[type='checkbox']").length !== 0);

    }
    var handle = function () {
        $.post("/Product/SelectSku", null, function (res) {
            if (res) {
                $('body').append(res);
                getShop();
                $("#skuSelect-Modal").on("shown.bs.modal", function () {
                    $('#skuSelect-Modal #shop-Id').select2({
                        placeholder: "请选择",
                        allowClear: true
                    });
                })
            }
        })
    }
    var confirm_ok = function () {
        confirmOk(_selectedList);
        $("#skuSelect-Modal").modal("hide");
    }
    return {
        init: function (mallId,includePCL=false,includeGroup=false) {
            _mallId = mallId;
            _includePCL = includePCL;
            _includeGroup = includeGroup;
            handle();
        },
        checkboxOne: checkboxOne,
        getProduct: getProduct,
        openModal: openModal,
        checkboxAll: checkboxAll,
        confirm_ok: confirm_ok
    }

}();