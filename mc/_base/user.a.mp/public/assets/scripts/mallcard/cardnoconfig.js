var CardNoConfigEdit = function () {

    var form = $('#formEdit');
    var form2 = $('#formEditV2');

    //保存
    var saveInfo = function () {
        if (form2.validate().form() && ($("input[name='IsCardNoDefault']:checked").val() == "true" || ($("input[name='IsCardNoDefault']:checked").val() == "false" && form.validate().form()))) {

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var formJson = form.serializeObject();
            var formJsonV2 = $('#formEditV2').serializeObject();
            //formJson.IsDisplayDefault = formJsonV2.IsDisplayDefault;
            formJson.CodeActiveRefreshNumber = $("#CodeActiveRefreshNumber").val();// formJsonV2.CodeActiveRefreshNumber;
            formJson.IsCodeRefresh = $("input[type='radio'][name='IsCodeRefresh']:checked").val();// formJsonV2.IsCodeRefresh;
            formJson.CodeDisplayMode = formJsonV2.CodeDisplayMode;
            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/api/user/MallCard/DoCardNoConfig?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    window.location.reload();
                                });
                            })
                        }
                        else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                CardNoPre: {
                    required: true,
                    maxlength: 6,
                    diyrule: true
                },
                CardNoLength: {
                    required: true,
                    digits: true,
                    min: 7,
                    max: 10
                },
            },

            messages: {
                CardNoPre: {
                    required: "请填写会员卡前缀",
                    maxlength: "不超过6个字符",
                    diyrule: "请输入字母或数字"
                },
                CardNoLength: {
                    required: "请输入会员卡数字位数",
                    digits: "请输入整数",
                    min: "最少7位",
                    max: "最大10位"
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            //unhighlight: function (element) { // revert the change done by hightlight
            //    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            //},
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            //出错信息显示区域
            //errorPlacement: function (error, element) {
            //    error.insertAfter(element.closest('.input-inline'));
            //},

            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        var error2 = $('.alert-danger', form2);
        var success2 = $('.alert-success', form2);

        form2.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                CodeActiveRefreshNumber: {
                    required: true,
                    min: 1
                }
            },

            messages: {
                CodeActiveRefreshNumber: {
                    required: "请输入大于0的整数",
                    min: "请输入大于0的整数"
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            //unhighlight: function (element) { // revert the change done by hightlight
            //    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            //},
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            //出错信息显示区域
            //errorPlacement: function (error, element) {
            //    error.insertAfter(element.closest('.input-inline'));
            //},

            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        jQuery.validator.addMethod("diyrule", function (value, element, param) {
            var reg = /^[a-zA-Z0-9]+$/;
            return this.optional(element) || reg.test(value);
        }, $.validator.format("请输入字母或数字"));

        $('#btnSave').click(function () {
            saveInfo();
        });

        $("input[name='IsCardNoDefault']").click(function () {
            if ($(this).val() == "true") {
                $("#CardNoLength").val("");
                $("#CardNoPre").val("");
                $("#divWeight").hide();
            } else {
                $("#CardNoLength").val(7);
                $("#divWeight").show();
            }
            //$("#CardNoPre").rules("remove");
            //$("#CardNoPre").rules("add", { required: ($("input[name='IsCardNoDefault']:checked").val() == "true" ? false : true), messages: { required: "请填写会员卡前缀" } });
            //$("#CardNoLength").rules("remove");
            //$("#CardNoLength").rules("add", { required: ($("input[name='IsCardNoDefault']:checked").val() == "true" ? false : true), messages: { required: "请输入会员卡数字位数" } });

        });
        //$("#CardNoPre").rules("add", { required: ($("input[name='IsCardNoDefault']:checked").val() == "true" ? false : true), messages: { required: "请填写会员卡前缀" } });
        //$("#CardNoLength").rules("add", { required: ($("input[name='IsCardNoDefault']:checked").val() == "true" ? false : true), messages: { required: "请输入会员卡数字位数" } });
        $("input[type='radio'][name='CodeDisplayMode']").change(function () {
            codeDisplayModeHandle();
        });
    }
    //条形二维码显示方式事件
    var codeDisplayModeHandle = function () {
        var codeDisplayMode = $("input[type='radio'][name='CodeDisplayMode']:checked").val();
        $.uniform.update($("input[type = 'radio'][name = 'IsCodeRefresh']").attr("checked", false));
        if (codeDisplayMode == "1") {//CardNo
            $.uniform.update($("#IsCodeNoRefresh").attr("checked", true));
            $("input[type='radio'][name='IsCodeRefresh']").attr("disabled", true);
            $("#CodeActiveRefreshNumber").val(60);
            $("#CodeActiveRefreshNumber").attr("disabled", true);
        } else if (codeDisplayMode == "2") {//DynamicMemberNo
            $.uniform.update($("#IsCodeCanRefresh").attr("checked", true));
            $("input[type='radio'][name='IsCodeRefresh']").attr("disabled", true);
            $("#CodeActiveRefreshNumber").val(60);
            $("#CodeActiveRefreshNumber").attr("disabled", true);
        } else if (codeDisplayMode == "3") {//Diy
            $.uniform.update($("#IsCodeNoRefresh").attr("checked", true));
            $("input[type='radio'][name='IsCodeRefresh']").attr("disabled", false);
            $("#CodeActiveRefreshNumber").val(60);
            $("#CodeActiveRefreshNumber").attr("disabled", false);
        }
    }

    //初始化条形二维码显示方式
    var initCodeDisplayMode = function () {
        var codeDisplayMode = $("input[type='radio'][name='CodeDisplayMode']:checked").val();
        if (codeDisplayMode == "1") {//CardNo
            $("input[type='radio'][name='IsCodeRefresh']").attr("disabled", true);
            $("#CodeActiveRefreshNumber").attr("disabled", true);
        } else if (codeDisplayMode == "2") {//DynamicMemberNo
            $("input[type='radio'][name='IsCodeRefresh']").attr("disabled", true);
            $("#CodeActiveRefreshNumber").attr("disabled", true);
        } else if (codeDisplayMode == "3") {//Diy
            $("input[type='radio'][name='IsCodeRefresh']").attr("disabled", false);
            $("#CodeActiveRefreshNumber").attr("disabled", false);
        }
    }

    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
            initCodeDisplayMode();
        }
    };

}();
