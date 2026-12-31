var groupImportProduct = function () {

    var _selectedList = [];
    var currentData = [];
    var initSelectModal = function () {
        $.post("/PCL/PCLProduct/GroupImportProduct?mgroupId=" + groupId, null, function (res) {
            if (res) {
                $('body').append(res);
                $("#div_MallProductModal").on("shown.bs.modal", function () {
                    $('#product_channel').select2({
                        placeholder: "请选择",
                        allowClear: true
                    });
                })
                searchMallProduct(1)
            }
        })
    }
    var checkboxAll = function (obj) {
        $(" .table-responsive .table-data .table-tr input[type='checkbox']").attr("checked", $(obj).is(":checked"));
        if ($(obj).is(":checked")) {
            $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").each(function (index, e) {
                var ProductID = $(e).attr("data-id");
                var isHave = _selectedList.filter(x => x.ProductID === ProductID).length > 0;
                if (!isHave) {
                    for (var i = 0; i < currentData.length; i++) {
                        if (ProductID == currentData[i].ProductID) {
                            _selectedList.push(ProductID)
                            break;
                        }
                    }
                }

            })
        } else {
            for (var i = 0; i < currentData.length; i++) {
                for (var j = 0; j < _selectedList.length; j++) {
                    if (_selectedList[j] == currentData[i].ProductID) {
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
                if (id == currentData[i].ProductID) {
                    _selectedList.push(id);
                    break;
                }
            }
        } else {
            for (var i = 0; i < _selectedList.length; i++) {
                if (id == _selectedList[i].ProductID) {
                    _selectedList.splice(i, 1);
                    break;
                }
            }
        }
        $("#chk_allCheck").attr("checked", $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").length === $(" .table-responsive .table-data .table-tr input[type='checkbox']").length && $(".table-responsive .table-data .table-tr input[type='checkbox']").length !== 0);

    }

    var showSelectModel = function () {
        $("#div_MallProductModal").modal("show");
    }
    var isImported = false;
    var importProduct = function () {
        if (isImported) {
            return;
        }
        if (_selectedList.length == 0) {
            App.showTips("请选择导入商品");
            return;
        }
        if (seller_CategoryIdList.length == 0) {
            App.showTips("请选择分类");
            return;
        }
        var channelId = $("#product_channel").val();

        if (!channelId) {
            App.showTips("请选择集团商品渠道");
            return;
        }

        if (seller_CategoryIdList.length == 0) {
            App.showTips("请选择分类");
            return ;
        }
        isImported = true;
        var data = {
            GroupID: groupId,
            mallId: $("#txtMallID").val(),
            ChannelID: $("#product_channel").val(),
            CategoryIdList: seller_CategoryIdList,
            ProductIDList: _selectedList
        }
        $.post("/PCL/PCLProduct/GroupImportMallProduct", data, function (res) {
            App.showTips(res.Message);
            if (res.Code==1) {
                $("#div_MallProductModal").modal("hide");
            }
            isImported = false;
        })
        
    }
    var searchMallProduct = function (index) {
        var postData = {
            groupID: groupId,
            mallId: $("#txtMallID").val(),
            Name: $("#txtName").val(),
            Code: $("#txtCode").val(),
            pageIndex: index,
            pageSize: 20,
        }
        var tableHtml = "";
        $.post("/PCL/PCLProduct/GetGroupMallProduct", postData, function (res) {
            if (res.Code === 1) {
                currentData = [];
                if (res.Data.length === 0) {
                    $("#div_MallProductModal .table-responsive .table-data").html($("#trNoData-template").html());
                } else {
                    currentData = res.Data;

                    for (var i = 0; i < res.Data.length; i++) {
                        var isChecked = "";
                        var item = res.Data[i];
                        var firstTd = $("#trData-checked").html()
                        if (item.GroupID > 0) {
                            firstTd = $("#trData-joined").html();
                        } else if (_selectedList.length > 0) {
                            isChecked = _selectedList.filter(x => x.ProductID === item.ProductID).length > 0 ? "checked" : "";
                        }
                        tableHtml += $("#trData-template").html();
                        firstTd = firstTd.replace(/\$checked/g, isChecked);
                        tableHtml = tableHtml.replace(/\$td1/g, firstTd)
                            .replace(/\$img/g, item.Photo).replace(/\$productCode/g, item.ProductCode).replace(/\$productId/g, item.ProductID)
                            .replace(/\$shopName/g, item.ShopName).replace(/\$productName/g, item.ProductName)
                            .replace(/\$propertyValueNames/g, item.PropertyValueNames).replace(/\$storeCount/g, item.StoreCount)
                            .replace(/\$sumPrice/g, item.SalePrice).replace(/\$onSaleStatus/g, item.OnSaleStatusDesc)
                            .replace(/\$category1Name/g, item.Category1Name).replace(/\$category2Name/g, item.Category2Name);
                    }

                    $("#div_MallProductModal  .table-responsive .table-data").html(tableHtml);
                }
                $("#div_MallProductModal #pageDiv-modal").html(res.Data2);
            } else {
                $("#div_MallProductModal .table-responsive .table-data").html("");
                $("#div_MallProductModal #pageDiv-modal").html("");
            }
            $("#chk_allCheck").attr("checked", $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").length === $(" .table-responsive .table-data .table-tr input[type='checkbox']").length && $(" .table-responsive .table-data .table-tr input[type='checkbox']").length !== 0);
        });
    }

    return {
        init: function () {
            if (!isGroup) { return; }
            initSelectModal();
        },
        showSelectModel: showSelectModel,
        importProduct: importProduct,
        searchMallProduct: searchMallProduct,
        checkboxOne: checkboxOne,
        checkboxAll: checkboxAll,
    }
}()