var Edit = function () {
    var form = $('#formReturnBonusRule');

    var postData = function () {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            formData.IsOpenReturnCoupon = $("#IsOpenReturnCoupon").is(":checked");
            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formData)),
                url: "/Bonus/DoEditReturnBonusRule?mallID=" + $("#MallID").val(),
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("操作成功！", 1500, function () {
                                window.location.reload();
                            });

                        } else {
                            App.showTips(res.err, 2500);
                        }
                    }
                },
                error: function (res) {
                    App.showTips("操作失败，请重试!", 2500);
                }
            });
        }
    }


    jQuery.validator.addMethod("IsIntGtZero", function (value, element) {
        value = parseInt(value);
        return this.optional(element) || value >= 0;
    }, "请输入合法数字");

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                CanByReturnDay: {
                    required: true,
                    digits:true,
                    min: 1,
                    max:30
                },
                LowerLimitBonus: {
                    required: true,
                    digits: true,
                    IsIntGtZero: true
                }
            },

            messages: {
                CanByReturnDay: {
                    required: "请输入时间",
                    digits: "请输入合法数字",
                    min: "不能小于1天",
                    max:"不能大于30天"
                },
                LowerLimitBonus: {
                    required: "请输入积分",
                    digits: "请输入合法数字",
                    IsIntGtZero: "请输入合法数字"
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

        $('#btnSave').click(function () {
            postData();
        });
    }


    return {
        init: function () {
            handleEdit();
        }
    };
}();