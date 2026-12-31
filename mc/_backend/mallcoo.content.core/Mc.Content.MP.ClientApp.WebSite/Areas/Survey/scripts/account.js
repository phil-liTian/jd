var Account = function () {
    var form = $('form');
    var handleBasicInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            UserName: {
                required: true,
                hasChinese: true
            },
            Email: {
                required: true,
            }
        };

        var messageList = {
            UserName: {
                required: "请填写用户名",
                hasChinese:"账号不能出现中文"
            },
            Email: {
                required: "请填写邮箱",

            }
        };

        form.validate({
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

        jQuery.validator.addMethod('hasChinese', function (value, element) { return !(/[\u4E00-\u9FA5]/gi.test(value)); }, '账号不能出现中文');//!false


        $("#btnSave").click(function () {
            createAccount();
        });
    }

    var createAccount = function (status) {
        if (form.validate().form()) {
            var data = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            $.ajax({
                url: "/survey/account/create",
                type: "POST",
                data: data,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips("创建成功", 1500, function () {
                            location.reload(true);
                        });
                    }
                    else {
                        App.showTips(res.err || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    return {
        init: function () {
            handleBasicInfo();
        }
    }
}();
