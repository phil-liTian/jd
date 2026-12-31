function ClearSBDTimeStart() {
    $("#ImportTimeStart").val("");
}

function ClearSBDTimeEnd() {
    $("#ImportTimeEnd").val("");
}

$('#ImportTimeStart').datetimepicker({
    language: 'zh-CN',
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 0,
    forceParse: 0
});

$('#ImportTimeEnd').datetimepicker({
    language: 'zh-CN',
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 0,
    forceParse: 0
});

function getList(index) {
    var pageContent = $('#divList');

    App.blockUI(pageContent, false);

    var postData = {
        mallID: $("#MallID").val(),
        groupID: $("#GroupID").val(),
        ChannelID: $("#ChannelID").val(),
        ImportTimeStart: $("#ImportTimeStart").val(),
        ImportTimeEnd: $("#ImportTimeEnd").val(),
        pageIndex: 1,
        pageSize: 20,
    };
    $.ajax({
        type: "POST",
        data: postData,
        url: "/PCL/PCLProduct/GroupImportRecordView",
        success: function (res) {
            App.unblockUI(pageContent);

            if (res != null && res != "") {
                $('#divList').html(res);
            } else {
                $('#divList').html("暂无数据");
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}
getList(1);


function getImportProduct(id, mallId) {
    var postData = {
        groupID: groupId,
        mallId: mallId,
        pageIndex: 1,
        pageSize: 1000,
        ImportRecordID: id
    }
    var tableHtml = "";
    $.post("/PCL/PCLProduct/GetGroupMallProduct", postData, function (res) {
        $("#div_MallProductModal").modal("show");
        if (res.Code === 1) {
            if (res.Data.length === 0) {
                $("#div_MallProductModal .table-responsive .table-data").html($("#trNoData-template").html());
            } else {
                for (var i = 0; i < res.Data.length; i++) {
                    // var isChecked = "";
                    var item = res.Data[i];
                    // var firstTd = $("#trData-checked").html()
                    // if (item.GroupID > 0) {
                    //     firstTd = $("#trData-joined").html();
                    // } else if (_selectedList.length > 0) {
                    //     isChecked = _selectedList.filter(x => x.ProductID === item.ProductID).length > 0 ? "checked" : "";
                    // }
                    tableHtml += $("#trData-template").html();
                    // firstTd = firstTd.replace(/\$checked/g, isChecked);
                    tableHtml = tableHtml
                        .replace(/\$img/g, item.Photo).replace(/\$productCode/g, item.ProductCode).replace(/\$productId/g, item.ProductID)
                        .replace(/\$shopName/g, item.ShopName).replace(/\$productName/g, item.ProductName)
                        .replace(/\$propertyValueNames/g, item.PropertyValueNames).replace(/\$storeCount/g, item.StoreCount)
                        .replace(/\$sumPrice/g, item.SalePrice).replace(/\$onSaleStatus/g, item.OnSaleStatusDesc)
                        .replace(/\$category1Name/g, item.Category1Name).replace(/\$category2Name/g, item.Category2Name);
                }

                $("#div_MallProductModal  .table-responsive .table-data").html(tableHtml);
            }
            // $("#div_MallProductModal #pageDiv-modal").html(res.Data2);
        } else {
            $("#div_MallProductModal .table-responsive .table-data").html("");
            // $("#div_MallProductModal #pageDiv-modal").html("");
        }
        $("#chk_allCheck").attr("checked", $(" .table-responsive .table-data .table-tr input[type='checkbox']:checked").length === $(" .table-responsive .table-data .table-tr input[type='checkbox']").length && $(" .table-responsive .table-data .table-tr input[type='checkbox']").length !== 0);
    });
}