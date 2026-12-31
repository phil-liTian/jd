var Info = function () {
    var form = $('#formInfo');

    //保存数据
    var postData = function () {
        if (form.validate().form()) {
            var nickname = $("#nickName").val();
            var avatar = $("#Avatar").val();
            var rqData = "nickname=" + encodeURIComponent(nickname);
            rqData += "&avatar=" + encodeURIComponent(avatar);

            var pageContent = $('#formInfo');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Account/SetNickName",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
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

    var handleUploadify = function () {
        var folder = "sp_mall";

        App.uploadifive("AvatarUploadify", "上传", 56, 25, "divQueueForUploadify", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    $("#imgAvatar").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                    $("#Avatar").val(folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }

    var handleForm = function () {
        //var error = $('.alert-danger', form);
        //var success = $('.alert-success', form);

        //form.validate({
        //    errorElement: 'span', //default input error message container
        //    errorClass: 'help-inline', // default input error message class
        //    focusInvalid: false, // do not focus the last invalid input
        //    ignore: "",
        //    rules: {
        //        //NickName: {
        //        //    required: true
        //        //}
        //    },

        //    messages: {
        //        //NickName: {
        //        //    required: "请填写昵称"
        //        //}
        //    },

        //    invalidHandler: function (event, validator) { //display error alert on form submit              
        //        success.hide();
        //        error.show();
        //        App.scrollTo(error, -200);
        //    },

        //    highlight: function (element) { // hightlight error inputs
        //        $(element)
        //            .closest('.form-group').addClass('has-error'); // set error class to the control group
        //    },

        //    unhighlight: function (element) { // revert the change done by hightlight
        //        $(element)
        //            .closest('.form-group').removeClass('has-error'); // set error class to the control group
        //    },

        //    success: function (label) {
        //        label
        //            .closest('.form-group').removeClass('has-error'); // set success class to the control group
        //    },

        //    submitHandler: function (form) {
        //        success.show();
        //        error.hide();
        //    }

        //});

        $('#btnRemoveAvatar').click(function () {
            $("#imgAvatar").attr("src", $("#imgAvatar").attr("defaultSrc"));
            $("#Avatar").val('');
        });


        $('#btnSave').click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleForm();
            handleUploadify();
        }
    };

}();