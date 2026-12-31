var ShopShareConfig = function () {
    var form = $('#FormShopConfig');
    var saveInfo = function () {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            var pageContent = $("#FormShopConfig");
            App.blockUI(pageContent, false);

            var rqData = "data=" + encodeURIComponent(JSON.stringify(formData));
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Shop/SaveShopShareConfig?mallID=" + $("#MallID").val() + "&shopID=" + $("#ShopID").val(),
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
                            App.showTips(res.err);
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

    var handleEdit = function () {
        //初始化微信分享图片
        App.uploadifive("up_PhotoWeiXin", "上传", 56, 25, "div_QueueForUploadWeiXin", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 300 || ph != 300) {
                            var tips = MpTools.getUploadPhotoTips(1, 300, 300, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#img_WeiXinPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //初始化微信图片删除
        $('#btn_RemoveWeixinPhoto').click(function () {
            $("#img_WeiXinPhoto").attr("src", App.FullDefaultSrc);
            $("#Photo").val('');
        });
        var tips = MpTools.getUploadPhotoTips(1, 300, 300, 4);
        $("#spanTips_Share").html(tips);
        $('#btnSave').click(function () {
            saveInfo();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        //表单验证
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: { maxlength: 50 },
                Content: { maxlength: 500 },
            },
            messages: {
                Title: {  maxlength: "长度不能超过50个字符" },
                Content: { maxlength: "长度不能超过500个字符" },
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
        })
    }

    return {
        init: function () {
            handleEdit();
        }
    };
}();