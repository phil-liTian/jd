var JDProduct = function () {

    var changePriceTipText = "商品已上架销售，更改售价可能会导致客诉，请谨慎操作！";
    var pageSize = 20;
    var pageActualCount = 20;
    //调整渠道价 START
    //调整渠道价弹窗
    var Update3tpPriceShow = function () {

        App.showConfirm({
            msg: changePriceTipText, yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");

                var Data = {
                    channelID: 0
                };
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    url: "/PCLProduct/ShowChannelScale",
                    data: Data,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code && res.Code != 1) {
                            App.showTips(res.Message, 2500);
                            return;
                        }
                        $("#div_show3tpPriceChange").html(res);
                        $("#div_3tpPriceChange").modal("show");
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                    }
                });

                //$("#div_show3tpPriceChange").modal("show");
            }, cancelBtnShow: true
        });
    }
    //确认改价
    var Update3tpPrice = function () {
        var scale = $("#txt_3tpPriceRate").val();;
        if (scale === '') {
            alert("请输入调整比例");
            return false;
        }

        var channelToChange = $("#ChannelToChange").val();
        var postData = {
            channelID: channelToChange,
            scale: scale
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            dataType: "json",
            url: "/PCLProduct/BatchChange3TPPrice",
            success: function (res) {
                if (res.Code && res.Code == 1) {
                    $("#div_3tpPriceChange").modal("hide");
                    App.showTips(res.Message, 6000);
                    getProductList();
                }
                else {
                    App.showTips(res.Message, 2500);
                }
            },
            error: function (res) {
                App.showTips("操作失败，请重试", 2500);
            }
        });
    }
    //调整渠道价 END

    //导入JD商品 START
    var ProductSelectModalshow = function () {
        var sourceType = $("#selectedChannel option:selected").attr("data-sourcetype");
        if (sourceType == 3) {
            var groupCode = $('#jdGroups').val();
            if (groupCode != "") {
                searchJDSkuData(1, groupCode);
            }
        } else if (sourceType == 2 || sourceType == 5) {
            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);
            var postData = {
                pageNo: 1,
                pageSize: 20,
            };
            $.ajax({
                type: "POST",
                url: "/PCL/PCLProduct/JDFindWareGroups",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res) {
                        $('#jdGroups').empty();
                        //$("#txt_3tpPriceRate").val(res.scale);
                        var defaultJDGroup = -1;

                        for (var i = 0; i < res.model.length; i++) {
                            var selected = selectedJDGroup > 0 && res.model[i].skuGroupCode == selectedJDGroup ? "selected" : "";

                            var disableOption = "";
                            var optionName = res.model[i].name;

                            if (res.model[i].ImportJDProductStatus == 1 || res.model[i].ImportJDProductStatus == 2) {
                                disableOption = " disabled='disabled'";
                                optionName += "(导入中)";
                            }
                            else if (defaultJDGroup == -1) {
                                defaultJDGroup = res.model[i].skuGroupCode;
                            }

                            $('#jdGroups').append("<option " + selected + disableOption + " value=" +
                                res.model[i].skuGroupCode +
                                ">" + optionName +
                                "</option>");
                        }

                        //默认获取第一个支持导入的商品组的所有商品sku
                        if (res.model.length > 1 && selectedJDGroup == 0) {
                            selectedJDGroup = defaultJDGroup;

                            searchJDSkuData(1, selectedJDGroup);
                        }
                        selectedChannelChange();
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }



    }

    ///渠道选择
    var selectedChannelChange = function (channelId) {
        selectedJDChannel = $("#selectedChannel").val();//选择的渠道

        var sourceType = $("#selectedChannel option:selected").attr("data-sourcetype");

        $(".searchDiv").hide();
        $("#txtName,#txtSku").val("");
        //京东开普勒商品
        if (sourceType == 3) {
            $('#jdGroups').empty();
            $('#jdGroups').append("<option selected value=185989344>开普勒商品</option>");
            $(".searchDiv").show();
        }
        //京东江湖商品
        else if (sourceType == 2) {
            ProductSelectModalshow();
        }
        else if (sourceType == 5) {
            $('#jdGroups').empty();
            $(".searchDiv").show();
            $('#jdGroups').append("<option selected value=88888>享库存商品</option>");
        }
        //JDVOP
        else if (sourceType == 6) {
            $('#jdGroups').empty();
            $(".searchDiv").show();
            $("#txtSkuDiv").hide();
            $('#jdGroups').append("<option selected value=234433>JDVOP商品</option>");
        } else if (sourceType == 8) {
            $('#jdGroups').empty();
            $('#jdGroups').append("<option selected value=999999>京东国际商品</option>");
            $(".searchDiv").show();
        }
        else {
            $('#jdGroups').empty();
        }
    }

    //搜索JD商品sku
    var searchJDSkuData = function (pageNo, groupCode) {
        var pageContent = $('#list');

        if (selectedJDGroup != groupCode) {
            selectedSkuIDList = new Array();//重置已经选择的skuID
            unSelectedSkuIDList = new Array();//重置未选择的skuID
        }
        selectedJDGroup = groupCode;

        var sourceType = $("#selectedChannel option:selected").attr("data-sourcetype");

        var postData = {
            groupCode: groupCode,
            jsFunc: "searchJDSkuData",
            pageNo: (pageNo == null) ? 1 : pageNo,
            pageSize: 10,//pageSize 测试需要
            isAllImport: isAllImport,
            sourceType: sourceType,
            name: $("#txtName").val(),
            sku: $("#txtSku").val()
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/PCLProduct/JDSkuListView"),
            success: function (res) {
                //App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);

                    //设置列表显示内容
                    var checkNum = 0;
                    var uncheckNum = 0;
                    $('input:checkbox[name=chk_CheckJDSku]').each(function () {
                        var trSelected = $(this).parent().parent();
                        var skuID = trSelected.find(".td_skuId").text();
                        if (isAllImport == false && $.inArray(skuID, selectedSkuIDList) >= 0) {
                            $(this).attr("checked", true);
                            checkNum++;
                        }
                        else if (isAllImport && $.inArray(skuID, unSelectedSkuIDList) >= 0) {
                            $(this).attr("checked", false);
                            uncheckNum++;
                        }
                    });

                    pageActualCount = $('input:checkbox[name=chk_CheckJDSku]').length;
                    if (isAllImport == false && checkNum >= pageActualCount) {
                        $("#chk_allJDCheck").prop("checked", true);
                    }
                    else if (isAllImport && uncheckNum > 0) {
                        $("#chk_allJDCheck").prop("checked", false);
                    }

                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    //全部-勾选
    var checkboxAll = function (e) {

        var isAllChecked = $(e).prop("checked");

        $.each($("#table_jdProucts tbody input[type='checkbox']"), function (index, item) {
            //所属行
            var trSelected = $(item).parents("tr");
            var skuID = trSelected.find(".td_skuId").text();

            //if (skuID == "") {
            //    continue;
            //}

            //是否已经存在
            var selectedIndex = $.inArray(skuID, selectedSkuIDList);
            var unSelectedIndex = $.inArray(skuID, unSelectedSkuIDList);

            //全选
            if (isAllChecked) {
                $(this).prop("checked", isAllChecked);
                if (selectedIndex < 0) {
                    selectedSkuIDList.push(skuID);
                }
                if (unSelectedIndex >= 0) {
                    unSelectedSkuIDList.splice(unSelectedIndex, 1);
                }
            }
            //全不选
            else {
                $(this).prop("checked", isAllChecked);
                if (selectedIndex >= 0) {
                    selectedSkuIDList.splice(selectedIndex, 1);
                }

                if (unSelectedIndex < 0) {
                    unSelectedSkuIDList.push(skuID);
                }
            }
        });
    }

    //单个-勾选
    var checkboxOne = function (elem) {
        var trSelected = $(elem).parents("tr");
        var skuID = trSelected.find(".td_skuId").text();
        var isChecked = $(elem).is(':checked');

        //是否已经存在
        var selectedIndex = $.inArray(skuID, selectedSkuIDList);
        var unSelectedIndex = $.inArray(skuID, unSelectedSkuIDList);

        //选中
        if (isChecked) {
            var checkedLength = $('input:checkbox[name=chk_CheckJDSku]:checked').length;
            if (checkedLength >= pageActualCount) {
                $("#chk_allJDCheck").prop("checked", true);
            }

            if (selectedIndex < 0) {
                selectedSkuIDList.push(skuID);
            }
            if (unSelectedIndex >= 0) {
                unSelectedSkuIDList.splice(unSelectedIndex, 1);
            }
        }
        //取消
        else {
            if ($("#chk_allJDCheck").is(':checked')) {
                $("#chk_allJDCheck").prop("checked", false);
            }
            if (selectedIndex >= 0) {
                selectedSkuIDList.splice(selectedIndex, 1);
            }

            if (unSelectedIndex < 0) {
                unSelectedSkuIDList.push(skuID);
            }
        }
    }

    //JD商品组商品是否全选
    var importType = function (e) {

        isAllImport = !isAllImport;

        selectedSkuIDList = new Array();//重置已经选择的skuID
        unSelectedSkuIDList = new Array();//重置未选择的skuID

        $("#chk_allJDCheck").prop("checked", isAllImport);

        //checkboxAll(e);
    }

    //选择分类
    var selectCategroies = function () {
        var pageContent = $("#seller_Choose");
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: urlChange("/CustomerCategory/CustomerControl?mallID=0"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    };

    var flag = true;
    var ImportJDProduct = function () {

        var importSkuCount = totalCount;
        if (isAllImport) {
            importSkuCount = totalCount - unSelectedSkuIDList.length;
        }
        else {
            importSkuCount = selectedSkuIDList.length;
        }

        if (selectedJDGroup == 0) {
            App.showTips("请先选择商品组");
            return false;
        }
        if (importSkuCount == 0) {
            App.showTips("请选择需要导入的商品");
            return false;
        }
        if (seller_CategoryIdList.length == 0) {
            App.showTips("请选择分类");
            return false;
        }

        var tips = "确定导入已勾选的" + importSkuCount + "款（包含已导入）商品？";

        App.showConfirm({
            msg: tips, yesBtnShow: true, yesBtnText: "导入商品", yesBtnCallback: function () {

                var postData = {
                    ProductCategoryMapList: seller_CategoryIdList,
                    SkuGroupCode: selectedJDGroup,
                    SkuGroupName: $("#jdGroups").find("option:selected").text(),
                    ChannelID: selectedJDChannel,
                    //isAllImport: isAllImport,
                    importSkuCount: importSkuCount,
                    ProductSource3TP: $("#selectedChannel option:selected").attr("data-sourcetype")
                }
                isAllImport ? postData.skuIDList = unSelectedSkuIDList : postData.skuIDList = selectedSkuIDList;

                var pageContent = $('#list');
                App.blockUI(pageContent, false);
                if (flag) {
                    flag = false;
                    $.ajax({
                        type: "post",
                        url: urlChange("/PCLProduct/ImportJDProducts"),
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
    //导入JD商品 End

    //复制商品Start
    //打开复制弹窗页面前赋值
    var copyPCLProductCheck = function (pid) {
        $("#copyPID").val(pid);
    }

    //选择复制的模式
    var selectPCLCopyMode = function () {
        var copyType = $(":radio[name='CopyPPType']:checked").val();

        if (copyType == 2) {//复制到商场商户
            $("#copyPPMallsGroup").css("display", "block");
            $("#copyPPShopsGroup").css("display", "block");
            $('#CopyPPMallIDs').empty();
            $('#CopyPPMallIDs').html("<option value='0'>全部</option>");
            $('#CopyPPShopIDs').attr("disabled", "disabled");
            $.ajax({
                type: "POST",
                url: urlChange("/MallShop/GetOpenedMalls"),
                success: function (res) {
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    } else {
                        if (res != null && res.model != "") {
                            for (var i = 0; i < res.model.length; i++) {
                                $('#CopyPPMallIDs').append("<option value=" +
                                    res.model[i].MallID +
                                    ">" + "[" + res.model[i].MallID + "]" +
                                    res.model[i].MallName +
                                    "</option>");
                            }
                            $("#CopyPPMallIDs").removeAttr("disabled");
                        }
                    }
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
        else {
            $("#copyPPMallsGroup").css("display", "none");
            $("#copyPPShopsGroup").css("display", "none");
        }
    }

    //拷贝PCL商品，将引导用户跳转到指定的复制页面
    var copyPCLProduct = function () {
        var copyType = $(":radio[name='CopyPPType']:checked").val();
        var copyPID = $("#copyPID").val();
        if (copyType == 2) {//复制到商场商户

            var mallID = $('#CopyPPMallIDs').val();
            if (mallID <= 0) {
                App.showTips("请选择商场", 5000);
                return;
            }

            var shopID = $('#CopyPPShopIDs').val();
            if (shopID <= 0) {
                App.showTips("请选择商户", 5000);
                return;
            }
            window.open("/ShopProduct/CopyFromPCLToShop?id=" + copyPID + "&shopID=" + shopID, "b");
        }
        else {
            window.open("/PCL/ShopProduct/PCLCopy?id=" + copyPID);
        }
    }

    //复制商品End

    var handleForm = function () {

        //导入JD商品 选择商品组后，点击查询按钮
        $("#btnSearchItem").click(function () {
            var groupCode = $('#jdGroups').val();
            if (groupCode != "") {
                searchJDSkuData(1, groupCode);
            }
        });

        //复制商品弹窗的商场切换时
        $('#CopyPPMallIDs').on('change', function () {
            var mallID = $("#CopyPPMallIDs").val();
            $('#CopyPPShopIDs').attr("disabled", "disabled");
            if (mallID > 0) {
                $('#CopyPPShopIDs').empty();
                $('#CopyPPShopIDs').html("<option value='0'>全部</option>");
                $.ajax({
                    type: "POST",
                    data: {
                        MallId: mallID
                    },
                    url: urlChange("/MallShop/GetECShops"),
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        } else {
                            if (res != null && res.model != "") {
                                for (var i = 0; i < res.model.length; i++) {
                                    $('#CopyPPShopIDs').append("<option value=" +
                                        res.model[i].ShopID +
                                        ">" + "[" + res.model[i].ShopID + "]" +
                                        res.model[i].ShopName +
                                        "</option>");
                                }
                                $("#CopyPPShopIDs").removeAttr("disabled");
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips("保存失败，请重试!");
                    }
                });
            } else {
                $('#CopyPPShopIDs').attr("disabled", "disabled");
            }
        });

        $("#selectedChannel").on('change', function () {
            selectedChannelChange();
        });
        selectedChannelChange();
    }

    var taxConfig = function (productId, config) {
        $("#txtProductId").val(productId)
        $("#txtTax").val(config.tax)
        $("#txtTaxCategoryCode").val(config.taxCode)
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
        xmlHttpPost('/PCLProduct/ImportExcel', formData, function (res) {
            if (res.Code == 1) {
                App.showTips("批量操作成功")
                $('#importForm').modal('hide');
            } else {
                App.showTips(res.Message);
            }
            $("#filed").val("");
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
            banTax: $("#txtBanTax").is(":checked"),
            shopID: 0
        }
        if (!data.tax || !data.taxCategoryCode) {
            App.showTips("税率与商品分类编码必填");
            return;
        }
        saveTaxFlag = true;
        $.ajax({
            type: "post",
            url: urlChange("/PCLProduct/SaveTax"),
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

    var removeGroup = function (productId) {
        App.showConfirm({
            msg: "移除商品后，会同时移除已同步至集团内各个项目的商品，请谨慎操作!", yesBtnShow: true, yesBtnCallback: function () {
                var rqData = {
                    productId: productId,
                    groupId: groupId
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/PCL/PCLProduct/RemoveFromGroup",
                    success: function (res) {
                        if (res.Code!=1) {
                            App.showTips(res.Message, 5000);
                        }
                        else {
                            App.showTips("移除成功", 1500);
                            getProductList();
                        }
                    },
                    error: function (res) {
                        App.showTips('商品移除失败，请刷新后重试!');
                    }
                });
            }, cancelBtnShow: true
        })
    }
    return {
        init: function () {
            handleForm();
            window.Update3tpPriceShow = Update3tpPriceShow;
            window.Update3tpPrice = Update3tpPrice;

            window.ProductSelectModalshow = ProductSelectModalshow;
            window.searchJDSkuData = searchJDSkuData;
            window.checkboxAll = checkboxAll;
            window.checkboxOne = checkboxOne;

            //window.importType = importType;

            window.selectCategroies = selectCategroies;

            window.ImportJDProduct = ImportJDProduct;

            window.selectPCLCopyMode = selectPCLCopyMode;
            window.copyPCLProduct = copyPCLProduct;
            window.copyPCLProductCheck = copyPCLProductCheck;
            window.taxConfig = taxConfig;
            window.btnImportTaxClick = btnImportTaxClick;
            window.saveTax = saveTax;
            $("#btnPCLImportData").click(function () {
                importTax();
            })
        },
        removeGroup: removeGroup
    }

}();