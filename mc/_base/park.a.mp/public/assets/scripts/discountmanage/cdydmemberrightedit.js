var Edit = function () {
    //保存
    var saveInfo = function () {
        var form = $('#cardfieldform');
        if (form.validate().form()) {
            var pageContent = $('#divcontent');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            formData.JMRightSetO = {
                DailyLimit: formData.DailyLimit
            }
            console.log(formData);
            //App.unblockUI(pageContent);
            //return
            var postData = {
                formData: JSON.stringify(formData)
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/CDYDMemberRightsSetSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        if (res.e == 'success') {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    //window.location.reload();
                                    location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List?mallID=" + $("#mallID").val() + "&groupid=6");
                                });
                            })
                        }
                        else {
                            $("#divErr").modal("show");
                            $("#divErr .modal-title").text(res.e);
                            if (res.d.sames) {
                                $("#divErr .showErr").text(res.d.sames);
                            }
                            //App.showTips(res.err);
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

    $(document).on("click", "#btnSave", function () {
         saveInfo();
    });

    var handleForm = function () {
        var form = $('#cardfieldform');
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                DailyLimit: {
                    //min: 1,
                    digits: true,
                },
            },
            messages: {
                DailyLimit: {
                    //min: "请输入大于0的整数",
                    digits: "请输入大于0数字",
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
        $('[data-toggle="tooltip"]').tooltip({
            html: true
        });
    }

    return {
        init: function () {
            handleForm();
        }
    };
}();