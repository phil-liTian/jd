var List = function () {

    var getProductList = function (pageIndex) {

        var IsPcl = $("#IsPCL").val();

        if (IsPcl != 1 && $("#ShopID").val() == "") {
            alert("请选择商家");
            return;
        }
        if (pageIndex != null) {
            $("#PageIndex").val(pageIndex);
        }
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val(),
            shopID: $("#ShopID").val(),
            ChannelID: $("#Channnels").val(),
            CategoryID: $("#CategoryID").val(),
            onSaleStatus: $("#OnSaleStatus").val(),
            needBooking: $("#NeedBooking").val(),
            status: $("#Status").val(),
            name: $("#Name").val(),
            code: $("#Code").val(),
            jsFunc: "getProductList",
            pageIndex: $("#PageIndex").val(),
            SkuCode: $("#SkuCode").val(),
            pageSize: App.PageSize,
            deliveryChannelType: $("#DeliveryChannelType").val(),
            ChannelSaleStatus: $("#ChannelSaleStatus").val()
        };
        if (IsPcl == 1) {
            postData.ChannelID = $("#ChannelID").val();
        }

        var url = IsPcl == 1 ? pclMiddleUrl + "/PCLProduct/Products" : "/Product/ProductListView";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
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

    var flag = true;
    var FixProductSpecData = function (productID) {
        if (flag) {
            flag = false;

            var postData = {
                productID: productID
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: urlChange("/PCLProduct/FixProductSpecData"),
                success: function (res) {
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    }
                    flag = true;
                    App.showTips("修复成功");
                },
                error: function (res) {
                    flag = true;
                    App.showTips("修复失败");
                }
            });
        }
    }
    //生成二维码
    var createCode = function (itemID, itemName, mid, sid) {
        //显示商品名称
        $("#header").html(itemName + "二维码");
        $("#itemCodeUrl").html("<img id='itemCodeUrl' src='/product/CreateCode?itemID=" + itemID + "&mid=" + mid + "&sid=" + sid + "' />");
        //显示div
        $('#divConfirm').modal('show');
    }

    $("#btnCancel").click(function () {
        //$("#btnSend").css("display", "inline");
    });

    //执行修改状态操作
    var changeStatus = function (id, status) {
        var msgKey = "";
        if (status == 1) { msgKey = "启用"; }
        else if (status == 0) { msgKey = "禁用"; }
        else if (status == -1) { msgKey = "删除"; }

        App.showConfirm({
            msg: "确认将该商品" + msgKey + "吗？", yesBtnShow: true, yesBtnCallback: function () {
                var rqData = {
                    shopID: $("#ShopID").val(),
                    id: id,
                    status: status
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: urlChange("/Product/ProductChangeStatus"),
                    success: function (res) {

                        $('#modal_tip').modal('hide');
                        if (!res.success) {
                            App.showTips(res.err, 5000);
                        }
                        else {
                            getProductList();
                        }
                       
                    },
                    error: function (res) {
                        App.showTips('状态修改失败，请重试!');
                        $('#modal_tip').modal('hide');
                    }
                });
            }, cancelBtnShow: true
        })
    }

    //执行上下架操作
    var changeOnSaleStatus = function (id, status) {
        var msgKey = "";

        if (status == 1) { msgKey = "上架"; }
        else if (status == 3) { msgKey = "下架"; }

        App.showConfirm({
            msg: "确认将该商品" + msgKey + "吗？", yesBtnShow: true, yesBtnCallback: function () {
                var rqData = {
                    id: id,
                    status: status
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: urlChange("/Product/ProductChangeOnSaleStatus"),
                    success: function (res) {
                        //$('#modal_tip').modal('hide');
                        //getProductList();

                        $('#modal_tip').modal('hide');
                        if (!res.success) {
                            App.showTips(res.err, 5000);
                        }
                        else {
                            getProductList();
                        }
                    },
                    error: function (res) {
                        App.showTips('商品' + msgKey + '失败，请重试!');
                        $('#modal_tip').modal('hide');
                    }
                });
            }, cancelBtnShow: true
        })
    }


    //执行批量上下架操作
    var changeOnSaleStatusBatch = function (batchOnSaleStatus) {
        var msgKey = "";
        if (batchOnSaleStatus == 1) { msgKey = "批量上架"; }
        else if (batchOnSaleStatus == 2) { msgKey = "批量下架"; }

        var productIds = [];
        $.each($("#table_selectProduct tbody input[type='checkbox']:checked"), function (index, item) {
            productIds.push($(item).data("id"));
        });

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        App.showConfirm({
            msg: "确认" + msgKey + "所选商品吗？", yesBtnShow: true, yesBtnCallback: function () {
                var rqData = {
                    MallID: $("#MallID").val(),//取mallID
                    ProductIDs: productIds,//取所有选择的商品ID集合
                    BatchOnSaleStatus: batchOnSaleStatus// 当前是批量上架，还是批量下架
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: urlChange("/Product/ProductChangeOnSaleStatusBatch"),
                    success: function (res) {
                        $('#modal_tip').modal('hide');
                        App.unblockUI(pageContent);
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 4500);
                           
                        }
                        else {
                            getProductList();
                        }
                    },
                    error: function (res) {
                        App.showTips('商品' + msgKey + '失败，请重试!');
                        $('#modal_tip').modal('hide');
                    }
                });
            }, cancelBtnShow: true, cancelBtnCallback: function () {
                App.unblockUI(pageContent);
            }
        })
    }
    
    //全部-勾选商品
    var checkboxAll = function (e) {
        $.each($("#table_selectProduct tbody input[type='checkbox']:not(:disabled)"), function (index, item) {
            $(item).prop("checked", $(e).prop("checked"));
        });
    }

    //单个-勾选商品
    var checkboxOne = function (elem) {
        var isChecked = $(elem).is(':checked');
        var pageActualCount = $("#table_selectProduct tbody input[type='checkbox']:not(:disabled)").length;

        if (isChecked) {
            var checkedLength = $("#table_selectProduct tbody input[type='checkbox']:checked:not(:disabled)").length;
            if (checkedLength == pageActualCount) {
                $("#batchOnSaleUpdateDiv input[type='checkbox']").prop("checked", true);
            }
        }
        else {
            if ($("#batchOnSaleUpdateDiv input[type='checkbox']").is(':checked')) {
                $("#batchOnSaleUpdateDiv input[type='checkbox']").prop("checked", false);
            }
        }
    }
    var applyOnSaleStatus = function (id) {
        $.ajax({
            type: "POST",
            url: urlChange("/Product/ProductApplyOnSale/") + id,
            success: function (res) {
                $('#modal_tip').modal('hide');
                if (!res.success) {
                    App.showTips(res.err, 5000);
                }
                else {
                    getProductList();
                }
            },
            error: function (res) {
                App.showTips('商品申请上架失败，请重试!');
            }
        });
    }


    //打开库存更新页面前赋值
    var UpdateStoreCountCheck = function (specID, oldStoreCount) {
        $("#updateSpecID").val(specID);
        $("#oldStoreCount").text(oldStoreCount);
        $("#newStoreCount").val(0);
        $("#updateStoreCount input[type='radio'][name='adjustType'][value=1]").prop("checked", true);
        $.uniform.update();
    }

    ///更新库存
    var UpdateStoreCount = function () {
        var specID = $("#updateSpecID").val();
        var storeCount = $("#newStoreCount").val();
        var adjustType = $("#updateStoreCount input[type='radio'][name='adjustType']:checked").val();
        if (storeCount == "" || storeCount <= 0) {
            App.showTips("请输入大于0的整数", 2500);
            return;
        }
        adjustType = parseInt(adjustType);
        storeCount = parseInt(storeCount) * adjustType;
        $.ajax({
            type: "POST",
            data: {
                specID: specID,
                storeCount: storeCount
            },
            url: urlChange("/Product/UpdateStoreCount"),
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    App.showTips("库存修改成功", 2500, function () {
                        $('#updateStoreCount').modal('hide');
                        getProductList($("#PageIndex").val());
                    });
                }
            },
            error: function (res) {
            }
        });

    }

    var handleForm = function () {
        $("#btnSearch").click(function () {
            $("#PageIndex").val("1");
            getProductList();
        });

        getProductList();
    }

    var copyModal = function (url) {
        var str = "<div style='word-wrap:break-word;'>商品链接：" + url + "<br><br></div>";
        str += "<div  style='word-wrap:break-word;'>微信小程序路径：pages/index/index?url=" + encodeURIComponent(url) + "</div>";
        App.showTips(str,1000*60)
    }

    var adjustPriceShow = function (productID) {
        var postData = {
            mallID: Menu.mallID,
            productID: productID,
            shopID: shopid
        };
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallProduct/ShowSpecInfo",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code && res.Code != 1) {
                    App.showTips(res.Message, 2500);
                    return;
                }
                $("#div_showPrice").html(res);
                $("#div_adjustPrice").modal("show");

                //用户可能变更了商场的积分兑换比例，此处重新计算
                $.each($("table input[name='price']"), function (index, item) {
                    convertToBonus(item);
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    //确认调整售价
    var adjustPrice = function (productID) {
        var postData = {
            mallID: Menu.mallID,
            productID: productID,
            AdjustPriceInfoList: []
        };

        $("#tableSpecInfo tbody tr").each(function (i, tr) {
            var specInfo = {
                ProductSpecExpensesID: $(tr).children("td:eq(1)").find("input[name='ProductSpecExpensesID']").val(),
                SkuName: $(tr).children("td:eq(1)").find("input[name='SkuName']").val(),
                Price: $(tr).children("td:eq(1)").find("input[name='price']").val(),
                Points: $(tr).children("td:eq(1)").find("input[name='point']").val()
            }

            postData.AdjustPriceInfoList.push(specInfo);
        });

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            dataType: "json",
            url: "/ShopProduct/AdjustPrice",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.Message, 2500);
                if (res.Code && res.Code == 1) {
                    $("#div_adjustPrice").modal("hide");
                    getProductList();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }
    var taxConfig = function (productId, config) {
        $("#txtProductId").val(productId)
        $("#txtTax").val(config.tax)
        $("#txtTaxCategoryCode").val(config.taxCode)
        $("#txtTaxProductCode").val(config.pCode)
        $("#txtVAT").val(config.vatTax)
        $.uniform.update($("#txtBanTax").attr("checked", config.banTax));
        //$("#txtBanTax").is(":checked")
        $("#taxConfig_Modal").modal("show");
    }

    var btnImportTaxClick = function () {
        $("#importForm").modal("show")
    }

    var importTax = function () {
        var formData = new FormData();
        formData.append("cusFile", $("#filed")[0].files[0]);
        $.ajax({
            url: '/Product/ShopImportExcel',
            type: 'POST',
            data: formData,
            async: false,
            cache: false, //告诉浏览器不缓存
            contentType: false, //因为data值是FormData对象，不需要对数据做处理。
            processData: false,
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("批量操作成功")
                    $('#importForm').modal('hide');
                } else {
                    App.showTips(res.Message);
                }
                $("#filed").val("");
            }
        });
    }
    var saveTaxFlag = false;
    var saveTax = function () {
        if (saveTaxFlag) {
            App.showTips("正在处理中，请稍后");
            return;
        }
        var data = {
            productId: $("#txtProductId").val(),
            tax: $("#txtTax").val(),
            taxCategoryCode: $("#txtTaxCategoryCode").val(),
            taxProductCode: $("#txtTaxProductCode").val(),
            banTax: $("#txtBanTax").is(":checked"),
            shopId: shopid,
            vatTax: $("#txtVAT").val(),
        }
        if (!data.tax || !data.taxCategoryCode) {
            App.showTips("税率与商品分类编码必填");
            return;
        }
        saveTaxFlag = true;
        $.ajax({
            type: "post",
            url: urlChange("/ShopProduct/SaveTax"),
            data: data,
            traditional: true,
            success: function (res) {

                if (res.Code == 1) {
                    App.showTips("保存成功", 1500);
                    getProductList();
                    $("#taxConfig_Modal").modal("hide");

                } else {
                    App.showTips("保存失败：" + res.Message, 1500);
                }
                saveTaxFlag = false;
            },
            error: function () {
                saveTaxFlag = false;
            }
        });
    }

    return {
        init: function () {
            handleForm();
            window.getProductList = getProductList;
            window.adjustPrice = adjustPrice;
            window.taxConfig = taxConfig;
            window.btnImportTaxClick = btnImportTaxClick;
            window.saveTax = saveTax;
            $("#btnImportData").click(function () {
                importTax();
            })
        },
        changeStatus: changeStatus,
        changeOnSaleStatus: changeOnSaleStatus,
        applyOnSaleStatus: applyOnSaleStatus,
        createCode: createCode,
        FixProductSpecData: FixProductSpecData,
        UpdateStoreCountCheck: UpdateStoreCountCheck,
        UpdateStoreCount: UpdateStoreCount,
        copyModal: copyModal,
        changeOnSaleStatusBatch: changeOnSaleStatusBatch,
        checkboxAll: checkboxAll,
        checkboxOne: checkboxOne,
        adjustPriceShow: adjustPriceShow,
    };

}();