var Edit = function () {
    var form = $('#formConfig');
    var formShopSample = $('#formShopSample');
    var indexNum = 100;
    var shopIndexNum = 100;
    var currentDate = $("#CurrentDate").val() + " ";
    var surfix = ":00";
    //新增、编辑
    var postData = function () {
        var pageContent = $('#formConfig');

        if (form.validate().form()) {
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            formData.IsInvoiceAutomaticPass = $("#IsInvoiceAutomaticPass").is(':checked');
            formData.IsPrevSelectShop = $("#IsPrevSelectShop").is(':checked');
            formData.IsSupplementVoucherPic = $("#IsSupplementVoucherPic").is(':checked');
            formData.IsOpenSuboptimalConfidence = $("#IsOpenSuboptimalConfidence").is(':checked');
            formData.IsOpenApportionTimes = $("#IsOpenApportionTimes").is(':checked');
            formData.IsSkipConfirmPage = $("#IsSkipConfirmPage").is(':checked');
            formData.ShopSampleReVerifyConfigList = shopSampleConfigList;
            var apportionStartTime = currentDate + "00:00" + surfix;
            if (!isNullOrEmpty(formData.ApportionStartTime)) {
                apportionStartTime = currentDate + formData.ApportionStartTime + surfix;
            }
            formData.ApportionStartTime = apportionStartTime;
            var apportionEndTime = currentDate + "00:00" + surfix;
            if (!isNullOrEmpty(formData.ApportionEndTime)) {
                apportionEndTime = currentDate + formData.ApportionEndTime + surfix;
            }
            formData.ApportionEndTime = apportionEndTime;
            var replyTypeList = [];
            var quickReplyData = [];
            var errReplyType = "";
            $.each($('#divBaseQuickReplyList table tbody tr[name="yesdata"]'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var td = $(value).find("td:eq(2)");

                    var replyContent = "";
                    if (td.find("input").val() == undefined && td.text() != undefined && td.text() != "") {
                        replyContent = td.text();
                    } else {
                        replyContent = td.find("input").val().trim();
                    }
                    var replyType = $(value).find("td:eq(0)").text();
                    if ($.inArray(replyType, replyTypeList) >= 0) {
                        errReplyType = '驳回原因重复，重复驳回原因为：' + replyType;
                        return;
                    } else {
                        replyTypeList.push(replyType);
                    }

                    quickReplyData.push({
                        ID: $(value).attr("data-ID"),
                        MallID: $("#MallID").val(),
                        IsBase: true,
                        ReplyType: $(value).find("td:eq(0)").text(),
                        ReplyMaxType: $(value).find("td:eq(1)").attr("data-ReplyMaxType"),
                        ReplyContent: replyContent
                    });
                }
            });

            $.each($('#divQuickReplyList table tbody tr[name="yesdata"]'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var td = $(value).find("td:eq(0)");
                    var td2 = $(value).find("td:eq(2)");
                    var replyType = "";
                    if (td.find("input").val() == undefined && td.text() != undefined && td.text() != "") {
                        replyType = td.text();
                    } else {
                        replyType = td.find("input").val().trim();
                    }

                    var replyContent = "";
                    if (td2.find("input").val() == undefined && td2.text() != undefined && td2.text() != "") {
                        replyContent = td2.text();
                    } else {
                        replyContent = td2.find("input").val().trim();
                    }

                    if ($.inArray(replyType, replyTypeList) >= 0) {
                        errReplyType = '驳回原因重复，重复驳回原因为：' + replyType;
                        return;
                    } else {
                        replyTypeList.push(replyType);
                    }

                    quickReplyData.push({
                        ID: $(value).attr("data-ID") == undefined || $(value).attr("data-ID") == "" ? "0" : $(value).attr("data-ID"),
                        MallID: $("#MallID").val(),
                        IsBase: false,
                        ReplyType: replyType,
                        ReplyMaxType: $(value).find("td:eq(1)").attr("data-ReplyMaxType"),
                        ReplyContent: replyContent
                    });
                }
            });

            if (errReplyType != "") {
                App.showTips(errReplyType, 3000);
                App.unblockUI(pageContent);
                return;
            }

            $.ajax({
                type: "POST",
                data: "&postData=" + encodeURIComponent(JSON.stringify(formData)) + "&quickReplyData=" + encodeURIComponent(JSON.stringify(quickReplyData)),
                url: "/api/user/OutSource/DoMcRVMallRuleConfig",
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

    var addQuickReply = function () {
        $("#divQuickReplyList tbody tr[name='nodata']").remove();
        var newRowID = indexNum = indexNum + 1;// $('#divQuickReplyList tbody tr').length;
        var replyType_newRowID = "ReplyType_" + newRowID;
        var replyMaxType_newRowID = "ReplyMaxType_" + newRowID;
        var replyContent_newRowID = "ReplyContent_" + newRowID;
        var html = "<tr name='yesdata'><td><div class='form-group col-md-12'><input type='text' name='" + replyType_newRowID + "'"
            + "class='form-control' ></div ></td ><td data-ReplyMaxType='4'><div class='form-group col-md-12'><select class='form-control select' name='" + replyMaxType_newRowID + "'"
            + "> <option value='4'>Ⅳ-业务规则</option><option value='1'>Ⅰ-不可积分票类型</option><option value='2'>Ⅱ-非项目单据</option><option value='3'>Ⅲ-拍摄问题</option></select ></div ></td > <td><div class='form-group col-md-12'><input type='text' name='" + replyContent_newRowID + "'"
            + "class='form-control' ></div ></td > <td><a class='btn btn-sm green' name='doEditData' onclick='doEditData(this)' style='display: none;'>编辑</a>"
            + "<a class='btn btn-sm green' name='doSaveData' onclick ='doSaveData(this)' > 保存</a> "
            + "<a class='btn btn-sm green' name='doDelData' onclick ='doDelData(this)' > 删除</a></td></tr> ";

        $('#divQuickReplyList tbody').append(html);
        var addtr = $('#divQuickReplyList tbody').find("tr[name='yesdata']:last");
        //初始化验证
        validReplyType($(addtr).find("td:eq(0)").find("[name='" + replyType_newRowID + "']"));
        validReplyContent($(addtr).find("td:eq(2)").find("[name='" + replyContent_newRowID + "']"));
        $(addtr).find("td:eq(0)").find("input").blur();
        $(addtr).find("td:eq(2)").find("input").blur();
        //绑定回复类型change事件
        $("select[name='" + replyMaxType_newRowID + "']").change(function () {
            $(addtr).find("td:eq(1)").attr("data-ReplyMaxType", $(this).val());
        });
    }

    ///添加商户抽样比例配置
    var addShopSampleConfig = function (shopID, shopName, shopSampleProprotion) {
        if ($("#ShopSampleConfigTable tbody tr[name='yesdata']").length >= 20) {
            App.showTips("最多添加20个商户特殊抽样比例配置");
            return false;
        }

        var newRowID = shopIndexNum = shopIndexNum + 1;
        var showShopDiv_newRowID = "ShowShopDiv_" + newRowID;
        var shopIDSample_newRowID = "ShopSample_" + newRowID;
        var shopNameSample_newRowID = "ShopNameSample_" + newRowID;
        var shopSampleProprotion_newRowID = "ShopSampleProprotion_" + newRowID;

        //var html = "<tr name='yesdata'><td style='width: 33.333%;'><div id='" + showShopDiv_newRowID + "'><input type='hidden' id='" + shopIDSample_newRowID + "' name='ShopIDSample' value='" + shopID + "' class='form-control select2' style='width:200px;'/>"
        //    + "<input id='" + shopNameSample_newRowID + "' name='ShopNameSample' class='form-control' type='hidden' value='" + shopName + "' /></div></td><td style='width: 33.333%;'><label class='control-label inline'>1/</label><input type='text' name='ShopSampleProprotion' id='" + shopSampleProprotion_newRowID + "'"
        //    + "class='form-control' min='0' max='100' data-inputmask='&apos;rightAlign&apos;:false' maxlength='3' value='" + shopSampleProprotion + "' style='display: inline-block;width: 120px;'></td><td style='width: 33.333%;'><a class='btn btn-sm green' name='doDelData' onclick ='doDelShopSampleConfig(this)' > 删除</a></td></tr> ";

        var html = "<tr name='yesdata'><td style='width: 33.333%;'><div id='" + showShopDiv_newRowID + "'><input type='hidden' id='" + shopIDSample_newRowID + "' name='ShopIDSample' value='" + shopID + "' class='form-control select2' style='width:200px;'/>"
            + "<input id='" + shopNameSample_newRowID + "' name='ShopNameSample' class='form-control' type='hidden' value='" + shopName + "' /></div></td><td style='width: 33.333%;'><div class='form-group'><label class='control-label inline'>1/</label><input type='text' name='" + shopSampleProprotion_newRowID + "' id='" + shopSampleProprotion_newRowID + "'"
            + "class='form-control' min='0' max='100' data-inputmask='&apos;rightAlign&apos;:false' maxlength='3' value='" + shopSampleProprotion + "' style='display: inline-block;width: 120px;'></div></td><td style='width: 33.333%;'><a class='btn btn-sm green' name='doDelData' onclick ='doDelShopSampleConfig(this)' > 删除</a></td></tr> ";

        $('#ShopSampleConfigTable tbody').append(html);
        //初始化商户控件
        initShop(shopIDSample_newRowID, shopNameSample_newRowID);
        $("#" + shopSampleProprotion_newRowID).inputmask("decimal", { digits: 0, allowMinus: false });
        //商户名称显示赋值
        if (!isNullOrEmpty(shopName)) {
            var div1 = $("#" + showShopDiv_newRowID + " div a").find(".select2-chosen");
            $(div1).html(shopName);
        }
        //var addtr = $('#ShopSampleConfigTable tbody').find("tr[name='yesdata']:last");
        ////初始化验证
        //validReplyType($(addtr).find("td:eq(0)").find("[name='" + replyType_newRowID + "']"));
        //validReplyContent($(addtr).find("td:eq(2)").find("[name='" + replyContent_newRowID + "']"));
        //$(addtr).find("td:eq(0)").find("input").blur();
        //$(addtr).find("td:eq(2)").find("input").blur();
        ////绑定回复类型change事件
        //$("select[name='" + replyMaxType_newRowID + "']").change(function () {
        //    $(addtr).find("td:eq(1)").attr("data-ReplyMaxType", $(this).val());
        //});
    }

    //初始化商户控件
    var initShop = function (shopID, shopName) {
        //商家列表
        $("#" + shopID).select2({
            placeholder: "商户名/快速查询号",
            minimumInputLength: 1,
            multiple: false,
            ajax: {
                type: "POST",
                url: mpGlobalUtils.createRequestPath("/Service/GetShopListBySampleVerify"),
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: $("#MallID").val(),
                        name: term, // search term
                        shopIDList: selShopIDList
                        //limit: 10
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            initSelection: function (element, callback) {
                var data = [];
                var vals = element.val().split(",");
                var texts = $('#' + shopName).val().split(",");

                if (vals != null) {
                    $.each(vals, function (i, v) {
                        data.push({ ID: v, Name: texts[i] });
                    });
                }

                callback(data);
            },
            formatResult: function (shop) {
                var block = "";
                //var folder = "mc";
                var markup = "<table class='movie-result'><tr>";

                if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                    markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                } else {
                    markup += "<td valign='top'><img src='/a/user/assets/img/avatar.png'/></td>";
                }

                if (shop.Block != null && shop.Block != "") {
                    block = shop.Block + "/";
                }
                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + shop.Name + "</h5>";
                //markup += "<td valign='top'><h5 style='margin-left:5px;'>" + '[' + block + shop.Floor + '层] ' + shop.Name + "</h5>";
                markup += "</td></tr></table>"

                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (shop) {
                //添加到已选择商户集合中
                if (!isNullOrEmpty(shop.ID)) {
                    selShopIDList.push(shop.ID);
                }
                $("#" + shopID).val(shop.ID);
                $("#" + shopName).val(shop.Name);
                return shop.Name;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });
    }

    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                MallID: {
                    required: true
                },
                ReceiptVerifyNumber: {
                    required: true,
                    digits: true,
                    min:1
                }
            },

            messages: {
                MallID: {
                    required: "请选择项目"
                },
                ReceiptVerifyNumber: {
                    required: "请输入同审人数",
                    digits: "请输入整数",
                    min: "请输入大于等于1的整数"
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

        var error1 = $('.alert-danger', formShopSample);
        var success1 = $('.alert-success', formShopSample);

        formShopSample.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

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

        //Inputmask("hh:mm").mask($(".inputmask"));

        $("#ApportionStartTime").inputmask("datetime", {
            inputFormat: "HH:MM",
            outputFormat: "HH:MM",
            inputEventOnly: false,
            placeholder: '__ __'
        });
        $("#ApportionEndTime").inputmask("datetime", {
            inputFormat: "HH:MM",
            outputFormat: "HH:MM",
            inputEventOnly: false,
            placeholder: '__ __'
        });

        $("#MaxAmonut").inputmask("decimal", { digits: 2, allowMinus: false });
        $("#SynthesizeConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#SynthesizeConfidence').rules("add", { max: 300, messages: { max: "最大300%" } });
        $("#TradeTimeConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#TradeTimeConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
        $("#AmountConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#AmountConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
        $("#ShopConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#ShopConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
        $("#SerialNoConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#SerialNoConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
        $("#WholeConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#WholeConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
        $("#ReceiptTemplateConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $('#ReceiptTemplateConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });

        $("#PassSampleReVerifyProprotion").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#UserDayReceiptDiscernLimit").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#UserDayReceiptSubmitLimit").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SampleReVerifyMinAmount").inputmask("decimal", { digits: 2, allowMinus: false });
        //次优置信度控制
        changeSuboptimal();
        //人工审核派单时段开关控制
        changeOpenApportionTimes();
        //初始化商户抽样复审配置数量
        if (shopSampleConfigList != null && shopSampleConfigList.length > 0) {
            $("#ShopSampleReVerifyCount").text(shopSampleConfigList.length);
        }

        //$("#MaxAmonut").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#MaxAmonut").rules("add", { min: 0.01, messages: { min: "输入值必须大于0" } });
        $("#AssignShopLimitAmonut").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#AssignShopLimitAmonut').rules("add", { gt: "#MaxAmonut", messages: { gt: "不低于I-人工审核 限定值" } });
        $("#AssignShopLimitAmonut").rules("add", { min: 0.01, messages: { min: "输入值必须大于0" } });
        $("#ReceptionBonusLimitAmonut").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#ReceptionBonusLimitAmonut').rules("add", { gt: "#AssignShopLimitAmonut", messages: { gt: "不低于II-指派项目 限定值" } });
        $("#ReceptionBonusLimitAmonut").rules("add", { min: 0.01, messages: { min: "输入值必须大于0" } });

        $.validator.methods.gt = function (value, element, param) {
            var prev = $(param).val();
            if (!value || value == "" || !prev || prev == "")
                return true;
            return parseInt(value) >= parseInt(prev);
        };

        //通过
        $('#btnSave').click(function () {
            postData();
        });

        $("a[name='doBaseEditData']").click(function () {
            $(this).hide();
            $(this).parent().find("a[name='doBaseSaveData']").show();
            var td = $(this).closest("tr").find("td:eq(2)");
            var newRowID = indexNum = indexNum + 1;
            var replyContent_newRowID = "ReplyContent_" + newRowID;
            td.html("<div class='form-group col-md-12'><input type='text' name='" + replyContent_newRowID + "' value=" + td.text() + "  class='form-control'></div>");

            validReplyContent($(td).find("[name='" + replyContent_newRowID + "']"));
            $(this).closest("tr").find("td:eq(2) input").blur();
        })

        $("a[name='doBaseSaveData']").click(function () {
            if (!$(this).closest("tr").find("td:eq(2) input").valid()) {
                return;
            }
            $(this).hide();
            $(this).parent().find("a[name='doBaseEditData']").show();
            var td = $(this).closest("tr").find("td:eq(2)");
            td.html($(td).find("input").val());
        })

        ///打开商户特殊抽样比例设置
        $("#OpenShopSampleEdit").click(function () {
            $("#ShopSampleConfigTable tbody tr").remove();
            if (shopSampleConfigList.length > 0) {
                for (var i = 0; i < shopSampleConfigList.length; i++) {
                    var shopSample = shopSampleConfigList[i];
                    addShopSampleConfig(shopSample.ShopID, shopSample.ShopName, shopSample.ShopSampleProprotion);
                }
            } else {
                //新增一条默认
                addShopSampleConfig("", "", "");
            }

            $("#divShopSampleConfigEdit").modal('show');
        });

        //商户抽样配置保存确认
        $("#btnShopSampleConfigConfirm").click(function () {
            if (formShopSample.validate().form()) {
                var trObj = $("#ShopSampleConfigTable tbody tr[name='yesdata']");
                //清空商户抽样配置
                shopSampleConfigList = [];
                selShopIDList = [];
                $.each($(trObj), function (i, value) {
                    var shopID = $(value).find("input[name='ShopIDSample']").val();
                    var shopSampleProprotion = $(value).find("td:eq(1) input").val();

                    if (!isNullOrEmpty(shopID) && !isNullOrEmpty(shopSampleProprotion) && shopSampleProprotion != "0") {
                        shopSampleConfigList.push({
                            ShopID: shopID,
                            ShopName: $(value).find("input[name='ShopNameSample']").val(),
                            ShopSampleProprotion: shopSampleProprotion,
                        });
                        selShopIDList.push(shopID);
                    }
                });

                $("#ShopSampleReVerifyCount").text(shopSampleConfigList.length);
                $("#divShopSampleConfigEdit").modal('hide');
            }
        });

        $("#ApportionStartTime").blur(function () {
            if ($(this).valid()) {
                $("#ApportionEndTime").valid();
            }
        });

        $("#ApportionEndTime").blur(function () {
            if ($(this).valid()) {
                $("#ApportionStartTime").valid();
            }
        });
    };

    var doEditData = function (obj) {
        $(obj).hide();
        $(obj).parent().find("a[name='doSaveData']").show();
        var td = $(obj).closest("tr").find("td:eq(0)");
        var td1 = $(obj).closest("tr").find("td:eq(1)");
        var td1Value = $(td1).attr("data-ReplyMaxType");
        var td2 = $(obj).closest("tr").find("td:eq(2)");
        var newRowID = indexNum = indexNum + 1;
        var replyType_newRowID = "ReplyType_" + newRowID;
        var replyMaxType_newRowID = "ReplyMaxType_" + newRowID;
        var replyContent_newRowID = "ReplyContent_" + newRowID;
        td.html("<div class='form-group col-md-12'><input type='text' name='" + replyType_newRowID + "' value=" + td.text() + "  class='form-control'></div>");
        td1.html("<div class='form-group col-md-12'><select class='form-control select' name='" + replyMaxType_newRowID + "'" + "> <option value='4'>Ⅳ-业务规则</option><option value='1'>Ⅰ-不可积分票类型</option><option value='2'>Ⅱ-非项目单据</option><option value='3'>Ⅲ-拍摄问题</option></select ></div >");
        td2.html("<div class='form-group col-md-12'><input type='text' name='" + replyContent_newRowID + "' value=" + td2.text() + "  class='form-control'></div>");

        validReplyType($(td).find("[name='" + replyType_newRowID + "']"));
        validReplyContent($(td2).find("[name='" + replyContent_newRowID + "']"));
        $(obj).closest("tr").find("td:eq(0) input").blur();
        //获取td1回复类型值判断选中的option
        var td1Index = 0;
        if (td1Value != 4) {
            td1Index = td1Value;
        }
        $(td1).find("select option:eq(" + td1Index + ")").attr("selected", true);
        $(obj).closest("tr").find("td:eq(2) input").blur();
        //绑定回复类型change事件
        $("select[name='" + replyMaxType_newRowID + "']").change(function () {
            $(td1).attr("data-ReplyMaxType", $(this).val());
        });
    }

    var doSaveData = function (obj) {
        if (!$(obj).closest("tr").find("td:eq(0) input").valid() || !$(obj).closest("tr").find("td:eq(2) input").valid()) {
            return;
        }
        $(obj).hide();
        $(obj).parent().find("a[name='doEditData']").show();
        var td = $(obj).closest("tr").find("td:eq(0)");
        var td1 = $(obj).closest("tr").find("td:eq(1)");
        var td2 = $(obj).closest("tr").find("td:eq(2)");
        td.html($(td).find("input").val());
        //获取td1回复类型值判断选中的option
        var td1Value = $(td1).find("select").val();
        var td1Index = 0;
        if (td1Value != 4) {
            td1Index = td1Value;
        }
        $(td1).attr("data-ReplyMaxType", td1Value);
        td1.html($(td1).find("option").eq(td1Index).text());
        td2.html($(td2).find("input").val());
    }

    var doDelData = function (obj) {
        $(obj).closest("tr").remove();
    }
    //删除商户抽样配置
    var doDelShopSampleConfig = function (obj) {
        var shopID = $(obj).closest("tr").find("input[name='ShopIDSample']").val();
        var selShopIDIndex = selShopIDList.indexOf(shopID);
        if (!isNullOrEmpty(shopID) && selShopIDIndex > -1) {
            selShopIDList.splice(selShopIDIndex, 1);
        }
        $(obj).closest("tr").remove();
    }
    //获取项目配置
    var getMallConfig = function () {
        var mallId = $("#MallID").val();
        if (!mallId)
            mallId = 0;
        var postData = {
            mallId: mallId
        };
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/user/OutSource/GetMallConfig",
            success: function (res) {
                res.data = res?.Data?.Data || {}
                $("#IsMallcooOutSource").html(res.data.IsMallcooOutSource == true ? "开启" : "未开启");
                $("#tip_IsMallcooOutSource").val(res.data.IsMallcooOutSource);
                $("#ConsumeDay").html(res.data.ConsumeDay);
                $("#IsUserInfo").html(res.data.IsUserInfo == true ? "开启" : "未开启");
                $("#tip_IsUserInfo").val(res.data.IsUserInfo);
                $("#IsManyPhoto").html(res.data.IsManyPhoto == true ? "开启" + "(" + res.data.PhotoNumber + ")张" : "未开启");
                $("#tip_IsManyPhoto").val(res.data.IsManyPhoto);
            }
        });
    }
    //var changePass = function () {
    //    var isPass = $("#IsInvoiceAutomaticPass").is(':checked');
    //    if (isPass) {
    //        var isMallcooOutSource = $("#tip_IsMallcooOutSource").val();
    //        var isUserInfo = $("#tip_IsUserInfo").val();
    //        var isManyPhoto = $("#tip_IsManyPhoto").val();
    //        if (isMallcooOutSource == "false" || isUserInfo == "true" || isManyPhoto == "true") {
    //            $("#tip_IsPass").css("display", "block");
    //        }
    //        else {
    //            $("#tip_IsPass").css("display", "none");
    //        }
    //    }
    //    else {
    //        $("#tip_IsPass").css("display", "none");
    //    }
    //}

    //次优置信度控制
    var changeSuboptimal = function () {
        $("#SubSynthesizeConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SubTradeTimeConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SubAmountConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SubShopConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SubSerialNoConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SubWholeConfidence").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#SubReceiptTemplateConfidence").inputmask("decimal", { digits: 0, allowMinus: false });

        var isSuboptimal = $("#IsOpenSuboptimalConfidence").is(':checked');
        if (isSuboptimal) {
            $("#thSuboptimal").removeAttr("Style");
            $(".tdSuboptimal").removeAttr("Style");
            $(".tdConfidence").find("div:eq(0)").removeClass("col-md-6").addClass("col-md-11");

            $('#SubSynthesizeConfidence').rules("add", { max: 300, messages: { max: "最大300%" } });
            $('#SubTradeTimeConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
            $('#SubAmountConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
            $('#SubShopConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
            $('#SubSerialNoConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
            $('#SubWholeConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
            $('#SubReceiptTemplateConfidence').rules("add", { max: 100, messages: { max: "最大100%" } });
        }
        else {
            $("#thSuboptimal").css("display", "none");
            $(".tdSuboptimal").css("display", "none");
            $(".tdConfidence").find("div:eq(0)").removeClass("col-md-11").addClass("col-md-6");

            form.validate().resetForm();
            $('#SubSynthesizeConfidence').rules("remove");
            $("#SubSynthesizeConfidence").closest(".has-error").removeClass("has-error");
            $('#SubSynthesizeConfidence').val("");
            $('#SubTradeTimeConfidence').rules("remove");
            $("#SubTradeTimeConfidence").closest(".has-error").removeClass("has-error");
            $('#SubTradeTimeConfidence').val("");
            $('#SubAmountConfidence').rules("remove");
            $("#SubAmountConfidence").closest(".has-error").removeClass("has-error");
            $('#SubAmountConfidence').val("");
            $('#SubShopConfidence').rules("remove");
            $("#SubShopConfidence").closest(".has-error").removeClass("has-error");
            $('#SubShopConfidence').val("");
            $('#SubSerialNoConfidence').rules("remove");
            $("#SubSerialNoConfidence").closest(".has-error").removeClass("has-error");
            $('#SubSerialNoConfidence').val("");
            $('#SubWholeConfidence').rules("remove");
            $("#SubWholeConfidence").closest(".has-error").removeClass("has-error");
            $('#SubWholeConfidence').val("");
            $('#SubReceiptTemplateConfidence').rules("remove");
            $("#SubReceiptTemplateConfidence").closest(".has-error").removeClass("has-error");
            $('#SubReceiptTemplateConfidence').val("");
        }
    }

    var changeVoucherPic = function () {
        var isCheck = $("#IsSupplementVoucherPic").is(':checked');
        if (isCheck) {
            $("#divSupplementVoucherGuide").css("display", "block");
        }
        else {
            $("#divSupplementVoucherGuide").css("display", "none");
            $("#SupplementVoucherGuide").val("");
        }
    }
    //人工审核派单时段开关控制
    var changeOpenApportionTimes = function () {
        var isCheck = $("#IsOpenApportionTimes").is(':checked');
        if (isCheck) {
            $('#ApportionStartTime').rules("remove");
            $('#ApportionStartTime').rules("add", { required: true, MaskDate: true, compareSessionEndTime: true, messages: { required: "请填写开始时段", MaskDate: "时间格式不正确", compareSessionEndTime: "派单开始时段不能大于结束时段" } });
            $('#ApportionEndTime').rules("remove");
            $('#ApportionEndTime').rules("add", { required: true, MaskDate: true, compareSessionEndTime: true, messages: { required: "请填写结束时段", MaskDate: "时间格式不正确", compareSessionEndTime: "派单结束时段不能小于开始时段" } });

            $("#divApportionTime").css("display", "block");
        }
        else {
            form.validate().resetForm();
            $('#ApportionStartTime').rules("remove");
            $("#ApportionStartTime").closest(".has-error").removeClass("has-error");
            $('#ApportionStartTime').val("");
            $('#ApportionEndTime').rules("remove");
            $("#ApportionEndTime").closest(".has-error").removeClass("has-error");
            $('#ApportionEndTime').val("");

            $("#divApportionTime").css("display", "none");
        }
    }

    var jumpmallcooOutSource = function () {
        var mallId = $("#MallID").val();
        if (!mallId)
            mallId = 0;
        var tempwindow = window.open('_blank');
        tempwindow.location.href = "/a/user/Consume/AdvancedBonusConfig?mallID=" + mallId;
    }
    var jumpconsumeDay = function () {
        var mallId = $("#MallID").val();
        if (!mallId)
            mallId = 0;
        var tempwindow = window.open('_blank');
        tempwindow.location.href = "/a/user/Consume/BonusConfig?ShowTabType=2&mallID=" + mallId;
    }
    var jumpuserInfo = function () {
        var mallId = $("#MallID").val();
        if (!mallId)
            mallId = 0;
        var tempwindow = window.open('_blank');
        tempwindow.location.href = "/a/user/Consume/BonusConfig?ShowTabType=3&mallID=" + mallId;
    }
    var jumpmanyPhoto = function () {
        var mallId = $("#MallID").val();
        if (!mallId)
            mallId = 0;
        var tempwindow = window.open('_blank');
        tempwindow.location.href = "/a/user/Consume/BonusConfig?ShowTabType=3&mallID=" + mallId;
    }
    //添加规则

    function validReplyType(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, maxlength: 15, messages: { required: "驳回原因不能为空", maxlength: "最多可输入15个字" } });
    }

    function validReplyContent(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, maxlength: 200, messages: { required: "回复话术不能为空", maxlength: "最多可输入200个字" } });
    }

    jQuery.validator.addMethod("MaskDate", function (value, element) {
        return value.indexOf("_") <= 0;
    }, "格式不正确");

    jQuery.validator.addMethod("compareSessionEndTime", function (value, element) {
        return !App.compareDateTime(currentDate + $("#ApportionStartTime").val() + surfix, currentDate + $("#ApportionEndTime").val() + surfix);
    }, "派单结束时间不能小于开始时间");

    return {
        init: function () {
            form = $('#formConfig');
            formShopSample = $('#formShopSample')
            handleEdit();
            getMallConfig();
            window.addQuickReply = addQuickReply;
            window.doEditData = doEditData;
            window.doSaveData = doSaveData;
            window.doDelData = doDelData;
            window.getMallConfig = getMallConfig;
            window.jumpmallcooOutSource = jumpmallcooOutSource;
            window.jumpconsumeDay = jumpconsumeDay;
            window.jumpuserInfo = jumpuserInfo;
            window.jumpmanyPhoto = jumpmanyPhoto;
            //window.changePass = changePass;
            window.changeVoucherPic = changeVoucherPic;
            window.changeSuboptimal = changeSuboptimal;
            window.changeOpenApportionTimes = changeOpenApportionTimes;
            window.addShopSampleConfig = addShopSampleConfig;
            window.doDelShopSampleConfig = doDelShopSampleConfig;
        }
    };
}();