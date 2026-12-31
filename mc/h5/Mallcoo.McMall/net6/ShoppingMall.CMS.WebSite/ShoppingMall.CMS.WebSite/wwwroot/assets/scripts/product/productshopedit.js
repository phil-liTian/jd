//定义SKU的验证配置
$.validator.addMethod("cRequired", $.validator.methods.required, "此项不能为空");
$.validator.addMethod("cDigits", $.validator.methods.digits, "此项应为整数");
$.validator.addMethod("cNumber", $.validator.methods.number, "此项应为数字");
$.validator.addClassRules("cRequired", { cRequired: true });
$.validator.addClassRules("cDigits", { cDigits: true });
$.validator.addClassRules("cNumber", { cNumber: true });

//SKU必须录入校验
$.validator.addMethod("SkuRequired", function (value, element) {

    var bResult = false;
    $('input[dataname=SkuStoreCount]').each(function (i) {
        //判断是否存在不为空的项
        if ($(this).val() != "" || $('input[dataname=SkuPrice]').eq(i).val() != "") {
            bResult = true;
            //break jquery each
            return false;
        }
    });
    return bResult;

}, "库存、售价不能全部为空");

//库存与售价必须完整
$.validator.addMethod("SkuWhole1", function (value, element) {

    var line = $(element).attr("line");
    //都为空，或都不为空
    if ((value == "") && ($('input[name=SkuPrice' + line + ']').val() != "" || $('input[name=ItemSkuCode' + line + ']').val() != "")) {
        return false;
    } else {
        return true;
    }
}, "该行已录入部分数据，请录入库存");

//库存与售价必须完整
$.validator.addMethod("SkuWhole2", function (value, element) {

    var line = $(element).attr("line");
    //都为空，或都不为空
    if ((value == "") && ($('input[name=StoreCount' + line + ']').val() != "" || $('input[name=ItemSkuCode' + line + ']').val() != "")) {
        return false;
    } else {
        return true;
    }
}, "该行已录入部分数据，请录入售价");

//售价范围校验
$.validator.addMethod("SkuPriceRange", function (value, element) {

    if (value == "") {
        return true;
    }
    if (value > 0) {
        return true;
    } else {
        return false;
    }
}, "售价必须大于0");

