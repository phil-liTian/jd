var productLabelEdit = function () {
    var mallId = $("#mallId").val();
    var shopId = $("#shopId").val();
    var Id = $("#txtId").val();
    var selectProducts = [];
    var selectLabelPhotoId = 0;
    var getLabelSelectData = function () {
        $.get("/Label/GetLabelsForSelect?mallId=" + mallId, function (res) {
            if (res.Code == 1) {
                for (var i = 0; i < res.Data.length; i++) {
                    $("#labelId").append("<option value=" + res.Data[i].Value + ">" + res.Data[i].Text + "</option>");
                }
                if (Id != 0) {
                    getData();
                }
            }

        })

    }

    var clearDate = function (obj) {
        $(obj).val("")
    }
    var getProducts = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex,
            pageSize: 10,
            mallId: mallId,
            shopId: shopId,
            keyword: $("#keyword").val(),
            startTime: $('#StartTime').val(),
            endTime: $('#EndTime').val()
        }
        var pageContent = $("#selectList");
        App.blockUI(pageContent, false);
        $.post("/Product/GetProductForSelectData?shopId=" + shopId, postData, function (res) {
            if (res.Code == 1) {
                if (res.Data2.length == 0) {
                    $("#selectList table tbody").html($("#noData").html());

                } else {
                    var strHtml = "";
                    for (var i = 0; i < res.Data2.length; i++) {
                        var item = res.Data2[i];
                        for (var j = 0; j < selectProducts.length; j++) {
                            if (selectProducts[j].Id == item.Id) {
                                item.isChecked = true;
                                item.IsSelected = false;
                                break;
                            }
                        }
                        strHtml += $("#selectViewTable").html().replace(/\$0/g, item.Id)
                            .replace(/\$1/g, item.Code).replace(/\$2/g, item.Name)
                            .replace(/\$3/g, item.SumPrice).replace(/\$4/g, item.StoreCount)
                            .replace(/\$5/g, item.Photo).replace(/\$6/g, item.IsSelected ? "none" : "inline-block")
                            .replace(/\$7/g, item.IsSelected ? "inline-block" : "none")
                            .replace(/\$8/g, item.isChecked ? "checked" : "");
                    }
                    $("#selectList table tbody").html(strHtml);
                    isAllChecked();
                }
                $("#modalPage").html(res.Data);
               
            }
            App.unblockUI(pageContent);
        });

    }

    var checkboxAll = function (obj) {
        var isChecked = $(obj).is(":checked");
        $("#selectList table tbody td input[type='checkbox']").prop("checked", isChecked);
        var list = $("#selectList table tbody td input[type='checkbox']")
        for (var i = 0; i < list.length; i++) {
            var checkItem = list[i];
            var id = parseInt($(checkItem).attr("data-id"));
            if ($("#product_" + id).is(":hidden")) {
                continue;
            }
            selectOne(id);
        }
    }
    var isAllChecked = function () {

        var visibleCheckboxes = $("#itemSelectModal input[type=checkbox][name='chk_CheckProduct']:visible");

        // 检查是否所有可见的复选框都被选中
        var allChecked = visibleCheckboxes.length > 0 && visibleCheckboxes.filter(':checked').length === visibleCheckboxes.length;

        $.uniform.update($("#chk_allCheck").attr("checked", allChecked));
    }
    var selectOne = function (id) {
        var isChecked = $("#product_" + id).is(':checked');
        var id = parseInt($("#product_" + id).attr("data-id"));
        if (!isChecked) {
            for (var i = 0; i < selectProducts.length; i++) {
                if (selectProducts[i].Id == id) {
                    selectProducts.splice(i, 1);
                    break;
                }
            }
        } else {
            var isHad = false;
            for (var i = 0; i < selectProducts.length; i++) {
                if (selectProducts[i].Id == id) {
                    isHad = true;
                    break;
                }
            }
            if (isHad) {
                return;
            }
            var item = {
                Id: parseInt($("#product_" + id).attr("data-id")),
                Code: $("#product_" + id).attr("data-code"),
                Name: $("#product_" + id).attr("data-name"),
                SumPrice: $("#product_" + id).attr("data-sumprice"),
                StoreCount: $("#product_" + id).attr("data-storecount"),
                Photo: $("#product_" + id).attr("data-photo"),
            }
            selectProducts.push(item);
        }
        isAllChecked();
    }


    var btnConfirmOK = function () {
        if (selectProducts.length == 0) {
            App.showTips("请选择商品");
            return;
        }
        var strHtml = "";
        for (var i = 0; i < selectProducts.length; i++) {
            var item = selectProducts[i];
            strHtml += $("#tableView").html().replace(/\$0/g, item.Id)
                .replace(/\$1/g, item.Code).replace(/\$2/g, item.Name)
                .replace(/\$3/g, item.SumPrice).replace(/\$4/g, item.StoreCount)
                .replace(/\$5/g, item.Photo);
        }
        $("#list table tbody").html("");
        $("#list table tbody").append(strHtml);
        $("#itemSelectModal").modal("hide");

        return;
        //var checkedList = $("#selectList table tbody td input[type='checkbox']:checked");
        //if (checkedList.length == 0) {
        //    App.showTips("请选择商品");
        //    return;
        //}
        //var strHtml = "";
        //for (var i = 0; i < checkedList.length; i++) {
        //    var checkItem = checkedList[i];
        //    var item = {
        //        Id: parseInt($(checkItem).attr("data-id")),
        //        Code: $(checkItem).attr("data-code"),
        //        Name: $(checkItem).attr("data-name"),
        //        SumPrice: $(checkItem).attr("data-sumprice"),
        //        StoreCount: $(checkItem).attr("data-storecount"),
        //        Photo: $(checkItem).attr("data-photo"),
        //    }
        //    selectProducts.push(item);

        //    strHtml += $("#tableView").html().replace(/\$0/g, item.Id)
        //        .replace(/\$1/g, item.Code).replace(/\$2/g, item.Name)
        //        .replace(/\$3/g, item.SumPrice).replace(/\$4/g, item.StoreCount)
        //        .replace(/\$5/g, item.Photo);

        //}
        //$("#list table tbody").append(strHtml);
        //$("#itemSelectModal").modal("hide");
    }

    var getLabelPhotos = function () {
        var labelId = $("#labelId").val();
        if (labelId == 0) {
            $("#selectPhotosDiv").html("");
            return;
        }
        var strHtml = "";
        $.get("/label/GetLabelPhotos?mallId=" + mallId + "&labelId=" + labelId, function (res) {
            if (res.Code == 1) {
                for (var i = 0; i < res.Data.length; i++) {
                    var item = res.Data[i];
                    strHtml += $("#selectPhotos").html().replace(/\$0/g, item.ID).replace(/\$1/g, item.Url);
                }
            }
            $("#selectPhotosDiv").html(strHtml);
            if (strHtml === "") {
                $("#selectPhotosDiv").html("当前暂无可用标签，可联系商场添加");
            }
            $(".imgDiv").click(function () {
                $(".imgDiv").removeClass("imgDivActive");
                $(this).addClass("imgDivActive");
            });
            if (selectLabelPhotoId != 0) {
                $(".imgDiv").removeClass("imgDivActive");
                $("#img_" + selectLabelPhotoId).addClass("imgDivActive");
            }
        })
    }

    var delBtn = function (id) {
        $("#tr_" + id).remove();
        for (var i = 0; i < selectProducts.length; i++) {
            if (selectProducts[i].Id == id) {
                selectProducts.splice(i, 1);
            }
        }
    }
    var saveData = function () {
        var postData = $("#form1").serializeObject();
        if (!postData.Name) {
            App.showTips("请输入活动名称", 1000);
            return;
        }
        if (!postData.StartTime) {
            App.showTips("请选择展示开始时间", 1000);
            return;
        }
        if (!postData.EndTime) {
            App.showTips("请选择展示结束时间", 1000);
            return;
        }
        if (postData.labelId == 0) {
            App.showTips("请选择标签", 1000);
            return;
        }
        if ($("#selectPhotosDiv .imgDivActive").length == 0) {
            App.showTips("请选择标签图标", 1000);
            return;
        }
        if ($("#list table tbody tr").length == 0) {
            App.showTips("请选择商品", 1000);
            return;
        }
        if ($("#list table tbody tr").length > 200) {
            App.showTips("最多选择200个商品", 1000);
            return;
        }
        postData.labelPhotoId = $("#selectPhotosDiv .imgDivActive").attr("data-id");
        postData.itemIds = [];
        for (var i = 0; i < $("#list table tbody tr").length; i++) {
            postData.itemIds.push($($("#list table tbody tr")[i]).attr("data-id"));
        }

        $.post("/Product/SaveProductLabelActivity?shopId=" + shopId, postData, function (res) {
            if (res.Code == 1) {
                App.showTips("保存成功", 1000);
                setTimeout(function () {
                    window.location.href = "/Product/ProductLabel?shopID=" + shopId;
                }, 1000)

            } else {
                App.showTips("保存失败：" + res.Message, 1000);
            }
        });

    }

    var getData = function () {
        $.post("/Product/GetProductLabelActivity?shopId=" + shopId, { Id }, function (res) {
            if (res.Code == 1) {
                $('#StartTime').val(res.Data.Activity.StartTime);
                $('#EndTime').val(res.Data.Activity.EndTime);
                $('#Name').val(res.Data.Activity.Name);
                $('#labelId').val(res.Data.Activity.LabelId);
                selectLabelPhotoId = res.Data.Activity.LabelPhotoId;
                selectProducts = res.Data.ProductList;
                var strHtml = "";
                for (var i = 0; i < selectProducts.length; i++) {
                    var item = selectProducts[i];
                    strHtml += $("#tableView").html().replace(/\$0/g, item.Id)
                        .replace(/\$1/g, item.Code).replace(/\$2/g, item.Name)
                        .replace(/\$3/g, item.SumPrice).replace(/\$4/g, item.StoreCount)
                        .replace(/\$5/g, item.Photo);
                }
                $("#list table tbody").html(strHtml);
                getLabelPhotos();

            } else {

            }
        })

    }


    return {
        init: function () {
            getLabelSelectData();
            $('#StartTime').datetimepicker({
                format: 'yyyy-mm-dd hh:ii:00',
                dateFormat: 'yyyy-mm-dd',
                timeFormat: 'HH:mm',
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0,
            });
            $('#EndTime').datetimepicker({
                format: 'yyyy-mm-dd hh:ii:59',
                dateFormat: 'yyyy-mm-dd',
                timeFormat: 'HH:mm',
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 0,
                forceParse: 0,
            });

            $("#btnAddProduct").click(function () {
                if (!$("#StartTime").val() || !$("#EndTime").val()) {
                    App.showTips("请先选择展示时间", 1000);
                    return;
                }
                getProducts(1);
                $("#itemSelectModal").modal("show");
            })
            $("#btnConfirmOK").click(function () {
                btnConfirmOK();
            })

            $("#labelId").change(function () {
                getLabelPhotos();
            })
            $("#btnSave").click(function () {
                saveData();
            })
        },
        clearDate: clearDate,
        getProducts: getProducts,
        checkboxAll: checkboxAll,
        delBtn: delBtn,
        selectOne: selectOne
    };
}();