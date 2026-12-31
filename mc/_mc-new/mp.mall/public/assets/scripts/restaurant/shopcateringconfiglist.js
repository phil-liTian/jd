var pageIndex = 1;
var ShopConfigList = function () {

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&shopName=" + $("#shopname").val();
        rqData += "&categoryID=" + $("#categoryID").val();
        rqData += "&isBindThirdParty=" + $("#isBindThirdParty").val();
        rqData += "&isqueueUp=" + $("#isqueueUp").val();
        rqData += "&queueUpqulification=" + $("#queueUpqulification").val();
        rqData += "&hasQueueUpBonusSetting=" + $("#hasQueueUpBonusSetting").val();
        rqData += "&isVipQueueUp=" + $("#isVipQueueUp").val();
        rqData += "&vipQueueUpqulification=" + $("#vipQueueUpqulification").val();
        rqData += "&hasVipQueueUpBonusSetting=" + $("#hasVipQueueUpBonusSetting").val();
        rqData += "&isbook=" + $("#isbook").val();
        rqData += "&bookqulification=" + $("#bookqulification").val();
        rqData += "&hasBookBonusSetting=" + $("#hasBookBonusSetting").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";
        rqData += "&btype=" + businessType;
        rqData += "&isOrderDishes=" + $("#isOrderDishes").val();

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var listviewMethod = "ShopQueueUpConfigListView";
        if (businessType == 2)
            listviewMethod = "ShopBookConfigListView";
        else if (businessType == 3)
            listviewMethod = "ShopOrderDishesConfigListView"

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Restaurant/" + listviewMethod + "?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                first = false;
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#list").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('搜索失败，请重试!');
            }
        });

        return false;
    }


    //批量操作
    var batch = function () {
        var count = $("[name='select']:checked").length;
        if (count == 0) {
            $('#pleaseBatchDiv').modal('show');
            return;
        }
        $('#batchDiv').modal('show');
        $("#batchDiv .modal-body p").eq(0).html("请选择您要对勾选的<label style='color:red'>" + count + "</label>个商户批量操作的类型：")
        $("#btnBatch").one("click", function () {
            $('#divConfirm').modal('show');
            $("#divConfirm .modal-body p").eq(0).html("确认要对这些商户进行批量<label style='color:red'>" + $("[name='batchR']:checked").closest("label").text() + "</label>的操作吗？")
            var rqData = {
                mallid: $("#MallID").val(),
                shopIds: "",
                status: false,
                itemID: ""
            };
            var batchType = parseInt($("[name='batchR']:checked").val());
            switch (batchType) {
                case 1: rqData.status = true; rqData.itemID = 1; break;
                case 2: rqData.status = false; rqData.itemID = 1; break;
                case 3: rqData.status = true; rqData.itemID = 3; break;
                case 4: rqData.status = false; rqData.itemID = 3; break;
                case 5: rqData.status = true; rqData.itemID = 4; break;
                case 6: rqData.status = false; rqData.itemID = 4; break;
            }
            var shops = [];
            $("[name='select']:checked").each(function () {
                shops.push($(this).val());
            })
            rqData.shopIds = shops.join(",");

            $("#btnBatchConfirm").one("click", function () {
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/Restaurant/ChangeStatusBatch",
                    success: function (res) {
                        App.showTips(res.success ? "修改成功！" : res.err);
                        searchData(pageIndex);
                    },
                    error: function (res) {
                        App.showTips('修改失败，请重试!');
                    }
                });
            })
            $("#btnCancelBatchConfirm").one("click", function () {
                $("#btnBatchConfirm").unbind("click");
            })
            changeBatchRadio();
        })

        $("#btnCancelBatch").one("click", function () {
            $("#btnBatch").unbind("click");
            changeBatchRadio();
        })
    }

    //重置批量操作的radio选中
    var changeBatchRadio = function () {
        $("[name='batchR']").closest("span").removeClass("checked");
        $("[name='batchR']").attr("checked", false)
        $("[name='batchR']").eq(0).attr("checked", true)
        $("[name='batchR']").eq(0).closest("span").addClass("checked");
    }


    //当个改变状态
    var changeStatus = function (shopId, status, shopName, itemID) {
        $('#changeStatusDiv').modal('show');
        var itemName = "";
        switch (itemID) {
            case 1: itemName = "排号状态"; break;
            case 2: itemName = "VIP排号状态"; break;
            case 3: itemName = "订座状态"; break;
            case 4: itemName = "点菜状态"; break;
        }
        $("#changeStatusDiv .modal-title").text("修改" + itemName);
        $("#changeStatusDiv #name").text(itemName + "：");
        if (status == 1) {
            $("#changeStatusDiv #enabled").attr("checked", "checked").closest("span").addClass("checked");
        }
        else {
            $("#changeStatusDiv #disabled").attr("checked", "checked").closest("span").addClass("checked");
        }

        $("#btnChange").one("click", (function () {
            var submitStatus = $("#changeStatusDiv input[type='radio']:checked").val() == "false" ? "0" : "1";
            if (status == submitStatus)
                return;

            var rqData = {
                mallid: $("#MallID").val(),
                shopId: shopId,
                status: $("#changeStatusDiv input[type='radio']:checked").val(),
                itemID: itemID
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Restaurant/ChangeStatus",
                success: function (res) {
                    App.showTips(res.success ? "修改成功！" : res.err);
                    searchData(pageIndex);
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
            $("#changeStatusDiv input[type='radio']").removeAttr("checked").closest("span").removeClass("checked");
        }));

        $("#btnCancelChange").one("click", function () {
            $("#btnChange").unbind("click");
            $("#changeStatusDiv input[type='radio']").removeAttr("checked").closest("span").removeClass("checked");
        })
    }

    var copyAddress = function (id) {
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("地址复制成功");
    }

    $(document).on("change", "[name='selectAll']", function () {
        $("[name='select']").attr("checked", $(this).is(":checked"));
    })

    $(document).on("change", "[name='select']", function () {
        var selectAll = true
        $("[name='select']").each(function () {
            if (!$(this).is(":checked")) {
                selectAll = false;
            }
        })
        $("[name='selectAll']").attr("checked", selectAll);
    })

    $('#btnSearch').click(function () {
        searchData();
    });

    return {
        //main function to initiate the module
        init: function () {

            window.searchData = searchData;
            window.changeStatus = changeStatus;
            window.batch = batch;
            window.copyAddress = copyAddress;
            first = true;
            searchData();
        }
    };

}();
