var Edit = function () {
    var form = $('#formPosTicketBonus');
    var temporaryCardno = 0;
    var indexNum = 100;
    //新增、编辑
    var postData = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);

        var formData = form.serializeObject();
        formData.TradeTime = formData.TradeDate + " " + formData.TradeTime;
        //formData.TradeTime = inputmaskHMS(formData.TradeTime).trim();
        var userID = formData.UserID;
        userID = userID == "" ? 0 : userID;
        var cardNoMobile = formData.CardNoMobile;
        delete formData.CardNoMobile;
        delete formData.UserID;

        if (isCsTicketBonusAboveAmountUploadImage && formData.Amount > csTicketBonusAboveAmount && (imgsDataList == undefined || imgsDataList.length == 0)) {
            App.showTips("请上传小票图片， 上传图片后才可正常提交。");
            App.unblockUI(pageContent);
            return;
        }

        var consumePayList = [];
        $.each($("#divConsumePayDetail tbody tr[name='yesData']"), function (i, value) {
            consumePayList.push({
                PayType: $(value).find("td:eq(0) select").val(),
                PayNo: $(value).find("td:eq(1) input").val(),
                Amount: $(value).find("td:eq(2) input").val(),
            });
        });

        var promotionAmountSum = 0;
        var consumePromotionList = [];
        $.each($("#divConsumePromotionDetail tbody tr[name='yesData']"), function (i, value) {
            promotionAmountSum += parseInt($(value).find("td:eq(2) input").val());
            consumePromotionList.push({
                PromotionType: $(value).find("td:eq(0) select").val(),
                Desc: $(value).find("td:eq(1) input").val(),
                Amount: $(value).find("td:eq(2) input").val(),
            });
        });

        if (isNullOrEmpty(formData.OrderTotalAmount) || formData.OrderTotalAmount == "0" || formData.OrderTotalAmount == undefined) {
            formData.OrderTotalAmount = formData.Amount;
        }
        if (isNullOrEmpty(formData.PromotionTotalAmount) || formData.PromotionTotalAmount == "0" || formData.PromotionTotalAmount == undefined) {
            formData.PromotionTotalAmount = promotionAmountSum;
        }
        //if (!isNullOrEmpty(formData.CsTicketPhoto)) {
        //    formData.CsTicketPhotoList = [formData.CsTicketPhoto];
        //}
        if (imgsDataList != undefined && imgsDataList.length > 0) {
            formData.CsTicketPhotoList = imgsDataList;
            formData.CsTicketPhoto = imgsDataList[0];
        } 

        formData.ConsumePayList = consumePayList;
        formData.ConsumePromotionList = consumePromotionList;
        $("#btnSave").attr("disabled", true);
        $.ajax({
            type: "POST",
            data: "userID=" + userID + "&mallID=" + Tools.GetParam('mallID') + "&cardNoMobile=" + encodeURIComponent(encodeURIComponent(cardNoMobile)) + "&postData=" + encodeURIComponent(JSON.stringify(formData)) + "&checkCode=" + $("#CheckCode").val(),
            url: "/api/user/Pos/DoCsTicketBonusEdit",
            success: function (res) {
                if (res.success == true) {
                    //TODO 会员卡号或者手机号写入Cookie
                    setCookie("_CsTicketCardNoOrMobile", cardNoMobile, $CookieExpiresDays, '', $CookieCommonDomain);

                    window.location.href = "/Pos/CsTicketBonusEdit" + "?mallID=" + Tools.GetParam('mallID') + "&groupID=" + App.getQueryStringByName('groupID');
                }
                else {
                    $("#btnSave").attr("disabled", false);
                    App.unblockUI(pageContent);
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                $("#btnSave").attr("disabled", false);
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }
    var inputmaskHMS = function (str) {
        return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0')
    };


    //初始化图片相关数据
    var initImages = function () {
        App.uploadifive("up_TypeIcon", "上  传", 62, 35, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 98 || ph != 98) {
                        //    window.alert("请上传98像素*98像素的图片");
                        //    return false;
                        //}
                        $("#imageSrc").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 1080, 1));
                        $("#CsTicketPhoto").val(App.img_folder + "/" + resJSON.filePath);
                        $("#snapBtn").hide();
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    };

    var handleEdit = function () {
        var cardNoOrMobile = getCookie("_CsTicketCardNoOrMobile");
        if (!isNullOrEmpty(cardNoOrMobile)) {
            //TODO 显示会员卡或者手机号
            $("#DivCardNoMobileTips").show();
            $("#ACardNoMobileTips").text(cardNoOrMobile);
            $("#iptCardNoMobileTips").val(cardNoOrMobile);
        }
        $('#CardNoMobile').focus();
        //商家列表
        $("#ShopID").select2({
            placeholder: "商户名/快速查询号",
            minimumInputLength: 1,
            multiple: false,
            ajax: {
                type: "POST",
                url: "/api/user/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: Tools.GetParam('mallID'),
                        name: term, // search term
                        limit: 10
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data?.Data?.Shops
                    };
                }
            },
            id: function (obj) {
                return obj.Id;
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
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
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
                $("#ContShopName").val(shop.Name);
                $("#ShopID").val(shop.Id);
                $("#ShopName").val(shop.Name);

                if ((!shop.IsBonusShop && shop.IsBonusShop != undefined)) {
                    $("#NotBonusShopDiv").show();
                } else {
                    $("#NotBonusShopDiv").hide();
                }
                //强单号商户判断
                if ((shop.IsStrongSerialNumberShop && shop.IsStrongSerialNumberShop != undefined)) {
                    //流水号验证
                    validSerialNo();
                    $("#lbSerialNo").html('<span class="required">*</span>交易流水号：');
                } else {
                    //移除必填验证
                    //form.validate().resetForm();
                    $("#SerialNo").rules('remove', 'required');
                    //$("#SerialNo").closest(".has-error").removeClass("has-error");
                    $("#SerialNo").valid();
                    $("#lbSerialNo").html('交易流水号：');
                }
                return shop.Name;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });

        //通过
        $('#btnSave').click(function () {
            //$("#CardNoMobile").blur();
            if (form.validate().form()) {
                var amount = $("#Amount").val();
                if (amount >= 100000) {
                    if (confirm("您输入的消费金额较大，确认要继续吗？")) {
                        postData();
                    }
                } else {
                    postData();
                }
            }
        });

        if (shopName != "") {
            var div1 = $("#divSpan div a").find(".select2-chosen");
            $(div1).html(shopName);
        }

        $("#btnback").click(function () {
            window.location.href = "/Pos/CsTicketBonusList" + "?mallID=" + Tools.GetParam('mallID') + "&groupID=" + App.getQueryStringByName('groupID');
        });

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNoMobile").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
            //$("#CardNoMobile").blur();
        }

        if ($("#CardNoMobile").val() != "") {
            $("#CardNoMobile").blur();
        }

        //Inputmask("y-m-d h:s:s", {placeholder:'____-__-__ __:__:00'}).mask($("#TradeTime"));
        //$("#TradeTime").inputmask("datetime", {
        //    inputFormat: "yyyy-mm-dd HH:MM:ss",
        //    outputFormat: "yyyy-mm-dd HH:MM:ss",
        //    inputEventOnly: false,
        //    placeholder: '___ __ __ __ __ 000'
        //});

        $("#TradeDate").inputmask("datetime", {
            inputFormat: "yyyy-mm-dd",
            outputFormat: "yyyy-mm-dd",
            inputEventOnly: false,
            placeholder: '___ __ __',
            oncomplete: function () {
                $("#TradeTime").focus()
            }
        });
        // 新增模式下，若 TradeDate 为空则默认填入今天日期
        if (!$("#TradeDate").val()) {
            var today = new Date();
            var yyyy = today.getFullYear();
            var mm = String(today.getMonth() + 1).padStart(2, '0');
            var dd = String(today.getDate()).padStart(2, '0');
            $("#TradeDate").val(yyyy + '-' + mm + '-' + dd);
        }

        $("#TradeTime").inputmask("datetime", {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        });

        var detailShow = getCookie("_CsTicketDetailShow");
        if (!isNullOrEmpty(detailShow) && detailShow == "true") {
            $("#btnIsShowDetail").attr("data-IsShow", true);
            $("#btnIsShowDetail").find("i").removeClass("icon-arrow-down").addClass("icon-arrow-up");
            $("#btnIsShowDetail").find("span").text("收起详细字段");
            $("#divPayPromotionDetail").attr("style", "display:block");
        }

        $("#btnIsShowDetail").click(function () {
            var isShow = $(this).attr("data-IsShow");
            if (isShow == "true") {
                $(this).attr("data-IsShow", false);
                $(this).find("i").removeClass("icon-arrow-up").addClass("icon-arrow-down");
                $(this).find("span").text("展开详细字段");
                $("#divPayPromotionDetail").attr("style", "display:none");

                setCookie("_CsTicketDetailShow", "false", $CookieExpiresDays, '', $CookieCommonDomain);

            } else {
                $(this).attr("data-IsShow", true);
                $(this).find("i").removeClass("icon-arrow-down").addClass("icon-arrow-up");
                $(this).find("span").text("收起详细字段");
                $("#divPayPromotionDetail").attr("style", "display:block");

                setCookie("_CsTicketDetailShow", "true", $CookieExpiresDays, '', $CookieCommonDomain);
            }
        });

        //最近录入会员卡号或者手机号事件
        $("#ACardNoMobileTips").click(function () {
            var iptCardNoMobileTips = $("#iptCardNoMobileTips").val();
            $("#CardNoMobile").val(iptCardNoMobileTips);
            $("#CardNoMobile").blur();
        });

        //AI小票识别
        $('#ReceiptDiscernBtn').click(function () {
            var pageContent = $('form');
            App.blockUI(pageContent, false);

            if (imgsDataList == undefined || imgsDataList.length == 0) {
                App.showTips('请上传小票！');
                return;
            }

            var imgIndex = $("#smallImgsList div[class='imgitem active']").index();
            //var csTicketPhoto = imgsDataList[0];
            var csTicketPhoto = imgsDataList[$("#smallImgsList div[class='imgitem active']").index()];
            //图片未选中默认取最后一张上传图片
            if (imgIndex == -1) {
                csTicketPhoto = imgsDataList.findLast(t => t);
            }

            $("#ReceiptDiscernBtn").attr("disabled", true);
            $.ajax({
                type: "POST",
                data: "photo=" + csTicketPhoto + "&mallID=" + Tools.GetParam('mallID'),
                url: "/api/user/Pos/DoReceiptDiscern",
                success: function (res) {
                    if (res.success == true) {
                        var ocrData = res.Data;
                        if (ocrData != null && ocrData.length > 0) {
                            $("#CheckCode").val(res.checkCode);
                            var shopOcr = ocrData.find(t => t.Key == "shop");
                            var amountOcr = ocrData.find(t => t.Key == "money");
                            var tradeTimeOcr = ocrData.find(t => t.Key == "date");
                            if (tradeTimeOcr != undefined && !isNullOrEmpty(tradeTimeOcr.Value) && String.prototype.trim.call(tradeTimeOcr.Value) !== "") {
                                var date = tradeTimeOcr.Value.split(' ');
                                $("#TradeDate").val(date[0]);
                                $("#TradeTime").val(date[1]);
                                $("#TradeTime").blur();
                            }
                            if (amountOcr != undefined && !isNullOrEmpty(amountOcr.Value)) {
                                $("#Amount").val(amountOcr.Value);
                                $("#Amount").blur();
                            }
                            if (shopOcr != undefined && !isNullOrEmpty(shopOcr.Value)) {
                                $.ajax({
                                    type: "POST",
                                    data: "mallId=" + Tools.GetParam('mallID') + "&name=" + shopOcr.Value + "&shopIDStr=" + shopOcr.RefID + "&shopCode=" + shopOcr.Code,
                                    url: "/api/user/Service/GetShopListByCondition",
                                    success: function (res) {
                                        if (res.success) {
                                            res.shops = res.Data?.Shops
                                            $("#ShopID").val(res.shops[0].ID);
                                            $("#ShopName").val(res.shops[0].Name);
                                            $("#divSpan div a").find(".select2-chosen").html(res.shops[0].Name);
                                        } else {
                                            App.showTips('匹配不到商户信息');
                                        }
                                    },
                                    error: function (res) {
                                        App.showTips('处理失败，请重试!');
                                    }
                                })
                            }
                        } else {
                            App.showTips("未识别到小票");
                        }
                    }
                    else {
                        App.showTips(res.Message);
                    }

                    $("#ReceiptDiscernBtn").attr("disabled", false);
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    $("#ReceiptDiscernBtn").attr("disabled", false);
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        });

        //积分预计算
        $("#btnCheckBonus").click(function () {
            if (form.validate().form()) {
                var pageContent = $('form');
                App.blockUI(pageContent, false);

                var formData = form.serializeObject();
                formData.TradeTime = formData.TradeDate + " " + formData.TradeTime;
                //formData.TradeTime = inputmaskHMS(formData.TradeTime).trim();
                var userID = formData.UserID;
                userID = userID == "" ? 0 : userID;
                var cardNoMobile = formData.CardNoMobile;
                delete formData.CardNoMobile;
                delete formData.UserID;

                var consumePayList = [];
                $.each($("#divConsumePayDetail tbody tr[name='yesData']"), function (i, value) {
                    consumePayList.push({
                        PayType: $(value).find("td:eq(0) select").val(),
                        PayNo: $(value).find("td:eq(1) input").val(),
                        Amount: $(value).find("td:eq(2) input").val(),
                    });
                });

                var promotionAmountSum = 0;
                var consumePromotionList = [];
                $.each($("#divConsumePromotionDetail tbody tr[name='yesData']"), function (i, value) {
                    promotionAmountSum += parseInt($(value).find("td:eq(2) input").val());
                    consumePromotionList.push({
                        PromotionType: $(value).find("td:eq(0) select").val(),
                        Desc: $(value).find("td:eq(1) input").val(),
                        Amount: $(value).find("td:eq(2) input").val(),
                    });
                });

                if (isNullOrEmpty(formData.OrderTotalAmount) || formData.OrderTotalAmount == "0" || formData.OrderTotalAmount == undefined) {
                    formData.OrderTotalAmount = formData.Amount;
                }
                if (isNullOrEmpty(formData.PromotionTotalAmount) || formData.PromotionTotalAmount == "0" || formData.PromotionTotalAmount == undefined) {
                    formData.PromotionTotalAmount = promotionAmountSum;
                }
                //if (!isNullOrEmpty(formData.CsTicketPhoto)) {
                //    formData.CsTicketPhotoList = [formData.CsTicketPhoto];
                //}
                if (imgsDataList != undefined && imgsDataList.length > 0) {
                    formData.CsTicketPhotoList = imgsDataList;
                    formData.CsTicketPhoto = imgsDataList[0];
                }

                formData.ConsumePayList = consumePayList;
                formData.ConsumePromotionList = consumePromotionList;

                $("#btnCheckBonus").attr("disabled", true);
                $.ajax({
                    type: "POST",
                    data: "userID=" + userID + "&mallID=" + Tools.GetParam('mallID') + "&cardNoMobile=" + encodeURIComponent(encodeURIComponent(cardNoMobile)) + "&postData=" + encodeURIComponent(JSON.stringify(formData)),
                    url: "/api/user/Pos/DoConsumeBonusCheck",
                    success: function (res) {
                        if (res.success == true) {
                            $("#spCheckBonus").text(res.Bonus);
                        }
                        else {
                            App.showTips(res.Message);
                        }
                        App.unblockUI(pageContent);
                        $("#btnCheckBonus").attr("disabled", false);
                    },
                    error: function (res) {
                        $("#btnCheckBonus").attr("disabled", false);
                        App.unblockUI(pageContent);
                        App.showTips('处理失败，请重试!');
                    }
                });
            }
        });


        // 币种调整
        $("input[name='Currency']").change(function (e) {
            let currentCurrency = $(e.currentTarget).val();

            refreshCurrency(currentCurrency);

        });

        $("#CurrencyAmount").change(function (e) {
            let currentCurrency = $("input[name='Currency']:checked").val();

            refreshCurrency(currentCurrency);

        });

        $("#Amount").change(function (e) {
            //consumeAmountRemind小于等于0时，表示不用提示
            if (consumeAmountRemind > 0) {
                if ($("#Amount").val() > consumeAmountRemind) {
                    $("#AmountRemindDiv span").html("当前录入金额超过" + consumeAmountRemind + "，请确认金额是否录入有误");
                    $("#AmountRemindDiv").attr("style", "display:block");
                } else {
                    $("#AmountRemindDiv").attr("style", "display:none");
                }
            }

        });

        /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/

        //swfobject.addDomLoadEvent(function () {
        //    var swf = new fullAvatarEditor("/assets/plugins/fullavatareditor/fullAvatarEditor.swf", "/assets/plugins/fullavatareditor/expressInstall.swf", "swfContainer", {
        //        id: 'swf',
        //        upload_url: '/Service/UploadPosImage',
        //        src_upload: 1,
        //        tab_visible: false,
        //        tab_active: 'webcam',
        //        width: 620,
        //        height: 420,
        //        webcam_box_width: 620,
        //        webcam_box_height: 400,
        //        avatar_box_border_width: 0,
        //        //avatar_sizes: '800*800',
        //        browse_box_width: 620,
        //        browse_box_height: 400,
        //        src_box_width: 620,
        //        src_box_height: 400,
        //    }, function (msg) {
        //        switch (msg.code) {
        //            //case 1: alert("页面成功加载了组件！"); break;
        //            //case 2: alert("已成功加载默认指定的图片到编辑面板。"); break;
        //            case 3:
        //                if (msg.type == 1) {
        //                    alert("摄像头已准备就绪但用户未允许使用！");
        //                }
        //                else if (msg.type == 2) {
        //                    alert("摄像头被占用！");
        //                }
        //                break;
        //            case 5:
        //                if (msg.type == 0) {
        //                    $("#imageSrc").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + msg.content.path, 1080, 1));
        //                    $("#CsTicketPhoto").val(App.img_folder + "/" + msg.content.path);
        //                    $(".modal-header button").click();
        //                    $("#snapBtn").hide();
        //                }
        //                break;
        //        }
        //    });
        //    // 拍照
        //    $('#photoBtn').click(function () { swf.call("pressShutter"); $('#uploadBtn').show(); });
        //    // 上传
        //    $('#uploadBtn').click(function () { swf.call("upload"); });
        //});


    }

    var refreshCurrency = function (currentCurrency){
        var exchangeRate = $("#ExchangeRate").val();//人民币转港币汇率
        var revExchangeRate = $("#RevExchangeRate").val();//港币转人民币汇率
        var currencyAmount = $("#CurrencyAmount").val() || 0; // 消费单金额，可能为0，或者nul

        var currencyDesc = '';//汇率提示文案
        var amount = 0;//消费金额 = 消费单金额 * 人民币汇率
        var targetCurrencyAmountDesc = 0; //消费单金额汇率提示： 当前币种汇率currencyRate *  new decimal(currencyAmount);
        if (currentCurrency == 1) {
            //人民币
            currencyDesc = "1人民币=" + (exchangeRate) + "港币";
            amount = currencyAmount;
            targetCurrencyAmountDesc = (exchangeRate * currencyAmount).toFixed(2) + "港币";
        } else if (currentCurrency == 2) {
            //港币
            currencyDesc = "1港币=" + (revExchangeRate) + "人民币";
            amount = (currencyAmount * revExchangeRate).toFixed(2);
            targetCurrencyAmountDesc = (currencyAmount * revExchangeRate).toFixed(2) + "人民币";
        }

        $("#CurrencyDesc span").html(currencyDesc);
        $("#Amount").val(amount);
        $("#TargetCurrencyAmount span").html(targetCurrencyAmountDesc);

        if (consumeAmountRemind > 0) {
            if ($("#Amount").val() > consumeAmountRemind) {
                $("#AmountRemindDiv span").html("当前录入金额超过" + consumeAmountRemind + "，请确认金额是否录入有误");
                $("#AmountRemindDiv").attr("style", "display:block");
            } else {
                $("#AmountRemindDiv").attr("style", "display:none");
            }
        }
    }

    // 判断浮点数value是否大于0
    jQuery.validator.addMethod("isFloatGteZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value > 0;
    }, "请输入大于0的值");
    // 判断浮点数value是否大于等于0
    jQuery.validator.addMethod("isFloatAndZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value >= 0;
    }, "请输入大于等于0的值");

    jQuery.validator.addMethod("MaskDate", function (value, element) {
        return value.indexOf("_") <= 0;
    }, "格式不正确");

    var validateOP = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                TradeDate: {
                    required: true,
                    MaskDate: true
                },
                TradeTime: {
                    required: true,
                    MaskDate: true
                },
                CardNoMobile: {
                    required: true,
                    MaskDate: true
                },
                Amount: {
                    required: true,
                    //number: true,
                    isFloatAndZero: true,
                    maxlength: 11,
                    max: 99999999
                },
                ShopName: {
                    required: true,
                },
                Desc: {
                    maxlength: 30
                },
                OpDesc: {
                    maxlength: 100
                }

            },

            messages: {
                TradeDate: {
                    required: "请输入消费日期",
                    MaskDate: "日期格式不正确"
                },
                TradeTime: {
                    required: "请输入消费时间",
                    MaskDate: "时间格式不正确"
                },
                CardNoMobile: {
                    required: function () {
                        $("#lab_CardNo").text('');
                        $("#lab_Mobile").text('');
                        $("#lab_MallCardLevel").text('');
                        $("#lab_MallCardBonus").text('');
                        $("#lab_CreateTime").text('');
                        $("#lab_ApplyTime").text('');
                        $("#lab_MallCardDetail").unbind("click");
                        $("#divMallCardInfo").hide();
                        return "请输入会员卡号/手机号";
                    },
                },
                ShopName: {
                    required: "请输入商户名称"
                },
                Amount: {
                    required: "请输入消费金额",
                    //number: "请输入合法数字",
                    isFloatAndZero: "请输入大于等于0的值",
                    maxlength: "最多输入11位",
                    max: "最大输入99999999"
                },
                Desc: {
                    maxlength: "三十个汉字以内"
                },
                OpDesc: {
                    maxlength: "一百个汉字以内"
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

        $("#CardNoMobile").blur(function () {
            //$(this).val($(this).val().replace(/\s+/g, ""));
            if ($(this).valid() == false) {
                $("#lab_CardNo").text('');
                $("#lab_Mobile").text('');
                //$("#lab_MallCardLevel").text('');
                $("#lab_UserName").text('');
                $("#lab_MallCardBonus").text('');
                $("#lab_CreateTime").text('');
                $("#lab_ApplyTime").text('');
                $("#lab_MallCardDetail").unbind("click");
                $("#divMallCardInfo").hide();

                isGetUserBonusHistory(false);
                return;
            }
            $.ajax({
                type: "POST",
                data: "cardNoMobile=" + encodeURIComponent(encodeURIComponent($(this).val())) + "&mallId=" + Tools.GetParam('mallID'),
                url: "/api/user/Bonus/CheckUserBonusAdd",
                success: function (res) {
                    if (res.success == false) {
                        res = res.Data
                        var gotoUrl = "/Member/MallMemberEdit?mallID=" + Tools.GetParam('mallID');
                        if (Menu.crmType == 3) {
                            gotoUrl = SiteDomain_CRMMp + gotoUrl;
                        }
                        var str = '<a style="color:blue;margin-left:15px;" target="_blank" href="' + gotoUrl + '">去新增会员</a>';
                        $("#UserID").closest('.form-group').addClass('has-error');
                        $("#UserID").closest('.form-group').find('.help-block').html(res.Message + str);
                        $("#UserID").val("");

                        $("#lab_CardNo").text('');
                        $("#lab_Mobile").text('');
                        //$("#lab_MallCardLevel").text('');
                        $("#lab_UserName").text('');
                        $("#lab_MallCardBonus").text('');
                        $("#lab_CreateTime").text('');
                        $("#lab_ApplyTime").text('');
                        //$("#lab_MallCardDetail>a").attr("href", "#");
                        $("#lab_MallCardDetail").unbind("click");
                        $("#divMallCardInfo").hide();

                        isGetUserBonusHistory(false);
                    } else {
                        $("#UserID").val(res.UserId);

                        $("#lab_CardNo").text(res.CardNo + " (" + res.CardTitle + ")");
                        $("#lab_Mobile").text(res.Mobile);
                        //$("#lab_MallCardLevel").text(res.CardTitle);
                        if (res.UserName != "" && res.UserName != null && res.UserName != undefined) {
                            $("#lab_UserName").text(res.UserName);
                        } else {
                            $("#lab_UserName").text("");
                        }

                        $("#lab_MallCardBonus").text(res.Bonus);
                        $("#lab_CreateTime").text(res.CreateTime);
                        $("#lab_ApplyTime").text(res.ApplyTime);
                        //$("#lab_MallCardDetail>a").attr("href", "/Member/MallMemberDetail/" + res.mallCardID + "?mallID=" + res.MallID);
                        $("#lab_MallCardDetail").unbind("click");
                        $("#lab_MallCardDetail").click(function () {
                            window.open("/Member/UserInfoDetail?userid=" + res.UserId + "&mallID=" + res.MallID + "");
                        });
                        $("#divMallCardInfo").show();

                        isGetUserBonusHistory(true);
                    }

                },
                error: function (res) {
                    $("#UserID").val("");

                    $("#lab_CardNo").text('');
                    $("#lab_Mobile").text('');
                    //$("#lab_MallCardLevel").text('');
                    $("#lab_UserName").text('');
                    $("#lab_MallCardBonus").text('');
                    $("#lab_CreateTime").text('');
                    $("#lab_ApplyTime").text('');
                    //$("#lab_MallCardDetail>a").attr("href", "#");
                    $("#lab_MallCardDetail").unbind("click");
                    $("#divMallCardInfo").hide();
                }
            });
        });


        $("#CurrencyAmount").inputmask("decimal", { digits: 2, allowMinus: false });

        $("#Amount").inputmask("decimal", { digits: 2, allowMinus: false });

        $("#OrderTotalAmount").inputmask("decimal", { digits: 2, allowMinus: false });

        $("#PromotionTotalAmount").inputmask("decimal", { digits: 2, allowMinus: false });
    }
    //添加消费支付详情
    var addConsumePayDetail = function () {
        var newRowID = indexNum = indexNum + 1;
        var payType_newRowID = "PayType_" + newRowID;
        var payNo_newRowID = "PayNo_" + newRowID;
        var payAmount_newRowID = "PayAmount_" + newRowID;
        var thtml = '<tr name="yesData"><td><div class="form-group" style="margin:0;"><select name="' + payType_newRowID + '" class="form-control"><option value="">请选择</option>';
        thtml += $("#consPayType").val();
        thtml += '</select ></div></td ><td><div class="form-group" style="margin:0;"><input type="text" name="' + payNo_newRowID + '" class="form-control"></div></td><td><div class="form-group" style="margin:0;"><input type="text" maxlength="11" name="' + payAmount_newRowID + '" class="form-control"></div></td><td>';
        thtml += '<a href="javascript:void(0);" class="btn default btn-xs black" onclick="delConsumePayDetail(this);"><i class="icon-trash"></i>删除 </a></td></tr>';

        $("#divConsumePayDetail tbody").append(thtml);

        var addtr = $('#divConsumePayDetail tbody').find("tr[name='yesData']:last");
        //初始化验证
        validFieldPayType($(addtr).find("td:eq(0)").find("[name='" + payType_newRowID + "']"));
        validFieldPayAmount($(addtr).find("td:eq(2)").find("[name='" + payAmount_newRowID + "']"));
    };

    //添加消费优惠详情
    var addConsumePromotionDetail = function () {
        var newRowID = indexNum = indexNum + 1;
        var promotionType_newRowID = "PromotionType_" + newRowID;
        var promotionDesc_newRowID = "PromotionDesc_" + newRowID;
        var promotionAmount_newRowID = "PromotionAmount_" + newRowID;
        var thtml = '<tr name="yesData"><td><div class="form-group" style="margin:0;"><select name="' + promotionType_newRowID + '" class="form-control"><option value="">请选择</option>';
        thtml += $("#consPromotionType").val();
        thtml += '</select ></div></td ><td><div class="form-group" style="margin:0;"><input type="text" name="' + promotionDesc_newRowID + '" class="form-control"></div></td><td><div class="form-group" style="margin:0;"><input type="text" maxlength="11" name="' + promotionAmount_newRowID + '" class="form-control"></div></td><td>';
        thtml += '<a href="javascript:void(0);" class="btn default btn-xs black" onclick="delConsumePayDetail(this);"><i class="icon-trash"></i>删除 </a></td></tr>';

        $("#divConsumePromotionDetail tbody").append(thtml);

        var addtr = $('#divConsumePromotionDetail tbody').find("tr[name='yesData']:last");
        //初始化验证
        validFieldPromotionType($(addtr).find("td:eq(0)").find("[name='" + promotionType_newRowID + "']"));
        validFieldPromotionAmount($(addtr).find("td:eq(2)").find("[name='" + promotionAmount_newRowID + "']"));
    };

    //初始化消费详情相关规则
    function validConsumeDetailInit() {
        $.each($("#divConsumePromotionDetail tbody tr[name='yesData']"), function (i, value) {
            var promotionType_newRowID = "PromotionType_" + i;
            var promotionAmount_newRowID = "PromotionAmount_" + i;
            //初始化验证
            validFieldPromotionType($(value).find("td:eq(0)").find("[name='" + promotionType_newRowID + "']"));
            validFieldPromotionAmount($(value).find("td:eq(2)").find("[name='" + promotionAmount_newRowID + "']"));
        });
        $.each($("#divConsumePayDetail tbody tr[name='yesData']"), function (i, value) {
            var payType_newRowID = "PayType_" + i;
            var payAmount_newRowID = "PayAmount_" + i;

            //初始化验证
            validFieldPayType($(value).find("td:eq(0)").find("[name='" + payType_newRowID + "']"));
            validFieldPayAmount($(value).find("td:eq(2)").find("[name='" + payAmount_newRowID + "']"));
        });
    }

    //积分历史列表
    var offsetTops = 1050;
    var pageIndex = 1;
    var searchBonusData = function (isFirst) {
        if (isFirst) {
            pageIndex = 1;
            $("#bonusTable tbody tr").remove();
            $("#bonusTable tfoot tr td").text("");
        }
        pageIndex = pageIndex || 1;

        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&uid=" + $("#UserID").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;

        //var pageContent = $('#bonusTable').closest('.portlet');
        var pageContent = $('#bonusTable');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Member/GetBonusHistoryListByUser",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    res.data = res.Data?.BonusHistoryList
                    $("#bonusTable tfoot").remove();
                    var bonusStr = "";
                    for (var i = 0; i < res.data.length; i++) {
                        bonusStr += "<tr class='tableTheadTbodyTr'><td>" + res.data[i].MallName + "</td><td>" + res.data[i].BonusTime + "</td><td class='esip-150' title=" + res.data[i].BonusType + ">" + res.data[i].BonusType + "</td><td class='esip-150' title=" + res.data[i].Desc + ">" + res.data[i].Desc + "</td><td>" + res.data[i].Bonus + "</td></tr>";
                    }

                    if (bonusStr != "") {
                        $("#bonusTable tbody tr").addClass("tableTheadTbodyTr");
                        $("#bonusTable tbody").append(bonusStr);
                    }

                    if (res.data.length == 0 && $("#bonusTable tbody tr").length == 0) {
                        $("#bonusTable").append('<tfoot><tr><td style="text-align:center" colspan="5">暂无数据....</td></tr></tfoot>');
                    } else
                        if (res.data.length < 20) {
                            $("#bonusTable").append('<tfoot><tr><td style="text-align:center" colspan="5">已加载全部数据....</td></tr></tfoot>');
                        } else {
                            $("#bonusTable").append('<tfoot><tr><td style="text-align:center" colspan="5"><a href="#" onclick="searchBonusData();">点击加载更多....</a></td></tr></tfoot>');
                        }

                    $("#bonusTable tbody").animate({ scrollTop: offsetTops }, 0);

                    pageIndex += 1;
                    offsetTops += 700;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var isGetUserBonusHistory = function (isSel) {
        if (!isGetBonusHistory) {
            return;
        }

        if (isSel) {
            searchBonusData(true);
        } else {
            $("#bonusTable tbody tr").remove();
            $("#bonusTable tfoot tr").remove();
        }
    }

    //添加规则
    function validFieldPayType(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择支付方式" } });
    }

    //添加规则
    function validSerialNo() {
        $("#SerialNo").rules("remove");
        $("#SerialNo").rules("add", { required: true, messages: { required: "请输入流水号" } });
    }

    function validFieldPayAmount(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, isFloatAndZero: true, maxlength: 11, max: 99999999, messages: { required: "请填写支付金额", isFloatAndZero: "请输入大于等于0的值", maxlength: "最多输入11位", max: "最大输入99999999" } });
        $(obj).inputmask("decimal", { digits: 2, allowMinus: false });
    }
    function validFieldPromotionType(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择优惠类型" } });
    }
    function validFieldPromotionAmount(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, isFloatGteZero: true, maxlength: 11, max: 99999999, messages: { required: "请填写优惠金额", isFloatGteZero: "请输入大于0的值", maxlength: "最多输入11位", max: "最大输入99999999" } });
        $(obj).inputmask("decimal", { digits: 2, allowMinus: false });
    }
    //删除消费优惠明细
    var delConsumePromotionDetail = function (obj) {
        $(obj).closest("tr").remove();
    }
    //删除消费优惠明细
    var delConsumePayDetail = function (obj) {
        $(obj).closest("tr").remove();
    }

    var pic_img = $('.pic img')[0],
        count = 0,
        mo = 1,
        flag = true,
        _rotate = "",
        _deg = 0,
        _wid = mo * 400,
        _hei = mo * 400;
    // 旋转缩放函数
    function rotate_img() {
        _deg = count * 90;
        _rotate = 'rotate(' + _deg + 'deg)';
        scale = 'scale(' + mo + ')';
        pic_img.style.webkitTransform = _rotate + scale;
        if (mo != 1) {
            $('.pic img').css({
                "top": 200 * (mo - 1),
                "left": 200 * (mo - 1)
            });
        } else {
            $('.pic img').css({
                "top": 0,
                "left": 0
            });
        }
    }

    //$('.pic img').dblclick(function () {
    //    if (flag) {
    //        mo += 1;
    //        rotate_img();
    //        if (mo == 4) {
    //            flag = false;
    //            //$(this).html('<i class="fa fa-search"></i>缩小');
    //        }
    //    } else {
    //        mo -= 1;
    //        rotate_img();
    //        if (mo == 1) {
    //            flag = true;
    //            //$(this).html('<i class="fa fa-search"></i>放大');
    //        }
    //    }
    //});
    $('.left-deg').click(function () {
        --count;
        if (count == -4) {
            count = 0;
        }
        rotate_img();
    });
    $('.right-deg').click(function () {
        ++count;
        if (count == 4) {
            count = 0;
        }
        rotate_img();
    });

    return {
        init: function () {
            form = $('#formPosTicketBonus')
            validateOP();
            handleEdit();
            initImages();
            validConsumeDetailInit();

            window.addConsumePayDetail = addConsumePayDetail;
            window.addConsumePromotionDetail = addConsumePromotionDetail;
            window.delConsumePromotionDetail = delConsumePromotionDetail;
            window.delConsumePayDetail = delConsumePayDetail;
            window.searchBonusData = searchBonusData;
        }
    };
}();