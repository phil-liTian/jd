var Edit = function () {

    var form = $('#formData');

    //新增、编辑
    var postData = function () {
        let validata = form.validate().form();
        if (validata) {
            var pageContent = $('form');
            var formData = form.serializeObject();
            formData.MallID = Menu.mallID;
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: formData,
                url: "/JMJT/SaveClockInPalce",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/JMJT/PunchPointList?id=" + formData.ClockInActivityId+ "&mallId=" + Menu.mallID;
                            }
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

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ActivityName: {
                    required: true,
                    maxlength: 20,
                },
                ActivityDescription: {
                    required: true
                },
                TimeArea: {
                    required: true
                }
            },
            messages: {
                ActivityName: {
                    required: "请输入活动名称"
                },
                ActivityDescription: {
                    required: "请输入活动参与方式"
                },
                TimeArea: {
                    required: "请选择活动时间"
                },
                imgSharePhotoPhoto: {
                    required: "请上传转发图片"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        App.uploadifive("fileiconImg", "上传", 56, 25, "divQueueForShareUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw !=120|| ph!=120) { App.showTips("请上传宽高为120*120的图片"); return false; }//160*160
                        $("#imgfileiconImg").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#iconImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $("#btnSave").click(function () {
            postData();
        });

    }

    var ConfirmClose = function () {
        $("#confirmModal").modal("show");
    }
    var doConfirmClose = function () {
        location.href = "/JMJT/PunchPointList?id=" + $("#ClockInActivityId").val() + "&mallId=" + Menu.mallID
    }

    return {
        init: function () {
            handleForm();
        },
        ConfirmClose: ConfirmClose,
        doConfirmClose: doConfirmClose
    }
}();