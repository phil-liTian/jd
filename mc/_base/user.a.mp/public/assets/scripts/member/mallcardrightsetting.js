var MallCardRightSetting = function () {
    var form = $('#formInfo');

    //保存数据
    var postData = function () {
        if (form.validate().form()) {

            var formJson = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var data = {};
            data.postData = JSON.stringify(formJson);
            $.ajax({
                type: "POST",
                data: data,
                url: mpGlobalUtils.createRequestPath("/Member/DoEditMallCardRightSetting"),
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.Message, 1500, function () {
                            window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
    }

    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#CardOtherRights").val(App.img_folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#CardOtherRights").val($("#photoUrl").attr("defaultSrc"));
        });
    }

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                CardOtherRights: {
                    required: true
                },
            },

            messages: {
                CardOtherRights: {
                    required: "请上传权益说明"
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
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

        $('#bgColor').colorpicker({
            format: 'hex'
        });

        $('#fontColor').colorpicker({
            format: 'hex'
        });

        $('#btnSave').click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleForm();
            handleUploadify();
            App.scrollTop();
        }
    };
}();