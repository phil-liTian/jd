var Edit = function () {
    var form = $('#formEdit');

    var handleForm = function () {


        //$("#formEdit").rules("add", { rules: { IDs: { validAmount: true } }, messages: { IDs: { validAmount: "请输入大于0的数字" } } });


        var rules = {
        };
        var messages = {
        };

        //$("div .memberRight").each(function (index, item) {
        //    rules["MemberRightAmount_" + index] = { validAmount: true };
        //    messages["MemberRightAmount_" + index] = { validAmount: "请输入大于0的数字" };
        //    rules["MemberRightTime_" + index] = { validTime: true };
        //    messages["MemberRightTime_" + index] = { validTime: "请输入大于0的整数" };
        //});
        console.log(rules);

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: rules,
            messages: messages,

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

        //$("div .memberRight").each(function (index, item) {
        //    console.log($(item).find("input[name='MemberRightAmount_" + index + "']"))
        //    // 添加
        //    $(item).find("input[name='MemberRightAmount_" + index + "']").rules("add", { rules: { validAmount: true }, messages: { validAmount: "请输入大于0的数字" } });
        //    $(item).find("input[name='MemberRightTime_" + index + "']").rules("add", { rules: { validTime: true }, messages: { validTime: "请输入大于0的整数" } });
        //    // 移除
        //    //$("#addConnectUser").rules('remove', 'required');
        //})
        //$("div .memberRight").find("input[name='MemberRightTime_" + index + "']").rules("add", { rules: { validTime: true }, messages: { validTime: "请输入大于0的整数" } });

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

        // 初始化周期相关事件
        initCycleEvents();

        $('#btnSave').click(function () {
            postData();
        });
    }

    // 初始化周期相关事件
    var initCycleEvents = function () {
        // 有效期类型切换事件
        $('input[type=radio][name=DateValidityType]').change(function () {
            if (this.value == '1') {
                $('[data-group="Fixed"]').hide();
                $('[data-group="Regular"]').hide();
                $('[data-group="week"]').hide();
            } else if (this.value == '2') {
                $('[data-group="Fixed"]').show();
                $('[data-group="Regular"]').hide();
                $('[data-group="week"]').hide();
            } else if (this.value == '3') {
                $('[data-group="Fixed"]').hide();
                $('[data-group="Regular"]').show();
                if ($("#ConvertTimeType").val() != "3") {
                    $('[data-group="week"]').hide();
                } else {
                    $('[data-group="week"]').show();
                }
            }
        });

        // 周期规则切换事件
        $("#ConvertTimeType").change(function () {
            if ($(this).val() != "3") {
                $('[data-group="week"]').hide();
            } else {
                $('[data-group="week"]').show();
            }
        });

        // 初始化日期范围选择器
        initDateTimePicker();
    }

    // 初始化日期范围选择器
    var initDateTimePicker = function () {
        var dateA = moment()
        var dateB = moment()
        if ($("#id").val() && $('[name="DateValidityType"]:checked').val() == 2) {
            dateA = $("#StartTimeI").val()
            dateB = $("#EndTimeI").val()
        }
        
        if ($('#TimeRange').length > 0) {
            $('#TimeRange').daterangepicker({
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
                },
            }, function (start, end, label) {
            });

            $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
            });

            $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        }
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //会员权益
            var MemberRights = [];
            $("div .memberRight").each(function (index, item) {
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var rightType = $this.find("input[type='radio']:checked").val();
                var memberAmount = $this.find("input[name='MemberRightAmount_" + index + "']").val();
                var memberTime = $this.find("input[name='MemberRightTime_" + index + "']").val();
                var CardTypeID = $this.find(".memberLevel").attr("data-id").trim();

                memberRight.CardTypeID = CardTypeID;
                memberRight.MemberLevel = level;
                memberRight.RightType = rightType;
                memberRight.MemberTime = memberTime;
                memberRight.MemberAmount = parseFloat(memberAmount) * 100;
                MemberRights.push(memberRight);
            });
            formData.MemberRights = MemberRights;
            formData.IsIntellegent = formData.IsIntellegent == 'on'


           
            formData.IsLimitMember = $("input[name='IsLimitMember']:checked").val() == 0;
            if (formData.IsLimitMember) {
                formData.LimitMemberCount = $("#LimitMemberCount").val();
            } else {
                formData.LimitMemberCount = 0;
            }
            formData.IsLimitPlate = $("input[name='IsLimitPlate']:checked").val() == 0;
            if (formData.IsLimitPlate) {
                formData.LimitPlateCount = $("#LimitPlateCount").val();
            } else {
                formData.LimitPlateCount = 0;
            }

            // 处理周期相关数据
            var DateValidityType = $('[name="DateValidityType"]:checked').val();
            formData.DateValidityType = DateValidityType;
            
            if (DateValidityType == 1) {
                // 长期优惠
                formData.StartTime = null;
                formData.EndTime = null;
                formData.ConvertTimeType = 0;
                formData.Days = [];
            } else if (DateValidityType == 2) {
                // 定期优惠
                var timeRange = $("#TimeRange").val();
                if (timeRange) {
                    var times = timeRange.split('~');
                    formData.StartTime = times[0];
                    formData.EndTime = times[1];
                } else {
                    formData.StartTime = null;
                    formData.EndTime = null;
                }
                formData.ConvertTimeType = 0;
                formData.Days = [];
            } else if (DateValidityType == 3) {
                // 周期优惠
                formData.StartTime = null;
                formData.EndTime = null;
                formData.ConvertTimeType = parseInt($('#ConvertTimeType').val());
                
                var Days = [];
                $('input[name="Days"]:checked').each(function() {
                    Days.push(parseInt($(this).val()));
                });
                formData.Days = Days;
            }

            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/DoEditCustomizedMemberRightSet"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            //window.location.reload();
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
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

    return {
        init: function () {
            handleForm();
        }
    }
}();