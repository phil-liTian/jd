var Edit = function () {

    var form = $('#formEdit');
    var tip = "请输入大于0的整数";
    function triggerTip(id) {
        $("#" + id).next(".help-block").html(tip).show();
    }
    //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');

            // 表单数据
            var formData = form.serializeObject();

            //会员权益
            var isFalse = false;
            var UserLimitSettingConfigs = [];
            $("div .memberRight").each(function () {
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var code = $this.find(".memberLevel").attr("data-cardtypecode").trim();
                var CardTypeID = $this.find(".memberLevel").attr("data-cardtypeid").trim();
                var limitType = $this.find("input[name='LimitType_" + CardTypeID + "']:checked").val();
                var limitValue = 0;
                if (limitType == 1) {
                    limitValue = $this.find("input[name='LimitValue_" + CardTypeID + "']").val();
                    if (!checkRate(limitValue)) {
                        triggerTip("LimitValue_" + CardTypeID);
                        App.unblockUI(pageContent);
                        isFalse = true;
                        return false;
                    }
                }

                memberRight.MemberLevel = level;
                memberRight.CardTypeID = CardTypeID;
                memberRight.CardCode = code;
                memberRight.LimitType = limitType;
                memberRight.LimitValue = limitValue;
                UserLimitSettingConfigs.push(memberRight);
            });
            formData.UserLimitSettingConfigs = UserLimitSettingConfigs;


            //车辆权益
            var PlateNoLimitSettingConfigs = [];
            $("div .plateRight").each(function () {
                var memberRight = {};
                $this = $(this);
                var CardTypeID = $this.find(".plateLevel").attr("data-cardtypeid").trim();
                if (CardTypeID == 0) {
                    // 时间
                    if ($("#TimeRange").val() == "") {
                        alert("请选择时间");
                        App.unblockUI(pageContent);
                        isFalse = true;
                        return;
                    }
                    memberRight.StartTime = $("#TimeRange").val().split('~')[0];
                    memberRight.EndTime = $("#TimeRange").val().split('~')[1];
                }
                var limitType = $this.find("input[name='LimitType_" + CardTypeID + "']:checked").val();
                var limitValue = 0;
                if (limitType == 1) {
                    limitValue = $this.find("input[name='LimitValue_" + CardTypeID + "']").val();
                    if (!checkRate(limitValue)) {
                        triggerTip("LimitValue_" + CardTypeID);
                        App.unblockUI(pageContent);
                        isFalse = true;
                        return false;
                    }
                }

                memberRight.LimitSort = CardTypeID;
                memberRight.LimitType = limitType;
                memberRight.LimitValue = limitValue;
                PlateNoLimitSettingConfigs.push(memberRight);
            });
            formData.PlateNoLimitSettingConfigs = PlateNoLimitSettingConfigs;

            if (isFalse) {
                return;
            }

            var postData = { formData: JSON.stringify(formData) };
            //console.log(postData);
            //return
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/LBLimitRightsSetSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.e == 'success') {
                        App.showTips(res.e == 'success' ? "保存成功！" : res.err, 1500, function () {
                            window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //初始化数据
    var handleEdit = function () {
        //保存数据
        $('#btnSave').click(function () {
            console.log('save');
            postData();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $(document).on('click', ".radio-inline [type='radio']", function () {
            var $this = $(this);
            console.log($this.val())
            var $inputText = $this.closest(".radio-list").find(".mgstyle");
            console.log($inputText.val())
            if ($this.val() == 0) {
                $inputText.prop('disabled', true);
            } else {
                $inputText.prop('disabled', false);
            }
        });

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AmountOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    // UseNumberCheck: true,
                    validAmount: true,
                },
                TimeOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    validTime: true,
                },
            },
            messages: {
                AmountOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    // UseNumberCheck: "请输入大于0的整数",
                    validAmount: "请输入大于0的数字",
                },
                TimeOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    validTime: "请输入大于0的整数",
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
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        jQuery.validator.addMethod("validAmount", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            if (type == "Cash")
                return reg.test(value);
            return true;
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("validTime", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^[1-9]+[0-9]*$/;
            if (type == "Time")
                return reg.test(value);
            return true;
        }, "请输入大于0的整数");

        //  元
        $(document).on("blur", ".form-control-input2", function () {
            console.log($(this).val())
            limitInput(this)
        });

        // 分钟
        $(document).on("blur", ".form-control-input1", function () {
            console.log($(this).val())
            limitInputInt(this)
        });
    }

    var limitInput = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
        $(obj).val(replaceV)
    }

    var limitInputInt = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头
        $(obj).val(replaceV)
    }

    var dateTime = function () {
        var dateA = moment()
        var dateB = moment()
        if ($("#id").val() != "") {
            dateA = $("#StartTimeI").val()
            dateB = $("#EndTimeI").val()
        }
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
            "startDate": dateA,
            "endDate": dateB,
            "opens": 'bottom',
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "dateLimit": {
                days: 732
            }, //起止时间的最大间隔
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    return {
        init: function () {
            handleEdit();
            dateTime();

        }
    };
}();
