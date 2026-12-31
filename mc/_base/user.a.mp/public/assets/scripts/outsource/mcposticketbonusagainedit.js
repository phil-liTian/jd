var Edit = function () {
    var form = $('#formPosTicketBonus');
    var formReason = $('#formReason');
    var opx = true;//是否验证
    var ocrList = [];//小票识别结果ocr集合
    var rvMallRuleConfig = {};//项目规则配置
    var rdResult = {};//小票识别结果
    var isTipShop = false;//是否提示了商户
    var ocrShop = {};//ocr商户信息
    var ocrAmountObj = {};//ocr金额信息
    var ocrSerialNoObj = {};//ocr流水号信息
    var rvShopRuleConfig = {};//商户规则配置
    var ocrTradeTimeObj = {};//ocr消费时间信息
    var consumeDay = 7;//项目配置消费有效期
    var isShopDisabled = false;
    var isAmountDisabled = false;
    //新增、编辑(op 0:驳回；1:通过；2:指派项目)
    var postData = function (op) {
        var pageContent = $('#formPosTicketBonus');
        App.blockUI(pageContent, false);

        var formData = form.serializeObject();
        formData.TradeTime = inputmaskHMS(formData.TradeTime).trim();
        if (formData.Amount == "") {
            formData.Amount = 0;
        }
        if (op == "0") {
            formData.RVReplyReason = $("input[type='radio'][name='rdReply']:checked").attr("data-ReplyType");
            formData.Reason = $("input[type='radio'][name='rdReply']:checked").val();
            formData.RVReplyMaxType = $("input[type='radio'][name='rdReply']:checked").attr("data-ReplyMaxType");

            formData.AuditBillType = 0;
            if (formData.RVReplyReason == "不可积分模版小票" && formData.RVReplyMaxType == "1") {
                formData.AuditBillType = $("input[type='radio'][name='rdBillType']:checked").val();
            }
        }
        $.ajax({
            type: "POST",
            data: "op=" + op + "&postData=" + encodeURIComponent(JSON.stringify(formData)) + "&rvRecordID=" + $("#RVRecordID").val(),
            url: "/api/user/OutSource/DoMcPosTicketBonusEdit",
            success: function (res) {
                if (res.success == true) {
                    App.showTips("提交成功！", 3000, function () {
                        App.unblockUI(pageContent);
                        //window.location.reload();
                        window.location.href = "/a/user/OutSource/McPosTicketBonusDetail?id=" + $("#ID").val();
                    });
                }
                else {
                    App.unblockUI(pageContent);
                    if (res.isGotoDetailPage == true) {
                        App.showTips(res.Message, 3000, function () {
                            window.location.href = "/a/user/OutSource/McPosTicketBonusDetail?id=" + $("#ID").val();
                        });
                    } else {
                        App.showTips(res.Message);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }
    var inputmaskHMS = function (str) {
        return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0')
    };
    var handleEdit = function () {
        if ($("#Pstatus").val() != "1") {
            $(".form_datetime").datepicker({
                autoclose: true,
                format: 'yyyy-mm-dd',
                pickerPosition: 'bottom-left',
                //todayBtn: true,
                //minuteStep: 1,
                language: 'cn',
                //endDate: new Date()
            });
        }
        //商家列表
        $("#ShopID").select2({
            //placeholder: "商户名/快速查询号",
            placeholder: {
                id: '-1', // the value of the option
                text: '商户名/快速查询号'
            },

            minimumInputLength: 1,
            multiple: false,
            ajax: {
                type: "POST",
                url: mpGlobalUtils.createRequestPath("/Service/GetShopList"),
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: $("#MallID").val(),
                        name: term, // search term
                        limit: 10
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
                var texts = $('#ShopName').val().split(",");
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

                $("#lbshopDesc").text("");
                $("#lbshopDesc").parent("DIV").hide();

                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (shop) {
                $("#ContShopName").val(shop.Name);
                $("#ShopID").val(shop.ID);
                $("#ShopName").val(shop.Name);
                //$("#ShopName").valid();
                if ($("#MallID").val() != "" && $("#MallID").val() != undefined && shop.ID != undefined && shop.ID != "") {
                    shopRuleConfig($("#MallID").val(), shop.ID);
                }

                return shop.Name;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });

        $("#lab_MallCardDetail").click(function () {

            window.open($(this).attr("data-href"));
        });
        if ($("#MallID").val() != "" && $("#MallID").val() != undefined && $("#ShopID").val() != "" && $("#ShopID").val() != undefined) {
            console.log($("#ShopID").val());
            shopRuleConfig($("#MallID").val(), $("#ShopID").val());
        }

        if (shopName != "") {
            var div1 = $("#divSpan div a").find(".select2-chosen");
            $(div1).html(shopName);
            //$("#ShopName").valid();
        }
        //通过
        $('#btnSave').click(function () {
            opx = true;
            validateOP(1);
            $('#btnSave').attr("disabled", "disabled");
            $('#btnReject').attr("disabled", "disabled");
            if (form.validate().form()) {
                if (confirm("确认进行审核操作?")) {
                    //确认提交数据
                    confirmPostData();
                }
            }
            $('#btnSave').removeAttr("disabled");
            $('#btnReject').removeAttr("disabled");
        });

        //驳回
        $('#btnReject').click(function () {
            opx = false;
            validateOP(0);
            form.validate().form();
            $("#reasondiv").modal('show');
            //$('#btnSave').attr("disabled", "disabled");
            //$('#btnReject').attr("disabled", "disabled");

            $('#reasondiv').on('shown.bs.modal', function () {
                // 在模态框完全显示后执行的代码
                $("#formReason").find('table tr[name="selFastReply"]').click(function (event) {
                    var replyType = $(this).find('input:radio[name="rdReply"]').attr("data-ReplyType");
                    var rVReplyMaxType = $(this).find('input:radio[name="rdReply"]').attr("data-ReplyMaxType");
                    if (replyType == "不可积分模版小票" && rVReplyMaxType == "1") {
                        $('#btnReason').attr("disabled", "disabled");
                        $("#reasondiv").modal('hide');
                        $("#billTypediv").modal('show');
                    }
                    else {
                        $('#btnReason').removeAttr("disabled");
                    }
                });
            });

            formReason.validate().resetForm();
            $("#Reason").closest(".has-error").removeClass("has-error");
            $("#Reason").val("");
        });
        $("#btnReason").click(function () {
            $('#btnReason').attr("disabled", "disabled");
            if (!$("input[type='radio'][name='rdReply']").is(":checked")) {
                App.showTips("请选择驳回理由！", 3000);
                $('#btnReason').removeAttr("disabled");
                return;
            }

            postData(0);//单商户
            $('#btnReason').removeAttr("disabled");
        })


        //票据类型弹窗
        $("#btnBillTypeSure").click(function () {
            $('#btnBillTypeSure').attr("disabled", "disabled");
            if (!$("input[type='radio'][name='rdBillType']").is(":checked")) {
                App.showTips("请选择照片票据类型！", 3000);
                $('#btnBillTypeSure').removeAttr("disabled");
                return;
            }
            postData(0);//单商户
            $('#btnBillTypeSure').removeAttr("disabled");
        });

        //票据类型取消
        $("#btnBillTypeCancel").click(function () {
            $('#btnReason').removeAttr("disabled");
            $('input[type="radio"][name="rdReply"]:checked').parent().removeClass("checked");
            $('input[type="radio"][name="rdReply"]').removeAttr('checked');

            $('input[type="radio"][name="rdBillType"]:checked').parent().removeClass("checked");
            $('input[type="radio"][name="rdBillType"]').removeAttr('checked');
            $("#billTypediv").modal('hide');
        });

        //退出审核
        $("#btnReturnVerify").click(function () {
            var pageContent = $('#formPosTicketBonus');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: "id=" + $("#RVRecordID").val(),
                url: "/api/user/OutSource/CancelReceiptVerifyRecord",
                success: function (res) {
                    if (res.success == true) {
                        window.opener = null;
                        window.open('', '_self');
                        window.close();
                        //window.location.href = "/a/user/OutSource/McPosTicketBonusList";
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
        });
        //指派项目审核
        $("#btnAssignMallApprove").click(function () {
            $("#AssignMallApproveRemarks").val("");
            $("#divAssignMallApproveTip").modal('show');
            $("#btnConfirmAssignMallApprove").unbind().bind("click", function () {
                var rqData = "id=" + $("#ID").val();
                rqData += "&remarks=" + $("#AssignMallApproveRemarks").val().trim();

                var pageContent = $('#list').closest('.portlet');
                App.blockUI(pageContent, false);

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/OutSource/DoAssignMallApprove",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success == true) {
                            App.showTips("处理成功！", 2000, function () {
                                window.opener = null;
                                window.open('', '_self');
                                window.close();
                            });
                        } else {
                            App.showTips(res.Message);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips("处理失败，请重试!");
                        //alert("发生错误，导出失败！");
                    }
                });
            });
        });

        //项目特殊规则点击事件
        $("#divMallSpecialRule").click(function () {
            $("#divMallSpecialRuleTips").modal('show');
        });

        //确认快捷指派项目点击事件
        $("#btnConfirmAssignMall").click(function () {
            postData(2);
        });
        //消费金额确认点击事件
        $("#btnAmountConfirm").click(function () {
            postData(1);
        });
        //消费时间确认点击事件
        $("#btnTradeTimeConfirm").click(function () {
            //提交确认消费金额验证
            confirmAmountValid();
        });

        //初始化小票审核规则详情打开收起
        var raDetailShow = getCookie("_ReceiptApproveRuleDetail");
        if (!isNullOrEmpty(raDetailShow)) {
            if (raDetailShow == "true") {
                $(".rtog").toggle();
                $(".togruleword").html("收起小票审核规则").removeClass("rtog_rote");
            } else {
                $(".togruleword").html("展开小票审核规则").addClass("rtog_rote");
            }
        } else {
            $(".togruleword").html("收起小票审核规则").removeClass("rtog_rote");
            $(".rtog").show();
        }

        //展开收起右侧内容--小票审核规则
        $(".togruleword").click(function () {
            $(".rtog").toggle();
            if ($(".rtog").is(':visible')) {
                $(".togruleword").html("收起小票审核规则").removeClass("rtog_rote");
                setCookie("_ReceiptApproveRuleDetail", "true", $CookieExpiresDays, '', $CookieCommonDomain);
            } else {
                $(".togruleword").html("展开小票审核规则").addClass("rtog_rote");
                setCookie("_ReceiptApproveRuleDetail", "false", $CookieExpiresDays, '', $CookieCommonDomain);
            }
        })

        Inputmask("y-m-d h:s:s", { placeholder: '____-__-__ __:__:00' }).mask($("#TradeTime"));
        //初始化金额输入格式
        $("#Amount").inputmask("decimal", { digits: 2, allowMinus: false });
        //消费金额文本框变化事件(onblur oninput onpropertychange多事件)
        $("#Amount").bind('blur input propertychange', function () {
            //设置验证控件
            opx = true;
            validateOP(1);
            //判断是否通过基础验证
            if ($(this).valid()) {
                var amount = parseFloat($("#Amount").val());
                //项目规则配置
                if (Object.keys(rvMallRuleConfig).length > 0) {
                    //当前输入的金额大于项目金额限制-服务台积分
                    if (amount > rvMallRuleConfig.ReceptionBonusLimitAmonut && rvMallRuleConfig.ReceptionBonusLimitAmonut > 0) {
                        $("#pAmountTipsDesc").removeClass("f-orange").addClass("f-red");
                        $("#pAmountTipsDesc").html('当前金额需服务台积分 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;服务台积分&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                        //保存按钮启用禁用
                        isAmountDisabled = true;
                        btnSaveIsDisabled();
                        return;

                    }//当前输入的金额大于项目金额限制-指派项目
                    else if (amount > rvMallRuleConfig.AssignShopLimitAmonut && rvMallRuleConfig.AssignShopLimitAmonut > 0) {
                        $("#pAmountTipsDesc").removeClass("f-red").addClass("f-orange");
                        $("#pAmountTipsDesc").html('当前金额需指派项目审核 <a href="javascript:void(0);" onclick="clickAssignMallApprove();" style = "cursor:pointer;color:blue;" > 快速通过，指派项目</a > ');
                        //保存按钮启用禁用
                        isAmountDisabled = false;
                        btnSaveIsDisabled();
                        return;
                    }
                }

                ///商户规则配置
                if (Object.keys(rvShopRuleConfig).length > 0) {
                    //金额限制-不超过
                    if (amount <= rvShopRuleConfig.NoMoreLimitAmonut && rvShopRuleConfig.NoMoreLimitAmonut > 0) {
                        var noMoreTips = '不超过' + rvShopRuleConfig.NoMoreLimitAmonut + '元，' + getShopBonusRuleTypeDesc(rvShopRuleConfig.NoMoreShopBonusType);
                        if (rvShopRuleConfig.NoMoreShopBonusType == 4 && !isNullOrEmpty(rvShopRuleConfig.NoMoreLimitAmonutDesc)) {
                            noMoreTips += "，" + rvShopRuleConfig.NoMoreLimitAmonutDesc;
                        }
                        $("#pAmountTipsDesc").removeClass("f-red").addClass("f-orange");
                        $("#pAmountTipsDesc").text(noMoreTips);

                        //保存按钮启用禁用
                        isAmountDisabled = false;
                        btnSaveIsDisabled();
                        return;
                    }//金额限制-超过
                    else if (amount > rvShopRuleConfig.MoreLimitAmonut && rvShopRuleConfig.MoreLimitAmonut > 0) {
                        var moreTips = '超过' + rvShopRuleConfig.MoreLimitAmonut + '元，' + getShopBonusRuleTypeDesc(rvShopRuleConfig.MoreShopBonusType);
                        if (rvShopRuleConfig.MoreShopBonusType == 4 && !isNullOrEmpty(rvShopRuleConfig.MoreLimitAmonutDesc)) {
                            moreTips += "，" + rvShopRuleConfig.MoreLimitAmonutDesc;
                        }
                        $("#pAmountTipsDesc").removeClass("f-red").addClass("f-orange");
                        $("#pAmountTipsDesc").text(moreTips);

                        //保存按钮启用禁用
                        isAmountDisabled = false;
                        btnSaveIsDisabled();
                        return;
                    }
                }
                //固定写死5000判断
                if (amount > 5000) {
                    $("#pAmountTipsDesc").addClass("f-orange");
                    $("#pAmountTipsDesc").text('金额较大（已超过5000元），请注意核对');

                    //保存按钮启用禁用
                    isAmountDisabled = false;
                    btnSaveIsDisabled();
                    return;
                }

                //金额识别结果
                if (Object.keys(ocrAmountObj).length > 0) {
                    var ocrAmount = parseFloat(ocrAmountObj.Value);
                    if (!isNaN(ocrAmount) && ocrAmount == amount) {
                        $("#pAmountTipsDesc").removeClass("f-red").removeClass("f-orange");;
                        $("#pAmountTipsDesc").text('请核对识别结果是否准确，置信度' + ocrAmountObj.Confidence * 100 + '%');

                        //保存按钮启用禁用
                        isAmountDisabled = false;
                        btnSaveIsDisabled();
                        return;
                    }
                    //else {
                    //    $("#pAmountTipsDesc").addClass("f-orange");
                    //    $("#pAmountTipsDesc").text('用户填入与AI识别结果不同，请注意核对');
                    //}

                    ////保存按钮启用禁用
                    //isAmountDisabled = false;
                    //btnSaveIsDisabled();
                    //return;
                }
            }

            //保存按钮启用禁用
            isAmountDisabled = false;
            btnSaveIsDisabled();
            //执行到最后代表不需要任何验证提示
            $("#pAmountTipsDesc").removeClass("f-red").removeClass("f-orange");
            $("#pAmountTipsDesc").text('');
        });
        //消费时间文本框变化事件(onblur oninput onpropertychange多事件)
        $("#TradeTime").bind('blur input propertychange', function () {
            opx = true;
            validateOP(1);
            if ($(this).valid()) {
                var tradeTime = $("#TradeTime").val();
                var posTiocketCreateTime = $("#PosTicketCreateTime").val();
                //180天验证
                var mTradeTime = moment(tradeTime).add(180, "days").valueOf();
                var mPosTicketCreateTime = moment(posTiocketCreateTime).valueOf();
                if (mTradeTime < mPosTicketCreateTime) {
                    $("#pTradeTipsDesc").removeClass("f-red").addClass("f-orange");
                    $("#pTradeTipsDesc").text('消费时间与提交时间间隔较久，请注意核对');
                    return;
                }
                //消费有效期验证
                mTradeTime = moment(tradeTime).add(consumeDay, "days").valueOf();
                if (mTradeTime < mPosTicketCreateTime) {
                    $("#pTradeTipsDesc").removeClass("f-red").addClass("f-orange");
                    $("#pTradeTipsDesc").html('消费时间已过有效期（' + consumeDay + '天） <a href="javascript:void(0);" onclick="clickQuickReject(&quot;已过消费积分有效期&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                    return;
                }

                //消费时间ocr
                if (Object.keys(ocrTradeTimeObj).length > 0) {
                    if (!isNullOrEmpty(ocrTradeTimeObj.Value) && ocrTradeTimeObj.Value == tradeTime) {
                        $("#pTradeTipsDesc").removeClass("f-red").removeClass("f-orange");
                        $("#pTradeTipsDesc").text('请核对识别结果是否准确，置信度' + ocrTradeTimeObj.Confidence * 100 + '%');
                        return;
                    }
                    //else {
                    //    $("#pTradeTipsDesc").removeClass("f-red").addClass("f-orange");
                    //    $("#pTradeTipsDesc").text('用户填入与AI识别结果不同，请注意核对');
                    //}
                    //return;
                }
            }

            //执行到最后代表不需要任何验证提示
            $("#pTradeTipsDesc").removeClass("f-red").removeClass("f-orange");
            $("#pTradeTipsDesc").text('');
        });
        //流水号文本框变化事件(onblur oninput onpropertychange多事件)
        $("#SerialNo").bind('blur input propertychange', function () {
            opx = true;
            validateOP(1);

            ///商户规则配置
            if (Object.keys(rvShopRuleConfig).length > 0) {
                //开启流水号去重
                if (rvShopRuleConfig.IsSerialNumRemoveDuplicate) {
                    //添加验证
                    validSerialNo($("#SerialNo"));
                    //$(this).valid();
                    if (!$(this).valid()) {
                        //不需要任何验证提示
                        $("#pSerialNoTipsDesc").removeClass("f-red").removeClass("f-orange");
                        $("#pSerialNoTipsDesc").text('');
                        return;
                    }
                } else {
                    //移除必填验证
                    $("#SerialNo").rules('remove', 'required');
                }
            }

            if ($(this).valid()) {
                var serialNo = $("#SerialNo").val();
                //识别结果
                if (Object.keys(rdResult).length > 0) {
                    //StopType票据类型包含2
                    //if (rdResult.StopType.split(',').indexOf("2") != -1 && isNullOrEmpty(serialNo)) {
                    //TemplateType票据类型包含2
                    if (rdResult.TemplateType.split(',').indexOf("2") != -1 && isNullOrEmpty(serialNo)) {
                        $("#pSerialNoTipsDesc").removeClass("f-red").addClass("f-orange");
                        $("#pSerialNoTipsDesc").text('检测到可能为发票类型，需要输入流水号');
                        return;
                    }
                }
                //流水号ocr
                if (Object.keys(ocrSerialNoObj).length > 0) {
                    if (!isNullOrEmpty(ocrSerialNoObj.Value) && ocrSerialNoObj.Value == serialNo) {
                        $("#pSerialNoTipsDesc").removeClass("f-red").removeClass("f-orange");;
                        $("#pSerialNoTipsDesc").text('请核对识别结果是否准确，置信度' + ocrSerialNoObj.Confidence * 100 + '%');
                        return;
                    }
                    //else {
                    //    $("#pSerialNoTipsDesc").removeClass("f-red").addClass("f-orange");
                    //    $("#pSerialNoTipsDesc").text('用户填入与AI识别结果不同，请注意核对');
                    //}
                    //return;
                }
            }

            //执行到最后代表不需要任何验证提示
            $("#pSerialNoTipsDesc").removeClass("f-red").removeClass("f-orange");
            $("#pSerialNoTipsDesc").text('');
        });
        /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
        var error = $('.alert-danger', formReason);
        var success = $('.alert-success', formReason);

        formReason.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Reason: {
                    required: true,
                    maxlength: 300
                }
            },
            messages: {
                Reason: {
                    required: "请输入驳回理由",
                    maxlength: "300个字以内",
                },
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
            submitHandler: function (formReason) {
                success.show();
                error.hide();
            }

        });

        var arr = ["Q旁边的tab可以帮你切行输入。", "你可以在输入法中找到高级设置-自定义短语，设置自己的自定义短语，便捷输入常用短语。", "shift+tab可以帮你切回上一行。"];
        var index = Math.ceil(Math.random() * 3);
        var s = arr[index - 1];
        $("#littletips").html(s);

        var receiptVerifyStatus = "";
        var tradeTimeContrast = "";
        var amountContrast = "";
        var shopNameContrast = "";
        var serialNoContrast = "";
        var deviceIDContrast = "";
        $.each($("tr[name='Contrast']"), function (i, value) {

            if (i == 0) {
                receiptVerifyStatus = $(value).find("td:eq(5)").text();
                tradeTimeContrast = $(value).find("td:eq(6)").text();
                amountContrast = $(value).find("td:eq(7)").text();
                shopNameContrast = $(value).find("td:eq(8)").text();
                serialNoContrast = $(value).find("td:eq(9)").text();
                deviceIDContrast = $(value).find("td:eq(10)").text();
            } else {
                if (receiptVerifyStatus != $(value).find("td:eq(5)").text()) {
                    $("tr[name='Contrast']").find("td:eq(5)").attr("style", "color:red;")
                }
                if (tradeTimeContrast != $(value).find("td:eq(6)").text()) {
                    $("tr[name='Contrast']").find("td:eq(6)").attr("style", "color:red;")
                }
                if (amountContrast != $(value).find("td:eq(7)").text()) {
                    $("tr[name='Contrast']").find("td:eq(7)").attr("style", "color:red;")
                }
                if (shopNameContrast != $(value).find("td:eq(8)").text()) {
                    $("tr[name='Contrast']").find("td:eq(8)").attr("style", "color:red;")
                }
                if (serialNoContrast != $(value).find("td:eq(9)").text()) {
                    $("tr[name='Contrast']").find("td:eq(9)").attr("style", "color:red;")
                }
                if (deviceIDContrast != $(value).find("td:eq(10)").text()) {
                    $("tr[name='Contrast']").find("td:eq(10)").attr("style", "color:red;")
                }
            }
        });

        $("tr[name='selFastReply']").bind("click", function () {
            $("input[type='radio'][name='rdReply']").removeAttr("checked");
            $("input[type='radio'][name='rdReply']").closest("span").removeClass("checked");
            $(this).find("td:eq(0)").find("input[type='radio']").attr("checked", "checked");
            $(this).find("td:eq(0)").find("input[type='radio']").closest("span").addClass("checked");
        });

        $("tr[name='selBillType']").bind("click", function () {
            $("input[type='radio'][name='rdBillType']").removeAttr("checked");
            $("input[type='radio'][name='rdBillType']").closest("span").removeClass("checked");
            $(this).find("td:eq(0)").find("input[type='radio']").attr("checked", "checked");
            $(this).find("td:eq(0)").find("input[type='radio']").closest("span").addClass("checked");
        });
    }

    // 判断浮点数value是否大于0
    jQuery.validator.addMethod("isFloatGteZero", function (value, element) {
        if (!opx) {
            return true;
        }
        value = parseFloat(value);
        return this.optional(element) || value > 0;
    }, "请输入大于0的值");

    jQuery.validator.addMethod("MaskDate", function (value, element) {
        return value.indexOf("_") <= 0;
    }, "格式不正确");
    jQuery.validator.addMethod("BeforeCurrentTime", function (value, element) {
        var myDate = new Date();
        var now = myDate.valueOf();
        value = value.replace(/-/g, '/').replace('T', ' ');
        var time = new Date(value).valueOf();
        if (now > time) {
            return true;
        } else {
            return false;
        }
    }, "消费时间不能大于当前时间");

    //添加规则
    function validSerialNo(obj) {
        $(obj).rules("remove", "required");
        $(obj).rules("add", { required: true, checkSerialNo: true, messages: { required: "请输入流水号" } });
    }

    //op为操作标识，1-通过按钮，0-驳回
    var validateOP = function (op) {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                TradeTime: {
                    required: function () { return opx; },
                    MaskDate: true,
                    BeforeCurrentTime: true
                },
                Amount: {
                    required: function () { return opx; },
                    //number: true,
                    isFloatGteZero: true,
                    maxlength: 11,
                    max: 99999999
                },
                ShopName: {
                    required: function () { return opx; },
                },
                Desc: {
                    maxlength: 30
                },
                SerialNo: {
                    maxlength: 50,
                    checkSerialNo: true
                },
                DeviceID: {
                    maxlength: 50
                }
            },

            messages: {
                TradeTime: {
                    required: "请输入消费时间",
                    MaskDate: "时间格式不正确",
                    BeforeCurrentTime: "消费时间不能大于当前时间"
                },
                ShopName: {
                    required: "请输入商户名称"
                },
                Amount: {
                    required: "请输入消费金额",
                    //number: "请输入合法数字",
                    isFloatGteZero: "请输入大于0的值",
                    maxlength: "最多输入11位",
                    max: "最大输入99999999"
                },
                Desc: {
                    maxlength: "三十个汉字以内",
                },
                SerialNo: {
                    maxlength: "最多输入50位"
                },
                DeviceID: {
                    maxlength: "最多输入50位"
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
        var serialNoLimit = rvShopRuleConfig.SerialNumLimit;
        $.validator.addMethod("checkSerialNo", function (value, element, params) {
            if (serialNoLimit == 0 || !serialNoLimit)
                return true;
            return value.length == serialNoLimit;
        }, "流水号位数必须" + serialNoLimit + "位");
    }

    //获取商户规则配置
    var shopRuleConfig = function (mallID, shopID) {
        $.ajax({
            async: false,
            type: "POST",
            data: "mid=" + mallID + "&sid=" + shopID,
            url: "/api/user/OutSource/GetShopRuleConfig",
            success: function (res) {
                //初始化规则
                $("#divBonusTicketTypeDefinition").removeClass("cur");
                $("#divBonusTicketTypeDefinition .wcon").text("");
                $("#divIncludedBonusAmountTypeDefinition").removeClass("cur");
                $("#divIncludedBonusAmountTypeDefinition .wcon").text("");
                $("#divConsumeAmountDefinition").removeClass("cur");
                $("#divConsumeAmountDefinition .wcon").text("");
                $("#divConsumeTimeDefinition").removeClass("cur");
                $("#divConsumeTimeDefinition .wcon").text("");
                $("#divSerialNumberDefinition").removeClass("cur");
                $("#divSerialNumberDefinition .wcon").text("");
                //项目规则配置存在时赋值操作
                if (Object.keys(rvMallRuleConfig).length > 0) {
                    if (!isNullOrEmpty(rvMallRuleConfig.BonusTicketTypeDefinition)) {
                        $("#divBonusTicketTypeDefinition .wcon").text(rvMallRuleConfig.BonusTicketTypeDefinition);
                    }
                    if (!isNullOrEmpty(rvMallRuleConfig.IncludedBonusAmountTypeDefinition)) {
                        $("#divIncludedBonusAmountTypeDefinition .wcon").text(rvMallRuleConfig.IncludedBonusAmountTypeDefinition);
                    }
                    if (!isNullOrEmpty(rvMallRuleConfig.ConsumeAmountDefinition)) {
                        $("#divConsumeAmountDefinition .wcon").text(rvMallRuleConfig.ConsumeAmountDefinition);
                    }
                    if (!isNullOrEmpty(rvMallRuleConfig.ConsumeTimeDefinition)) {
                        $("#divConsumeTimeDefinition .wcon").text(rvMallRuleConfig.ConsumeTimeDefinition);
                    }
                    if (!isNullOrEmpty(rvMallRuleConfig.SerialNumberDefinition)) {
                        $("#divSerialNumberDefinition .wcon").text(rvMallRuleConfig.SerialNumberDefinition);
                    }
                }

                //小票积分模版示例初始化
                $(".unfoldbox").hide();
                $(".foldbox .lbar .tit").html("可积分小票模版示例（0）");
                $(".foldbox .lbar .con").html("");
                $(".foldbox .rbar .tit").html("不可积分小票模版示例（0）");
                $(".foldbox .rbar .con").html("");
                //不可积分模板编号
                //var noBonusTemplateNumberStr = "";
                var noBonusTemplateNumberList = [];
                //可积分模板编号
                //var canBonusTemplateNumberStr = "";
                var canBonusTemplateNumberList = [];
                //商户规则配置存在时赋值操作
                if (res != null && res.data != null) {
                    rvShopRuleConfig = res.data;
                } else {
                    rvShopRuleConfig = {};
                }
                ///初始化输入框触发事件
                initInputBoxEvent();

                //商户规则配置存在时赋值操作
                if (res != null && res.data != null) {
                    //rvShopRuleConfig = res.data;

                    //项目规则配置存在时与商户规则配置做对比赋值高亮
                    if (Object.keys(rvMallRuleConfig).length > 0) {
                        if (!isNullOrEmpty(res.data.BonusTicketTypeDefinition) && res.data.BonusTicketTypeDefinition != rvMallRuleConfig.BonusTicketTypeDefinition) {
                            $("#divBonusTicketTypeDefinition").addClass("cur");
                            $("#divBonusTicketTypeDefinition .wcon").text(res.data.BonusTicketTypeDefinition);
                        }
                        if (!isNullOrEmpty(res.data.IncludedBonusAmountTypeDefinition) && res.data.IncludedBonusAmountTypeDefinition != rvMallRuleConfig.IncludedBonusAmountTypeDefinition) {
                            $("#divIncludedBonusAmountTypeDefinition").addClass("cur");
                            $("#divIncludedBonusAmountTypeDefinition .wcon").text(res.data.IncludedBonusAmountTypeDefinition);
                        }
                        if (!isNullOrEmpty(res.data.ConsumeAmountDefinition) && res.data.ConsumeAmountDefinition != rvMallRuleConfig.ConsumeAmountDefinition) {
                            $("#divConsumeAmountDefinition").addClass("cur");
                            $("#divConsumeAmountDefinition .wcon").text(res.data.ConsumeAmountDefinition);
                        }
                        if (!isNullOrEmpty(res.data.ConsumeTimeDefinition) && res.data.ConsumeTimeDefinition != rvMallRuleConfig.ConsumeTimeDefinition) {
                            $("#divConsumeTimeDefinition").addClass("cur");
                            $("#divConsumeTimeDefinition .wcon").text(res.data.ConsumeTimeDefinition);
                        }
                        if (!isNullOrEmpty(res.data.SerialNumberDefinition) && res.data.SerialNumberDefinition != rvMallRuleConfig.SerialNumberDefinition) {
                            $("#divSerialNumberDefinition").addClass("cur");
                            $("#divSerialNumberDefinition .wcon").text(res.data.SerialNumberDefinition);
                        }
                    } else {//项目规则配置不存在，商户规则配置存在直接赋值高亮
                        if (!isNullOrEmpty(res.data.BonusTicketTypeDefinition)) {
                            $("#divBonusTicketTypeDefinition").addClass("cur");
                            $("#divBonusTicketTypeDefinition .wcon").text(res.data.BonusTicketTypeDefinition);
                        }
                        if (!isNullOrEmpty(res.data.IncludedBonusAmountTypeDefinition)) {
                            $("#divIncludedBonusAmountTypeDefinition").addClass("cur");
                            $("#divIncludedBonusAmountTypeDefinition .wcon").text(res.data.IncludedBonusAmountTypeDefinition);
                        }
                        if (!isNullOrEmpty(res.data.ConsumeAmountDefinition)) {
                            $("#divConsumeAmountDefinition").addClass("cur");
                            $("#divConsumeAmountDefinition .wcon").text(res.data.ConsumeAmountDefinition);
                        }
                        if (!isNullOrEmpty(res.data.ConsumeTimeDefinition)) {
                            $("#divConsumeTimeDefinition").addClass("cur");
                            $("#divConsumeTimeDefinition .wcon").text(res.data.ConsumeTimeDefinition);
                        }
                        if (!isNullOrEmpty(res.data.SerialNumberDefinition)) {
                            $("#divSerialNumberDefinition").addClass("cur");
                            $("#divSerialNumberDefinition .wcon").text(res.data.SerialNumberDefinition);
                        }
                    }

                    var shopBonusCanCount = 0;
                    var canBonusStr = "";
                    if (res.data.ShopCanBonusReceiptList.length > 0) {
                        shopBonusCanCount = res.data.ShopCanBonusReceiptList.length;
                        for (var i = 0; i < res.data.ShopCanBonusReceiptList.length; i++) {
                            var thumbnail = res.data.ShopCanBonusReceiptList[i].Thumbnail;
                            thsrc = App.ImgBaseURL + App.img_folder + '/' + App.getNewImage(thumbnail, 800, 1)
                            //thumbnail = App.getNewImage(thumbnail, 188, 314);
                            canBonusStr += '<img src="' + thsrc + '">';
                            var templateNumber = res.data.ShopCanBonusReceiptList[i].TemplateNumber;
                            if (!isNullOrEmpty(templateNumber)) {
                                //if (i != 0 && !isNullOrEmpty(canBonusTemplateNumberStr)) {
                                //    canBonusTemplateNumberStr += ",";
                                //}
                                //canBonusTemplateNumberStr += templateNumber;
                                canBonusTemplateNumberList.push(templateNumber);
                            }
                        }
                    }
                    $(".foldbox .lbar .tit").html("可积分小票模版示例（" + shopBonusCanCount + "）");
                    $(".foldbox .lbar .con").html(canBonusStr);
                    var shopBonusNoCount = 0;
                    var noBonusStr = "";
                    if (res.data.ShopNoBonusReceiptList.length > 0) {
                        shopBonusNoCount = res.data.ShopNoBonusReceiptList.length;
                        for (var i = 0; i < res.data.ShopNoBonusReceiptList.length; i++) {
                            var thumbnail = res.data.ShopNoBonusReceiptList[i].Thumbnail;
                            thsrc = App.ImgBaseURL + App.img_folder + '/' + App.getNewImage(thumbnail, 800, 1)
                            //thumbnail = App.getNewImage(thumbnail, 188, 314);
                            noBonusStr += '<img src="' + thsrc + '">';
                            var templateNumber = res.data.ShopNoBonusReceiptList[i].TemplateNumber;
                            if (!isNullOrEmpty(templateNumber)) {
                                //if (i != 0 && !isNullOrEmpty(noBonusTemplateNumberStr)) {
                                //    noBonusTemplateNumberStr += ",";
                                //}
                                //noBonusTemplateNumberStr += templateNumber;
                                noBonusTemplateNumberList.push(templateNumber);
                            }
                        }
                    }

                    $(".foldbox .rbar .tit").html("不可积分小票模版示例（" + shopBonusNoCount + "）");
                    $(".foldbox .rbar .con").html(noBonusStr);
                    //有小票模版时显示
                    if (shopBonusCanCount > 0 || shopBonusNoCount > 0) {
                        $(".unfoldbox").hide();
                        $(".foldbox").css("display", "flex");
                    }
                    //展开收起左侧小票模版示例
                    $(".unfoldbox").click(function () {
                        $(this).hide();
                        $(".foldbox").css("display", "flex");
                    })
                    $(".rtsub").click(function () {
                        $(this).parent().hide();
                        $(".unfoldbox").show();
                    })

                    //鼠标悬停图片时放大图片
                    $(".foldbox img").mouseover(function () {
                        var imgsrc = $(this).attr("src");
                        $(".zoombox").css("display", "flex");
                        $(".zoombox img").attr("src", imgsrc);
                    })
                    $(".foldbox img").mouseout(function () {
                        $(".zoombox").hide();
                    })

                    $(".foldbox img").click(function () {
                        var imgsrc = $(this).attr("src");
                        $(".pmask").show();
                        $(".poprelarge").show();
                        $(".poprelarge img").attr("src", imgsrc);

                        $(".reclose,.pmask").click(function () {
                            $(".pmask").hide();
                            $(".poprelarge").hide();
                        })
                    })
                    switch (res.data.ShopBonusType) {
                        case 1:
                            $("#divShopRuleConfigDesc").hide();
                            $("#pshopRuleConfigDesc").removeClass("f-red");
                            $("#pshopRuleConfigDesc").text("");
                            //保存按钮启用禁用
                            isShopDisabled = false;
                            btnSaveIsDisabled();
                            break;
                        case 2:
                            $("#divShopRuleConfigDesc").hide();
                            $("#pshopRuleConfigDesc").removeClass("f-red");
                            $("#pshopRuleConfigDesc").text("");
                            //保存按钮启用禁用
                            isShopDisabled = false;
                            btnSaveIsDisabled();
                            break;
                        case 3:
                            $("#divShopRuleConfigDesc").hide();
                            $("#pshopRuleConfigDesc").removeClass("f-red").addClass("f-orange");
                            $("#pshopRuleConfigDesc").html('该商户需指派项目 <a href="javascript:void(0);" onclick="clickAssignMallApprove();" style = "cursor:pointer;color:blue;" > 快速通过，指派项目</a > ');
                            //保存按钮启用禁用
                            isShopDisabled = false;
                            btnSaveIsDisabled();
                            return;
                            break;
                        case 4:
                            $("#divShopRuleConfigDesc").show();
                            $("#pshopRuleConfigDesc").removeClass("f-orange").addClass("f-red");
                            $("#pshopRuleConfigDesc").html('该商户需要服务台积分 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;服务台积分&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                            //保存按钮启用禁用
                            isShopDisabled = true;
                            btnSaveIsDisabled();
                            return;
                            break;
                        case 5:
                            $("#divShopRuleConfigDesc").show();
                            $("#pshopRuleConfigDesc").removeClass("f-orange").addClass("f-red");
                            $("#pshopRuleConfigDesc").html('该商户需要扫码积分 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;扫码积分&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                            //保存按钮启用禁用
                            isShopDisabled = true;
                            btnSaveIsDisabled();
                            return;
                            break;
                        case 6:
                            $("#divShopRuleConfigDesc").show();
                            $("#pshopRuleConfigDesc").removeClass("f-orange").addClass("f-red");
                            $("#pshopRuleConfigDesc").html('该商户不可积分 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;不可积分商户&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                            //保存按钮启用禁用
                            isShopDisabled = true;
                            btnSaveIsDisabled();
                            return;
                            break;
                        case 7:
                            $("#divShopRuleConfigDesc").show();
                            $("#pshopRuleConfigDesc").removeClass("f-orange").addClass("f-red");
                            $("#pshopRuleConfigDesc").html('该商户需其他渠道积分 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;其他渠道积分&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                            //保存按钮启用禁用
                            isShopDisabled = true;
                            btnSaveIsDisabled();
                            return;
                            break;
                        default:
                            $("#divShopRuleConfigDesc").hide();
                            $("#pshopRuleConfigDesc").removeClass("f-orange").removeClass("f-red");
                            $("#pshopRuleConfigDesc").text("");
                            //保存按钮启用禁用
                            isShopDisabled = false;
                            btnSaveIsDisabled();
                            break;
                    }

                } else {
                    $("#divShopRuleConfigDesc").show();
                    $("#pshopRuleConfigDesc").removeClass("f-orange").addClass("f-red");
                    //$("#pshopRuleConfigDesc").html('该商户不可积分 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;不可积分商户&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                    $("#pshopRuleConfigDesc").html('该商户审核规则未配置或已禁用');
                    //保存按钮启用禁用
                    isShopDisabled = true;
                    btnSaveIsDisabled();
                    return;
                }

                if (!isNullOrEmpty($("#OcrShopID").val()) && !isNaN(parseInt($("#OcrShopID").val()))) {
                    var ocrShopID = parseInt($("#OcrShopID").val());
                    shopID = parseInt(shopID);
                    if (ocrShopID > 0) {
                        if (ocrShopID == shopID) {
                            if (Object.keys(ocrShop).length > 0) {
                                //AI识别结果StopType中包含"2"或者"6"或者模版编号在不可积分模板中
                                if (rdResult.StopType.split(',').indexOf("2") != -1
                                    || rdResult.StopType.split(',').indexOf("6") != -1
                                    || (noBonusTemplateNumberList.length > 0 && !isNullOrEmpty(rdResult.TemplateNumber) && noBonusTemplateNumberList.indexOf(rdResult.TemplateNumber) != -1)) {
                                    $("#pshopRuleConfigDesc").removeClass("f-red").addClass("f-orange");
                                    $("#pshopRuleConfigDesc").html('检测到可能为不可积分票类型，请注意核对 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;不可积分模版小票&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');
                                }//AI识别结果HasMall，是否本项目小票
                                else if (!isNullOrEmpty(rdResult.HasMall) && rdResult.HasMall == "0") {
                                    $("#pshopRuleConfigDesc").removeClass("f-red").addClass("f-orange");
                                    $("#pshopRuleConfigDesc").html('检测到可能为非项目小票，请注意核对 <a href="javascript:void(0);" onclick="clickQuickReject(&quot;非项目单据&quot;);" style = "cursor:pointer;color:blue;" > 快速驳回</a > ');

                                }//AI识别结果StopType中包含"5"或者模板编号不在可积分模板中
                                else if (rdResult.StopType.split(',').indexOf("5") != -1
                                    || (canBonusTemplateNumberList.length > 0 && !isNullOrEmpty(rdResult.TemplateNumber) && canBonusTemplateNumberList.indexOf(rdResult.TemplateNumber) == -1)) {
                                    $("#pshopRuleConfigDesc").removeClass("f-red").addClass("f-orange");
                                    $("#pshopRuleConfigDesc").html('检测到风险内容，请注意核对');
                                } else {
                                    $("#pshopRuleConfigDesc").removeClass("f-red").removeClass("f-orange");
                                    $("#pshopRuleConfigDesc").html('请核对识别结果是否准确，置信度' + ocrShop.Confidence * 100 + '%');
                                }

                                //保存按钮启用禁用
                                isShopDisabled = false;
                                btnSaveIsDisabled();
                                return;
                            }
                        }
                        //else {
                        //    $("#pshopRuleConfigDesc").removeClass("f-red").addClass("f-orange");
                        //    $("#pshopRuleConfigDesc").html('用户填入与AI识别结果不同，请注意核对。');
                        //}

                        ////保存按钮启用禁用
                        //isShopDisabled = false;
                        //btnSaveIsDisabled();
                        //return;
                    }
                }

                //保存按钮启用禁用
                isShopDisabled = false;
                btnSaveIsDisabled();
                //执行到最后代表不需要任何验证提示
                $("#pshopRuleConfigDesc").removeClass("f-red").removeClass("f-orange");;
                $("#pshopRuleConfigDesc").html("");
            },
            error: function (res) {
                App.showTips('处理失败，请重试!');
            }
        })
    }
    //获取项目规则配置
    var getRVMallRuleConfig = function () {
        $.ajax({
            async: false,
            type: "POST",
            data: "mallId=" + $("#MallID").val(),
            url: "/api/user/OutSource/GetRVMallRuleConfig",
            success: function (res) {
                if (res != null && res.data != null) {
                    rvMallRuleConfig = res.data;
                    if (!isNullOrEmpty(res.data.BonusTicketTypeDefinition)) {
                        $("#divBonusTicketTypeDefinition").removeClass("cur");
                        $("#divBonusTicketTypeDefinition .wcon").text(res.data.BonusTicketTypeDefinition);
                    } else {
                        $("#divBonusTicketTypeDefinition").removeClass("cur");
                    }
                    if (!isNullOrEmpty(res.data.IncludedBonusAmountTypeDefinition)) {
                        $("#divIncludedBonusAmountTypeDefinition").removeClass("cur");
                        $("#divIncludedBonusAmountTypeDefinition .wcon").text(res.data.IncludedBonusAmountTypeDefinition);
                    } else {
                        $("#divIncludedBonusAmountTypeDefinition").removeClass("cur");
                    }
                    if (!isNullOrEmpty(res.data.ConsumeAmountDefinition)) {
                        $("#divConsumeAmountDefinition").removeClass("cur");
                        $("#divConsumeAmountDefinition .wcon").text(res.data.ConsumeAmountDefinition);
                    } else {
                        $("#divConsumeAmountDefinition").removeClass("cur");
                    }
                    if (!isNullOrEmpty(res.data.ConsumeTimeDefinition)) {
                        $("#divConsumeTimeDefinition").removeClass("cur");
                        $("#divConsumeTimeDefinition .wcon").text(res.data.ConsumeTimeDefinition);
                    } else {
                        $("#divConsumeTimeDefinition").removeClass("cur");
                    }
                    if (!isNullOrEmpty(res.data.SerialNumberDefinition)) {
                        $("#divSerialNumberDefinition").removeClass("cur");
                        $("#divSerialNumberDefinition .wcon").text(res.data.SerialNumberDefinition);
                    } else {
                        $("#divSerialNumberDefinition").removeClass("cur");
                    }
                    if (!isNullOrEmpty(res.data.OtherSpecialDefinition)) {
                        $("#MallSpecialRuleContent").html(res.data.OtherSpecialDefinition);
                    }
                }
            },
            error: function (res) {
                App.showTips('处理失败，请重试!');
            }
        })
    }
    //获取商户积分规则类型描述
    var getShopBonusRuleTypeDesc = function (key) {
        var shopBonusRuleTypeDesc = "";
        if (shopBonusRuleTypeList.length > 0) {
            for (var i = 0; i < shopBonusRuleTypeList.length; i++) {
                var item = shopBonusRuleTypeList[i];
                if (item.Key == key) {
                    shopBonusRuleTypeDesc = item.Value;
                    break;
                }
            }
        }
        return shopBonusRuleTypeDesc;
    };
    //快速通过，指派项目点击事件
    var clickAssignMallApprove = function () {
        $("#divQuickAssignMallTips").modal('show');
    }
    //快速驳回点击事件
    var clickQuickReject = function (replyType) {
        $.uniform.update($("input[type='radio'][name='rdReply']").attr("checked", false));
        $.uniform.update($("input[type='radio'][name='rdReply'][data-ReplyType='" + replyType + "']").attr("checked", true));
        $("#reasondiv").modal('show');
    }
    //确认提交数据
    var confirmPostData = function () {
        //消费时间验证
        var tradeTime = $("#TradeTime").val();
        var createTime = $("#PosTicketCreateTime").val();
        //180天验证
        var mTradeTime = moment(tradeTime).add(180, "days").valueOf();
        var mCreateTime = moment(createTime).valueOf();
        if (mTradeTime < mCreateTime) {
            $("#TradeTimeTips").text("消费时间：" + $("#TradeTime").val());
            $("#divTradeTimeConfirm").modal('show');
            return;
        }

        //提交确认消费金额验证
        confirmAmountValid();
    }
    //提交确认消费金额验证
    var confirmAmountValid = function () {
        //消费金额验证
        var amount = $("#Amount").val();
        if (amount > 5000) {
            $("#AmountTips").text("消费金额：" + amount + "元");
            $("#divAmountConfirm").modal('show');
            return;
        }
        //提交数据
        postData(1);
    };
    //保存按钮启用或者禁用
    var btnSaveIsDisabled = function () {
        if (isShopDisabled || isAmountDisabled) {
            $('#btnSave').attr("disabled", "disabled");
        } else {
            $('#btnSave').removeAttr("disabled");
        }
    }
    //小票图片处理
    window.Recognition = {
        init: function (res) {
            var _this = this;
            var pos = [];
            //this.theme = ["#50E3C2", "#F8E71C", "#F5A623", "#E16AF9"];
            this.theme = ["#F5A623", "#50E3C2", "#E16AF9", "#F8E71C"];
            res.OcrDataList.forEach(function (item) {
                if (item.Key == "shop") {
                    ocrShop = item;
                }
                if (item.Key == "money") {
                    ocrAmountObj = item;
                }
                if (item.Key == "date") {
                    ocrTradeTimeObj = item;
                }
                if (item.Key == "no") {
                    ocrSerialNoObj = item;
                }
                if (item.Position) {
                    pos.push({ Key: item.Key, PositionList: _this.format(item.Position) });
                }
            });
            ocrList = res.OcrDataList;
            this.res = res;
            this.pos = pos;
            this.image_angle = res.ImageAngle
            // 功能开关
            this.open = true;//$("#IsOpenInvoiceDiscern").val() == "1" ? true : false;//res.open;
        },
        /*  格式化 x,y为一组
         * @parm "303,423,403,421,403,438,303,440"
         * @retun [[303,423],[403,421]]
         */
        format: function (str) {
            var position = str;
            var d = [];
            position.split(",").forEach(function (element, i) {
                if (i % 2 === 0) {
                    d.push([element]);
                } else {
                    d[d.length - 1].push(element);
                }
            });
            return d;
        },
        // 画线
        line: function (ctx, color, x1, y1, x2, y2) {
            ctx.beginPath();
            ctx.strokeStyle = color;
            ctx.lineWidth = 2;
            ctx.moveTo(x1, y1);
            ctx.lineTo(x2, y2);
            ctx.stroke();
        },
        // 画框（4个坐标，4条线，组合一个类矩形）
        rect: function (d, ctx, idx) {
            var _this = this;
            d.forEach(function (e, i) {
                j = i === d.length - 1 ? 0 : i + 1;
                _this.line(
                    ctx,
                    _this.theme[idx],
                    d[i][0],
                    d[i][1],
                    d[j][0],
                    d[j][1]
                );
            });
        },
        //   采用
        act: function (v, type, cf, code, refid) {
            //console.log(v, type);
            switch (type) {
                case "money":
                    $("#Amount").val(v);
                    $("#Amount").blur();
                    break;
                case "date":
                    $("#TradeTime").val(v);
                    $("#TradeTime").blur();
                    break;
                case "no":
                    $("#SerialNo").val(v);
                    $("#SerialNo").blur();
                    break;
                case "shop":
                    $.ajax({
                        type: "POST",
                        data: "mallId=" + $("#MallID").val() + "&name=" + v + "&shopIDStr=" + refid + "&shopCode=" + code,
                        url: mpGlobalUtils.createRequestPath("/Service/GetShopListByCondition"),
                        success: function (res) {
                            if (res != null && res.shops != null && res.shops.length > 0) {
                                $("#ShopID").val(res.shops[0].ID);
                                $("#ShopName").val(res.shops[0].Name);
                                $("#divSpan div a").find(".select2-chosen").html(res.shops[0].Name);
                                //$("#ShopName").valid();
                                shopRuleConfig($("#MallID").val(), res.shops[0].ID);
                            } else {
                                App.showTips('匹配不到商户信息');
                                //$("#lbshopDesc").text("匹配不到商户信息");
                            }
                        },
                        error: function (res) {
                            App.showTips('处理失败，请重试!');
                        }
                    })
                    break;
            }
        },
        panelAct: function (el) {
            if ($(el).text() === "收起") {
                $(el).html("展开");
                $(".recognition .box").hide();
            } else {
                $(el).html("收起");
                $(".recognition .box").show();
            }
        },
        //   panel
        panel: function () {
            //var d = this.res.OcrDataList;
            //if (d != undefined && d != null&&d!="")
            //{
            //    var _this = this;
            //    var s = "";
            //    s +=
            //      '<div class="recognition">' +
            //      '<div class="action" onclick="window.Recognition.panelAct(this)">收起</div>' +
            //      '<div class="tit">识别结果</div>';
            //    function box(item, idx) {
            //        return (
            //            '<ul class="box">' +
            //            "<li>" +
            //            item.Description +
            //            "：</li>" +
            //            '<li style="background-color:' +
            //            _this.theme[idx] +
            //            '">' +
            //            item.Value +
            //            "</li>" +
            //            "<li>置信度 " +
            //            item.Confidence * 100 +
            //            "%</li>" +
            //            '<div class="adopt" onclick="window.Recognition.act(\'' +
            //            item.Value +
            //            "','" +
            //            item.Key +
            //            "','" +
            //            item.Confidence * 100 +
            //            "')\">采用</div>" +
            //            "</ul>"
            //        );
            //        //if (item.Key != "shop") {
            //        //    return (
            //        //  '<ul class="box">' +
            //        //  "<li>" +
            //        //  item.Description +
            //        //  "：</li>" +
            //        //  '<li style="background-color:' +
            //        //  _this.theme[idx] +
            //        //  '">' +
            //        //  item.Value +
            //        //  "</li>" +
            //        //  "<li>置信度 " +
            //        //  item.Confidence * 100 +
            //        //  "%</li>" +
            //        //  '<div class="adopt" onclick="window.Recognition.act(\'' +
            //        //  item.Value +
            //        //  "','" +
            //        //  item.Key +
            //        //  "','" +
            //        //  item.Confidence * 100 +
            //        //  "')\">采用</div>" +
            //        //  "</ul>"
            //        //);
            //        //} else {
            //        //    return (
            //        //  '<ul class="box">' +
            //        //  "<li>" +
            //        //  item.Description +
            //        //  "：</li>" +
            //        //  '<li style="background-color:' +
            //        //  _this.theme[idx] +
            //        //  '">' +
            //        //  item.Value +
            //        //  "</li>" +
            //        //  "<li>置信度 " +
            //        //  item.Confidence * 100 +
            //        //  "%</li>" +
            //        //  "</ul>"
            //        //);
            //        //}
            //        //return (
            //        //  '<ul class="box">' +
            //        //  "<li>" +
            //        //  item.Description +
            //        //  "：</li>" +
            //        //  '<li style="background-color:' +
            //        //  _this.theme[idx] +
            //        //  '">' +
            //        //  item.Value +
            //        //  "</li>" +
            //        //  "<li>置信度 " +
            //        //  item.Confidence * 100 +
            //        //  "%</li>" +
            //        //  '<div class="adopt" onclick="window.Recognition.act(\'' +
            //        //  item.Value +
            //        //  "','" +
            //        //  item.Key +
            //        //  "')\">采用</div>" +
            //        //  "</ul>"
            //        //);
            //    }

            //    d.forEach(function (item, idx) {
            //        if (item.Key != "sku") {
            //            s += box(item, idx);
            //        }
            //    });

            //    s += "</div>";
            //    $(".fileupload").append(s);
            //}
        },
        //   借助canvas 渲染
        createCanvas: function (src, cb) {
            //   项目没有开启AI功能
            if (!this.open) {
                return cb(src, 0);
            }

            // 面板
            this.panel();

            var _this = this;
            var canvas = document.createElement("canvas");
            var ctx = canvas.getContext("2d");
            var pic = new Image();
            pic.setAttribute("crossOrigin", "anonymous"); // works for me
            var d = this.pos;
            console.log(d);
            pic.onload = function (e) {
                _this.transform(canvas, ctx, pic, _this.image_angle)
                ctx.drawImage(pic, 0, 0);
                ctx.restore();

                d.forEach(function (item, idx) {
                    var colorIndex = 0;
                    switch (item.Key) {
                        case "money":
                            colorIndex = 0;
                            break;
                        case "date":
                            colorIndex = 1;
                            break;
                        case "no":
                            colorIndex = 2;
                            break;
                        case "shop":
                            colorIndex = 3;
                            break;
                    };
                    _this.rect(item.PositionList, ctx, colorIndex);
                });

                cb(canvas.toDataURL(), _this.image_angle);
            };
            pic.src = src;
        },
        transform: function (canvas, ctx, pic, angel) {
            if (angel === 0) {
                canvas.width = pic.width;
                canvas.height = pic.height;
                ctx.save();
                ctx.rotate(angel * Math.PI / 180)
            } else if (angel === 90) {
                canvas.width = pic.height;
                canvas.height = pic.width;
                ctx.save();
                ctx.rotate(angel * Math.PI / 180)
                ctx.translate(0, -pic.height)
            } else if (angel === 180) {
                canvas.width = pic.width;
                canvas.height = pic.height;
                ctx.save();
                ctx.rotate(angel * Math.PI / 180)
                ctx.translate(-pic.width, -pic.height)
            } else if (angel === 270) {
                canvas.width = pic.height;
                canvas.height = pic.width;
                ctx.save();
                ctx.rotate(angel * Math.PI / 180)
                ctx.translate(-pic.width, 0)
            }
        },
        onclickAct: function (index) {
            var ocr = ocrList[index];
            if (ocr != undefined && ocr != null) {
                window.Recognition.act(ocr.Value, ocr.Key, ocr.Confidence * 100, ocr.Code, ocr.RefID);
            }
        }
    };

    //var rdObj = JSON.parse(Tools.htmlDecode(rdStr.replace(/[\'\\\/\b\f\n\r\t]/g, '')));
    //if (rdObj.ID > 0) {
    //    Recognition.init(rdObj);
    //}
    //初始化小票识别结果
    var initRecognition = function initRecognition() {
        $.ajax({
            async: false,
            type: "POST",
            data: "mallID=" + $("#MallID").val() + "&refID=" + $("#ID").val(),
            url: mpGlobalUtils.createRequestPath("/Service/GetReceiptDiscernResultByRefID"),
            success: function (res) {
                if (res.success == true && res.data != null) {
                    rdResult = res.data;
                    Recognition.init(res.data);
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);
                //App.showTips('处理失败，请重试!');
            }
        });
    }

    var showShopReceiptTemplate = function () {
        $("#shoprespectdiv").modal('show');
    }

    ///初始化输入框触发事件
    var initInputBoxEvent = function () {
        $("#Amount").blur();
        $("#SerialNo").blur();
        $("#TradeTime").blur();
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
            async: false,
            type: "Post",
            data: postData,
            url: "/api/user/OutSource/GetMallConfig",
            success: function (res) {
                if (res.data != null) {
                    consumeDay = res.data.ConsumeDay;
                    $("#ConsumeDay").html(res.data.ConsumeDay);
                    if (res.data.IsManyPhoto) {
                        $("#IsManyPhoto").removeClass("f_color999").addClass("f-green");
                        $("#IsManyPhoto").html("已开启多张图片");
                    } else {
                        $("#IsManyPhoto").removeClass("f-green").addClass("f_color999");
                        $("#IsManyPhoto").html("已关闭多张图片");
                    }
                }
            }
        });
    }

    return {
        //初始化
        init: function () {
            ////////////这个区域的初始化位置不要动/////////////
            initRecognition();
            getRVMallRuleConfig();
            getMallConfig();
            handleEdit();
            ////////////这个区域的初始化位置不要动/////////////
            window.showShopReceiptTemplate = showShopReceiptTemplate;
            window.clickQuickReject = clickQuickReject;
            window.clickAssignMallApprove = clickAssignMallApprove;
            initInputBoxEvent();
            function map_core(opt) {
                var opts = this.opts = $.extend({}, this.defaults, opt);
                this.$box = opts.box;
                // 放缩初始化
                this.multitouch();
            }

            $('#svgFrame').css({
                height: $(window).height() - 45
            })

            //$('.form-typein').css({
            //    height: $(window).height() - 185
            //})

            map_core.prototype = {
                defaults: {
                    scale: 1,
                    maxScale: 3,
                    mapGap: 0.5 // 地图移动区域边距全屏80%
                },
                init: function (str_svg) {
                    // 生成svg及初始化
                    this.createSvg(str_svg);
                },
                createSvg: function (str_svg) {
                    this.vp = this.$box.find('img');
                    // svg体系宽高
                    this.vb_w = this.vp.width();
                    this.vb_h = this.vp.height();
                    this.r_w = 1 / 2;
                    this.r_h = 1 / 2;

                    this.getLevel();
                },
                // 计算比率
                getLevel: function () {
                    var box_w = this.box_w = this.$box.width(),
                        box_h = this.box_h = this.$box.height();
                    var widthLevel = box_w / this.vb_w;
                    var heightLevel = box_h / this.vb_h;
                    // ratio初始值是满屏时比例
                    this.ratio = this.scale = this.last_scale = Math.min(widthLevel, heightLevel);
                    this.ro = this.last_ro = 0;
                    // 四周空间
                    this.mapGap_w = this.opts.mapGap * this.box_w;
                    this.mapGap_h = this.opts.mapGap * this.box_h;
                },
                // 使x,y坐标点 在scale级上居中
                getPointCenter: function (scale, ro, x, y) {
                    // 先找到视图中心点,然后比对x|y 差值,再加上svg最后一次定位
                    //this.r_w = 1 / 2;
                    //this.r_h = 1 / 2;
                    var c = this.getViewPortCenter(), scale = scale || this.ratio;
                    var ro = ro == undefined ? this.ro : ro

                    var disX = c.x - x || 0,
                        disY = c.y - y || 0,
                        getPos = this.getPosTransform(scale),
                        posX = getPos.x + disX * scale,
                        posY = getPos.y + disY * scale;
                    // 旋转后的 原点坐标
                    var res = this.getRoXY(ro, posX, posY);
                    this.map_show(scale, res.x, res.y, 'transformend', ro);
                },
                // 视口中心点
                getViewPortCenter: function () {
                    // 视口中心点的左侧占比*总长度 等于 视口中心x,y
                    return {
                        x: this.vb_w * this.r_w,
                        y: this.vb_h * this.r_h
                    }
                },
                // 获取位移, 以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
                getPosTransform: function (scale) {
                    var w = this.vb_w, h = this.vb_h;
                    return {
                        x: (this.box_w / 2 - w * this.r_w * scale),
                        y: (this.box_h / 2 - h * this.r_h * scale)
                    }
                },
                // 平移放缩地图展示
                map_show: function (scale, posX, posY, type, ro) {
                    var radian = (Math.PI / 180) * ro,
                        cos = Math.cos(radian),
                        sin = Math.sin(radian),
                        r_bound = 0, l_bound = 0,
                        t_bound = 0, b_bound = 0,
                        box_h = this.box_h,
                        box_w = this.box_w,
                        box_h1 = this.vb_h,
                        box_w1 = this.vb_w,
                        mapGap_w = this.mapGap_w,
                        mapGap_h = this.mapGap_h,
                        _res, _res_l, _res_t,
                        diff_x, diff_y;

                    if (scale < this.ratio) {
                        scale = this.ratio;
                    }
                    if (scale > this.opts.maxScale) {
                        scale = this.opts.maxScale
                    }
                    this.ro = ro;
                    this.scale = scale;
                    // 放缩,移动停止时,记录最后一次数据
                    if (type == "dragend" || type == "transformend") {
                        // 边际值算法,以左上角为原点(0,0)
                        // 左上角
                        // 地图尽可能往右下角拖拽的极值 xy(正值)
                        t_bound = mapGap_h;
                        l_bound = mapGap_w;
                        //  右下角
                        // 地图尽可能往左上角拖拽的极值 xy(负值)
                        // 先使svg右侧贴地图左边，然后再往右移动露出gap空间
                        b_bound = -box_h1 * scale + (box_h - mapGap_h);
                        r_bound = -box_w1 * scale + (box_w - mapGap_w);

                        // 变形后的 左上角坐标
                        _res = this.vp.position();
                        _res_l = _res.left;
                        _res_t = _res.top;
                        // 原始左上角 与 变形后的左上角之间diff
                        diff_x = posX - _res_l;
                        diff_y = posY - _res_t;

                        // 右边拖动达到最小值, 禁止再往右(posX 控制在极值处，极值减去diff 等于真实的左上角)
                        if (_res_l < r_bound) {
                            posX = r_bound + diff_x;
                        }
                        if (_res_t < b_bound) {
                            posY = b_bound + diff_y;
                        }
                        if (_res_l > l_bound) {
                            posX = l_bound + diff_x;
                        }
                        if (_res_t > t_bound) {
                            posY = t_bound + diff_y;
                        }
                        // 最后原点坐标
                        this.lastPosX = posX;
                        this.lastPosY = posY;
                        // r_w,r_h 以视口中心点为基点,计算左侧占比
                        var r = this.getPosRatio(scale, posX, posY);
                        this.r_w = r.r_w;
                        this.r_h = r.r_h;
                        //console.log(r)
                    }
                    if (type == "transformend") {
                        this.last_scale = scale;
                        this.last_ro = ro;
                    }
                    // 实时原点坐标
                    this.posX = posX;
                    this.posY = posY;

                    var matrix = 'matrix(' + scale * cos + ',' + scale * sin + ',' + (-scale * sin) + ',' + scale * cos + ',' + posX + ',' + posY + ')'
                    this.vp[0].style.webkitTransform = matrix;

                    $(window).trigger('transform', [type, this]);
                },
                // 获取位移比率,以容器中心点为基点,放大后左半边的占比(中心点+左位移 除以总大小)
                getPosRatio: function (scale, x, y) {
                    // 反转化，获取真实比例
                    var res = this.getRoXY(-this.ro, x, y);
                    posX = res.x;
                    posY = res.y;
                    return {
                        r_w: (this.box_w / 2 - posX) / (this.vb_w * scale),
                        r_h: (this.box_h / 2 - posY) / (this.vb_h * scale)
                    }
                },
                // 根据铺位id或x,y,计算基于视口(0,0)的x,y
                id_calcPos: function () {
                    var $area, _ref, x, y, scale = this.scale, arg = arguments;
                    if (arg.length > 1) {
                        x = arg[0] * scale + this.posX;
                        y = arg[1] * scale + this.posY;
                    } else if (arg.length == 1) {
                        $area = $('#' + arg[0]);
                        _ref = this.getAreaCenter($area);
                        x = _ref.x * scale + this.posX;
                        y = _ref.y * scale + this.posY;
                    }
                    return { x: x, y: y }
                },
                // 放缩svg
                multitouch: function () {
                    var _this = this;
                    if (this.hammertime) { return }
                    var hammertime = this.hammertime = Hammer(this.$box[0], {
                        transform_always_block: true,
                        transform_min_scale: 1,
                        drag_block_horizontal: true,
                        drag_block_vertical: true,
                        drag_min_distance: 0
                    });

                    hammertime.on('drag dragstart dragend transformstart transform transformend', function (ev) {
                        manageMultitouch(ev);
                    })
                    function manageMultitouch(ev) {
                        var posX = _this.posX, posY = _this.posY, ro = _this.ro;
                        switch (ev.type) {
                            //缩放中
                            case 'transform':
                                _this.scale = Math.max(_this.ratio, Math.min(_this.last_scale * ev.gesture.scale, _this.opts.maxScale));
                                ro = _this.last_ro + ev.gesture.rotation;
                                //以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
                                var getPos = _this.getPosTransform(_this.scale);
                                // 旋转后的原点
                                var res = _this.getRoXY(ro, getPos.x, getPos.y);
                                posX = res.x;
                                posY = res.y;
                                break;
                            case 'drag':
                                posX = ev.gesture.deltaX + _this.lastPosX;
                                posY = ev.gesture.deltaY + _this.lastPosY;
                                break;
                        }
                        // 展示地图
                        _this.map_show(_this.scale, posX, posY, ev.type, ro);
                    }
                },
                // 旋转
                getRoXY: function (ro, posX, posY) {
                    // 根据角度转化弧度来计算 cos sin
                    var radian = (Math.PI / 180) * ro;
                    var cos = Math.cos(radian);
                    var sin = Math.sin(radian);
                    var x0 = this.box_w / 2;
                    var y0 = this.box_h / 2;
                    var x1 = posX;
                    var y1 = posY;
                    var x2 = (x1 - x0) * cos - (y1 - y0) * sin + x0;
                    var y2 = (x1 - x0) * sin + (y1 - y0) * cos + y0;
                    return { x: x2, y: y2 }
                }
            }
            // 初始化地图底层
            var MCore = new map_core({ box: $('#svgFrame') });
            function loadImage(url, callback) {
                var img = new Image(); //创建一个Image对象，实现图片的预下载
                img.onload = function () {
                    img.onload = null;
                    callback(img);
                }
                img.src = url;
            }

            // 切换照片
            var curImgIdx = 0;
            var imgLen = $("#temp_imgs img").length;
            function changeImg(idx) {
                var src = $("#temp_imgs img")
                    .eq(idx)
                    .attr("src");

                Recognition.createCanvas(src, function (base64) {
                    $("#svgBox").empty();
                    $("#svgBox").append('<img ondragstart="return false">');
                    $("#svgBox img").attr("src", base64);
                    loadImage(base64, function () {
                        // 定义响应
                        MCore.init();
                        // 全屏居中
                        MCore.getPointCenter();
                    });
                    // 切换按钮状态管理
                    if (idx == 0) {
                        $(".fa-chevron-left").addClass("disabled");
                        $(".fa-chevron-right").removeClass("disabled");
                    } else if (idx == imgLen - 1) {
                        $(".fa-chevron-right").addClass("disabled");
                        $(".fa-chevron-left").removeClass("disabled");
                    } else {
                        $(".fa-chevron-right,.fa-chevron-left").removeClass(
                            "disabled"
                        );
                    }
                });
            }
            changeImg(curImgIdx);

            $('#svgFrame').bind('mousewheel', function (event, delta) {
                var dir = delta > 0 ? 'Up' : 'Down';
                if (dir == 'Up') {
                    var scale = MCore.scale * 1.1;
                    if (scale > MCore.defaults.maxScale) {
                        return
                    }
                } else {
                    var scale = MCore.scale * 0.9;
                    if (scale < MCore.ratio) {
                        return
                    }
                }
                MCore.getPointCenter(scale);
                return false;
            });

            // 缩小
            $('.fa-minus').click(function () {
                var scale = MCore.scale * 0.8;
                if (scale < MCore.ratio) {
                    return
                }
                MCore.getPointCenter(scale);
            });
            //放大
            $('.fa-plus').click(function () {
                var scale = MCore.scale * 1.2;
                if (scale > MCore.defaults.maxScale) {
                    return
                }
                MCore.getPointCenter(scale);
            });
            // 顺时针
            var xzNum = 0;
            $('.fa-repeat').click(function () {
                var scale = MCore.scale;
                xzNum = xzNum + 90;
                MCore.getPointCenter(scale, xzNum);
            });
            // 逆时针
            $('.fa-rotate-left').click(function () {
                var scale = MCore.scale;
                xzNum = xzNum - 90;
                MCore.getPointCenter(scale, xzNum);
            });


            // 单张时 隐藏切换按钮
            if (imgLen == 1) {
                $('.fa-chevron-right,.fa-chevron-left').hide();
            }
            // 上一张
            $('.fa-chevron-left').click(function () {
                if ($(this).hasClass("disabled")) { return }
                curImgIdx--;
                changeImg(curImgIdx);
            })
            // 下一张
            $('.fa-chevron-right').click(function () {
                if ($(this).hasClass("disabled")) { return }
                curImgIdx++;
                changeImg(curImgIdx);
            })

        }
    };
}();