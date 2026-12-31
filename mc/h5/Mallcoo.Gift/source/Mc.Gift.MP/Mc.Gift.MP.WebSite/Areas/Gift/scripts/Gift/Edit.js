var Edit = function () {

    var form = $('#formInfo');
    var inputCount = 0;
    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true
                },
                StockCount: {
                    required: true,
                    min: 0,
                    digits: true,
                    compareThirdCount: true
                },
                MaxChangeCount: {
                    required: true,
                    min: 0,
                    digits: true
                },
                OrderRank: {
                    required: true,
                    min: 0,
                    digits: true,
                },
                //Photo: {
                //    required: true
                //},
                OnlineTime: {
                    required: true
                },
                OfflineTime: {
                    required: true,
                    compareOnlineTime: true
                },
                ExchangeStartTime: {
                    required: true
                },
                ExchangeEndTime: {
                    required: true,
                    compareExchangeTime: true
                },

                Bonus: {
                    required: true,
                    digits: true
                },
                MPPrice: {
                    digits: true,
                },
                Content: {
                    checkImg: true
                },
                MarketPrice:
                {
                    required: false,
                    min: 0.01,
                    max: 1000000,
                    isValidatePrice: true
                },
                PayMoney:
                {
                    required: false,
                    min: 0.01,
                    max: 1000000,
                    isValidatePrice: true
                },
                Photo: {
                    Photo: '#PhotoList .yz-uploadimg-item'
                },
                DiscountPrice: {
                    DiscountCheck: true
                },
                DiscountBonus: {
                    digits: true,
                    DiscountCheck: true
                },
                LabelName: {
                    required: true,
                },
                NewPeopleGiftStartTime: {
                    compareNewPeopleGiftTime: true
                },
                NewPeopleGiftEndTime: {
                    compareNewPeopleGiftTime: true
                },
                NewPeopleGiftDay: {
                    compareNewPeopleGiftTime: true,
                    min: 1,
                    max: 999,
                    digits: true
                },
                LimitCount: {
                    LimitCount: true,
                    min: 0,
                    digits: true
                }
            },

            messages: {
                Name: {
                    required: "请填写礼品名称"
                },
                StockCount: {
                    required: "请填写库存数",
                    digits: "请输入整数",
                    min: "库存数必须为大于等于0的整数",
                    compareThirdCount: "库存不能大于第三方实时库存"
                },
                MaxChangeCount: {
                    required: "请填写限购数量",
                    digits: "请输入整数",
                    min: "限购数量必须为大于等于0的整数"
                },
                OrderRank: {
                    required: "请填写排序权重",
                    digits: "请输入整数",
                    min: "排序权重必须为大于等于0的整数"
                },
                //Photo: {
                //    required: "请上传礼品图片"
                //},
                OnlineTime: {
                    required: "请选择上架时间",
                },
                OfflineTime: {
                    required: "请选择下架时间",
                    compareOnlineTime: "下架时间不能小于上架时间"
                },

                ExchangeStartTime: {
                    required: "请选择兑换开始时间"
                },
                ExchangeEndTime: {
                    required: "请选择兑换结束时间",
                    //compareExchangeTime: "兑换结束时间不能小于兑换开始时间"
                },
                Bonus: {
                    required: "所需积分",
                    digits: "所需积分为大于等于0的整数",
                },
                MPPrice: {
                    digits: "所需积分为大于等于0的整数",
                },
                Content: {
                    checkImg: "请上传图片，不要直接粘贴图片"
                },
                MarketPrice:
                {
                    min: "市场价不能小于0.01",
                    max: "市场价不能大于1000000",
                },
                PayMoney: {
                    min: "支付金额不能小于0.01",
                    max: "支付金额不能大于1000000",
                },
                LabelName: {
                    required: "请输入标签",
                }

            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                if ($(element).attr("name") == "DiscountPrice" || $(element).attr("name") == "DiscountBonus") {
                    var id = $(element).attr("id")
                    $('span[for="' + id + '"]').addClass('has-error')
                    $(element).addClass('has-error')
                } else
                if ($(element).attr("name") == "NewPeopleGiftEndTime" || $(element).attr("name") == "NewPeopleGiftStartTime") {
                    $(element)
                        .closest('.col-md-4').addClass('has-error');
                }
                else if ($(element).attr("name") == "NewPeopleGiftDay") {
                    $(element)
                        .closest('.col-md-10').addClass('has-error');
                }
                else if ($(element).attr("name") == "LabelName") {
                    $(element)
                        .closest('td').addClass('has-error');
                }
                else {
                    $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
                }
            },

            unhighlight: function (element) { // revert the change done by hightlight
                if ($(element).attr("name") == "DiscountPrice" || $(element).attr("name") == "DiscountBonus") {
                    var id = $(element).attr("id")
                    $('span[for="' + id + '"]').removeClass('has-error')
                    $(element).removeClass('has-error')
                } else
                if ($(element).attr("name") == "NewPeopleGiftEndTime" || $(element).attr("name") == "NewPeopleGiftStartTime") {
                    $(element)
                        .closest('.col-md-4').removeClass('has-error');
                }
                else if ($(element).attr("name") == "NewPeopleGiftDay") {
                    $(element)
                        .closest('.col-md-10').removeClass('has-error');
                }
                else if ($(element).attr("name") == "LabelName") {
                    $(element)
                        .closest('td').removeClass('has-error');
                }
                else {
                    $(element)
                        .closest('.form-group').removeClass('has-error'); // set error class to the control group
                }
            },

            errorPlacement: function (error, element) {
                if ($(element).attr("name") == "DiscountPrice" || $(element).attr("name") == "DiscountBonus")
                {
                    error.appendTo(element.closest('.col-md-7'));
                }else 
                if ($(element).attr("name") == "NewPeopleGiftEndTime" || $(element).attr("name") == "NewPeopleGiftStartTime") {
                    error.appendTo(element.closest('.col-md-4'));
                }
                else if ($(element).attr("name") == "NewPeopleGiftDay") {
                    error.appendTo(element.closest('.col-md-10'));
                }
                else if ($(element).attr("name") == "LabelName") {
                    //error.appendTo(element.closest('td'));
                }
                else {
                    error.appendTo(element.closest('.col-md-9'));
                }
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
        // 验证折扣价
        jQuery.validator.addMethod("DiscountCheck", function (value, element) {
            var ele = $(element)
            if (!$("#IsOpenDiscount").is(':checked')) {
                return true
            }
            if ($(element).closest(".row").css('display') == "none") {
                return true
            }
            if (ele.attr("name") == "DiscountPrice") {
                if ($("input[name='PayType']:checked").val() != '1') {
                    return true
                }
                if (!value || parseFloat(value) <= 0) {
                    return false;
                }
                if (!App.isPrice(value)) {
                    return false;
                }
                if (value > parseFloat($("#PayMoney").val() || '0')) {
                    return false;
                }
            }
            if (ele.attr("name") == "DiscountBonus") {
                if (!value) {
                    return false;
                }
                if (parseFloat(value) < 0) {
                    return false;
                }
                if (value > parseFloat($("#Bonus").val() || '0')) {
                    return false;
                }
            }
            return true
        }, function (params, element) {
            var ele = $(element)
            var value = ele.val();
            if (ele.attr("name") == "DiscountPrice") {
                if (!value || parseFloat(value) <= 0) {
                    return "会员优惠价支付金额必须大于0元";
                }
                if (!App.isPrice(value)) {
                    return "会员优惠价支付金额最多保留两位小数";
                }
                if (value > parseFloat($("#PayMoney").val() || '0')) {
                    return "会员优惠价支付金额不能高于默认支付金额";
                }
            }
            if (ele.attr("name") == "DiscountBonus") {
                if (!value) {
                    return "会员优惠价支付积分未录入";
                }
                if (parseFloat(value) < 0) {
                    return "会员优惠价支付积分不能小于0";
                }
                if (value > parseFloat($("#Bonus").val() || '0')) {
                    return "会员优惠价支付积分不能高于默认积分值";
                }
            }
        });
        //验证商品图片
        jQuery.validator.addMethod("Photo", function (value, element, param) {
            if ($(param).find("img").length >= 10) {
                $("#uploadimg").addClass("disabled");
            } else {
                $("#uploadimg").removeClass("disabled");
            }
            return $(param).find("img").length > 0
        }, "请上传礼品图片");
        jQuery.validator.addMethod('checkImg', function (value, element) {
            return !(/(src="data:image\/)/gi.test(value));
        }, '请上传图片，不要直接粘贴图片');
        jQuery.validator.addMethod("compareOnlineTime", function (value, element) {//上架时间
            return !App.compareDateTime($("#OnlineTime").val() + " " + $('#OnlineTime_time').val(), value + " " + $('#OfflineTime_time').val());
        }, "上架时间不能小于下架时间");
        jQuery.validator.addMethod("compareExchangeTime", function (value, element) {//上架时间

            //if (VoucherCouponObj != null && VoucherCouponObj.IsFixedDate && VoucherCouponObj.FixedDateEnd.indexOf("0001") == -1) {
            //    if (moment(VoucherCouponObj.FixedDateEnd) < moment(value)) {
            //        $(element).data('error-msg', '兑换结束时间不得晚于券过期时间');
            //        return false;
            //    }
            //}
            //else
            //if ($("#VoucherCouponYXQ").text().indexOf("至") > 0)// 编辑
            //{
                // 券列表
                value = value + " " + $('#ExchangeEndTime_time').val()
                var isValid = true;
                var cps = $("#couponBody").find("td[name='VoucherCouponYXQ']")
                cps.each(function (idx,vl) {
                    if ($(vl).text().indexOf("至") > 0) {
                        var yxqVal = $(vl).text();
                        var yxqVals = yxqVal.split('至')
                        if (yxqVals.length > 1) {
                            var temp_date = $.trim(yxqVals[1]);
                            if (temp_date.split(" ").length == 1) {
                                temp_date += " 23:59:59";
                            }
                            if (moment(temp_date) < moment(value)) {
                                $(element).data('error-msg', '兑换结束时间不得晚于券过期时间');
                                isValid = false;
                                return false;
                            }
                        }
                    }
                    else if ($(vl).text().indexOf("-") > 0 && $(vl).text().length > 20) {
                        var yxqVal = $(vl).text();
                        var yxqVals = [yxqVal.substr(0, 10), yxqVal.substr(20, 10)]
                        if (yxqVals.length > 1) {
                            var temp_date = $.trim(yxqVals[1]);
                            if (temp_date.split(" ").length == 1) {
                                temp_date += " 23:59:59";
                            }
                            if (moment(temp_date) < moment(value)) {
                                $(element).data('error-msg', '兑换结束时间不得晚于券过期时间');
                                isValid = false;
                                return false;
                            }
                        }
                    }
                })
                if (!isValid)
                    return isValid;
            //}
            if (App.compareDateTime($("#ExchangeStartTime").val() + " " + $('#ExchangeStartTime_time').val(), value)) {
                $(element).data('error-msg', '兑换结束时间不能小于兑换开始时间');
                return false;
            }
            return true;
        }, function (params, element) {
            return $(element).data('error-msg');
        });
        jQuery.validator.addMethod("compareThirdCount", function (value, element) {//库存校验
            if ($($("#GiftType option:selected")[0]).data("type") == "CRMGift") {
                // 使用第三方crm
                if (parseInt($("#ThirdStockCount").val()) < parseInt(value)) {
                    return false;
                }
            }
            return true;
        }, "库存不能大于第三方实时库存");

        jQuery.validator.addMethod("isValidatePrice", function (value, element) {//库存校验
            if (value == "" || value == null) {
                return true;
            }
            return App.isPrice(value);
        }, "最多保留两位小数");

        jQuery.validator.addMethod("compareNewPeopleGiftTime", function (value, element) {//新用户专享
            if (!$("#IsNewPeopleGift").is(':checked')) {
                return true;
            }
            var attrName = $(element).attr("name");
            var npgt = $("input[name='NewPeopleGiftType']:checked").val() || '0';
            if (npgt == 1)// 按固定时段
            {
                var ttitle = attrName == "NewPeopleGiftStartTime" ? "请选择开始时间" : "请选择结束时间"
                if (!value && attrName != "NewPeopleGiftDay") {
                    $(element).data('error-msg', ttitle);
                    return false;
                }
                if (attrName == "NewPeopleGiftStartTime" && App.compareDateTime(value, $("input[name='NewPeopleGiftEndTime']").val())) {
                    $(element).data('error-msg', '结束时间需晚于开始时间');
                    return false;
                }
                if (attrName == "NewPeopleGiftEndTime" && App.compareDateTime($("input[name='NewPeopleGiftStartTime']").val(), value)) {
                    $(element).data('error-msg', '结束时间需晚于开始时间');
                    return false;
                }
            }
            else if (npgt == 2)// 按固定天数
            {
                if (!value && attrName == "NewPeopleGiftDay") {
                    $(element).data('error-msg', "请输入大于0的整数");
                    return false;
                }
            }
            else {
                App.showTips("请选择新人专享配置");
                return false;
            }
            return true;
        }, function (params, element) {
            return $(element).data('error-msg');
        });

        jQuery.validator.addMethod("LimitCount", function (value, element) {//库存校验
            var isSelected = $("#IsLimitStock").is(':checked');
            if (isSelected) {
                //return false;
                var LimitCount = $("#LimitCount").val()
                if (LimitCount) {
                    if (parseInt(LimitCount) < 1) {
                        return false;
                    }
                } else {
                    return false;
                }
            }
            return true;
        }, "限制库存不能小于1");
        if ($.validator) {
            $.validator.prototype.elements = function () {
                var validator = this,
                    rulesCache = {};
                return $([]).add(this.currentForm.elements)
                    .filter(":input")
                    .not(":submit, :reset, :image, [disabled]")
                    .not(this.settings.ignore)
                    .filter(function () {
                        var elementIdentification = this.id || this.name;
                        !elementIdentification && validator.settings.debug && window.console && console.error("%o has no id nor name assigned", this);
                        if (elementIdentification in rulesCache || !validator.objectLength($(this).rules()))
                            return false;
                        rulesCache[elementIdentification] = true;
                        return true;
                    });
            };
        }
        $(".npgdatetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            startView: 2,
            minView: 2,
            maxView: 2,
            language: 'cn'
        });

        //$(".form_datetime").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd hh:ii',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    language: 'cn'
        //});
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        }).on('changeDate', function (ev) {
            $(this).find('input').focus().blur();
        });
        //文本框输入时分秒
        $(".inputmask_as_time").inputmask("hh:mm:ss", { "placeholder": "hh:mm:ss" });
        //$('#OnlineTime').daterangepicker({
        //    "timePicker": true,
        //    "singleDatePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "autoUpdateInput": false,
        //    "locale": {
        //        "applyLabel": "确认",
        //        "cancelLabel": "删除",
        //        "format": "YYYY-MM-DD HH:mm:ss"
        //    },
        //    "startDate": moment().format('YYYY-MM-DD HH:mm:ss'),
        //}
        //    //, function(start, end, label) {
        //    //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
        //    //}
        //);

        //$('#OnlineTime').on('apply.daterangepicker', function (ev, picker) {
        //    $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        //});

        //$('#OnlineTime').on('cancel.daterangepicker', function (ev, picker) {
        //    $(this).val('');
        //});

        //$('#OfflineTime').daterangepicker({
        //    "timePicker": true,
        //    "singleDatePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "autoUpdateInput": false,
        //    "locale": {
        //        "applyLabel": "确认",
        //        "cancelLabel": "删除",
        //        "format": "YYYY-MM-DD HH:mm:ss"
        //    },
        //    "startDate": moment().format('YYYY-MM-DD HH:mm:ss'),
        //}
        //    //, function(start, end, label) {
        //    //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
        //    //}
        //);

        //$('#OfflineTime').on('apply.daterangepicker', function (ev, picker) {
        //    $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        //});

        //$('#OfflineTime').on('cancel.daterangepicker', function (ev, picker) {
        //    $(this).val('');
        //});
        //$('#ExchangeStartTime').daterangepicker({
        //    "timePicker": true,
        //    "singleDatePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "autoUpdateInput": false,
        //    "locale": {
        //        "applyLabel": "确认",
        //        "cancelLabel": "删除",
        //        "format": "YYYY-MM-DD HH:mm:ss"
        //    },
        //    "startDate": moment().format('YYYY-MM-DD HH:mm:ss'),
        //}
        //    //, function(start, end, label) {
        //    //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
        //    //}
        //);

        //$('#ExchangeStartTime').on('apply.daterangepicker', function (ev, picker) {
        //    $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        //});

        //$('#ExchangeStartTime').on('cancel.daterangepicker', function (ev, picker) {
        //    $(this).val('');
        //});

        //$('#ExchangeEndTime').daterangepicker({
        //    "timePicker": true,
        //    "singleDatePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "autoUpdateInput": false,
        //    "locale": {
        //        "applyLabel": "确认",
        //        "cancelLabel": "删除",
        //        "format": "YYYY-MM-DD HH:mm:ss"
        //    },
        //    "startDate": moment().format('YYYY-MM-DD HH:mm:ss'),
        //}
        //    //, function(start, end, label) {
        //    //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
        //    //}
        //);

        //$('#ExchangeEndTime').on('apply.daterangepicker', function (ev, picker) {
        //    $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        //});

        //$('#ExchangeEndTime').on('cancel.daterangepicker', function (ev, picker) {
        //    $(this).val('');
        //});

       

        $.each($("input[name='DiscountPrice']"), function (i, v) {
            form.validate().element($(v))
        })
        $.each($("input[name='DiscountBonus']"), function (i, v) {
            form.validate().element($(v))
        })

        //礼品列表
        $("#CrmItemNo").select2({
            placeholder: "请输礼品名称",
            minimumInputLength: 0,
            ajax: {
                type: "POST",
                url: "/Gift/Gift/GetThirdGiftList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        name: term, // search term
                        limit: 100,
                        mallID: $("#mallID").val(),
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.cards
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            initSelection: function (element, callback) {
                form.find(".select2-chosen").text($("#Name").val());
            },
            formatResult: cardFormatResult, // omitted for brevity, see the source of this page
            formatSelection: cardFormatSelection, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });

        $('#btnSave').click(function () {
            saveCategory();
        });

        $("#IsHaveThumbnail").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked") {
                $(this).val(true);
                $("#ThumbnailDiv").show();
            }
            else {
                $(this).val(false);
                $("#ThumbnailDiv").hide();
            }
        });

        $("#IsNeedConfirmTakePlace").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked") {
                $(this).val(true);
            }
            else {
                $(this).val(false);
            }
        });

        $("#IsLimitStock").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked") {
                $(this).val(true);
                $("#IsLimitStockDiv").show();
            }
            else {
                $(this).val(false);
                $("#IsLimitStockDiv").hide();
            }
        });

        $("#IsRefund").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked") {
                $(this).val(true);
                $("div.IsRefundDiv").show();
            }
            else {
                $(this).val(false);
                $("div.IsRefundDiv").hide();
            }
        });

        $("#IsAdvancedRestriction").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked") {
                $(this).val(true);
                $("#AdvancedRestrictionDiv").show();
            }
            else {
                $(this).val(false);
                $("#AdvancedRestrictionDiv").hide();
            }
        });

        if ($("#IsLhCustom").val() == 1 && $("#ID").val() <= 0)// 龙湖定制
        {
            var cp = {
                "ID": $("#LhCustomCouponID").val(),
                "RuleNo": $("#LhCustomCouponNo").val(),
                "Name": "礼品兑换券",
                "StoreCount": 10000,
                "StoreOverCount": 10000,
                "Verification": 1,
                "JoinShopList": [],
                "IsPwdForVerify": false,
                "FixedDateEnd": "长期有效",
                "YXQ": "",
                "TypeName": "礼品券",
                "StatuName": "审核成功.",
                "IsFixedDate": false
            };
            doAddContent(cp)
        }
        //图片排序初始化
        $('.yz-uploadimg-list').sortable({
            items: ".yz-uploadimg-item",
            cursor: 'move',
            opacity: '.7',
            scroll: false,
            placeholder: 'yz-uploadimg-item yz-uploadimg-item--placeholder',
            update: function (event, ui) {

            }
        }).disableSelection();

        $(document).on('click', '#PhotoList .yz-file-clear', function () {
            $(this).parent(".yz-uploadimg-item").remove();
            $("#Photo").valid();
        });

        $(document).on('change', '#StockCount', function (e,f) {
            var curr_count = parseInt($(this).val())
            // 修改锁定库存
            if (inputCount == 0)
                inputCount = curr_count
            var rows = $("#couponBody tr");
            var lockCounts = []
            rows.each(function (idx, v) {
                // 设置数量
                var setCount = parseInt($(v).find("input[name='CouponECount']").val())
                // 可用库存
                var haveCount = parseInt($(v).find("td[name='storeOverCount']").text())
                // 锁定库存
                var lockCount = setCount * curr_count
                if (lockCount <= haveCount) {
                    lockCounts.push(lockCount)
                }
            });
            if (lockCounts.length == rows.length) {
                rows.each(function (idx, v) {
                    $(v).find("td[name='lockCount']").text(lockCounts[idx])
                    var coupon = coupons[idx]
                    console.log(coupon)
                    coupon.LockCount = lockCounts[idx];
                    console.log(coupons)
                })
                inputCount = curr_count
            }
            else {
                App.showTips('券锁定库存大于券可用库存,请调整券数量');
                $("#StockCount").val(inputCount);
            }
        });
        

        $(document).delegate("#CouponTd", "click", function () {
            if(confirm("是否确定删除该券?"))
            {
                var deleteRowIndex = $(this).data("index")
                var coupon = coupons.splice(deleteRowIndex, 1)
                if (coupon.PlatformType !=1) {
                    isHavaWxCoupon = false
                }
                couponRuleNos.splice(deleteRowIndex, 1)
                $(this).parents('tr').remove();
                VoucherCouponObj = null;
                if ($("#ExchangeStartTime").val() != "") {
                    form.validate().element($("#ExchangeStartTime"))
                }
                $("#CouponTd").each(function (i, v) {
                    $(v).attr("data-index", i)
                })
                formatIsMPGiftUseNow()
                console.log(coupons)
                console.log(couponRuleNos)
            }
            
        });
    }

    //判断
    var formatIsMPGiftUseNow = function ()
    {
        debugger
        var hasShopCoupon = false
        $("#couponBody tr").each(function (i, v) {
            /*  $(v).attr("data-index", i)*/
            var verification = $(v).find("td").eq(6).text();
            if (verification == "商家") {
                hasShopCoupon = true
            }
        })
        if (hasShopCoupon) {
            $("#IsMPGiftUseNow").removeAttr('checked').closest("span").removeClass("checked");
            $("#IsMPGiftUseNow").prop('disabled', "disabled")
        } else {
            $("#IsMPGiftUseNow").removeAttr('disabled')
        }
    }
    //格式化下列表选项
    var cardFormatResult = function (card) {
        var markup = "<table class='movie-result'><tr>";
        markup += "<td valign='top'><h5 style='margin-left:5px;'>" + card.Title + "</h5>";
        markup += "</td></tr></table>"

        return markup;
    }

    //选中方法
    var cardFormatSelection = function (card) {
        $("#Name").val(card.Title);
        $("#CrmGiftName").val(card.Title);
        $("#Bonus").val(card.Point);
        $("#StockCount").val(card.StockCount);
        $("#ItemNo").val(card.ID);
        // 设置库存、积分不可改变
        $("#Bonus").attr("readonly", "readonly");
        $("#ItemNo").attr("readonly", "readonly");
        //$("#StockCount").attr("readonly", "readonly");
        $("#ThirdStockCount").val(card.StockCount);
        // 客服台礼品
        $("#MPPrice").val(card.Point);
        $("#MPPrice").attr("readonly", "readonly");
        // 附加字段
        if (card.Remark != "" && card.Remark != null) {
            $("#Remark").val(card.Remark);
        }
        else {
            $("#Remark").val("");
        }

        return card.Title;
    }

    var saveCategory = function () {
        if (form.validate().form()) {
            $("input[name ='MallCardTypeIDList']").removeAttr("disabled")
            var data = form.serializeObject();
            $("input[name ='MallCardTypeIDList']").attr("disabled")
            var pageContent = $('.portlet-body');

            App.blockUI(pageContent, false);
            /***********************库存限制 开始*/
            var isLimitStock = $("#IsLimitStock").is(':checked');
            if (!isLimitStock) {
                data.LimitStockType = 0;
                data.LimitCount = 0;
                data.LimitStockCount = data.StockCount;
            } else {
                data.LimitStockType = $("#LimitStockType option:selected").val()
                data.LimitCount = $("#LimitCount").val()
                data.LimitStockCount = data.LimitCount
            }
            /***********************库存限制 结束*/
            /***********************退款 开始*/
            var isRefund = $("#IsRefund").is(':checked');
            data.IsRefund = isRefund
            data.GiftType = $($("#GiftType option:selected")[0]).data("type")
            if (data.GiftType != "MallCooGift") {
                data.IsRefund = false;
                data.RefundInfo = null;
            } else {
                if (!isRefund) {
                    data.RefundInfo = null;
                } else {
                    var isAnyTimeRefund = $("#IsAnyTimeRefund").is(':checked');
                    var isExpireAutoRefund = $("#IsExpireAutoRefund").is(':checked');
                    var isRefundAudit = $("#IsRefundAudit").is(':checked');
                    var isWholeRefund = $("#IsWholeRefund").is(':checked');
                    if (!isAnyTimeRefund && !isExpireAutoRefund) {
                        App.unblockUI(pageContent);
                        App.showTips('请选择退款方式');
                        return false;
                    }
                    data.RefundInfo = {
                        IsAnyTimeRefund: isAnyTimeRefund,
                        IsExpireAutoRefund: isExpireAutoRefund,
                        IsRefundAudit: isRefundAudit,
                        IsWholeRefund: isWholeRefund
                    }
                }
            }
           
            /***********************退款 结束*/

            /***********防刷开始 */
            data.IsCaptcha = $("#IsCaptcha").is(':checked');
            /***********防刷结束 */
            data.Photos = [];
            $("#PhotoList .yz-uploadimg-item img").each(function () {
                data.Photos.push($(this).attr("Mc_Url"));
            })
            if (data.Photos.length <= 0) {
                App.unblockUI(pageContent);
                App.showTips('请上传礼品图片');
                return false;
            }
            data.IsWheelPlanting = $("#IsWheelPlanting").is(':checked');
            if (!data.IsWheelPlanting) {
                data.WheelPlantingRate = 0
            }
            if ($("#IsHaveThumbnail").val() == "true" && $("#Thumbnail").val() == "") {
                App.unblockUI(pageContent);
                App.showTips('请上传列表图片');
                return false;
            }


            if (data.CRMGiftNoCoupon == 0 && $("#CouponTd").length == 0 && parseInt(data.ID) <= 0) {
                App.unblockUI(pageContent);

                App.showTips('请选择投放的券!');
                return false;
            }
            /***********************上下架时间 开始*/
            data.OnlineTime = data.OnlineTime + " " + $("#OnlineTime_time").val()
            data.OfflineTime = data.OfflineTime + " " + $("#OfflineTime_time").val()
            /***********************上下架时间 结束*/

            /***********************兑换时间 开始*/
            data.ExchangeStartTime = data.ExchangeStartTime +" "+ $("#ExchangeStartTime_time").val()
            data.ExchangeEndTime = data.ExchangeEndTime + " " + $("#ExchangeEndTime_time").val()
            /***********************兑换时间 结束*/

            if ($($("#GiftType option:selected")[0]).data("type") == "CRMGift") {
                // 使用第三方crm
                if ($("#CrmItemNo").val() == "" && parseInt(data.ID) <= 0) {
                    App.unblockUI(pageContent);
                    App.showTips('请从pos系统中选择礼品');
                    return false;
                }
            }

            // 分类 GiftCategoryName
            data.GiftCategoryName = $($("#GiftCategoryID option:selected")[0]).data("name");

            data.PayType = $("input[name='PayType']:checked").val();

            //if (data.PayType == "1")// 混合支付
            //{
            //    if ((parseInt($("#Bonus").val()) || 0) < 0) {
            //        App.unblockUI(pageContent);
            //        App.showTips('混合支付积分必须大于等于0');
            //        return false;
            //    }
            //}
            //if (parseInt(data.ID) <= 0 || parseInt(data.Status)==0) {
                //会员卡类型
                var mallCardTypeList = [];
                data.IsNeedCard = $("#IsNeedCard").is(':checked');
                var showCids = []
                if (data.IsNeedCard) {
                    if (data.MallCardTypeIDList != null && data.MallCardTypeIDList != '') {
                        var mallCardTypeIDList = data.MallCardTypeIDList.split(',');
                        if (mallCardTypeIDList.length > 0) {
                            $.each($("#MallcardTypeListDiv span[class='checked']"), function (i, v) {
                                mallCardTypeList.push({
                                    ID: $(v).find("[name='MallCardTypeIDList']").val(),
                                    Name: $.trim($(v).parent().parent().text().replace(/[\r\n]/g, "")),
                                    IsVipCard: $(v).find("[name='MallCardTypeIDList']").data("vip")
                                });
                                showCids.push($(v).find("[name='MallCardTypeIDList']").val() + "-" + $(v).find("[name='MallCardTypeIDList']").data("vip"))
                            });
                        }
                        else {
                            App.unblockUI(pageContent);
                            App.showTips('请选择对应的会员类型');
                            return false;
                        }
                    } else {
                        App.unblockUI(pageContent);
                        App.showTips('请选择对应的会员类型');
                        return false;
                    }

                }
                else {
                    $.each($("#MallcardTypeListDiv span"), function (i, v) {
                        mallCardTypeList.push({
                            ID: $(v).find("[name='MallCardTypeIDList']").val(),
                            Name: $.trim($(v).parent().parent().text().replace(/[\r\n]/g, "")),
                            IsVipCard: $(v).find("[name='MallCardTypeIDList']").data("vip")
                        });
                        showCids.push($(v).find("[name='MallCardTypeIDList']").val() + "-" + $(v).find("[name='MallCardTypeIDList']").data("vip"))
                    });
                }


                // 优惠价
                data.IsOpenDiscount = $("#IsOpenDiscount").is(':checked');
                
                var isValid = true;
                var isErrMsg = "";
                var discountPrices = []
                if (data.IsOpenDiscount) {
                    // 优惠价
                    $.each($("#OpenDiscountListDiv div[class='row']"), function (i, v) {
                        var cid = $(v).data("cid")
                        var cindex = showCids.indexOf(cid);
                        if (cindex != -1) {
                            var dp = 0;
                            if (data.PayType == "1") {
                                dp = parseFloat($(v).find("input[name='DiscountPrice']").val() || '0')
                                if (dp <= 0) {
                                    isErrMsg = '会员优惠价支付金额必须大于0；';
                                    isValid = false;
                                    return false;
                                }
                                if (!App.isPrice(dp)) {
                                    isErrMsg = '会员优惠价支付金额最多保留两位小数；';
                                    isValid = false;
                                    return false;
                                }
                                if (dp > parseFloat(data.PayMoney)) {
                                    App.unblockUI(pageContent);
                                    isValid = false;
                                    isErrMsg = '会员优惠价支付金额不能高于默认支付金额；';
                                    return false;
                                }
                            }

                            if (!$(v).find("input[name='DiscountBonus']").val()) {
                                isValid = false;
                                isErrMsg = '会员优惠价支付积分未录入；';
                                return false;
                            }
                            var db = parseInt($(v).find("input[name='DiscountBonus']").val() || "0")
                            if (db < 0) {
                                isValid = false;
                                isErrMsg = '会员优惠价支付积分不能小于0；';
                                return false;
                            }
                            if (db > parseInt(data.Bonus)) {
                                isValid = false;
                                isErrMsg = '会员优惠价支付积分不能高于默认积分值';
                                return false;
                            }
                            var cur_discount = mallCardTypeList[cindex];
                            cur_discount.Price = dp
                            cur_discount.Bonus = db
                            cur_discount.Icon = $(v).data("icon")
                            cur_discount.DiscountID = $(v).data("discountid")
                            discountPrices.push(cur_discount)
                        }
                    })

                    if (!isValid) {
                        App.unblockUI(pageContent);
                        App.showTips(isErrMsg);
                        return false;
                    }
                }
                data.DiscountPrices = discountPrices;
            //}
            data.IsMPGift = $("#IsMPGift").is(':checked');
            if (data.IsMPGift)// 客服台礼品
            {
                data.IsMPGiftUseNow = $("#IsMPGiftUseNow").is(':checked');
                data.IsOnlyMPGift = $("#IsOnlyMPGift").is(':checked');
                if ($("#MPPrice").val() == "") {
                    App.unblockUI(pageContent);
                    App.showTips('客服台价格为大于等于0的正整数!');
                    return false;
                }
            }
            else {
                data.MPPrice = 0;
                data.IsMPGiftUseNow = false
                data.IsOnlyMPGift =false
            }

            // 领取地点
            data.IsShowTakePlace = $("#IsShowTakePlace").is(':checked');
            if (data.IsShowTakePlace && data.TakePlace == "") {
                App.unblockUI(pageContent);
                App.showTips('请输入领取/兑换地点!');
                return false;
            }

            // 市场价
            var mkPrice = $("#MarketPrice").val();
            if (mkPrice != "" && !App.isPrice(mkPrice)) {
                App.unblockUI(pageContent);
                App.showTips('市场价为最多保留两位小数的数值!');
                return false;
            }

            if (!data.IsNeedCard)
                mallCardTypeList = [];
            data.MallCardTypeList = mallCardTypeList;
            data.VoucherCoupons = coupons;

            if (data.CRMGiftNoCoupon == 0 && coupons.length == 0 && parseInt(data.ID) <= 0) {
                App.unblockUI(pageContent);
                App.showTips('请选择投放的券');
                return false;
            }

            //if (data.CRMGiftNoCoupon == 0 && parseInt(data.ID) <= 0 && CouponStoreCount < parseInt($("#StockCount").val())) {
            //    App.unblockUI(pageContent);
            //    App.showTips('礼品库存数量不能大于投放券的可用数量');
            //    return false;
            //}

            // 新人专享
            data.IsNewPeopleGift = $("#IsNewPeopleGift").is(':checked');
            if (data.IsNewPeopleGift) {
                var npgrule = { CreateStartTime: null, CreateEndTime: null, Day:null}
                npgrule.NewPeopleGiftType = $("input[name='NewPeopleGiftType']:checked").val();
                if (npgrule.NewPeopleGiftType == 1) {
                    npgrule.CreateStartTime = $("input[name='NewPeopleGiftStartTime']").val()+" 00:00:00";
                    npgrule.CreateEndTime = $("input[name='NewPeopleGiftEndTime']").val() + " 23:59:59";
                }
                else {
                    npgrule.Day = $("input[name='NewPeopleGiftDay']").val();
                }
                data.NewPeopleGiftRule = npgrule;
            }


            // 礼品说明
            var gdesc = data.Content;
            delete data.Content;
            var exdesc = data.ExchangeDesc;
            delete data.ExchangeDesc;


            data.IsNotShowInGiftList = $("#IsNotShowInGiftList").is(':checked');
            data.IsNotShowSellStock = $("#IsNotShowSellStock").is(':checked');
            data.IsNeedVIPCard = $("#IsNeedVIPCard").is(':checked');
            data.DiscountCoreConfigInfoID = $("#DiscountCoreConfigInfoID").val()||"";
            data.IsDiscountUpdate = $("#IsDiscountUpdate").val() || 0

            //标签
            var labels = []; 
            $("#divLabels tbody tr").each((function (index, element) {
                $input = $(element).find(':first-child input')
                value = $input.val();
                if (!value) {
                    App.showTips('请输入标签');
                    return false;
                }
                labels.push(value)
            }))
            if (labels.length>3) {
                App.showTips('最多可创建3个标签');
                return false;
            }
            data.Labels = labels
            data.IsShare = $("#IsShare").is(':checked');
            // 转发内容
            data.ShareContent = {
                Content: data.ShareContentContent,
                Title: data.ShareContentTitle,
                Photo: data.ShareContentPhoto
            };

            if (data.IsAdvancedRestriction != "true") {
                data.AdvancedRestriction = 1;
                data.WeekRestriction = 0;
            }
            console.log(data)
            var postData = {
                postData: JSON.stringify(data),
                content: window.filterXSSVal(gdesc),
                desc: window.filterXSSVal(exdesc),
                CopyGift: $("#CopyGift").val()
            };
            console.log(postData)
            $.ajax({
                url: "/Gift/Gift/SaveGift",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            //window.opener.location.reload();
                            window.close();
                            //setTimeout(function () { window.location.href = "/Gift/Gift/Edit?mallID=" + $("#mallID").val() + "&ID=" + res.ID + "&groupID=6"; }, 500);
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var handleUploadify = function () {
        //App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
        //    var length = $('#PhotoList .yz-uploadimg-item').find("img").length;
        //    if (length >= 10) {
        //        window.alert("最多上传10张!");
        //        $("#Photo").valid();
        //        return false;
        //    }
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "gif" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG、GIF格式的图片");
        //                return false;
        //            }
        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传小于4M的礼品图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (pw / ph != 1 / 1 && pw / ph != 75 / 32) {
        //                    window.alert("请上传宽、高比为75:32或1:1的礼品图片");
        //                    return false;
        //                }
        //                if (pw < 750)                        {
        //                    window.alert("请上传最小宽度为750px的礼品图片");
        //                    return false;
        //                }
        //                //if (pw / ph != 1 / 1) {
        //                //    if (ph < 320) {
        //                //        window.alert("请上传最小宽度为320px的礼品图片");
        //                //        return false;
        //                //    }
        //                //    if (pw / ph != 75 / 32) {
        //                //        window.alert("请上传宽、高比为75:32的礼品图片");
        //                //        return false;
        //                //    }
        //                //}
        //                $("#PhotoList").append('<div class="yz-uploadimg-item"><span class= "yz-file-clear"></span ><img alt="" src="' + upUrl + '" Mc_Url="' + App.img_folder + "/" + resJSON.filePath + '" height="64"></div>');
        //                $("#Photo").valid();
        //                //$("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
        //                //$("#Photo").val(App.img_folder + "/" + resJSON.filePath);

        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});
        $('.LogoUploadify').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [PhotoSize_Width, PhotoSize_Height],
                'autoCropWidth': PhotoSize_Width,
                'autoCropHeight': PhotoSize_Height,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "LogoUploadify") {
                    var resJSON = data.resJSON;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    $("#PhotoList").append('<div class="yz-uploadimg-item"><span class= "yz-file-clear"></span ><img alt="" src="' + upUrl + '" Mc_Url="' + App.img_folder + "/" + resJSON.filePath + '" height="64"></div>');
                    $("#Photo").valid();
                    /* $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));*/
                    $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        })
    }

    var delPhoto = function () {
        $("#imgLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Photo").val("");
    }


    var ThumbnailUploadify = function () {
        $('.ThumbnailUploadify').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [ThumbnailSize_Width, ThumbnailSize_Height],
                'autoCropWidth': ThumbnailSize_Width,
                'autoCropHeight': ThumbnailSize_Height,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "ThumbnailUploadify") {
                    var resJSON = data.resJSON;
                    $("#imgThumbnail").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#Thumbnail").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        })
        //App.uploadifive("ThumbnailUploadify", "上传", 56, 25, "divThumbnailForUploadify", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "gif" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG、GIF格式的图片");
        //                return false;
        //            }

        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传小于4M的礼品图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (ph < 375) {
        //                    window.alert("请上传最小宽度为375px的图片");
        //                    return false;
        //                }
        //                if (pw / ph != 1 / 1) {
        //                    window.alert("请上传宽、高比为1:1的图片");
        //                    return false;
        //                }
        //                $("#imgThumbnail").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
        //                $("#Thumbnail").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});
    }

    var delThumbnailPhoto = function () {
        $("#imgThumbnail").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Thumbnail").val("");
    }

    var sharePhotoUploadify = function () {
        $('.SharePhotoUploadify').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [5, 4],
                'autoCropWidth':500,
                'autoCropHeight': 400,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "SharePhotoUploadify") {
                    var resJSON = data.resJSON;
                    $("#imgSharePhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        })
        //App.uploadifive("SharePhotoUploadify", "上传", 56, 25, "divSharePhotoForUploadify", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG格式的图片");
        //                return false;
        //            }

        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传小于4M的礼品图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (pw != 500 || ph != 400) {
        //                    window.alert("请上传尺寸为500*400的图片");
        //                    return false;
        //                }
        //                $("#imgSharePhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
        //                $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});
    }

    var delSharePhoto = function () {
        $("#imgSharePhoto").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#SharePhoto").val("");
    }




    var xhEditor = function () {
        //初始化
        $('#Content').xheditor({
            tools: 'skin1',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });

        $('#ExchangeDesc').xheditor({
            tools: 'skin1',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }

    var GetCouponView = function (mallid) {
        var litCount = 0;
        $("input[name='CouponECount']").each(function (idx, item) {
            litCount += parseInt($(item).val() || '0')
        })
        if (litCount >= 100) {
            App.showTips('用户单次能兑换券的数量最多为100张!');
            return false;
        }
        if ($("#StockCount").val() == "" || parseInt($("#StockCount").val()) <= 0) {
            App.showTips('请先输入礼品库存!');
            return false;
        }
        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    // 投放的券
    var coupons = [];
    // 投放的券编号
    var couponRuleNos = [];
    var isHavaWxCoupon = false;
    var CouponStoreCount = 0;
    var VoucherCouponObj = null;
    var doAddContent = function (coupon) {
        if (coupons.length >=20)
        {
            
            App.showTips('兑换券最多设置20种!');
            return false;
        }
        var selectedCoupon = coupon || confirmOn();
        if (selectedCoupon == "") {
            //App.showTips('请先选择投放的券!');
            $('#divShowReward').modal('hide');
            return false;
        }
        if (couponRuleNos.indexOf(selectedCoupon.RuleNo)!=-1)
        {
            App.showTips('已添加相同的券!');
            return false;
        }
        
        if (selectedCoupon.PlatformType != 1 && selectedCoupon.PlatformType != 5) {
            isHavaWxCoupon = true;
            if (couponRuleNos.length > 0) {
                App.showTips('第三方券只能添加1种且不能与猫酷券组合投放!'); 
                return false;
            }
        }
        if (isHavaWxCoupon && couponRuleNos.length > 0) {
            App.showTips('第三方券只能添加1种且不能与猫酷券组合投放!');
            return false;
        }

        if (parseInt($("#StockCount").val()) > selectedCoupon.StoreOverCount) {
            App.showTips('您输入的礼品库存是' + parseInt($("#StockCount").val()) + ',已大于券的可用库存' + selectedCoupon.StoreOverCount + ',请重新选择券!');
            return false;
        }

        VoucherCouponObj = new Object();
        
        VoucherCouponObj.FixedDateEnd = selectedCoupon.FixedDateEnd;
        VoucherCouponObj.IsFixedDate = (selectedCoupon.IndateType == 2);
        // 拼接html
        var trHtml = "<tr>";
        // 券种类
        VoucherCouponObj.TypeName = selectedCoupon.TypeName;
        trHtml += "<td>" + selectedCoupon.TypeName + "</td>";
        // 券编号
        VoucherCouponObj.RuleNo = selectedCoupon.RuleNo;
        couponRuleNos.push(VoucherCouponObj.RuleNo);
        trHtml += "<td>" + selectedCoupon.RuleNo + "</td>";
        // 券名称     
        VoucherCouponObj.Name = selectedCoupon.Name;
        trHtml += "<td>" + selectedCoupon.Name + "</td>";
        // 设置数量
        VoucherCouponObj.Count = 1;
        //var upStr = 'Edit.updateCouponCount(' + (coupons.length - 1) + ')';
        trHtml += "<td style='width:100px;'><input type='text' value='" + VoucherCouponObj.Count + "' name='CouponECount' maxlength='2'></td>";
        //trHtml += "<td><a class='btn btn-xs green' onclick='" + upStr + "'><i class='icon-reorder icon-white'></i>" + VoucherCouponObj.Count + "</a></td>";
        // 锁定库存
        VoucherCouponObj.LockCount = parseInt($("#StockCount").val());
        trHtml += "<td name='lockCount'>" + VoucherCouponObj.LockCount + "</td>";
        // 库存
        VoucherCouponObj.StoreCount = selectedCoupon.StoreCount;
        //可用库存
        VoucherCouponObj.StoreOverCount = selectedCoupon.StoreOverCount;
        CouponStoreCount = selectedCoupon.StoreOverCount;
        trHtml += "<td name='storeOverCount'>" + selectedCoupon.StoreOverCount + "</td>";
        //核销方
        VoucherCouponObj.Verification = (selectedCoupon.Verification == 1 ? "无需核销" : (selectedCoupon.Verification == 2 ? "商场" : "商家"));
        //trHtml += "<td>" + (selectedCoupon.Verification == 1 ? "无需核销" : (selectedCoupon.Verification == 2 ? "商场" : "商家")) + "</td>";
        //核销商户
        var shopStr = "";
        if (selectedCoupon.JoinShopList != undefined && selectedCoupon.JoinShopList != null) {
            selectedCoupon.JoinShopList.forEach(function (shop) {
                shopStr += shop.Name + "、";
            });

            if (shopStr != undefined && shopStr != "") {
                shopStr = shopStr.substring(0, shopStr.length - 1);
            }
        }
        VoucherCouponObj.JoinShopStr = shopStr;
        //trHtml += "<td>" + shopStr + "</td>";

        if (VoucherCouponObj.Verification == "商家") {
            var jsStr = 'Edit.showShopList("' + escape(shopStr.replace("\"", "'")) + '")';
            trHtml += "<td><a class='btn btn-xs green' onclick='" + jsStr + "'><i class='icon-reorder icon-white'></i>" + VoucherCouponObj.Verification + "</a></td>";
        }
        else {
            trHtml += "<td>" + VoucherCouponObj.Verification + "</td>";
        }

        //支持口令验证
        VoucherCouponObj.IsPwdForVerify = (selectedCoupon.IsPwdForVerify ? "是" : "否");
        trHtml += "<td>" + (selectedCoupon.IsPwdForVerify ? "是" : "否") + "</td>";

        // 有效期
        trHtml += "<td name='VoucherCouponYXQ'>" + selectedCoupon.YXQ + "</td>";
        VoucherCouponObj.YXQ = selectedCoupon.YXQ;
        //券状态
        VoucherCouponObj.StatuName = selectedCoupon.StatuName;
        VoucherCouponObj.ID = selectedCoupon.ID;
        VoucherCouponObj.PlatformType = selectedCoupon.PlatformType;
        coupons.push(VoucherCouponObj)

        //trHtml += "<td>" + selectedCoupon.StatuName + "</td>";
        if ($("#IsLhCustom").val() == 1) {
            trHtml += "<td>--</td>";
        }
        else {
            trHtml += "<td><a id = 'CouponTd' data-index='" + (coupons.length - 1) + "' class='btn btn-default green'>删除</a></td>";
        }
        
        //$(this).parents('tr').remove();
        trHtml += "</tr>";
        $("#couponBody").append(trHtml);
        formatIsMPGiftUseNow()
        //if (VoucherCouponObj.Verification == "商家")
        //{
        //    $("#IsMPGiftUseNow").removeAttr('checked').closest("span").removeClass("checked");
        //    $("#IsMPGiftUseNow").prop('disabled',"disabled")
        //}
        var limit_c = 20;
        if (selectedCoupon.PlatformType !=1) {
            limit_c = 1;
        }
        $("#tblCoupon tr:last").find("input[name='CouponECount']").TouchSpin({
            min: 1,
            max: limit_c,
        }).on("change", function (e) {
            console.log(e);
            var curr_tr = $(e.target).closest("tr");
            var gct = parseInt($("#StockCount").val());
            var cct =parseInt($(e.target).val())
            var lcc = gct * cct;
            var storeOverCount = parseInt($(curr_tr).find("td[name='storeOverCount']").text());
            var isreturn = false;
            if (lcc > storeOverCount)
            {
                App.showTips('券锁定库存不能大于可用库存!');
                cct = parseInt(storeOverCount / gct);
                $(e.target).val(cct)
                $(curr_tr).find("td[name='lockCount']").text(cct * gct)
                isreturn = true;
            }
            // 限购数量
            var litCount = 0;
            $("input[name='CouponECount']").each(function (idx, item) {
                litCount += parseInt($(item).val() || '0')
            })
            if (litCount > 100) {
                App.showTips('单次兑换券总数量不能大于100!');
                cct = 100 - litCount + cct;
                $(e.target).val(cct)
                $(curr_tr).find("td[name='lockCount']").text(cct * gct)
                isreturn = true;
                litCount = 100;
            }
            var litcount_real = Math.floor(100 / litCount);
            var litcount_global = parseInt($.trim($("#SingleExCount").data("val")))
            if (litcount_global < litcount_real) {
                // litcount_global
                $("#SingleExCount").text(litcount_global)
            }
            else {
                // litcount_real
                $("#SingleExCount").text(litcount_real)
            }
            if (isreturn) {
                return false;
            }
            // 修改coupons
            var coupon = coupons[parseInt($(curr_tr).find("a[id='CouponTd']").data("index"))]
            console.log(coupon)
            coupon.Count = cct;
            coupon.LockCount = lcc;
            console.log(coupons)
            $(curr_tr).find("td[name='lockCount']").text(lcc);
        });
        
        if ($("#ExchangeStartTime").val() != "") {
            form.validate().element($("#ExchangeStartTime"))
        }
        $('#divShowReward').modal('hide');
        
    }


    //显示商家信息
    var showShopList = function (shoplistStr) {
        App.showTips(unescape(shoplistStr), 1000 * 60 * 5);
    }

    var SelectMallcardType = function (target, relatedID) {
        if ($(target).is(':checked')) {
            // 会员专享,默认全选
            $("#" + relatedID).show();
            if (relatedID == "MallcardTypeListDiv") {
                $("#MallcardTypeListDiv input[type='checkbox']").each(function () {
                    $(this).attr("checked", "checked");
                    $(this).parent().addClass("checked");
                });
                // 同时会员优惠价全部展示
                $("#OpenDiscountListDiv").find(".row").each(function () {
                    if ($(this).css("display") == "none") {
                        $(this).find("input[name='DiscountBonus']").val($("#Bonus").val());
                        $(this).find("input[name='DiscountPrice']").val($("#PayMoney").val());
                        $(this).show();
                    }
                });

            }
            else if (relatedID == 'OpenDiscountListDiv') {
                // 判断是否开启了会员专享
                if ($("#IsNeedCard").is(':checked')) {
                    $("#OpenDiscountListDiv").find(".row").css("display", "none");
                    $.each($("#MallcardTypeListDiv span[class='checked']"), function (i, v) {
                        var cid = $(v).find("[name='MallCardTypeIDList']").val() + "-" + $(v).find("[name='MallCardTypeIDList']").data("vip");
                        var rowDiv = $("#OpenDiscountListDiv").find("div[data-cid='" + cid + "']")
                        rowDiv.show();
                        rowDiv.find("input[name='DiscountBonus']").val($("#Bonus").val());
                        rowDiv.find("input[name='DiscountPrice']").val($("#PayMoney").val());
                        // 判断是否是混合支付
                        //if ($("input[name='PayType']:checked").val() == "1")
                        //    form.validate().element(rowDiv.find("input[name='DiscountPrice']"))
                        //form.validate().element(rowDiv.find("input[name='DiscountBonus']"))
                    });
                }
                else {
                    // 同时会员优惠价全部展示
                    $("#OpenDiscountListDiv").find(".row").each(function () {
                        $(this).find("input[name='DiscountBonus']").val($("#Bonus").val());
                        $(this).find("input[name='DiscountPrice']").val($("#PayMoney").val());
                    });
                }
                $.each($("input[name='DiscountPrice']"), function (i, v) {
                    form.validate().element($(v))
                })
                $.each($("input[name='DiscountBonus']"), function (i, v) {
                    form.validate().element($(v))
                })
            }
            else if (relatedID == "showTakePlaceDiv") {
                $("#showIsNeedConfirmTakePlaceDiv").show()
            } else if (relatedID == "mpPriceDiv") {
                $("div.isMPGiftUseNowDiv").show()
            }
        }
        else {
            $("#" + relatedID).hide();

            if (relatedID == "MallcardTypeListDiv") {
                // 同时会员优惠价全部展示
                $("#OpenDiscountListDiv").find(".row").each(function () {
                    if ($(this).css("display") == "none") {
                        $(this).find("input[name='DiscountBonus']").val($("#Bonus").val());
                        $(this).find("input[name='DiscountPrice']").val($("#PayMoney").val());
                        $(this).show();
                    }
                });
            } else if (relatedID == "showTakePlaceDiv") {
                $("#showIsNeedConfirmTakePlaceDiv").hide()
            } else if (relatedID == "mpPriceDiv") {
                $("div.isMPGiftUseNowDiv").hide()
            }
        }
    }


    var ChangeMallCardType = function (target) {
        var cid = $(target).data("cid");
        if ($(target).is(":checked")) {
            // 此时赋值已输入的内容
            $("#OpenDiscountListDiv div[data-cid='" + cid + "']").find("input[name='DiscountBonus']").val($("#Bonus").val());
            $("#OpenDiscountListDiv div[data-cid='" + cid + "']").find("input[name='DiscountPrice']").val($("#PayMoney").val());
            // 显示
            $("#OpenDiscountListDiv div[data-cid='" + cid + "']").show();
        }
        else {
            $("#OpenDiscountListDiv div[data-cid='" + cid + "']").hide();
        }
    }

    var SelectChange = function (target, relatedID, type) {
        $("#Name").val("");
        $("#Bonus").val(0);
        $("#StockCount").val(0);
        $("#ItemNo").val("");
        $("#CrmGiftName").val("");
        $("#ThirdStockCount").val(0);

        var CRMGiftNoCoupon = $("#CRMGiftNoCoupon").val();
        if (type == "category") {
            if ($($("#GiftType option:selected")[0]).data("type") == "CRMGift") {
                $("#ItemNoDiv .select2-chosen").text("");
                // 使用第三方crm
                $(relatedID).show();
                $("#ThirdStockCountDiv").show();
                if (CRMGiftNoCoupon == 1) {
                    $("div[name='couponDiv']").hide();
                }
                $("#IsRefundRow").hide();
            }
            else {
                $(relatedID).hide();
                $("#Bonus").attr("readonly", false);
                $("#ItemNo").attr("readonly", false);
                $("#StockCount").attr("readonly", false);
                $("#ThirdStockCountDiv").hide();
                $("div[name='couponDiv']").show();
                if ($($("#GiftType option:selected")[0]).data("type") == "SyncGift") {
                    $("#IsRefundRow").hide();
                } else {
                    $("#IsRefundRow").show();
                }
  
            }
            return false;
        }
        if ($(target).val() == "true") {
            $("input[name='" + relatedID + "']").val(1);
            $("#" + relatedID).hide();
        }
        else {
            $("#" + relatedID).show();
        }
    }

    var ChangeAdvancedRestriction = function () {
        if ($("select[name='AdvancedRestriction']").val() == "2") {
            $("#WeekRestrictionDiv").closest("div").show();
            $("#WeekRestrictionDiv").find("select").val("0");
        }
        else {
            $("#WeekRestrictionDiv").closest("div").hide();
        }
    }

    var UpdateDiscount = function (tag) {
        var val = $(tag).val();
        if ($(tag).attr("id") == "PayMoney") {
            if (App.isPrice(val))
            {
                $.each($("input[name='DiscountPrice']"), function (i, v) {
                    
                    form.validate().element($(v))
                    //$(v).val(val);
                })
            }
        }
        else {
            if (/^[0-9]+$/.test(val)) {
                $.each($("input[name='DiscountBonus']"), function (i, v) {
                    form.validate().element($(v))
                    //$(v).val(val);
                })
            }
        }
       
    }
    //显示优惠核心弹框
    var ShowCoreEdit = function () {
        var DiscountCoreId = $("#DiscountCoreConfigInfoID").val();
        var iframeSrc = BaseDiscountCoreUrl.replace(/&amp;/g, "&")
        iframeSrc += "&v_timestamp=" + new Date().getTime()
        if (DiscountCoreId) {
            iframeSrc += "&ID=" + DiscountCoreId
        }

        $("#iframeCore").attr("src", iframeSrc)
        $("#divShowCore").modal("show")
    }
    //监听弹框内部发送表单填写的信息
    var getPayMessage = function () {
        window.addEventListener("message", e => {
            let { type, fromSource, data } = e.data;
            console.log("获取ID值" + e.data);
            if (type == "mp-paymessage") {
                let { resResult, titledata } = fromSource
                if (titledata && titledata.BusiTypeName) {
                    $("#hxTitle2").html(`${titledata.BusiTypeName} ${titledata.SceneName} <text style="font-weight: normal;color: rgb(96, 98, 102);">${$("#ID").val() == '0' ? "" : $("#ID").val() || ""}</text>`)
                }
                if (resResult && resResult.d && resResult.d.ID) {
                    let id = resResult.d.ID
                    //保存ID
                    $("#DiscountCoreConfigInfoID").val(id)
                    $("#IsDiscountUpdate").val(1);
                    $("#Corehelp").show()
                    $("#CoreSavehelp").show()
                    $("#divShowCore").modal('hide');
                }
            }
            if (type == "mp-paypoststart") {
                //this.isConfirmDisabled = true;
                //保存按钮禁用
                $("#btnCoreConfirm").prop("disabled", "disabled");
            }
            if (type == "mp-paypostend") {
                //this.isConfirmDisabled = false;
                // 保存按钮启用
                $("#btnCoreConfirm").removeProp("disabled")
            }
            if (type == 'mp-ai-ouput') {
                $("#Name").val(data)
                $("#divShowAIGC").modal("hide")
                $("html").css("overflow", "")
            }
            if (type == 'mp-ai-close') {
                $("#divShowAIGC").modal("hide")
                $("html").css("overflow", "")
            }
        });
    };
    //向弹框内部要信息
    var confirmPayHandle = function () {
        document.getElementById("iframeCore").contentWindow.postMessage(
            {
                type: "mp-wantmessage"
            },
            "*"
        );
    };
    var doCopyLinkUrl = function () {
        $("#linkAddress").select();
        document.execCommand("Copy");
        alert("礼品地址复制成功");
    }
 
    var showAIGC = function () {
        $("#divShowAIGC").modal('show')
        $("html").css("overflow","hidden")
    }
    var addGiftCategory = function () {
        document.getElementById("GiftCategoryFormInfo").reset();
        $("#divGiftCategory .form-group").each(function (index, element) {
            $(element).removeClass("has-error");
            $(element).find(".help-block").remove()
        })
        $("#divGiftCategory").modal('show')
    }
    var categoryform = $('#GiftCategoryFormInfo');

    var handleCategoryInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            GiftCategoryName: {
                required: true
            },
            GiftCategorySort: {
               /* required: true,*/
                min: 0,
                digits: true,
            }
        };

        var messageList = {
            GiftCategoryName: {
                required: "请输入分类名称"
            },
            GiftCategorySort: {
               /* required: "请填写权重",*/
                digits: "请输入整数",
                min: "权重必须为大于等于0的整数"
            }
        };

        categoryform.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: ruleList,
            messages: messageList,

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
    }
    var doAddGiftCategory = function () {
        if (categoryform.validate().form()) {
            var data = categoryform.serializeObject();
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            data.NoShowInList = false
            data.Desc = data.GiftCategoryDesc
            data.Name = data.GiftCategoryName
            data.Sort = data.GiftCategorySort||"0"
            data.MallID = Menu.mallID
            var postData = {
                postData: JSON.stringify(data)
            };

            $.ajax({
                url: "/Gift/GiftCategory/SaveCategory",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功');
                        $("#divGiftCategory").modal('hide')
                        $("#GiftCategoryID").append(`<option selected data-name="${res.data.Name}" value="${res.data.ID}">${res.data.Name}</option>`);
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    ///编辑标签
    var editLabelItem = function () {
        var length = $("#divLabels tbody tr").length;
        if (length==3) {
            App.showTips('最多可创建3个标签!');
            return
        }
        // 拼接html
        var trHtml = "<tr>";
        trHtml += `<td><input id="LabelName${getGUID()}" class="form-control" maxlength="5" type="text" value="" name="LabelName" placeholder="请输入标签"></td>`
        trHtml +="<td>"
        trHtml += `<a href="javascript: void(0);" target="_self" class="c-sort-row"  disabled="disabled" onclick="Edit.moveUpLabelItem(this)"><i class="fa fa-angle-up"></i></a>`
        trHtml += `<a href="javascript:void(0);" class="c-sort-row"  disabled="disabled" onclick="Edit.moveDownLabelItem(this)"><i class="fa fa-angle-down"></i></a>`
        trHtml += "</td>"
        trHtml += "<td>"
        trHtml += `<a href="javascript: void (0); " class="btn default btn-xs black" onclick="Edit.delLabelItem(this);"><i class="icon-trash"></i>删除</a>`
        trHtml += "</td>"
        trHtml += "</tr>"
        $("#divLabels tbody").append(trHtml)
        formatLabelButton()
    }
    var delLabelItem = function (obj) {
        $(obj).closest("tr").remove()
        formatLabelButton()
    }
    ///向上
    var moveUpLabelItem = function (obj) {
        if ($(obj).attr("disabled") == "disabled") {
            return;
        }
        $tr = $(obj).closest("tr");
        var previousTr = $tr.prev('tr'); // 获取当前 <tr> 的上一个兄弟 <tr>
        if (previousTr.length > 0) { // 确保上一个兄弟 <tr> 存在
            previousTr.before($tr); // 将当前 <tr> 插入到上一个兄弟 <tr> 之前
        }
        formatLabelButton()
    }
    ///向下
    var moveDownLabelItem = function (obj) {
        if ($(obj).attr("disabled") == "disabled") {
            return;
        }
        $tr = $(obj).closest("tr");
        var nextTr = $tr.next('tr'); // 获取当前 <tr> 的下一个兄弟 <tr>
        if (nextTr.length > 0) { // 确保下一个兄弟 <tr> 存在
            $tr.before(nextTr); // 将当前 <tr> 插入到下一个兄弟 <tr> 之前
        }
        formatLabelButton()
    }

    var formatLabelButton = function () {
        var length = $("#divLabels tbody tr").length-1;
        $("#divLabels tbody tr").each((function (index, element) {
            $td = $(this).find(':nth-child(2)')
            $td.find(":first-child").removeAttr("disabled")
            $td.find(":last-child").removeAttr("disabled")
            if (index == 0) {//第一个
                $td.find(":first-child").attr("disabled", "disabled")
            }
            if (index == length)//最后一个
            {
                $td.find(":last-child").attr("disabled", "disabled")
            }
        }))
    }
    var getGUID = function () {
        function s4() {
            return Math.floor((1 + Math.random()) * 0x10000).toString(16).substring(1);
        }
        return s4() + s4() + '-' + s4() + '-' + s4() + '-' + s4() + '-' + s4() + s4() + s4();
    }
    return {
        init: function () {
            handleBasicInfo();
            handleUploadify();
            ThumbnailUploadify();
            sharePhotoUploadify();
            handleCategoryInfo();
            $("#refresh").click(function () {
                reloadCategory();
            })
            xhEditor();
            getPayMessage()
            $('#aiIframe').on('load', function () {
                var iframeObj = document.getElementById('aiIframe').contentWindow
                // 附初始值
                iframeObj.postMessage(
                    {
                        type: 'mp-ai-input',
                        data: {
                            key: $("#Name").val()||"",
                        },
                    },
                    '*'
                )
            });
        },
        delPhoto: delPhoto,
        delSharePhoto: delSharePhoto,
        delThumbnailPhoto: delThumbnailPhoto,
        GetCouponView: GetCouponView,
        doAddContent: doAddContent,
        SelectChange: SelectChange,
        SelectMallcardType: SelectMallcardType,
        showShopList: showShopList,
        ChangeAdvancedRestriction: ChangeAdvancedRestriction,
        changeMallCardType: ChangeMallCardType,
        UpdateDiscount: UpdateDiscount,
        ShowCoreEdit: ShowCoreEdit,
        confirmPayHandle: confirmPayHandle,
        doCopyLinkUrl: doCopyLinkUrl,
        showAIGC: showAIGC,
        addGiftCategory: addGiftCategory,
        doAddGiftCategory: doAddGiftCategory,
        editLabelItem: editLabelItem,
        delLabelItem: delLabelItem,
        moveUpLabelItem: moveUpLabelItem,
        moveDownLabelItem:moveDownLabelItem
    }
}();