var ShopProductEdit = function () {

    //生成表格(销售)
    var setSaleTable = function (res, a) {
        if ($(a).attr("clone") == "1") {
            if ($(a).attr("checked") == "checked") {
                $(a).parent().addClass("checked");
            }
            else {
                $(a).parent().removeClass("checked");
            }
        }
        //记录属性值数据
        $('input[dataname=SkuStoreCount]').each(function (i) {
            var valStoreCount, valSkuPrice, valSkuData, valItemSkuCode, speID;
            valStoreCount = $(this).val();
            valSkuPrice = $('input[dataname=SkuPrice]').eq(i).val();
            valItemSkuCode = $('input[dataname=ItemSkuCode]').eq(i).val();
            speID = $('input[dataname=specid]').eq(i).val();
            valSkuData = $(this).attr("oldSkuData");
            //判断该sku项是否曾有录入值
            var j;
            for (j = 0; j < skuArray.length; j++) {
                if (skuArray[j]["oldSkuData"] == valSkuData) {
                    skuArray[j]["StoreCount"] = valStoreCount;
                    skuArray[j]["SkuPrice"] = valSkuPrice;
                    skuArray[j]["ItemSkuCode"] = valItemSkuCode;
                    skuArray[j]["specid"] = speID;
                    break;
                }
            }
            //如果数组中不存在该sku项
            if (j == skuArray.length) {
                //新增该sku项
                var info = {};
                info.StoreCount = valStoreCount;
                info.SkuPrice = valSkuPrice;
                info.ItemSkuCode = valItemSkuCode;
                info.Specid = speID;
                info.oldSkuData = valSkuData;
                //入栈
                skuArray.push(info);
            }
        });

        if (res.length > 0) {
            $("#aaa").hide();
            //每个销售属性是否都选中
            var saleSel = true;
            //生存属性值表格
            $("#tblSku thead").empty();
            $("#tblSku tbody").empty();



            var sTblHtml = ""; //html
            var iTotalLineCount = 1;//最大行数

            sTblHtml += "<tr style=\"border: 1px solid gray; background-color:lightgray;\">\n";

            for (var i = 0; i < res.length; i++) {
                sTblHtml += "<th style='text-align:center;vertical-align:middle;'>" + res[i].AttributeName + "</th>\n";

                if ($('input:checked[name=propertyID' + res[i].AttributeID + ']').attr("value") == undefined) {
                    saleSel = false;
                    break;
                }

                //累乘得到最大行数（选中的销售属性）
                iTotalLineCount *= $('input:checked[name=propertyID' + res[i].AttributeID + ']').length;
            }

            sTblHtml += "<th>库存<span style='color:red;'>*</span></th>\n";
            sTblHtml += "<th>售价<span style='color:red;'>*</span></th>\n";
            sTblHtml += "<th>商品条形码</th>\n";
            sTblHtml += "</tr>\n";
            //如果每个销售属性都有选中项
            if (saleSel) {
                //把表头加入
                $("#tblSku thead").append(sTblHtml);
                //然后生成行数据
                sTblHtml = "";
                for (var line = 0; line < iTotalLineCount; line++) {
                    sTblHtml += "<tr id='tblSkuTr" + line + "' idx='" + line + "' style='border:1px solid gray;'>\n";
                    var nowSkuData = "";
                    var propertyIds = "";//属性ID
                    var propertyNames = "";//属性名称
                    var productspecid = "";//规格ID
                    var propertyValueIds = "";//属性值ID

                    var propertyValueNames = "";//属性值名称
                    for (var i = 0; i < res.length; i++) {
                        //当前销售属性中选中的checkbox数组
                        var checkedProps = $('input:checked[name=propertyID' + res[i].AttributeID + ']');
                        //阶乘，求得本销售属性应重复的行数
                        var iSpecLoop = 1;
                        for (var m = i + 1; m < res.length; m++) {
                            //本组以后的其余各组被选中项的笛卡尔积
                            iSpecLoop *= $('input:checked[name=propertyID' + res[m].AttributeID + ']').length;
                        }
                        //合并重复的单元格
                        if (line % iSpecLoop == 0) {
                            sTblHtml += "<td class='form-group' style='text-align:center;vertical-align:middle;' rowspan='" + iSpecLoop + "'>"
                                        + checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("propertyvaluename")
                                        + "</td>\n";
                        }
                        //记录checkbox点击之前的sku数据
                        propertyIds += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("AttributeID") + ",";
                        //propertyIds += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("userpropertyid") + ",";
                        propertyNames += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("Propertyname") + ",";
                        productspecid += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("productspecid") + ",";
                        propertyValueIds += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("value") + ",";
                        //propertyValueIds += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("userpropertyvalueid") + ",";
                        propertyValueNames += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("propertyvaluename") + ",";

                        nowSkuData += checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("AttributeID") + ":"
                                    + checkedProps.eq(Math.floor(line / iSpecLoop) % checkedProps.length).attr("value") + ",";
                    }
                    //删除最后一个逗号
                    nowSkuData = nowSkuData.substr(0, nowSkuData.length - 1);
                    propertyIds = propertyIds.substr(0, propertyIds.length - 1);
                    propertyNames = propertyNames.substr(0, propertyNames.length - 1);
                    productspecid = productspecid.substr(0, productspecid.length - 1);
                    propertyValueIds = propertyValueIds.substr(0, propertyValueIds.length - 1);
                    propertyValueNames = propertyValueNames.substr(0, propertyValueNames.length - 1);



                    //对nowSkuData重新排序
                    //nowSkuData = nowSkuData.split(",").sort().join(",");
                    var valStoreCount = "", valSkuPrice = "", valItemSkuCode = "", specid = "";
                    //新增的时候，sku售价默认等于商城价(避免加载编辑页面并重演点击checkbox事件时，将为空的sku行填入商城价)
                    if ($("#ID").val() == "0") {
                        valSkuPrice = $("#Price").val();
                    }
                    //还原此前录入的SKU数据
                    for (var i = 0; i < skuArray.length; i++) {
                        if (skuArray[i]["oldSkuData"] == nowSkuData) {
                            valStoreCount = skuArray[i]["StoreCount"];
                            valSkuPrice = skuArray[i]["SkuPrice"];
                            valItemSkuCode = skuArray[i]["ItemSkuCode"];
                            specid = skuArray[i]["specid"];
                            break;
                        }
                    }

                    sTblHtml += "<td class='form-group'><input name='StoreCount" + line + "' line='" + line + "' dataname='SkuStoreCount' type='text' ippropertyValueNames='" + propertyValueNames + "' ippropertyValueIds='" + propertyValueIds + "' ippropertyNames='" + propertyNames + "' productspecid='" + productspecid + "' ippropertyIds='" + propertyIds + "' oldSkuData='" + nowSkuData + "' size='10' value='" + valStoreCount + "' class='" + (line == 0 ? "SkuRequired " : "") + "cDigits SkuWhole1' /></td>\n";
                    sTblHtml += "<td class='form-group'><input name='SkuPrice" + line + "' line='" + line + "' dataname='SkuPrice' type='text' size='10' value='" + valSkuPrice + "' class='cNumber SkuPriceRange SkuWhole2" + "' /><input type='hidden' dataname='Specid' name='specid' value='" + specid + "' /></td>\n";
                    sTblHtml += "<td class='form-group'><input name='ItemSkuCode" + line + "' line='" + line + "' dataname='ItemSkuCode' type='text' size='15' value='" + valItemSkuCode + "' />\n";
                    sTblHtml += "</tr>\n";
                }
                $("#tblSku tbody").append(sTblHtml);
            }
            else {
                $("#aaa").show();
            }
        }
    }

    function comptime() {
        var beginTime = $("#PutawayStartTime").val();
        var endTime = $("#PutawayEndTime").val();
        if (beginTime != "" && endTime != "") {
            var beginTimes = beginTime.substring(0, 10).split('-');
            var endTimes = endTime.substring(0, 10).split('-');
            beginTime = beginTimes[1] + '-' + beginTimes[2] + '-' + beginTimes[0] + ' ' + beginTime.substring(10, 19);
            endTime = endTimes[1] + '-' + endTimes[2] + '-' + endTimes[0] + ' ' + endTime.substring(10, 19);
            var a = (Date.parse(endTime) - Date.parse(beginTime)) / 3600 / 1000;
            if (a > 0) {
                return true;
            }
            else {
                return false;
            }
        }
        return true;
    }

    ///获取页面中数据
    var GetProductValue = function () {

        var form = $('#formItem');
        if (form.validate().form()) {
            var formData = form.serializeObject();
            formData.MallID = $('#MallID').val();
            formData.ShopID = $('#ShopID').val();
            formData.ProductTypeID = $('#ProductTypeID').val();
            formData.BrandID = 0;
            //是否限购
            formData.HasQtyLimit = false;
            if ($("#ckbHasQtyLimit").is(':checked') == true) {
                formData.HasQtyLimit = true;
            }
            //是否需要预约
            formData.IsNeedBooking = false;
            if ($('#chkIsNeedBooking').is(":checked") == true) {
                formData.IsNeedBooking = true;
            }
            //是否支持退款
            formData.IsAllowRefund = false;
            if ($('#ckbIsAllowRefund').is(":checked") == true) {
                formData.IsAllowRefund = true;
            }
            formData.RefundDays = $('#RefundDays').val();
            formData.PutawayStartTime = $("#PutawayStartTime").val();
            formData.PutawayEndTime = $("#PutawayEndTime").val();
            var CustomerCategoryIDList = "";
            var falg1 = 0;
            $("input[name='CustomerCategoryID']:checkbox").each(function () {
                if ($(this).attr("checked")) {
                    falg1 += 1;
                    if (CustomerCategoryIDList == "") {
                        CustomerCategoryIDList = $(this).val();
                    } else {
                        CustomerCategoryIDList += "," + $(this).val();
                    }
                }
            })
            if (comptime() == false) {
                window.alert('自动下线时间必须大于自动上线时间');
                return;
            }
            if (falg1 == 0) {
                alert("商品分组不能为空");
                return;
            }

            if ($('#Code').val() == "") {
                alert("商品编码不能为空");
                return;
            }
            if ($('#Name').val() == "") {
                alert("商品名称不能为空");
                return;
            }
            //if ($("#BrandID").val() == "") {
            //    alert("商品品牌不能为空");
            //    return;
            //}

            var speIndex = 0;
            if ($('#tbodyProp').children("tr").length > 1) {
                $('input[dataname=SkuStoreCount]').each(function (i) {
                    speIndex++;
                });
            }

            if ($('#Photo1').val() == "" && $('#Photo2').val() == "" && $('#Photo3').val() == "" && $('#Photo4').val() == "" && $('#Photo5').val() == "") {
                alert("商品至少有一张图");
                return;
            }

            if ($('#Content').val() == "") {
                alert("商品简介不能为空");
                return;
            }

            if ($('#Content').val().indexOf('src="data:image') >= 0) {
                alert("商品简介不能包含粘贴的图片");
                return;
            }


            formData.Desc = $('#Content').val();
            var falg = 0;
            $("input[name='DeliverType']:checkbox").each(function () {
                if ($(this).attr("checked")) {
                    falg += 1;
                }
            })
            if (falg == 0) {

                alert("运送方式不能为空");
                return;
            }

            if ($("#deliverTemplateIDDiv").is(":hidden") == false) {
                if ($('#DeliverTemplateID').val() == "") {
                    alert("运费模版不能为空")
                    return;
                }
            }

            App.blockUI(form, false);

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formData)) + GetSaleOrNoSaleValue() + getPhotoListData() + "&desc=123&mapList=" + CustomerCategoryIDList,
                url: "/Product/ShopProductDoEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            $('#ID').val(res.err);
                            App.unblockUI(form);
                            App.showTips("编辑成功！", 1500, function () {
                            });
                            if ($("#u").val() == "1") {
                                window.location.href = "/MallProduct?mallID=" + $('#MallID').val();
                            }
                            else {
                                window.location.href = "/Product/ProductList?shopID=" + $('#ShopID').val();
                            }
                        }
                        else {
                            App.unblockUI(form);
                            App.showTips(res.err, 2500);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(form);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //下移
    var GoNext = function (i) {
        if (i <= 5) {
            var currentSelImg = $('#imgPhoto' + i).attr("src");
            //$("#imgPhoto1").attr("src", $("#imgPhoto1").attr("defaultSrc"));
            var currentSelPho = $('#Photo' + i).val();
            var next = i + 1;
            $('#imgPhoto' + i).attr("src", ($('#imgPhoto' + next).attr("src")));
            $('#Photo' + i).val($('#Photo' + next).val());
            $('#imgPhoto' + next).attr("src", currentSelImg);
            $('#Photo' + next).val(currentSelPho);
        }
    }

    var GoBack = function (i) {
        if (i > 1) {
            var currentSelImg = $('#imgPhoto' + i).attr("src");
            //$("#imgPhoto1").attr("src", $("#imgPhoto1").attr("defaultSrc"));
            var currentSelPho = $('#Photo' + i).val();
            var back = i - 1;
            $('#imgPhoto' + i).attr("src", ($('#imgPhoto' + back).attr("src")));
            $('#Photo' + i).val($('#Photo' + back).val());
            $('#imgPhoto' + back).attr("src", currentSelImg);
            $('#Photo' + back).val(currentSelPho);
        }
    }

    //获取销售属性与非销售属性选择的值
    var GetSaleOrNoSaleValue = function () {
        var returnStr = "";
        var chkArray = [];//属性
        var valueArray = [];//属性值
        var specArray = [];//规格
        //销售属性与非销售属性选择的值
        $('option:selected[flag=selItemProp],input:checked[flag=chkItemProp],input:checked[flag=chkItemSpec]').each(function (i) {
            var info = {};
            info.ProductTypePropertyID = $(this).attr("PropertyID");//属性ID
            info.Name = $(this).attr("PropertyName");//属性名称
            var declare = true;
            chkArray.forEach(function (s) {
                if (s.ProductTypePropertyID == info.ProductTypePropertyID) {
                    declare = false;
                }
            });
            if (declare) {
                chkArray.push(info);
            }
        });
        $('option:selected[flag=selItemProp],input:checked[flag=chkItemProp],input:checked[flag=chkItemSpec]').each(function (i) {
            var info = {};
            info.ID = $(this).attr("productpropertyid");//ID  
            info.ProductPropertyID = $(this).attr("userpropertyid");
            info.ProductTypePropertyID = $(this).attr("PropertyID");//属性ID
            info.ProductPropertyName = $(this).attr("PropertyName");// 属性名称
            info.Name = $(this).attr("propertyvaluename");//属性值名称
            info.ProductTypePropertyValueID = $(this).attr("value") == "" ? "0" : $(this).attr("value");//属性值ID
            info.IsSale = $(this).attr("propertyvalueissale");//是否销售属性
            info.IsColor = $(this).attr("propertyvalueiscolor");//是否颜色
            info.Value = $(this).attr("value") == "" ? "0" : $(this).attr("value");//属性值ID


            valueArray.push(info);
        });

        $('input[dataname=SkuStoreCount]').each(function (i) {
            var valStoreCount, valSkuPrice, valSkuData, valItemSkuCode, valpropertyIds, valpropertyNames, valpropertyValueIds, valpropertyValueNames, productspecIDs;
            valStoreCount = $(this).val();
            valSkuPrice = $('input[dataname=SkuPrice]').eq(i).val();
            valSkuData = $(this).attr("oldSkuData");
            valpropertyIds = $(this).attr("ippropertyIds");
            //productspecIDs = $(this).attr("productspecid");
            valpropertyNames = $(this).attr("ippropertyNames");
            valpropertyValueIds = $(this).attr("ippropertyValueIds");
            valpropertyValueNames = $(this).attr("ippropertyValueNames");
            valItemSkuCode = $('input[dataname=ItemSkuCode]').eq(i).val();
            productspecIDs = $('input[dataname=specid]').eq(i).val();
            // valItemSkuName = $('input[dataname=ItemSkuCodeKu]').eq(i).val();

            //只提交录入了数据的sku行
            if (valStoreCount >= 0 && valSkuPrice > 0) {
                //新增该sku项
                var info = {};
                info.ID = productspecIDs == "" ? 0 : productspecIDs;
                info.StoreCount = valStoreCount;
                info.SkuPrice = valSkuPrice;
                info.Code = valItemSkuCode;

                info.BasePropertyIds = valpropertyIds;
                info.PropertyNames = valpropertyNames;
                info.BasePropertyValueIds = valpropertyValueIds;
                info.PropertyValueNames = valpropertyValueNames;

                //入栈
                specArray.push(info);
            }
        });

        returnStr = "&chkArrayData=" + encodeURIComponent(JSON.stringify(chkArray)) + "&valueArrayData=" + encodeURIComponent(JSON.stringify(valueArray))
                   + "&specArrayData=" + encodeURIComponent(JSON.stringify(specArray));

        return returnStr;
    }
    //获取图片列表
    var getPhotoListData = function () {
        var photoListData = "";
        var dataArray = [];
        var rank = 1;
        for (var i = 1; i <= 5; i++) {
            var info = {};
            info.Rank = rank;
            info.ID = $("#" + "Photo" + i).attr("picid") == "" ? rank : $("#" + "Photo" + i).attr("picid");
            info.Url = $("#" + "Photo" + i).attr("value");
            info.Width = $("#" + "Photo" + i).attr("pwidth");
            info.Height = $("#" + "Photo" + i).attr("pheight");
            info.IsDefault = false;
            if (dataArray.length == 0) {
                info.IsDefault = true;
            }
            if (info.Url != "") {
                dataArray.push(info);
                rank = rank + 1;
            }
        }
        console.log(dataArray);
        photoListData = "&photoListData=" + encodeURIComponent(JSON.stringify(dataArray));
        return photoListData;
    }

    //是否限购
    var HasQtyLimitDiv = function () {
        if ($("#ckbHasQtyLimit").is(':checked') == true) {
            $('#DivQtyLimit').show();
        } else {
            $('#DivQtyLimit').hide();
            $('#QtyLimit').val(0);
        }
    }

    var IsAllowRefundDiv = function () {
        if ($("#ckbIsAllowRefund").is(':checked') == true) {
            $('#DivIsAllow').show();
        } else {
            $('#DivIsAllow').hide();
            $('#RefundDays').val(0);
        }
    }


    //处理上传
    var handleUploadify = function () {
        var folder = "mc";

        //图片宽高限制
        var maxWidth = 640;
        var maxHeight = 640;
        var maxSize = 1024 * 1024 * 4;
        var strSize = "4M";

        App.uploadifive("Photo1Uploadify", "上传", 56, 25, "divQueueForUploadify1", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > maxWidth || ph > maxHeight) {
                            window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                            return false;
                        }
                        if (resJSON.fileSize > maxSize) {
                            window.alert("图片大小必须小于" + strSize);
                            return false;
                        }
                        $("#imgPhoto1").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo1").val(folder + "/" + resJSON.filePath);
                        $("#Photo1").attr("pwidth", pw);
                        $("#Photo1").attr("pheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $("#btnRemovePhoto1").bind("click", function () {
            //imgPhotoForTop  PhotoForTop
            $("#imgPhoto1").attr("src", $("#imgPhoto1").attr("defaultSrc"));
            $("#Photo1").val("");
        });

        App.uploadifive("Photo2Uploadify", "上传", 56, 25, "divQueueForUploadify2", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > maxWidth || ph > maxHeight) {
                            window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                            return false;
                        }
                        if (resJSON.fileSize > maxSize) {
                            window.alert("图片大小必须小于" + strSize);
                            return false;
                        }
                        $("#imgPhoto2").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo2").val(folder + "/" + resJSON.filePath);
                        $("#Photo2").attr("pwidth", pw);
                        $("#Photo2").attr("pheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $("#btnRemovePhoto2").bind("click", function () {
            //imgPhotoForTop  PhotoForTop
            $("#imgPhoto2").attr("src", $("#imgPhoto2").attr("defaultSrc"));
            $("#Photo2").val("");
        });

        App.uploadifive("Photo3Uploadify", "上传", 56, 25, "divQueueForUploadify3", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > maxWidth || ph > maxHeight) {
                            window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                            return false;
                        }
                        if (resJSON.fileSize > maxSize) {
                            window.alert("图片大小必须小于" + strSize);
                            return false;
                        }
                        $("#imgPhoto3").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo3").val(folder + "/" + resJSON.filePath);
                        $("#Photo3").attr("pwidth", pw);
                        $("#Photo3").attr("pheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $("#btnRemovePhoto3").bind("click", function () {
            //imgPhotoForTop  PhotoForTop
            $("#imgPhoto3").attr("src", $("#imgPhoto3").attr("defaultSrc"));
            $("#Photo3").val("");
        });

        App.uploadifive("Photo4Uploadify", "上传", 56, 25, "divQueueForUploadify4", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > maxWidth || ph > maxHeight) {
                            window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                            return false;
                        }
                        if (resJSON.fileSize > maxSize) {
                            window.alert("图片大小必须小于" + strSize);
                            return false;
                        }
                        $("#imgPhoto4").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo4").val(folder + "/" + resJSON.filePath);
                        $("#Photo4").attr("pwidth", pw);
                        $("#Photo4").attr("pheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $("#btnRemovePhoto4").bind("click", function () {
            //imgPhotoForTop  PhotoForTop
            $("#imgPhoto4").attr("src", $("#imgPhoto4").attr("defaultSrc"));
            $("#Photo4").val("");
        });

        App.uploadifive("Photo5Uploadify", "上传", 56, 25, "divQueueForUploadify5", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > maxWidth || ph > maxHeight) {
                            window.alert("图片尺寸不能大于" + maxWidth + "*" + maxHeight + "。");
                            return false;
                        }
                        if (resJSON.fileSize > maxSize) {
                            window.alert("图片大小必须小于" + strSize);
                            return false;
                        }
                        $("#imgPhoto5").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo5").val(folder + "/" + resJSON.filePath);
                        $("#Photo5").attr("pwidth", pw);
                        $("#Photo5").attr("pheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $("#btnRemovePhoto5").bind("click", function () {
            //imgPhotoForTop  PhotoForTop
            $("#imgPhoto5").attr("src", $("#imgPhoto5").attr("defaultSrc"));
            $("#Photo5").val("");
        });
    }

    var checkBoxChecked = function (obj, value) {
        if (value == 2) {
            if (obj.checked == true) {
                $("#deliverTemplateIDDiv").show();
            } else {
                $("#deliverTemplateIDDiv").hide();
            }
        }
    }

    var handleForm = function () {
        $('#PutawayStartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0,
            format: 'yyyy-mm-dd hh:ii:00'
        });

        $('#PutawayEndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0,
            format: 'yyyy-mm-dd hh:ii:00'
        });

        handleUploadify();

        $('#ckbIsAllowRefund').on('switchChange.bootstrapSwitch', function (event, state) {
            IsAllowRefundDiv();
        });

        $('#ckbHasQtyLimit').on('switchChange.bootstrapSwitch', function (event, state) {
            HasQtyLimitDiv();
        });


        $('#btnSave').click(function () {
            GetProductValue();
        });

        HasQtyLimitDiv();
        IsAllowRefundDiv();
    }

    return {
        init: function () {
            handleForm();
            window.setSaleTable = setSaleTable;
            window.GoNext = GoNext;
            window.GoBack = GoBack;
            window.checkBoxChecked = checkBoxChecked;
        }
    };

}();