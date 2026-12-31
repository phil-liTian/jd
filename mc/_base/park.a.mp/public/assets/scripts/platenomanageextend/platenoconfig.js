var PlateNoConfig = function () {

    var form = $('#formPlateNoConfig');

    var saveConfig = function () {

        // 表单数据
        var formData = form.serializeObject();
        var numberLimited = $("#NumberLimited").val();
        var countLimited = $("#CountLimited").val();
        var dayNumLimited = $("#DayCountLimited").val();
        var limitType = $('input[name="LimitType"]:checked').val();
        if (0 == limitType) {
            isOpen = false;
        } else {
            // 判断下
            // 验证是否为大于等于0的整数
            var countLimit = parseInt(countLimited, 10);
            var dayLimit = parseInt(dayNumLimited, 10);

            // 检查是否为有效整数且大于0
            if (isNaN(countLimit) || countLimit <= 0 || !Number.isInteger(countLimit)) {
                alert("数量限制必须是大于0的整数");
                // 可以在这里添加更多处理，如阻止表单提交等
                return; // 如果是在函数中，可以返回阻止后续操作
            }

            if (countLimit > 10) {
                alert("数量限制必须是小于等于10的整数");
                return;
            }

            if (isNaN(dayLimit) || dayLimit <= 0 || !Number.isInteger(dayLimit)) {
                alert("天数限制必须是大于0的整数");
                // 可以在这里添加更多处理，如阻止表单提交等
                return; // 如果是在函数中，可以返回阻止后续操作
            }

            if (dayLimit > 365) {
                alert("天数限制必须小于等于365的整数");
                return;
            }

            // 如果验证通过，使用转换后的整数
            countLimited = countLimit;
            dayNumLimited = dayLimit;
        }

        var rqData = {
            mallID: $("#mallID").val(),
            bindCarNumber: $("#bindNum").val(),
            limitType: limitType,
            numberLimited: numberLimited,
            countLimited: countLimited,
            dayNumLimited: dayNumLimited
        };
        
        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/PlateNoConfigEdit"),
            success: function (res) {
                if (res) {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/PlateNoManageExtend/PlateNoView" + location.search);
                    });
                }
            },
            error: function (res) {
                App.showTips('保存失败，请重试!');
            }
        });
    }

    var handle = function () {
        $("#btnSave").click(function () {
            saveConfig();
        });

        //停车券显示
        $("#IsOpen-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#IsOpen-wrap").show();
            } else {
                $("#IsOpen-wrap").hide();
            }
        });

        var rules = {
            DayCountLimited: {
                required: true,
                number: true
            },
            CountLimited: {
                required: true,
                digits: true
            },
        };
        var messages = {
            CountLimited: {
                required: "天数不能为空",
                number: "请输入正确的格式"
            },
            CountLimited: {
                required: "限制个数不能为空",
                digits: "请输入正确的格式"
            },
        };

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

        jQuery.validator.addMethod("DayCountLimited", function (value, element) {
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            return reg.test(value);
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("CountLimited", function (value, element) {
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            return reg.test(value);
        }, "请输入大于0的数字");

        // 监听name为LimitType的单选按钮变化
        $('input[name="LimitType"]').change(function () {
            // 判断当前单选是否被选中
            if ($(this).is(':checked')) {
                // 获取选中的值并转换为数字
                const selectedValue = parseInt($(this).val(), 10);

                // 触发处理函数
                handleLimitTypeChange(selectedValue);
            }
        });

    }

    // 处理选中值变化的函数
    var handleLimitTypeChange = function(selectedValue) {
        // 根据选中值执行不同操作
        if (selectedValue === 0) {
            $("#daysWrap").addClass("display_none");
            $("#monthWrap").removeClass("display_none");
            // 按月度限制的相关逻辑
        } else if (selectedValue === 1) {
            // 按最近天数限制的相关逻辑
            $("#monthWrap").addClass("display_none");
            $("#daysWrap").removeClass("display_none");
        }
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
        },

        saveConfig: saveConfig,
        //,showModal: showModal
    };

}();