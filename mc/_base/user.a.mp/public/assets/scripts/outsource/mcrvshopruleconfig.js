var Edit = function () {
    var form = $('#formConfig');
    var form1 = $('#formShopItem');
    var indexNum = 100;
    var divTableItem = "";
    //新增、编辑
    var postData = function () {
        var pageContent = $('#formConfig');

        if (form.validate().form()) {
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            formData.IsParticipateBonus = $("#IsParticipateBonus").is(':checked');
            formData.IsSerialNumRemoveDuplicate = $("#IsSerialNumRemoveDuplicate").is(':checked');
            var shopCanBonusReceiptData = [];
            var shopNoBonusReceiptData = [];
            var shopTicketGuideData = [];
            $("#divShopCanBonusReceiptItems table tbody tr[name='yesData']").each(function () {
                shopCanBonusReceiptData.push({
                    Thumbnail: $(this).attr("data-Thumbnail"),
                    TemplateNumber: $(this).attr("data-TemplateNumber")
                });
            });

            $("#divShopNoBonusReceiptItems table tbody tr[name='yesData']").each(function () {
                shopNoBonusReceiptData.push({
                    Thumbnail: $(this).attr("data-Thumbnail"),
                    TemplateNumber: $(this).attr("data-TemplateNumber")
                });
            });
            $("#divShopTicketGuideItems table tbody tr[name='yesData']").each(function () {
                shopTicketGuideData.push({
                    Thumbnail: $(this).attr("data-Thumbnail"),
                    ShopTicketGuideRemark: $(this).attr("data-TemplateNumber")
                });
            });
            formData.ShopCanBonusReceiptList = shopCanBonusReceiptData;
            formData.ShopNoBonusReceiptList = shopNoBonusReceiptData;
            formData.ShopTicketGuideList = shopTicketGuideData;
            console.log(formData);

            $.ajax({
                type: "POST",
                data: "&postData=" + encodeURIComponent(JSON.stringify(formData)),
                url: "/api/user/OutSource/DoMcRVShopRuleConfig",
                success: function (res) {
                    if (res.success == true) {
                        App.showTips("提交成功！", 3000, function () {
                            App.unblockUI(pageContent);
                            window.location.reload();
                        });
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        }
    }

    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        var error1 = $('.alert-danger', form1);
        var success1 = $('.alert-success', form1);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                MallID: {
                    required: true
                },
                ShopID: {
                    required: true
                }
            },

            messages: {
                MallID: {
                    required: "请选择项目"
                },
                ShopID: {
                    required: "请选择商户"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                TemplateNumber: {
                    checkTemplateNumber: true
                }
            },

            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success1.hide();
                error1.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success1.show();
                error1.hide();
            }
        });
        $("#NoMoreLimitAmonut").inputmask("decimal", { digits: 2, allowMinus: false });
        $("#NoMoreLimitAmonut").rules("add", { min: 0.01, messages: { min: "输入值必须大于0" } });
        $("#SerialNumLimit").rules("add", { rang: "#SerialNumLimit", messages: { rang: "输入值必须在1-50之间的整数" } });
        $("#MoreLimitAmonut").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#MoreLimitAmonut').rules("add", { gt: "#NoMoreLimitAmonut", messages: { gt: "不低于前项设定值" } });
        $("#MoreLimitAmonut").rules("add", { min: 0.01, messages: { min: "输入值必须大于0" } });

        $.validator.methods.gt = function (value, element, param) {
            var prev = $(param).val();
            if (!value || value == "" || !prev || prev == "")
                return true;
            return parseFloat(value) >= parseFloat(prev);
        };
        $.validator.methods.rang = function (value, element, param) {
            var prev = $(param).val();
            var min = 1;
            var max = 50;
            var checkNumber = /^[1-9]\d*$/;
            if (!value || value == "" || !prev || prev == "")
                return true;
            return checkNumber.test(value) && parseFloat(value) >= parseFloat(min) && parseFloat(value) <= max;
        };
        $.validator.addMethod("checkTemplateNumber", function (value, element, params) {
            var checkTemplateNumber = /^[A-Za-z0-9]+$/;
            return this.optional(element) || (checkTemplateNumber.test(value));
        }, "模版编号必须是字母或数字！");
        //通过
        $('#btnSave').click(function () {
            postData();
        });

        //查询MallID下的商户
        $("#MallID").change(function () {
            var postData = {
                mallId: $(this).val()
            };
            $.ajax({
                type: "POST",
                async: false,
                data: postData,
                url: "/api/user/OutSource/GetShopListByMallID",
                success: function (res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.shops, function (i, item) {
                            optionStr += "<option value='" + item.ID + "'>" + item.Name + "(" + item.ID + ") </option>";
                        });

                        $("#ShopID").html(optionStr);
                    }
                }
            });

            $.ajax({
                type: "POST",
                async: false,
                data: postData,
                url: "/api/user/OutSource/GetRVMallRuleConfig",
                success: function (res) {
                    if (res != null && res != "") {
                        var bonusTicketTypeDefinition = res.data.BonusTicketTypeDefinition;
                        var includedBonusAmountTypeDefinition = res.data.IncludedBonusAmountTypeDefinition;
                        $("#BonusTicketTypeDefinition").html(res.data.BonusTicketTypeDefinition);
                        $("#IncludedBonusAmountTypeDefinition").html(res.data.IncludedBonusAmountTypeDefinition);
                        $("#ConsumeAmountDefinition").html(res.data.ConsumeAmountDefinition);
                        $("#ConsumeTimeDefinition").html(res.data.ConsumeTimeDefinition);
                        $("#SerialNumberDefinition").html(res.data.SerialNumberDefinition);
                        $("#BonusRuleGuideDefinition").html((bonusTicketTypeDefinition == null ? "" : bonusTicketTypeDefinition) + "\r" + (includedBonusAmountTypeDefinition == null ? "" : includedBonusAmountTypeDefinition));
                    }
                }
            });
        });

        //删除图片
        $('#btnRemoveImgThumbnail').click(function () {
            $("#showThumbnail").attr("src", $("#showThumbnail").attr("defaultSrc"));
            $("#ImgThumbnail").val('');
        });

        //切换类型
        $('#NoMoreShopBonusType').change(function () {
            if ($('#NoMoreShopBonusType').val() == 4)
                $("#NoMoreLimitAmonutDesc_box").css("display", "block");
            else {
                $("#NoMoreLimitAmonutDesc_box").css("display", "none");
                $("#NoMoreLimitAmonutDesc").val("");
            }
        });
        $('#MoreShopBonusType').change(function () {
            if ($('#MoreShopBonusType').val() == 4)
                $("#MoreLimitAmonutDesc_box").css("display", "block");
            else {
                $("#MoreLimitAmonutDesc_box").css("display", "none");
                $("#MoreLimitAmonutDesc").val("");
            }
        });
        $('#ShopBonusType').change(function () {
            var shopBonusType = $('#ShopBonusType').val();
            if (shopBonusType == 4 || shopBonusType == 5 || shopBonusType == 6 || shopBonusType == 7)
                $("#ShopBonusType_box").css("display", "none");
            else {
                $("#ShopBonusType_box").css("display", "block");
            }
        });
        $('#BonusTicketTypeDefinition').change(function () {
            $("#tip_BonusTicketType").css("display", "block");
        });
        $('#IncludedBonusAmountTypeDefinition').change(function () {
            $("#tip_IncludedBonusAmountType").css("display", "block");
        });
    };
    //启用禁用(1启用，0禁用)
    var updateStatusTemplate = function (templateId, status) {
        $('#divStatusConfirm').modal('show');
        $("#btnStatusConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                templateId: templateId,
                status: status
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/UpdateStatusOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "操作成功！" : res.mess || res.Message);
                    window.location.reload()
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    };
    //删除模版
    var removeTemplate = function (templateId) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                templateId: templateId
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/RemoveOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "删除成功！" : res.Message);
                    window.location.reload()
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('删除失败，请重试!');
                }
            });
        }));
    };
    //上传初始化
    var handleUploadify = function () {
        //var folder = "mc";
        App.uploadifive("imgThumbnailUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw > 500 || ph > 500) {
                        //    var tips = MpTools.getUploadPhotoTips(11, 500, 500, 4, true);
                        //    window.alert(tips);
                        //    return false;
                        //}
                        $("#showThumbnail").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#ImgThumbnail").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    //////////////////////////////  Start Function //////////////////////////////
    //添加列表项
    function addItem(obj) {
        divTableItem = obj;
        var itemCount = $("#" + obj + " table tbody tr[name='yesData']").length;
        if (itemCount >= 5) {
            App.showTips("操作已取消，最多支持添加5个商户小票，无法再添加！");
            return;
        }

        ///置空
        $("#TitleName").text("新增商户小票");
        if (divTableItem == 'divShopTicketGuideItems') {
            $("#TemplateNumberTitle").text("备注:");
            $("#TemplateNumber").rules("remove");
        } else {
            $("#TemplateNumberTitle").text("模版编号:");
            $("#TemplateNumber").rules("add", { checkTemplateNumber: true });
        }
        $("#showThumbnail").attr("src", $("#showThumbnail").attr("defaultSrc"));
        $("#ImgThumbnail").val('');
        $("#ItemNum").val("");
        $("#TemplateNumber").val("");

        $("#divShopItem").modal("show");
        $("#TemplateNumber").removeAttr("readonly");
    }

    //确认增加或修改列表项
    function confirmItem() {
        if (form1.validate().form()) {
            if ($("#ImgThumbnail").val().trim() == "" || $("#ImgThumbnail").val().trim() == undefined) {
                App.showTips("请上传缩略图！");
                return;
            }
            //删除“无数据”行
            if ($("#" + divTableItem + " table tbody tr.nodata").length > 0) {
                $("#" + divTableItem + " table tbody tr.nodata").remove();
            }

            var item = {};
            item.Thumbnail = $("#ImgThumbnail").val().trim();
            item.ImgThumbnail = $("#showThumbnail").attr("src");
            item.TemplateNumber = $("#TemplateNumber").val().trim();
            item.DivItem = divTableItem;
            //列表展现
            if ($("#ItemNum").val() == "") {//添加
                var num = $("#" + divTableItem + " table tbody tr[name='yesData']").length;
                var template = $("#ShopBonusReceiptTemplate").html();
                var html = new EJS({ text: template }).render({ data: item, num: num == 0 ? 1 : num + 1 });
                $("#" + divTableItem + " table tbody").append(html);

                reflashItems(divTableItem);
            }
            else {//编辑
                var trIndex = $("#ItemNum").val() - 1;
                var editTR = $("#" + divTableItem + " table tbody tr")[trIndex];
                $($(editTR).find("td:eq(1) img")).attr("src", item.ImgThumbnail);
                $($(editTR).find("td")[2]).text(item.TemplateNumber);
                $(editTR).attr("data-ImgThumbnail", item.ImgThumbnail);
                $(editTR).attr("data-Thumbnail", item.Thumbnail);
                $(editTR).attr("data-TemplateNumber", item.TemplateNumber);
            }

            $("#divShopItem").modal("hide");
        }
    }

    //编辑列表项
    function editItem(obj, divItems) {
        divTableItem = divItems;
        $("#TitleName").text("编辑商户小票");
        if (divTableItem == 'divShopTicketGuideItems') {
            $("#TemplateNumberTitle").text("备注:");
            $("#TemplateNumber").rules("remove");
        } else {
            $("#TemplateNumberTitle").text("模版编号:");
            $("#TemplateNumber").rules("add", { checkTemplateNumber: true });
        }
        var thumbnail = $(obj).closest("tr").attr("data-Thumbnail");
        var templateNumber = $(obj).closest("tr").attr("data-TemplateNumber");
        var imgThumbnail = $(obj).closest("tr").attr("data-ImgThumbnail");
        var num = $(obj).closest("tr").attr("data-Num");

        $("#ItemNum").val(num);
        $("#TemplateNumber").val(templateNumber);
        $("#ImgThumbnail").val(thumbnail);
        $("#showThumbnail").attr("src", imgThumbnail);
        $("#divShopItem").modal("show");
        if (templateNumber == "001" && divTableItem == "divShopCanBonusReceiptItems" && num == 1)
            $("#TemplateNumber").attr("readonly", "readonly");
        else
            $("#TemplateNumber").removeAttr("readonly");
    }

    //删除列表项
    function delItem(obj, divItems) {
        $(obj).closest("tr").remove();
        var dataTr = $("#" + divItems + " table tbody");
        if ($(dataTr).find("tr[name='yesData']").length == 0) {
            var str = "<tr class='nodata'><td colspan='5' style='text-align: center;'>暂无数据</td></tr>";
            dataTr.append(str);
        }
        reflashItems(divItems);
    }

    //移动、删除时重新展现列表项
    function reflashItems(obj) {
        //展现列表项
        //$("#divFuncItems table tbody").empty();
        var dataTr = $("#" + obj + " table tbody tr[name='yesData']");
        var num = 1;
        if (dataTr.length > 0) {

            $(dataTr).each(function () {
                $(this).find("td:eq(0)").text(num);
                $(this).attr("data-Num", num);
                $(this).find("td:eq(3) a").attr("disabled", false);
                num++;
            });
            $("#" + obj + " tr:eq(1) td:eq(3) a:eq(0)").attr("disabled", true);//第一行不允许上移
            //$("#" + obj + " tr:eq(2) td:eq(3) a:eq(0)").attr("disabled", true);//第一行不允许上移
            $("#" + obj + " tr:last td:eq(3) a:eq(1)").attr("disabled", true);//最后一行不允许下移
        }
    }

    //向上
    function moveUpItem(obj, divItems) {
        var $tr = $(obj).closest("tr");
        if ($tr.index() != 0 && $tr.index() != 1) {
            $tr.prev().before($tr);
        }

        reflashItems(divItems);
    }

    //向下
    function moveDownItem(obj, divItems) {
        var trLength = $(obj).closest("tbody").find("tr").length;
        var $tr = $(obj).parents("tr");
        if ($tr.index() != trLength - 1) {
            $tr.next().after($tr);
        }

        reflashItems(divItems);
    }
    //向上
    function moveTicketUpItem(obj, divItems) {
        var $tr = $(obj).closest("tr");
        if ($tr.index() != 0) {
            $tr.prev().before($tr);
        }
        reflashItems(divItems);
    }


    //////////////////////////////  End Function //////////////////////////////

    return {
        init: function () {
                        App.init()
            form = $('#formConfig');
            form1 = $('#formShopItem');
            handleEdit();
            handleUploadify();
            reflashItems('divShopCanBonusReceiptItems');
            reflashItems('divShopNoBonusReceiptItems');
            window.updateStatusTemplate = updateStatusTemplate;
            window.removeTemplate = removeTemplate;
        },
        addItem: addItem,
        confirmItem: confirmItem,
        reflashItems: reflashItems,
        editItem: editItem,
        delItem: delItem,
        moveUpItem: moveUpItem,
        moveDownItem: moveDownItem,
        moveTicketUpItem: moveTicketUpItem
    };
}();