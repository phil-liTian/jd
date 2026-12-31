var MallProduct = function () {
    var productIDs = [];//选择的商品ID列表，用于批量操作

    var getProductList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        if (pageIndex != null) {
            $("#PageIndex").val(pageIndex);
        }
        postData.ChannelID = $("#Channnels").val();
        postData.PageIndex = $("#PageIndex").val();
        postData.sf = sortField;
        postData.sd = sortDirection;
        var url = "/MallProduct/Products";
        if (isDouYin == "True") {
            url = "/MallProduct/ProductsForDY";
        } else if (isApprovePage == "True") {
            url = "/MallProduct/ProductsForApprove";
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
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
                App.unblockUI(pageContent);
            }
        });
    };

    /*排序相关*/
    var sortField = "";
    var sortDirection = "";
    var sortCount = 0;
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");
        sortCount++;
        //根据当前操作以及排序方式来判断本次排序方式
        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc sorting_disabled");
            sortDirection = "asc";

        } else {
            $(elem).attr("class", "sorting_desc sorting_disabled");
            sortDirection = "desc";
        }
        sortField = name;

        if (sortCount == 3) {
            sortField = "";
            sortDirection = "";
            $(elem).attr("class", "sorting sorting_disabled");
            sortCount = 0;
        }

        getProductList();
    }

    var changePriceTipText = "商品已上架销售，更改售价可能会导致客诉，请谨慎操作！";

    var changeVipRightTipText = "若商品已上架销售，更改会员权限可能会导致客诉，请谨慎操作!";
    //批量改积分 START
    //批量改积分弹窗
    var batchChangePriceShow = function () {
        //每次弹出滑动条时，将默认值复位
        var slider = $("#slider_BatchChange").data("ionRangeSlider");
        slider.update({ from: batchPriceScale });

        App.showConfirm({
            msg: changePriceTipText, yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");

                $("#div_showBatchChange").modal("show");
            }, cancelBtnShow: true
        });
    }
    //确认改积分
    var flag = false;
    var batchChangePrice = function () {
        var slider = $("#slider_BatchChange").data("ionRangeSlider");
        var channelToChange = $("#ChannelToChange").val();
        var postData = {
            mallID: Menu.mallID,
            channelID: channelToChange,
            scale: slider.old_from,
            scaleType: 1
        }

        var pageContent = $('.modal-dialog');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            dataType: "json",
            url: "/MallProduct/BatchChangePrice",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code && res.Code == 1) {
                    $("#div_showBatchChange").modal("hide");
                    batchPriceScale = postData.scale;
                    App.showTips("批量改价完成，共修改了公共商品“" + res.Data + "”个，规格共“" + res.Data2 + "”个", 6000);
                    getProductList();
                }
                else {
                    App.showTips(res.Message, 2500);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }
    //批量改积分 END

    //批量改价格 ---start
    //批量改价格 弹窗
    var batchChangeSumPriceShow = function () {
        App.showConfirm({
            msg: changePriceTipText, yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");
                $("#showBatchChange_Modal").modal("show");
                $("#scale").val();
                $("#scale").val(Math.abs(batchSumPriceScale));
                if (batchSumPriceScale < 0) {
                    $("input[type=radio][name=adjustType][value='-1']").click();
                } else {
                    $("input[type=radio][name=adjustType][value='1']").click();
                }
                $.uniform.update($(':radio[name="adjustType"]'));
            }, cancelBtnShow: true
        });
    }

    var confirmChangeSumPrice = function () {
        var channelId = $("#channelChangeSelect").val();
        var scale = parseInt($("#scale").val()) * parseInt($("input[type=radio][name='adjustType']:checked").val());
        var postData = {
            mallID: Menu.mallID,
            channelID: channelId,
            scale: scale,
            scaleType: 2
        }
        if (scale <= -100) {
            App.showTips("下调不能设置为100%及以上", 1500);
            return;
        }

        if (scale > 1000) {
            App.showTips("上调不能超过1000%", 1500);
            return;
        }

        var pageContent = $('.modal-dialog');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            dataType: "json",
            url: "/MallProduct/BatchChangePrice",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code && res.Code == 1) {
                    batchSumPriceScale = postData.scale
                    $("#showBatchChange_Modal").modal("hide");
                    App.showTips("批量改价完成，共修改了公共商品“" + res.Data + "”个，规格共“" + res.Data2 + "”个", 6000);
                    getProductList();
                }
                else {
                    App.showTips(res.Message, 2500);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });

    }

    //批量改价格 ----end

    //单独调整售价 START
    //调整售价弹窗
    var adjustPriceShow = function (productID) {
        App.showConfirm({
            msg: changePriceTipText, yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");
                var postData = {
                    mallID: Menu.mallID,
                    productID: productID,
                    isMall: true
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
            }, cancelBtnShow: true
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
                Points: $(tr).children("td:eq(1)").find("input[name='point']").val(),
                SumPrice: $(tr).children("td:eq(1)").find("input[name='sumPrice']").val(),
                MarketPrice: $(tr).children("td:eq(1)").find("input[name='marketPrice']").val(),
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
            url: "/MallProduct/AdjustPrice",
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
    //单独调整售价 END

    ///会员权限 - 弹窗展示
    var vipRights = function (isBatch, productID) {

        GetSelectedProducts(isBatch, productID);

        var postData = {
            MallID: Menu.mallID,
            ProductIDs: productIDs
        };

        if (productIDs.length == 0) {
            App.showTips("未选择任何商品", 5000);
            return;
        }

        App.showConfirm({
            msg: changeVipRightTipText, yesBtnShow: true, yesBtnText: "确认修改", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");

                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/MallProduct/GetVipRights",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code && res.Code != 1) {
                            App.showTips(res.Message, 2500);
                            return;
                        }
                        $("#div_vipRightsShow").html(res);
                        $("#div_vipRightsModal").modal("show");

                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                    }
                });
            }, cancelBtnShow: true
        });
    }

    ///Type=1表示单选时，则必须传入productID
    var GetSelectedProducts = function (isBatch, productID) {
        productIDs = [];//清空

        if (isBatch == false) {
            productIDs.push(productID);
        }
        else {
            $.each($("#table_selectMallProduct tbody input[type='checkbox']:checked"), function (index, item) {
                productIDs.push($(item).data("id"));//批量操作
            });
        }
        productIDs.push();
    }

    ///会员权限 - 保存更新
    var vipRightsUpdate = function () {
        var form = $('#tableVipRights');
        var formJson = form.serializeObject();
        if (formJson.MallCardLevels == null) {
            formJson.MallCardLevels = "";
        }
        if (formJson.VIPCardLevels == null) {
            formJson.VIPCardLevels = "";
        }
        formJson.MallID = Menu.mallID;
        formJson.ProductIDs = productIDs;

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: formJson,
            dataType: "json",
            url: "/MallProduct/UpdateVipRights",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips("修改成功", 2500);
                if (res.Code && res.Code == 1) {
                    $("#div_vipRightsModal").modal("hide");
                    getProductList();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }

    //隐藏/展示 商品
    var productDisplayShow = function (isBatch, isDisplayOn, productID, e) {
        var displayMsg = "确定隐藏所选商品在分类页面的展示？";
        if (isDisplayOn) {  //展示商品
            displayMsg = "确定展示所选商品？";
        }

        GetSelectedProducts(isBatch, productID);
        if (productIDs.length == 0) {
            App.showTips("未选择任何商品", 5000);
            return;
        }

        App.showConfirm({
            msg: displayMsg, yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                productDisplay(isBatch, isDisplayOn, e);
            }, cancelBtnShow: true
        })
    }
    var productDisplay = function (isBatch, isDisplayOn, e) {
        var postData = {
            MallID: $("#MallID").val(),
            ProductIDs: productIDs,
            IsDisplayOn: isDisplayOn
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallProduct/ProductDisplay",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.Message, 9999999);//多个弹窗提示会有bug，临时处理

                if (res.Code && res.Code == 1) {
                    getProductList();//如果是批量操作，则直接刷新页面
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }

    //审核 START
    //审核成功
    var approve = function (id) {
        $.ajax({
            type: "POST",
            url: "/MallProduct/ApproveOnSale/" + id + "?mallId=" + $("#MallID").val(),
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    App.showTips("审核成功", 2500, function () {
                        getProductList();
                    });
                }
            },
            error: function (res) {
            }
        });
    }
    var reject_modal = function (id) {
        $("#txtRejectReson").val("")
        if (id == -1) {
            GetSelectedProducts(true, 0);
            if (productIDs.length == 0) {
                App.showTips("未选择任何商品", 5000);
                return;
            }
            $("#reject_batch").show();
            $("#reject_one").hide();
        } else {
            $("#reject_batch").hide();
            $("#reject_one").show();
        }
        $("#reject_Modal").modal("show");
        $("#txtId").val(id);
        getRejctList();
    }
    //审核驳回
    var reject = function () {
        //if (!$("#txtRejectReson").val()) {
        //    App.showTips("请填写驳回原因", 2500);
        //    return;
        //}
        $.ajax({
            type: "POST",
            url: "/MallProduct/RejctOnSaleNew/",
            data: {
                ProductID: $("#txtId").val(),
                RejectReson: $("#reject_sel").find("option:selected").text() + "；" + $("#txtRejectReson").val(),
                MallID: $("#MallID").val()
            },
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips(res.Message, 2500);
                }
                else {
                    App.showTips("审核驳回成功", 2500, function () {
                        getProductList();
                    });

                    $("#reject_Modal").modal("hide");
                }
            },
            error: function (res) {
            }
        });
    }


    //审核 END
    var selectedAll = function (e) {
        if (e.checked) {
            $("input[name='MallCardLevels']").each(
                function () {
                    $(this).attr("checked", true);
                    //$(this).parent().parent().parent().attr("style", 'display:inline-block;');
                    $(this).parent().attr("class", "checked");
                });

            $("input[name='VIPCardLevels']").each(
                function () {
                    $(this).attr("checked", true);
                    //$(this).parent().parent().parent().attr("style", 'display:inline-block;');
                    $(this).parent().attr("class", "checked");
                });
        }
        else {
            $("input[name='MallCardLevels']").each(
                function () {
                    $(this).attr("checked", false);
                    $(this).parent().parent().parent().attr("style", 'display:inline-block;');
                    $(this).parent().attr("class", "");
                });

            $("input[name='VIPCardLevels']").each(
                function () {
                    $(this).attr("checked", false);
                    $(this).parent().parent().parent().attr("style", 'display:inline-block;');
                    $(this).parent().attr("class", "");
                });
        }
    }
    //全部-勾选商品
    var checkboxAll = function (e) {
        $.each($("#table_selectMallProduct tbody input[type='checkbox']:not(:disabled)"), function (index, item) {
            $(item).prop("checked", $(e).prop("checked"));
        });
    }

    //单个-勾选商品
    var checkboxOne = function (elem) {
        var isChecked = $(elem).is(':checked');
        var pageActualCount = $("#table_selectMallProduct tbody input[type='checkbox']:not(:disabled)").length;

        if (isChecked) {
            var checkedLength = $("#table_selectMallProduct tbody input[type='checkbox']:checked:not(:disabled)").length;
            if (checkedLength == pageActualCount) {
                $("#batchMallProductDiv input[type='checkbox']").prop("checked", true);
            }
        }
        else {
            if ($("#batchMallProductDiv input[type='checkbox']").is(':checked')) {
                $("#batchMallProductDiv input[type='checkbox']").prop("checked", false);
            }
        }
    }


    var handleForm = function () {
        $("#btnSearch").click(function () {
            $("#PageIndex").val("1");
            getProductList();
        });
        getProductList();

        //批量改价滑动条
        $("#slider_BatchChange").ionRangeSlider({
            min: 0,
            max: 100,
            from: batchPriceScale,
            postfix: '%'
        });

        //批量改积分 选择渠道时
        $("#ChannelToChange").change(function () {
            var channelId = $("#ChannelToChange").val();
            getChannelScale(channelId, 1, function (res) {
                var slider = $("#slider_BatchChange").data("ionRangeSlider");
                slider.update({ from: res.scale });
            });
        });

        //批量改价 选择渠道时
        $("#channelChangeSelect").change(function () {
            var channelId = $("#channelChangeSelect").val();
            getChannelScale(channelId, 2, function (res) {
                $("#scale").val(Math.abs(res.scale));
                if (res.scale < 0) {
                    $("input[type=radio][name=adjustType][value='-1']").click();
                } else {
                    $("input[type=radio][name=adjustType][value='1']").click();
                }
                $.uniform.update($(':radio[name="adjustType"]'));
            });
        })

        $("#btnSearchItem").click(function () {
            showThirdProduct()
        })
    }
    var copyModal = function (url) {
        var str = "<div style='word-wrap:break-word;'>商品链接：" + url + "<br><br></div>";
        if (isDouYin == "False") {
            str += "<div  style='word-wrap:break-word;'>微信小程序路径：pages/index/index?url=" + encodeURIComponent(url) + "</div>";
        }
        App.showTips(str, 1000 * 60)
    }


    var batchExamine = function (isPass) {
        var displayMsg = "确定批量审核所选商品？";
        if (!isPass) {  //展示商品
            displayMsg = "确定批量驳回所选商品？";
            //if (!$("#txtRejectReson").val()) {
            //    App.showTips("请填写驳回原因", 3000);
            //    return;
            //}
        }
        GetSelectedProducts(true, 0);
        if (productIDs.length == 0) {
            App.showTips("未选择任何商品", 5000);
            return;
        }

        App.showConfirm({
            msg: displayMsg, yesBtnShow: true, yesBtnText: "确定", yesBtnCallback: function () {
                productExamine(isPass);
            }, cancelBtnShow: true
        })
    }

    //昂捷导入商品 START

    var rmisPrdSelectModalshow = function () {

        selected3SkuIDList = new Array();//重置已经选择的skuID
        unSelected3SkuIDList = new Array();//重置未选择的skuID
        _channelType = defaultFulu == "True" ? 2 : 1;
        showThirdProduct();

    }

    var searchRMISSkuData = function (pageNo) {
        $("#lblSelTitle li").removeClass("active");
        $("#RMIS").addClass("active");
        $("#itemSelectFormInfo .fuluSearch").hide();
        _channelType = 1;
        var postData = {
            mallId: $("#MallID").val(),
            jsFunc: "searchRMISSkuData",
            pageNo: (pageNo == null) ? 1 : pageNo,
            pageSize: 20,
            isAllImport: isAllImport,
            sourceType: 4,//取值于ProductSource3TP，4表示昂捷
            name: $("#txtName").val(),
            sku: $("#txtSku").val()
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/MallProduct/ThirdSkuListView"),
            success: function (res) {

                if (res != null && res != "") {
                    $('#list_3tp').html(res);

                    //设置列表显示内容
                    var checkNum = 0;
                    var uncheckNum = 0;
                    $('input:checkbox[name=chk_Check3tpSku]').each(function () {
                        var trSelected = $(this).parent().parent();
                        var skuID = trSelected.find(".td_skuId").text();
                        if (isAllImport == false && $.inArray(skuID, selected3SkuIDList) >= 0) {
                            $(this).attr("checked", true);
                            checkNum++;
                        }
                        else if (isAllImport && $.inArray(skuID, unSelected3SkuIDList) >= 0) {
                            $(this).attr("checked", false);
                            uncheckNum++;
                        }
                    });

                    pageActualCount = $('input:checkbox[name=chk_Check3tpSku]').length;
                    if (isAllImport == false && checkNum >= pageActualCount) {
                        $("#chk_all3tpCheck").prop("checked", true);
                    }
                    else if (isAllImport && uncheckNum > 0) {
                        $("#chk_all3tpCheck").prop("checked", false);
                    }

                } else {
                    $('#list_3tp').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }


    //是否全选
    var importType = function (e) {

        isAllImport = !isAllImport;

        selected3SkuIDList = new Array();//重置已经选择的skuID
        unSelected3SkuIDList = new Array();//重置未选择的skuID

        $("#chk_all3tpCheck").prop("checked", isAllImport);

        checkboxAll_3tp(e);
    }

    //全部-勾选 - 用于第三方商品导入
    var checkboxAll_3tp = function (e) {

        var isAllChecked = $(e).prop("checked");

        $.each($("#table_3tpProucts tbody input[type='checkbox']"), function (index, item) {
            //所属行
            var trSelected = $(item).parents("tr");
            var skuID = trSelected.find(".td_skuId").text();

            //是否已经存在
            var selectedIndex = $.inArray(skuID, selected3SkuIDList);
            var unSelectedIndex = $.inArray(skuID, unSelected3SkuIDList);

            //全选
            if (isAllChecked) {
                $(this).prop("checked", isAllChecked);
                if (selectedIndex < 0) {
                    selected3SkuIDList.push(skuID);
                }
                if (unSelectedIndex >= 0) {
                    unSelected3SkuIDList.splice(unSelectedIndex, 1);
                }
            }
            //全不选
            else {
                $(this).prop("checked", isAllChecked);
                if (selectedIndex >= 0) {
                    selected3SkuIDList.splice(selectedIndex, 1);
                }

                if (unSelectedIndex < 0) {
                    unSelected3SkuIDList.push(skuID);
                }
            }
        });
    }

    //单个-勾选 - 用于第三方商品导入
    var checkboxOne_3tp = function (elem) {
        var trSelected = $(elem).parents("tr");
        var skuID = trSelected.find(".td_skuId").text();
        var isChecked = $(elem).is(':checked');

        //是否已经存在
        var selectedIndex = $.inArray(skuID, selected3SkuIDList);
        var unSelectedIndex = $.inArray(skuID, unSelected3SkuIDList);

        //选中
        if (isChecked) {
            var checkedLength = $('input:checkbox[name=chk_Check3tpSku]:checked').length;
            if (checkedLength >= pageActualCount) {
                $("#chk_all3tpCheck").prop("checked", true);
            }

            if (selectedIndex < 0) {
                selected3SkuIDList.push(skuID);
            }
            if (unSelectedIndex >= 0) {
                unSelected3SkuIDList.splice(unSelectedIndex, 1);
            }
        }
        //取消
        else {
            if ($("#chk_all3tpCheck").is(':checked')) {
                $("#chk_all3tpCheck").prop("checked", false);
            }
            if (selectedIndex >= 0) {
                selected3SkuIDList.splice(selectedIndex, 1);
            }

            if (unSelectedIndex < 0) {
                unSelected3SkuIDList.push(skuID);
            }
        }
    }

    //选择分类
    var selectCategroies = function () {
        var pageContent = $("#seller_Choose");
        var mallId = $("#MallID").val();
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: urlChange("/CustomerCategory/CustomerControl?mallID=" + mallId),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Modal').modal('show');

                $("#btnConfirmSeller").click(function () {
                    $("#seller_Choose .has-Business-Select-Num").html(seller_CategoryIdList.length);
                });
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    };


    var flag = true;
    var import3tpProduct = function () {
        //福禄商品导入
        if (_channelType == 2) {
            importFuluProduct();
            return;
        }
        var importSkuCount = totalCount;
        if (isAllImport) {
            importSkuCount = totalCount - unSelected3SkuIDList.length;
        }
        else {
            importSkuCount = selected3SkuIDList.length;
        }

        if (importSkuCount == 0) {
            App.showTips("请选择需要导入的商品");
            return false;
        }

        var shopId = $("#3tp_ShopID").val();
        if (shopId == 0) {
            App.showTips("请选择需要导入的商户");
            return false;
        }

        if (seller_CategoryIdList.length == 0) {
            App.showTips("请选择分类");
            return false;
        }

        var tips = "确定导入已勾选的" + importSkuCount + "款（包含已导入）渠道商品？";

        App.showConfirm({
            msg: tips, yesBtnShow: true, yesBtnText: "导入渠道商品", yesBtnCallback: function () {

                var postData = {
                    ProductCategoryMapList: seller_CategoryIdList,
                    isAllImport: isAllImport,
                    importSkuCount: importSkuCount,
                    shopId: shopId,
                    mallId: $("#MallID").val(),
                    ProductSource3TP: 4,//取值于ProductSource3TP，4表示昂捷
                }
                isAllImport ? postData.skuIDList = unSelected3SkuIDList : postData.skuIDList = selected3SkuIDList;

                var pageContent = $('#list');
                App.blockUI(pageContent, false);
                if (flag) {
                    flag = false;
                    $.ajax({
                        type: "post",
                        url: urlChange("/MallProduct/Import3tpProducts"),
                        data: postData,
                        traditional: true,
                        success: function (result) {
                            App.unblockUI(pageContent);
                            if (typeof result == "object") {
                                if (result.AlertMessage) {
                                    App.showTips(result.AlertMessage, 2500);
                                } else {
                                    App.showTips("导入中",
                                        2500,
                                        function () {
                                            location.reload();
                                        });
                                }
                                flag = true;
                            }
                        },
                        error: function () {
                            App.unblockUI(pageContent);
                            flag = true;
                        }
                    });
                }
            }, cancelBtnShow: true
        });
        return false;
    }

    //同步渠道商品
    var sync3tpProduct = function () {
        var msgKey = "确定需手动同步商品库商品？同步过程异步处理，为避免服务器造成压力，每天仅支持1 次数据同步";

        App.showConfirm({
            msg: msgKey, yesBtnShow: true, yesBtnCallback: function () {
                var rqData = {
                    mallId: $("#MallID").val()
                }
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: urlChange("/MallProduct/Sync3tpProduct"),
                    success: function (res) {

                        $('#modal_tip').modal('hide');
                        if (!res.success) {
                            App.showTips(res.err, 5000);
                        }
                        else {
                            App.showTips("同步任务提交成功，请稍后", 5000);
                        }

                    },
                    error: function (res) {
                        App.showTips('同步失败，请重试!');
                        $('#modal_tip').modal('hide');
                    }
                });
            }, cancelBtnShow: true
        })
    }

    //昂捷导入商品 End


    //排序值变更
    var rankByMallChange = function (e, pid, oldrank) {

        if (oldrank == $(e).val())
            return;

        var postData = {
            MallID: Menu.mallID,
            ID: pid,
            RankByMall: $(e).val()
        };
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "post",
            url: "/MallProduct/ChangeMallRank",
            data: postData,
            traditional: true,
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.Message, 3000);
                if (res.Code && res.Code == 1) {
                    getProductList();//修改完之后直接生效，无需刷新
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }

    var productExamine = function (isPass) {
        var postData = {
            MallID: $("#MallID").val(),
            ProductIDs: productIDs,
            IsPass: isPass,
            RejectReson: $("#txtRejectReson").val()
        }
        if (!isPass) {
            postData.RejectReson = $("#reject_sel").find("option:selected").text() + "；" + postData.RejectReson
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallProduct/ProductExamine",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.Message, 3000);
                if (res.Code && res.Code == 1) {
                    getProductList();//如果是批量操作，则直接刷新页面
                }
                $("#reject_Modal").modal("hide");
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }

    //渠道下拉change 事件
    var getChannelScale = function (channelId, scaleType, func) {
        var Data = {
            mallID: Menu.mallID,
            channelID: channelId,
            scaleType: scaleType
        }
        $.ajax({
            type: "POST",
            url: "/MallProduct/GetPriceScale",
            data: Data,
            success: function (res) {
                if (res) {
                    func(res);
                }
            },
            error: function (res) {
            }
        });
    }

    var getRejctList = function () {
        $.ajax({
            type: "POST",
            url: "/MallDataDict/GetSelectData",
            data: {
                MallID: Menu.mallID,
                DictType: 1
            },
            success: function (res) {
                $("#reject_sel").html('');
                if (res.Code != 1) {
                    $("#reject_sel").append('<option value="0">其他</option>');
                    return;
                }
                for (var i = 0; i < res.Data.length; i++) {
                    $("#reject_sel").append('<option value="' + res.Data[i].ID + '">' + res.Data[i].Content + '</option>')
                }
                $("#reject_sel").append('<option value="0">其他</option>');
            },
            error: function (res) {
            }
        });
    }

    var getFloors = function () {
        $.ajax({
            type: "POST",
            url: "/MallConfig/GetMallFloors?mallID=" + Menu.mallID,
            data: {},
            success: function (res) {
                if (res.Data != null) {
                    for (var i = 0; i < res.Data.length; i++) {
                        var floor = res.Data[i];
                        $("#floor").append('<option value="' + floor + '">' + floor + '</option>');
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //------ 选择福禄渠道商品---------//
    var _channelType = 1;
    var selectedFuluSkuIDList = [];
    var fuluFlag = false;
    var showThirdProduct = function () {
        if (_channelType == 2) {
            searchFuLuProductList(1);
        } else {
            searchRMISSkuData(1);
        }
    }
    var selectChannel = function (id) {
        $("#lblSelTitle li").removeClass("active");
        $("#" + id).addClass("active");
        if (id == "Fulu") {
            $("#itemSelectFormInfo .fuluSearch").show();
            _channelType = 2;
        } else {
            $("#itemSelectFormInfo .fuluSearch").hide();
            _channelType = 1;
        }
        showThirdProduct();
    }

    var searchFuLuProductList = function (pageNo) {
        var postData = {
            mallId: $("#MallID").val(),
            pageIndex: (pageNo == null) ? 1 : pageNo,
            pageSize: 20,
            sourceType: 10,//取值于ProductSource3TP，10表示福禄商品
            productName: $("#txtName").val(),
            ProductCode: $("#txtSku").val(),
            ProductType: $("#txtProductType").val(),
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/MallProduct/FuluProductListView"),
            success: function (res) {

                if (res != null && res != "") {
                    $('#list_3tp').html(res);

                    ////设置列表显示内容
                    //var checkNum = 0;
                    //var uncheckNum = 0;
                    //$('input:checkbox[name=chk_Check3tpSku]').each(function () {
                    //    var trSelected = $(this).parent().parent();
                    //    var skuID = trSelected.find(".td_skuId").text();
                    //    if (isAllImport == false && $.inArray(skuID, selected3SkuIDList) >= 0) {
                    //        $(this).attr("checked", true);
                    //        checkNum++;
                    //    }
                    //    else if (isAllImport && $.inArray(skuID, unSelected3SkuIDList) >= 0) {
                    //        $(this).attr("checked", false);
                    //        uncheckNum++;
                    //    }
                    //});

                    //pageActualCount = $('input:checkbox[name=chk_Check3tpSku]').length;
                    //if (isAllImport == false && checkNum >= pageActualCount) {
                    //    $("#chk_all3tpCheck").prop("checked", true);
                    //}
                    //else if (isAllImport && uncheckNum > 0) {
                    //    $("#chk_all3tpCheck").prop("checked", false);
                    //}

                } else {
                    $('#list_3tp').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //全部-勾选 - 用于第三方商品导入
    var checkboxAll_Fulu = function (e) {

        var isAllChecked = $(e).prop("checked");

        $.each($("#table_FuluProucts tbody input[type='checkbox']"), function (index, item) {
            //所属行
            var trSelected = $(item).parents("tr");
            var skuID = trSelected.find(".td_productId").val();

            //是否已经存在
            var selectedIndex = $.inArray(skuID, selectedFuluSkuIDList);
            //var unSelectedIndex = $.inArray(skuID, unSelected3SkuIDList);

            //全选
            if (isAllChecked) {
                $(this).prop("checked", isAllChecked);
                if (selectedIndex < 0) {
                    selectedFuluSkuIDList.push(skuID);
                }

            }
            //全不选
            else {
                $(this).prop("checked", isAllChecked);
                if (selectedIndex >= 0) {
                    selectedFuluSkuIDList.splice(selectedIndex, 1);
                }
            }
        });
    }

    //单个-勾选 - 用于第三方商品导入
    var checkboxOne_Fulu = function (elem) {
        var trSelected = $(elem).parents("tr");
        var skuID = trSelected.find(".td_productId").val();
        var isChecked = $(elem).is(':checked');

        //是否已经存在
        var selectedIndex = $.inArray(skuID, selectedFuluSkuIDList);
        //var unSelectedIndex = $.inArray(skuID, unSelected3SkuIDList);

        //选中
        if (isChecked) {
            var checkedLength = $('input:checkbox[name=chk_CheckFuluSku]:checked').length;
            //if (checkedLength >= pageActualCount) {
            //    $("#chk_allFuluCheck").prop("checked", true);
            //}

            if (selectedIndex < 0) {
                selectedFuluSkuIDList.push(skuID);
            }
            if (checkedLength == selectedFuluSkuIDList.length) {
                $("#chk_allFuluCheck").prop("checked", true);
            }
            //if (unSelectedIndex >= 0) {
            //    unSelected3SkuIDList.splice(unSelectedIndex, 1);
            //}
        }
        //取消
        else {
            if ($("#chk_allFuluCheck").is(':checked')) {
                $("#chk_allFuluCheck").prop("checked", false);
            }
            if (selectedIndex >= 0) {
                selectedFuluSkuIDList.splice(selectedIndex, 1);
            }

            //if (unSelectedIndex < 0) {
            //    unSelected3SkuIDList.push(skuID);
            //}
        }
    }

    var importFuluProduct = function () {
        if (fuluFlag) {
            return;
        }
        var importSkuCount = selectedFuluSkuIDList.length;

        if (importSkuCount == 0) {
            App.showTips("请选择需要导入的商品");
            return false;
        }

        var shopId = $("#3tp_ShopID").val();
        if (shopId == 0) {
            App.showTips("请选择需要导入的商户");
            return false;
        }

        if (seller_CategoryIdList.length == 0) {
            App.showTips("请选择分类");
            return false;
        }

        var tips = "确定导入已勾选的" + importSkuCount + "款渠道商品？";

        App.showConfirm({
            msg: tips, yesBtnShow: true, yesBtnText: "导入渠道商品", yesBtnCallback: function () {
                var postData = {
                    ProductCategoryMapList: seller_CategoryIdList,
                    shopId: shopId,
                    mallId: $("#MallID").val(),
                    skuIDList: selectedFuluSkuIDList,
                    ProductSource3TP: 10,//取值于ProductSource3TP，4表示昂捷
                }
                var pageContent = $('#list');
                App.blockUI(pageContent, false);
                fuluFlag = true;
                $.ajax({
                    type: "post",
                    url: urlChange("/MallProduct/Import3tpProducts"),
                    data: postData,
                    traditional: true,
                    success: function (result) {
                        App.unblockUI(pageContent);
                        if (typeof result == "object") {
                            if (result.AlertMessage) {
                                App.showTips(result.AlertMessage, 2500);
                            } else {
                                App.showTips("导入中",
                                    2500,
                                    function () {
                                        location.reload();
                                    });
                            }
                            fuluFlag = true;
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        fuluFlag = true;
                    }
                });
            }, cancelBtnShow: true
        });
    }

    //------ 选择福禄渠道商品---------//

    var showDouYinConfig = function (obj) {
        $("#txt_AppID").val(obj.AppID);
        $("#txt_AppSecret").val(obj.AppSecret);
        $("#txt_AccountID").val(obj.AccountID);
        $("#txt_ThirdShopID").val(obj.ThirdShopID);
        $("#txt_TiktokNo").val(obj.TiktokNo);
        $("#txt_KfTiktokNo").val(obj.KfTiktokNo);
        $('#txt_RefundNotApprove').bootstrapSwitch("state", obj.RefundApprove);
        $("#divDouYinConfig").modal("show");
        $('#txt_OpenSubAccount').bootstrapSwitch("state", obj.OpenSubAccount)
    }

    var saveDouYinConfig = function () {
        var data = {
            AppID: $("#txt_AppID").val(),
            AppSecret: $("#txt_AppSecret").val(),
            AccountID: $("#txt_AccountID").val(),
            MallID: $("#MallID").val(),
            ThirdShopID: $("#txt_ThirdShopID").val(),
            OpenSubAccount: $('#txt_OpenSubAccount').bootstrapSwitch("state"),
            TiktokNo: $('#txt_TiktokNo').val(),
            KfTiktokNo: $('#txt_KfTiktokNo').val(),
            RefundApprove: $('#txt_RefundNotApprove').is(":checked")
        };
        $.ajax({
            type: "POST",
            url: "/MallConfig/SaveTiktokAppletConfig",
            data: data,
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功")
                    $("#divDouYinConfig").modal("hide");
                    setTimeout(function () {
                        window.location.reload();
                    }, 1500)
                    return;
                } else {
                    App.showTips("保存失败：" + res.Message);
                }
            },
            error: function (res) {
            }
        });
    }

    return {
        init: function () {
            handleForm();
            getFloors();
            window.getProductList = getProductList;
            window.reject = reject;
            window.approve = approve;
            window.adjustPriceShow = adjustPriceShow;
            window.adjustPrice = adjustPrice;

            window.vipRights = vipRights;
            window.vipRightsUpdate = vipRightsUpdate;

            window.selectedAll = selectedAll;  //会员权限页面的全选
            window.checkboxAll = checkboxAll; //商品列表页面的全选
            window.checkboxOne = checkboxOne; //商品列表页面的单选

            window.batchChangePriceShow = batchChangePriceShow;
            window.batchChangePrice = batchChangePrice;

            window.productDisplayShow = productDisplayShow;
            window.copyModal = copyModal;
            window.batchExamine = batchExamine;

            window.rankByMallChange = rankByMallChange;
            window.toggleSort = toggleSort;

            window.batchChangeSumPriceShow = batchChangeSumPriceShow;
            window.confirmChangeSumPrice = confirmChangeSumPrice;

            window.rmisPrdSelectModalshow = rmisPrdSelectModalshow;
            window.searchRMISSkuData = searchRMISSkuData;
            window.selectCategroies = selectCategroies;
            window.checkboxAll_3tp = checkboxAll_3tp;//商品列表页面的全选
            window.checkboxOne_3tp = checkboxOne_3tp;//商品列表页面的单选
            window.importType = importType;
            window.import3tpProduct = import3tpProduct;
            window.sync3tpProduct = sync3tpProduct;
            window.reject_modal = reject_modal;
            window.selectChannel = selectChannel;
            window.checkboxAll_Fulu = checkboxAll_Fulu;
            window.checkboxOne_Fulu = checkboxOne_Fulu;
            window.searchFuLuProductList = searchFuLuProductList;
            window.showDouYinConfig = showDouYinConfig;
            window.saveDouYinConfig = saveDouYinConfig;
        },
    };
}();