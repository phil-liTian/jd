var list = function () {
    var mallId = $("#mallId").val();
    var shopId = $("#shopId").val();
    var getList = function (pageindex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.PageIndex = pageindex;
        postData.PageSize = 10;
        postData.OrderNo = $("#OrderNo").val();
        postData.StartTime = $("#StartTime").val();
        postData.EndTime = $("#EndTime").val();
        postData.DeliveryStatus = $("#DeliveryStatus").val();
        postData.mallId = mallId;
        postData.shopId = shopId;
        postData.groupId = groupId;
        var url = "/ImportExcel/DeliveryView";
        if (isGroup) {
            url = "/PCL/ImportExcel/DeliveryViewGroup";
        }
        else if (isPCL == 1) {
            url = "/ImportExcel/DeliveryViewPCL";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    var importExcel = function () {
        var formData = new FormData();
        formData.append("cusFile", $("#filed")[0].files[0]);
        formData["mallId"] = mallId;
        formData["posId"] = shopId;
        var url = "/ImportExcel/ImportExcel";
        if (isGroup) {
            url = "/PCL/ImportExcel/ImportExcelGroup"
        }
        else if (isPCL == 1) {
            url = "/ImportExcel/ImportExcelPCL";
        }
        xmlHttpPost(url + '?mallId=' + mallId + '&posId=' + shopId + "&mgroupId=" + groupId, formData, function (res) {
            if (res.Code == 1) {
                App.showTips("批量发货操作成功，稍后可刷新页面查看发货结果")
                $('#importForm').modal('hide');
                getList(1);
            } else {
                App.showTips(res.Message);
            }
            $("#filed").val("");
        });
    }

    return {
        init: function () {
            getList(1);
            $('#StartTime').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 2,
                forceParse: 0
            });


            $('#EndTime').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 2,
                forceParse: 0
            });

            $("#btnImportData").click(function () {
                importExcel();
            })
            $("#btnImport").click(function () {
                $("#filed").val("");
                $('#importForm').modal('show');
            })
        },
        getList: getList
    };

}()